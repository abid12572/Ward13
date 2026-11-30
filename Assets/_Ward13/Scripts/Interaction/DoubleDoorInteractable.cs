
using UnityEngine;

public class DoubleDoorInteractable : MonoBehaviour, IInteractable
{
    public Transform leftDoorPivot;
    public Transform rightDoorPivot;

    public float leftOpenAngle = -90f;
    public float rightOpenAngle = 90f;
    public float openSpeed = 3f;

    private bool isOpen = false;

    private Quaternion leftClosedRotation;
    private Quaternion rightClosedRotation;

    private Quaternion leftOpenRotation;
    private Quaternion rightOpenRotation;

    void Start()
    {
        leftClosedRotation = leftDoorPivot.localRotation;
        rightClosedRotation = rightDoorPivot.localRotation;

        leftOpenRotation = leftClosedRotation *
            Quaternion.Euler(0f, leftOpenAngle, 0f);

        rightOpenRotation = rightClosedRotation *
            Quaternion.Euler(0f, rightOpenAngle, 0f);
    }

    void Update()
    {
        Quaternion leftTargetRotation;
        Quaternion rightTargetRotation;

        if (isOpen)
        {
            leftTargetRotation = leftOpenRotation;
            rightTargetRotation = rightOpenRotation;
        }
        else
        {
            leftTargetRotation = leftClosedRotation;
            rightTargetRotation = rightClosedRotation;
        }

        leftDoorPivot.localRotation = Quaternion.Slerp(
            leftDoorPivot.localRotation,
            leftTargetRotation,
            openSpeed * Time.deltaTime
        );

        rightDoorPivot.localRotation = Quaternion.Slerp(
            rightDoorPivot.localRotation,
            rightTargetRotation,
            openSpeed * Time.deltaTime
        );
    }

    public void Interact()
    {
        isOpen = !isOpen;
    }
}
