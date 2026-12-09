using UnityEngine;

public class Ward13Interactable : MonoBehaviour, IInteractable
{
    public enum Role { Record, Key, EmergencyExit, EndingTrigger }

    public Ward13Loop loop;
    public Role role;
    public Transform inspectionView;

    public bool IsAvailable => role != Role.EndingTrigger
        && (role != Role.EmergencyExit || !loop.ExitOpen);

    public void Interact()
    {
        switch (role)
        {
            case Role.Record: loop.ReadRecord(inspectionView); break;
            case Role.Key: loop.CollectKey(gameObject); break;
            case Role.EmergencyExit: loop.UseExit(); break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (role == Role.EndingTrigger) loop.Escape(other);
    }
}

