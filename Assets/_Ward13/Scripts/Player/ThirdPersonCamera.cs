
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;

    public float distance = 4f;
    public float shoulderOffset = 0.8f;
    public float verticalOffset = 0.2f;

    public float mouseSensitivity = 0.15f;

    public float minPitch = -20f;
    public float maxPitch = 60f;

    public float collisionRadius = 0.25f;
    public float collisionPadding = 0.15f;

    [SerializeField] private bool adjustPivotUnderCeilings;

    private float yaw;
    private float pitch = 15f;
    private Transform lastTarget;
    private Vector3 previousTargetPosition;
    private float previousPivotY;
    private Vector3 previousOffset;
    private float? previousCloseOrbitAngle;
    private Quaternion automaticFraming = Quaternion.identity;
    public Vector3 AimHeading => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
    private static readonly float[] CloseOrbitAngles = { 0f, 28f, -28f, 50f, -50f, 80f, -80f, 105f, -105f };

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = transform.eulerAngles.y;

        float savedSensitivity = Mathf.Clamp01(
            PlayerPrefs.GetFloat("MouseSensitivity", 0.5f)
        );

        mouseSensitivity *= Mathf.Lerp(
            1f / 3f, 5f / 3f, savedSensitivity
        );
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        if (Mouse.current != null)
        {
            Vector2 mouseDelta =
                Mouse.current.delta.ReadValue();

            yaw += mouseDelta.x * mouseSensitivity;
            pitch -= mouseDelta.y * mouseSensitivity;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rotation =
            Quaternion.Euler(pitch, yaw, 0f);

        Vector3 pivotPosition =
            target.position
            + Vector3.up * verticalOffset;

        int collisionMask = Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player");

        const float ceilingClearance = 1.25f;
        const float ceilingProbeOffset = 0.45f;
        if (adjustPivotUnderCeilings)
        {
            float probeDistance = ceilingClearance + ceilingProbeOffset;
            float approachRadius = collisionRadius + 0.65f;
            Vector3 approachStart = pivotPosition - Vector3.up * (ceilingProbeOffset + approachRadius);
            Vector3 probeStart = pivotPosition - Vector3.up * (ceilingProbeOffset + collisionRadius);

            // Ease toward the lower framing before the collision sphere reaches a lintel.
            if (Physics.SphereCast(approachStart, approachRadius, Vector3.up, out RaycastHit approach,
                    probeDistance, collisionMask, QueryTriggerInteraction.Ignore) &&
                approach.normal.y < -0.15f)
            {
                float gap = Vector3.ProjectOnPlane(approach.point - pivotPosition, Vector3.up).magnitude;
                float proximity = Mathf.InverseLerp(approachRadius, collisionRadius + 0.08f, gap);
                float lowHeight = Mathf.Min(pivotPosition.y, approach.point.y - ceilingClearance);
                pivotPosition.y = Mathf.Lerp(pivotPosition.y, lowHeight, Mathf.SmoothStep(0f, 1f, proximity));
            }

            // Use the actual collision radius as a hard clearance check at the edge.
            if (Physics.SphereCast(probeStart, collisionRadius, Vector3.up, out RaycastHit ceiling,
                    probeDistance, collisionMask, QueryTriggerInteraction.Ignore))
            {
                pivotPosition.y = Mathf.Min(pivotPosition.y, probeStart.y + ceilingProbeOffset
                    + collisionRadius - probeDistance + ceiling.distance);
            }
        }

        bool sameTarget = lastTarget == target;
        float followBlend = 1f - Mathf.Exp(-14f * Time.deltaTime);
        Vector3 lookAhead = Vector3.zero;
        if (adjustPivotUnderCeilings && sameTarget)
        {
            Vector3 travel = Vector3.ProjectOnPlane(target.position - previousTargetPosition, Vector3.up);
            lookAhead = Vector3.ClampMagnitude(travel * (0.11f / Mathf.Max(Time.deltaTime, 0.005f)), 0.8f);

            // Lower immediately for a ceiling. Bound the rise so the rear arm can clear the lintel.
            float desiredHeight = pivotPosition.y;
            float easedHeight = Mathf.Lerp(previousPivotY, desiredHeight, followBlend);
            pivotPosition.y = Mathf.Min(desiredHeight,
                Mathf.Min(easedHeight, previousPivotY + 3.5f * Time.deltaTime));

            if (pivotPosition.y > previousPivotY + 0.001f && previousOffset.sqrMagnitude > 1f)
            {
                // Check the beam along the existing arm here and ahead before raising the pivot.
                Vector3 clearanceProbe = pivotPosition;
                float raisedClearance = GetClearDistance(clearanceProbe, previousOffset, collisionMask);
                float retainedLength = previousOffset.magnitude - 0.15f;
                if (raisedClearance >= retainedLength && lookAhead.sqrMagnitude > 0.0001f)
                {
                    clearanceProbe += lookAhead;
                    raisedClearance = GetClearDistance(clearanceProbe, previousOffset, collisionMask);
                }

                Vector3 lowerPivot = clearanceProbe;
                lowerPivot.y = previousPivotY;
                if (raisedClearance < retainedLength &&
                    GetClearDistance(lowerPivot, previousOffset, collisionMask) > raisedClearance + 0.15f)
                {
                    pivotPosition.y = previousPivotY;
                }
            }
        }

        Vector3 arm = rotation * new Vector3(shoulderOffset, 0f, -distance);
        float clearDistance = GetClearDistance(pivotPosition, arm, collisionMask);
        float? closeOrbitAngle = null;
        float? retainedAngle = sameTarget ? previousCloseOrbitAngle : null;
        if (adjustPivotUnderCeilings && clearDistance < (retainedAngle.HasValue ? 1.55f : 1.2f))
        {
            Vector3 shortArm = rotation * (Vector3.back * Mathf.Min(distance, 2.2f));
            shortArm.y = Mathf.Min(shortArm.y, 0.28f);

            // Keep a usable side until the rear view clears or that side becomes blocked.
            if (retainedAngle is float angle)
            {
                Vector3 retainedArm = Quaternion.AngleAxis(angle, Vector3.up) * shortArm;
                float retainedDistance = GetClearDistance(pivotPosition, retainedArm, collisionMask);
                if (retainedDistance >= 0.8f && retainedDistance > clearDistance + 0.12f)
                {
                    arm = retainedArm;
                    clearDistance = retainedDistance;
                    closeOrbitAngle = angle;
                }
            }

            if (!closeOrbitAngle.HasValue)
            {
                foreach (float candidateAngle in CloseOrbitAngles)
                {
                    // Use a large angle only when a rear view leaves the camera inside the character.
                    if (Mathf.Abs(candidateAngle) > 60f && clearDistance >= 0.65f)
                        break;

                    Vector3 candidate = Quaternion.AngleAxis(candidateAngle, Vector3.up) * shortArm;
                    float candidateDistance = GetClearDistance(pivotPosition, candidate, collisionMask);
                    if (candidateDistance <= clearDistance + 0.12f)
                        continue;

                    arm = candidate;
                    clearDistance = candidateDistance;
                    closeOrbitAngle = candidateAngle;
                    if (clearDistance >= 1.4f)
                        break;
                }
            }
        }

        Vector3 offset = arm.normalized * clearDistance;
        if (adjustPivotUnderCeilings && sameTarget)
        {
            // Follow the orbit arc without shortening the arm through the character on a sharp turn.
            Vector3 candidate = Vector3.Slerp(previousOffset, offset, followBlend);
            float candidateClearance = GetClearDistance(pivotPosition, candidate, collisionMask);
            if (candidateClearance > 1f && lookAhead.sqrMagnitude > 0.0001f)
            {
                // Begin retracting as a moving player approaches the edge of an opening.
                float nearClearance = GetClearDistance(pivotPosition + lookAhead * 0.45f, candidate, collisionMask);
                float farClearance = GetClearDistance(pivotPosition + lookAhead, candidate, collisionMask);
                float anticipatedClearance = Mathf.Min(
                    Mathf.Lerp(nearClearance, candidateClearance, 0.45f),
                    Mathf.Lerp(farClearance, candidateClearance, 0.75f));
                float gradualRetraction = previousOffset.magnitude - 10f * Time.deltaTime;
                candidateClearance = Mathf.Min(candidateClearance,
                    Mathf.Max(anticipatedClearance, gradualRetraction));
            }

            offset = candidate.normalized * candidateClearance;
        }

        Vector3 finalCameraPosition = pivotPosition + offset;
        if (adjustPivotUnderCeilings)
        {
            Quaternion aimRotation = rotation;
            bool usedAlternate = closeOrbitAngle.HasValue;
            Vector3 horizontalOffset = Vector3.ProjectOnPlane(offset, Vector3.up);
            if (usedAlternate && horizontalOffset.sqrMagnitude > 0.04f)
            {
                float followYaw = Vector3.SignedAngle(Vector3.forward, -horizontalOffset, Vector3.up);
                rotation = Quaternion.Euler(pitch, followYaw, 0f);
            }

            float framingWeight = Mathf.InverseLerp(2.35f, 0.65f, offset.magnitude);
            if (usedAlternate)
                framingWeight = Mathf.Max(framingWeight, 0.65f);

            Vector3 subjectDirection = target.position - Vector3.up * 0.65f - finalCameraPosition;
            Vector3 horizontalDirection = Vector3.ProjectOnPlane(subjectDirection, Vector3.up);
            if (framingWeight > 0f && horizontalDirection.sqrMagnitude > 0.04f)
            {
                rotation = Quaternion.Slerp(rotation,
                    Quaternion.LookRotation(subjectDirection, Vector3.up), framingWeight);
            }

            // Smooth automatic framing without delaying the mouse-controlled aim.
            Quaternion desiredFraming = Quaternion.Inverse(aimRotation) * rotation;
            automaticFraming = sameTarget
                ? Quaternion.RotateTowards(automaticFraming,
                    Quaternion.Slerp(automaticFraming, desiredFraming, followBlend),
                    240f * Time.deltaTime)
                : desiredFraming;
            rotation = aimRotation * automaticFraming;
        }

        lastTarget = target;
        previousTargetPosition = target.position;
        previousPivotY = pivotPosition.y;
        previousOffset = offset;
        previousCloseOrbitAngle = closeOrbitAngle;
        transform.position = finalCameraPosition;
        transform.rotation = rotation;
    }

    private float GetClearDistance(Vector3 pivot, Vector3 arm, int collisionMask)
    {
        float length = arm.magnitude;
        if (length > 0.001f &&
            Physics.SphereCast(pivot, collisionRadius, arm / length, out RaycastHit hit,
                length, collisionMask, QueryTriggerInteraction.Ignore))
        {
            return Mathf.Max(hit.distance - collisionPadding, 0f);
        }

        return length;
    }
}
