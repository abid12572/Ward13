using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    public PlayerInventory playerInventory;
    public ObjectiveManager objectiveManager;

    public void Interact()
    {
        playerInventory.AddTestKey();

        objectiveManager.SetObjective("Unlock the door");

        gameObject.SetActive(false);
    }
}