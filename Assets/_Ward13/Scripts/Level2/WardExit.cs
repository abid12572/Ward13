using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Ward13.AI;
using Ward13.Horror;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>Puzzle 5 and the ending: the exit needs the generator and Dr. Hale's keycard.</summary>
    public class WardExit : MonoBehaviour, IStoryInteractable
    {
        public Transform[] leftDoor, rightDoor;
        public Renderer statusLight;
        public Material greenLight;
        public float openSeconds = 2f;
        public string mainMenuScene = "MainMenu";
        public DialogueLine[] lastWords =
        {
            new DialogueLine("Adam", "Go. The door will not stay open for me."),
            new DialogueLine("Adam", "Tell them we were here. All twenty-seven of us."),
        };
        [TextArea(3, 8)] public string endCard =
            "<size=150%><color=#C0392B><b>WARD 13</b></color></size>\n\nYou got out.\n\n" +
            "<size=60%><i>26 patients died in the fire. 27 were on the list.\nAdam is still in there.</i></size>";

        public void Interact()
        {
            WardProgress progress = WardProgress.Instance;
            if (progress.Escaped) return;
            if (!progress.GeneratorOn) { WardProgress.Say("The exit has no power. The generator must be close."); return; }
            if (!progress.HasKeycard) { WardProgress.Say("It wants a keycard. Dr. Hale had one."); return; }
            progress.Escape();
            foreach (EnemyAI enemy in EnemyAI.Active.ToArray()) enemy.gameObject.SetActive(false);   // safe now
            DialogueUI.Instance.Play(lastWords, () => StartCoroutine(Ending()));
        }

        IEnumerator Ending()
        {
            PlayerFreeze.Set(true);
            statusLight.sharedMaterial = greenLight;

            for (float moved = 0f; moved < 1.05f;)
            {
                float step = 1.05f / openSeconds * Time.deltaTime;
                moved += step;
                foreach (Transform t in leftDoor) t.position += Vector3.left * step;
                foreach (Transform t in rightDoor) t.position += Vector3.right * step;
                yield return null;
            }

            ScreenFader fader = ScreenFader.Instance;
            fader.SetColor(Color.black);
            yield return fader.FadeTo(1f, 1.5f);
            TitleCard card = TitleCard.Show(endCard, 0f, 60f);
            yield return card.FadeText(1f, 1.5f);
            yield return new WaitForSecondsRealtime(2f);
            card.Text.text += "\n\n<size=35%><color=#999999>Press E to return to the main menu</color></size>";
            while (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) yield return null;

            card.Close();
            fader.SetAlpha(0f);                  // the fader survives scene loads
            PlayerFreeze.Set(false);
            HospitalStory.IsNight = false;       // a new game starts by day again
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(mainMenuScene);
        }
    }
}
