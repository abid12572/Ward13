using UnityEngine;

public class DoorInteractable : MonoBehaviour, IInteractable
{
    public Transform doorPivot;
    public float openAngle = 90f;
    public float openSpeed = 3f;

    private bool isOpen = false;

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
        isOpen = !isOpen;
    }
}