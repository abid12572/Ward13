using UnityEngine;
using TMPro;

public class ObjectiveManager : MonoBehaviour
{
    public TextMeshProUGUI objectiveText;

    void Start()
    {
        SetObjective("Find the key");
    }

    public void SetObjective(string newObjective)
    {
        objectiveText.text = "Objective: " + newObjective;
    }
}