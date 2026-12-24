using System.Collections;
using UnityEngine;
using Ward13.Sound;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Ward13.AI;
using Ward13.Horror;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>Puzzle 7 and the ending: the exit needs the generator and Dr. Hale's keycard. WardEnding plays the last cutscene.</summary>
    public class WardExit : MonoBehaviour, IStoryInteractable
    {
        public Transform[] leftDoor, rightDoor;
        public Renderer statusLight;
        public Material greenLight;
        public string mainMenuScene = "MainMenu";
        public DialogueLine[] lastWords =
        {
            new DialogueLine("Adam", "Jao. Yeh darwaza mere liye nahi khulta."),
            new DialogueLine("{player}", "Adam… tum bhi chalo mere saath."),
            new DialogueLine("Adam", "Main to us raat hi yahin reh gaya tha. Bas logon ko bata dena hum yahan thay."),
            new DialogueLine("Adam", "Hum sattaees ke sattaees."),
        };
        [TextArea(3, 8)] public string endCard =
            "<size=150%><color=#C0392B><b>WARD 13</b></color></size>\n\nTum bach gaye.\n\n" +
            "<size=60%><i>Aag mein 26 patients mare thay. List mein 27 naam thay.\nAdam abhi bhi wahin hai.</i></size>";

        public void Interact()
        {
            WardProgress progress = WardProgress.Instance;
            if (progress.Escaped) return;
            if (!progress.GeneratorOn) { WardProgress.Say("Exit mein power nahi hai. Pehle generator chalana hoga."); return; }
            if (!progress.HasKeycard) { WardProgress.Say("Keycard maang raha hai. Dr. Hale ka keycard chahiye."); return; }
            progress.Escape();
            foreach (EnemyAI enemy in EnemyAI.Active.ToArray()) enemy.gameObject.SetActive(false);   // safe now
            DialogueUI.Instance.Play(lastWords, () => StartCoroutine(Ending()));      // Adam is only heard
        }

        IEnumerator Ending()
        {
            PlayerFreeze.Set(true);
            Sfx.Loop("ending_music", transform, 0.7f, 0f, 1.5f).loop = false;
            yield return WardEnding.Play(this);          // the last cutscene, ends with a black screen

            ScreenFader fader = ScreenFader.Instance;
            fader.SetColor(Color.black);
            fader.SetAlpha(1f);
            TitleCard card = TitleCard.Show(endCard, 0f, 60f);
            yield return card.FadeText(1f, 1.5f);
            yield return new WaitForSecondsRealtime(2f);
            card.Text.text += "\n\n<size=35%><color=#999999>[E]  main menu</color></size>";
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
