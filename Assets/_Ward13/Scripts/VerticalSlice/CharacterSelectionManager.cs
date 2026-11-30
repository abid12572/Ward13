using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectionManager : MonoBehaviour
{
    public static string SelectedCharacter = "";

    public void SelectHaider()
    {
        SelectedCharacter = "Haider";
        SceneManager.LoadScene("Hospital_V2");
    }

    public void SelectAreeba()
    {
        SelectedCharacter = "Areeba";
        SceneManager.LoadScene("Hospital_V2");
    }

    public void SelectAbid()
    {
        SelectedCharacter = "Abid";
        SceneManager.LoadScene("Hospital_V2");
    }
}