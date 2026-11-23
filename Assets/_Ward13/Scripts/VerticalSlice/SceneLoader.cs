using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadCharacterSelection()
    {
        SceneManager.LoadScene("CharacterSelection");
    }

    public void LoadHospital()
    {
        SceneManager.LoadScene("Hospital");
    }

    public void LoadWard13()
    {
        SceneManager.LoadScene("Ward13");
    }

    public void LoadVerticalSliceEnd()
    {
        SceneManager.LoadScene("VerticalSliceEnd");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}