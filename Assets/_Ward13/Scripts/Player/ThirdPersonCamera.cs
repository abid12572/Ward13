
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

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = transform.eulerAngles.y;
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
        Vector3 ceilingProbeStart = pivotPosition - Vector3.up * ceilingProbeOffset;
        if (adjustPivotUnderCeilings &&
            Physics.Raycast(ceilingProbeStart, Vector3.up, out RaycastHit ceiling,
                ceilingClearance + ceilingProbeOffset, collisionMask, QueryTriggerInteraction.Ignore))
        {
            pivotPosition.y -= ceilingClearance + ceilingProbeOffset - ceiling.distance;
        }

        Vector3 shoulderPosition =
            pivotPosition
            + rotation * Vector3.right * shoulderOffset;

        Vector3 desiredCameraPosition =
            shoulderPosition
            - rotation * Vector3.forward * distance;

        Vector3 direction =
            desiredCameraPosition - pivotPosition;

        float castDistance = direction.magnitude;

        Vector3 finalCameraPosition =
            desiredCameraPosition;

        // Detect obstacles between target and camera
        if (castDistance > 0.001f &&
            Physics.SphereCast(
                pivotPosition,
                collisionRadius,
                direction.normalized,
                out RaycastHit hit,
                castDistance,
                collisionMask,
                QueryTriggerInteraction.Ignore))
        {
            float safeDistance = Mathf.Max(
                hit.distance - collisionPadding,
                0f
            );

            finalCameraPosition =
                pivotPosition
                + direction.normalized * safeDistance;
        }

        if (adjustPivotUnderCeilings)
        {
            float followDistance = Vector3.Distance(finalCameraPosition, pivotPosition);
            float framingWeight = Mathf.InverseLerp(1.6f, 0.65f, followDistance);
            Vector3 subjectDirection = target.position - Vector3.up * 0.45f - finalCameraPosition;
            Vector3 horizontalDirection = Vector3.ProjectOnPlane(subjectDirection, Vector3.up);
            if (framingWeight > 0f && horizontalDirection.sqrMagnitude > 0.04f)
            {
                rotation = Quaternion.Slerp(rotation,
                    Quaternion.LookRotation(subjectDirection, Vector3.up), framingWeight);
            }
        }

        transform.position = finalCameraPosition;
        transform.rotation = rotation;
    }
}
