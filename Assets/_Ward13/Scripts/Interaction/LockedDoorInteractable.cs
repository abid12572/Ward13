using UnityEngine;

public class LockedDoorInteractable : MonoBehaviour, IInteractable
{
    public Transform doorPivot;
    public PlayerInventory playerInventory;
    public ObjectiveManager objectiveManager;

    public float openAngle = 90f;
    public float openSpeed = 3f;

    private bool isOpen = false;
    private bool isUnlocked = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        closedRotation = doorPivot.localRotation;

        openRotation = Quaternion.Euler(
            0f,
            doorPivot.localEulerAngles.y + openAngle,
            0f
        );
    }

    void Update()
    {
        Quaternion targetRotation;

        if (isOpen)
        {
            targetRotation = openRotation;
        }
        else
        {
            targetRotation = closedRotation;
        }

        doorPivot.localRotation = Quaternion.Slerp(
            doorPivot.localRotation,
            targetRotation,
            openSpeed * Time.deltaTime
        );
    }

    public void Interact()
    {
        if (!isUnlocked)
        {
            if (playerInventory.hasTestKey)
            {
                isUnlocked = true;
                Debug.Log("Door unlocked.");

                objectiveManager.SetObjective("Enter the next area");
            }
            else
            {
                Debug.Log("The door is locked. Find the key.");
                return;
            }
        }

        isOpen = !isOpen;
    }
}