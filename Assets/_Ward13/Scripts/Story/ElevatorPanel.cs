using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Ward13.Horror;

namespace Ward13.Story
{
    /// <summary>
    /// Hospital-level rules for Abid's ElevatorControl: by day the 13 button is hidden (and refused if pressed);
    /// at night the lift dings to pull the player over, 13 appears, and pressing it takes the player to Level 2
    /// (the Ward13 scene). The old "Under development" card only shows if that scene is missing from the build.
    /// </summary>
    public class ElevatorPanel : MonoBehaviour
    {
        public float dingInterval = 14f;
        public string mainMenuScene = "MainMenu";
        public string ward13Scene = "Ward13";
        [TextArea] public string panelThought = "Barah button… aur yeh terah? Yeh pehle to yahan nahi tha.";
        [TextArea] public string pressThought = "Kareem chacha ne mana kiya tha…";
        [TextArea(4, 8)] public string endCard =
            "<size=150%><color=#C0392B><b>WARD 13</b></color></size>\n<size=70%>Under development</size>\n\n" +
            "<size=55%>Abhi 60% bana hai – 100% hone ka intezar karein to see what's inside…\n\n<i>Kareem ne mana kiya tha na?</i></size>";

        [Tooltip("AudioSource at the elevator that plays the ding at night.")]
        public AudioSource dingSource;

        static ElevatorPanel instance;
        GameObject floor13Button, modal;
        float nextDing;
        bool thoughtShown, ending, nightApplied;
        readonly System.Collections.Generic.List<TMP_Text> cabin13 = new System.Collections.Generic.List<TMP_Text>();
        TMP_Text indicator;
        string indicatorDay;
        Color indicatorDayColor;

        void OnEnable()
        {
            instance = this;
            ElevatorControl.Floor13Handler = HandleFloor13;
        }

        void OnDisable()
        {
            if (ElevatorControl.Floor13Handler == (System.Func<string>)HandleFloor13) ElevatorControl.Floor13Handler = null;
            if (instance == this) instance = null;
        }

        void Start()
        {
            if (dingSource == null)
            {
                var lift = FindFirstObjectByType<ElevatorControl>();
                dingSource = new GameObject("Elevator Ding").AddComponent<AudioSource>();
                dingSource.transform.position = lift ? lift.transform.position : transform.position;
                dingSource.spatialBlend = 1f;
                dingSource.minDistance = 4f;
                dingSource.maxDistance = 45f;
                dingSource.rolloffMode = AudioRolloffMode.Linear;
                dingSource.volume = 0.9f;
            }
            if (dingSource.clip == null) dingSource.clip = Ward13Audio.Ding;

            // Abid's 3D cabin labels: the "13" button label is hidden by day; the floor indicator shows 13 at night.
            foreach (var t in FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))
            {
                if (t is TextMeshPro && t.text.Trim() == "13") { cabin13.Add(t); t.enabled = false; }
                if (t.name == "Floor_Indicator_Label_Depth_Tested") { indicator = t; indicatorDay = t.text; indicatorDayColor = t.color; }
            }
        }

        void ApplyNightLabels(bool night)
        {
            foreach (var t in cabin13) if (t) t.enabled = night;
            if (indicator)
            {
                indicator.text = night ? "13" : indicatorDay;
                indicator.color = night ? new Color(0.9f, 0.15f, 0.12f) : indicatorDayColor;
            }
        }

        public static void PlayDingNow()
        {
            if (instance && instance.dingSource) { instance.dingSource.Play(); instance.nextDing = Time.time + instance.dingInterval; }
        }

        void Update()
        {
            if (HospitalStory.IsNight != nightApplied) { nightApplied = HospitalStory.IsNight; ApplyNightLabels(nightApplied); }
            if (HospitalStory.IsNight && !ending && Time.time >= nextDing && dingSource)
            {
                dingSource.Play();
                nextDing = Time.time + dingInterval;
            }

            // Abid's floor panel is built the first time it opens: find it, then show 13 only at night.
            if (modal == null)
            {
                var ui = GameObject.Find("Elevator Floor Selection");
                if (ui)
                {
                    var m = ui.transform.Find("Elevator modal");
                    if (m) { modal = m.gameObject; var b = m.Find("Control plate/Floor 13"); if (b) floor13Button = b.gameObject; }
                }
            }
            if (floor13Button && floor13Button.activeSelf != HospitalStory.IsNight) floor13Button.SetActive(HospitalStory.IsNight);
            if (modal && modal.activeSelf && HospitalStory.IsNight && !thoughtShown)
            {
                thoughtShown = true;
                DialogueUI.Instance.Thought(panelThought, 4f);
            }
        }

        /// <summary>Testing / demo shortcut: acts as if 13 was pressed (at night this plays the ending).</summary>
        [ContextMenu("QA: Press 13")]
        public void Press13() { if (Application.isPlaying) HandleFloor13(); }

        /// <summary>ElevatorControl asks this when 13 is pressed. Text = show on the panel; null = we handle it.</summary>
        string HandleFloor13()
        {
            if (!HospitalStory.IsNight) return "FLOOR 13 · NOT IN SERVICE";
            if (!ending) StartCoroutine(EndSequence());
            return null;
        }

        IEnumerator EndSequence()
        {
            ending = true;
            yield return null;                       // ElevatorControl closes its panel first
            PlayerFreeze.Set(true);
            DialogueUI.Instance.Thought(pressThought, 2.4f);
            dingSource.Play();
            yield return new WaitForSecondsRealtime(2.4f);

            var fader = ScreenFader.Instance;
            fader.SetColor(Color.black);
            yield return fader.FadeTo(1f, 1.2f);
            yield return new WaitForSecondsRealtime(0.8f);

            if (Application.CanStreamedLevelBeLoaded(ward13Scene))
            {
                // The ride up: Resources/Cutscenes/Elevator. Without the video the game simply goes on.
                var night = FindFirstObjectByType<NightTransition>();
                if (night && night.humSource) night.humSource.Stop();
                bool arrived = false;
                Cutscene.Play("Elevator", () => arrived = true);
                while (!arrived) yield return null;
                SceneManager.LoadScene(ward13Scene);   // the screen stays black; WardIntro fades it in
                yield break;
            }

            var card = TitleCard.Show(endCard, 0f, 60f);
            yield return card.FadeText(1f, 1.5f);
            yield return new WaitForSecondsRealtime(2.5f);
            card.Text.text += "\n\n<size=35%><color=#999999>Press E to return to the main menu</color></size>";
            while (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) yield return null;

            card.Close();
            fader.SetAlpha(0f);                      // the fader survives scene loads
            HospitalStory.IsNight = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (Application.CanStreamedLevelBeLoaded(mainMenuScene)) SceneManager.LoadScene(mainMenuScene);
            else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
