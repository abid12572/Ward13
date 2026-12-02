using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMovement : MonoBehaviour
{
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;
    public float gravity = -9.81f;
    public float rotationSpeed = 10f;

    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
                input.y += 1f;

            if (Keyboard.current.sKey.isPressed)
                input.y -= 1f;

            if (Keyboard.current.dKey.isPressed)
                input.x += 1f;

            if (Keyboard.current.aKey.isPressed)
                input.x -= 1f;
        }

        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 move = Vector3.zero;

        if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;
            if (cameraTransform.TryGetComponent(out ThirdPersonCamera orbitCamera))
            {
                // The collision camera can look sideways while the player's aim stays fixed.
                forward = orbitCamera.AimHeading;
                right = Vector3.Cross(Vector3.up, forward);
            }

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            move = forward * input.y + right * input.x;
        }

        // Rotate toward movement direction
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(move, Vector3.up);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Sprint with Left Shift
        bool isSprinting =
            Keyboard.current != null &&
            Keyboard.current.leftShiftKey.isPressed &&
            input.magnitude > 0.1f;

        float currentSpeed = isSprinting ? sprintSpeed : walkSpeed;

        if (controller.isGrounded && velocity.y < 0f)
        {
            // Keep contact on the hospital's 1:2 stair ramps even while sprinting downhill.
            velocity.y = -Mathf.Max(2f, move.magnitude * currentSpeed * 0.55f);
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move((move * currentSpeed + velocity) * Time.deltaTime);
    }
}
