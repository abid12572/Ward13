using UnityEngine;
using UnityEngine.SceneManagement;
using Ward13.Story;

public class CharacterSelectionManager : MonoBehaviour
{
    public static string SelectedCharacter = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSelection()
    {
        SelectedCharacter = "";
    }

    public void SelectHaider() => Choose("Haider");
    public void SelectAreeba() => Choose("Areeba");
    public void SelectAbid() => Choose("Abid");

    /// <summary>First the car crash of this character, then the hospital where he or she wakes up.</summary>
    private void Choose(string character)
    {
        if (Cutscene.Playing) return;
        SelectedCharacter = character;
        Cutscene.Play("Crash_" + character, () => SceneManager.LoadScene("Hospital_V2"));
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
