using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectionManager : MonoBehaviour
{
    public static string SelectedCharacter = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSelection()
    {
        SelectedCharacter = "";
    }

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

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}