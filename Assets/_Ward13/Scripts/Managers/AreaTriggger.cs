using UnityEngine;

public class AreaTrigger : MonoBehaviour
{
    public ObjectiveManager objectiveManager;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        PlayerInventory player =
            other.GetComponent<PlayerInventory>();

        if (player != null)
        {
            hasTriggered = true;

            objectiveManager.SetObjective("Objective Complete");

            Debug.Log("Player entered the next area.");
        }
    }
}