using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public bool hasTestKey = false;

    public void AddTestKey()
    {
        hasTestKey = true;
        Debug.Log("Test Key collected.");
    }
}