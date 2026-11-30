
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

        // Ignore the Player layer
        int collisionMask =
            Physics.DefaultRaycastLayers
            & ~LayerMask.GetMask("Player");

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

        transform.position = finalCameraPosition;
        transform.rotation = rotation;
    }
}
