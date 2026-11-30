
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;
    public TextMeshProUGUI interactionText;

    private const float DoorReach = 2.1f;
    private const float DoorFacingThreshold = 0.55f;
    private readonly Collider[] nearbyColliders = new Collider[48];
    private ThirdPersonCamera thirdPersonCamera;
    private ElevatorControl elevator;
    private int interactionMask;
    private GameObject promptContainer;

    public void BindInteractionPrompt(TextMeshProUGUI label, GameObject container)
    {
        SetPromptVisible(false);
        interactionText = label;
        promptContainer = label != null ? container : null;
        SetPromptVisible(false);
    }

    private void SetPromptVisible(bool visible)
    {
        var view = promptContainer != null ? promptContainer :
            interactionText != null ? interactionText.gameObject : null;
        if (view != null && view.activeSelf != visible)
            view.SetActive(visible);
    }

    private void OnDisable() => SetPromptVisible(false);

    void Start()
    {
        // Automatically find the Main Camera
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (playerCamera != null)
            thirdPersonCamera = playerCamera.GetComponent<ThirdPersonCamera>();

        elevator = FindFirstObjectByType<ElevatorControl>();
        interactionMask = Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player");

        SetPromptVisible(false);
    }

    void Update()
    {
        if (playerCamera == null)
        {
            SetPromptVisible(false);
            return;
        }

        bool pressed = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        if (!pressed && interactionText == null)
            return;

        var ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        IInteractable target = Physics.SphereCast(ray, 0.35f, out RaycastHit hit,
            interactionDistance, interactionMask)
            ? hit.collider.GetComponentInParent<IInteractable>()
            : null;

        if (target is Ward13Interactable wardTarget && !wardTarget.IsAvailable)
            target = null;

        if (target == null || IsDoor(target))
            target = FindNearbyInteractable();

        if (target == null && elevator && elevator.CanReach(this,
            thirdPersonCamera ? thirdPersonCamera.AimHeading : playerCamera.transform.forward))
            target = elevator;

        SetPromptVisible(interactionText != null && target != null);

        if (target != null && pressed)
            target.Interact();
    }

    private IInteractable FindNearbyInteractable()
    {
        Vector3 origin = transform.position + Vector3.up * 0.3f;
        Vector3 bodyHeading = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        Vector3 aimHeading = thirdPersonCamera != null
            ? thirdPersonCamera.AimHeading
            : Vector3.ProjectOnPlane(playerCamera.transform.forward, Vector3.up).normalized;
        float reach = Mathf.Min(DoorReach, interactionDistance);
        int count = Physics.OverlapSphereNonAlloc(origin, reach, nearbyColliders,
            interactionMask, QueryTriggerInteraction.Ignore);
        float bestScore = float.PositiveInfinity;
        IInteractable bestDoor = null;

        for (int i = 0; i < count; i++)
        {
            Collider candidate = nearbyColliders[i];
            var door = candidate.GetComponentInParent<IInteractable>();
            // Doors, Ward 13 items and the hospital story's NPCs / props are found by standing next to them.
            if (!IsDoor(door) && !(door is Ward13Interactable wardItem && wardItem.IsAvailable) &&
                !(door is Ward13.Story.IStoryInteractable))
                continue;

            // The leaf can swing behind the frame, so test a point on its visible face.
            Vector3 point = candidate.ClosestPoint(origin);
            Vector3 offset = point - origin;
            float distance = offset.magnitude;
            if (distance < 0.01f || distance > reach)
                continue;

            Vector3 heading = Vector3.ProjectOnPlane(offset, Vector3.up).normalized;
            float facing = Mathf.Max(Vector3.Dot(heading, bodyHeading), Vector3.Dot(heading, aimHeading));
            float score = distance + (1f - facing) * 0.35f;
            if (facing < DoorFacingThreshold || score >= bestScore)
                continue;

            if (!Physics.Raycast(origin, offset / distance, out RaycastHit obstruction,
                distance + 0.04f, interactionMask, QueryTriggerInteraction.Ignore) ||
                obstruction.collider.GetComponentInParent<IInteractable>() != door)
                continue;

            bestScore = score;
            bestDoor = door;
        }

        return bestDoor;
    }

    private static bool IsDoor(IInteractable target)
    {
        return target is DoorInteractable || target is DoubleDoorInteractable ||
            target is LockedDoorInteractable;
    }
}
