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
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            yaw += mouseDelta.x * mouseSensitivity;
            pitch -= mouseDelta.y * mouseSensitivity;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 shoulderPosition =
            target.position
            + rotation * Vector3.right * shoulderOffset
            + Vector3.up * verticalOffset;

        Vector3 desiredCameraPosition =
            shoulderPosition
            - rotation * Vector3.forward * distance;

        Vector3 direction =
            desiredCameraPosition - shoulderPosition;

        float finalDistance = distance;

        // Check for walls/objects between player and camera
        if (Physics.SphereCast(
            shoulderPosition,
            collisionRadius,
            direction.normalized,
            out RaycastHit hit,
            distance))
        {
            finalDistance =
                Mathf.Max(
                    hit.distance - collisionPadding,
                    0.5f
                );
        }

        Vector3 finalCameraPosition =
            shoulderPosition
            - rotation * Vector3.forward * finalDistance;

        transform.position = finalCameraPosition;
        transform.rotation = rotation;
    }
}