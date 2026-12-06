using UnityEngine;

public class Ward13Ending : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Ward13Loop.EnsureEventSystem();
        var canvas = Ward13Loop.CreateCanvas("Vertical slice ending", 20);
        var panel = Ward13Loop.Panel(canvas, new Vector2(3400, 2400));
        Ward13Loop.Label(panel, "WARD 13 / VERTICAL SLICE COMPLETE", 23,
            new Vector2(920, 55), new Vector2(0, 165));
        Ward13Loop.Label(panel, "YOU ESCAPED", 62, new Vector2(920, 90), new Vector2(0, 65));
        Ward13Loop.Label(panel, "But the truth remains buried.\nTO BE CONTINUED...", 26,
            new Vector2(920, 95), new Vector2(0, -43));
        Ward13Loop.AddButton(panel, "MAIN MENU", new Vector2(0, -164),
            gameObject.AddComponent<SceneLoader>().LoadMainMenu);
    }
}

