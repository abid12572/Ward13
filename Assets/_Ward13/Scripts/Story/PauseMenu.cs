using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Ward13.Horror;

namespace Ward13.Story
{
    /// <summary>
    /// In-game pause menu (Esc): Resume, Main Menu, Quit, plus the controls. Pauses time, frees the cursor and
    /// stops the player/camera. Styled like Abid's main menu (dark panel, Cinzel title, red accent).
    /// Lives in the scene as UI_PauseMenu (built by Ward 13 > 5. Build Hospital Level).
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] string mainMenuScene = "MainMenu";

        public static bool IsPaused { get; private set; }
        bool frozeOnOpen, liftPanelOpen;

        void Awake()
        {
            IsPaused = false;
            Time.timeScale = 1f;               // a scene always starts unpaused
            if (panel) panel.SetActive(false);
        }

        void OnDestroy()
        {
            // Leaving the scene while paused (e.g. the end card returns to the main menu) must not keep time stopped.
            if (IsPaused) { IsPaused = false; Time.timeScale = 1f; }
        }

        void Update()
        {
            // A title card (night fade, end card) takes over the screen: close the pause menu under it.
            if (IsPaused && TitleCardVisible()) { IsPaused = false; panel.SetActive(false); Time.timeScale = 1f; return; }
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
            if (IsPaused) { Resume(); return; }
            // Esc already closes the elevator panel, and the end card owns the screen.
            if (liftPanelOpen || TitleCardVisible() || Ward13.Level2.WardEnding.Playing) return;
            Pause();
        }

        /// <summary>Remembered at the end of the frame: the panel may already have closed itself when Update runs.</summary>
        void LateUpdate()
        {
            var lift = GameObject.Find("Elevator Floor Selection");
            liftPanelOpen = lift && lift.transform.Find("Elevator modal") is Transform m && m.gameObject.activeSelf;
        }

        static bool TitleCardVisible()
        {
            // The card object can be there without showing anything (Ward 13), so its text and the black screen count.
            var card = FindFirstObjectByType<TitleCard>();
            return (card != null && card.Text.alpha > 0.01f) || ScreenFader.Instance.Alpha > 0.5f;
        }

        public void Pause()
        {
            IsPaused = true;
            frozeOnOpen = !PlayerFreeze.Frozen;
            if (frozeOnOpen) PlayerFreeze.Set(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            EnsureEventSystem();
            panel.SetActive(true);
        }

        public void Resume()
        {
            IsPaused = false;
            panel.SetActive(false);
            Time.timeScale = 1f;
            if (frozeOnOpen) PlayerFreeze.Set(false);
            Cursor.lockState = CursorLockMode.Locked;     // also after a pause during a talk or inside a locker
            Cursor.visible = false;
        }

        public void MainMenu()
        {
            IsPaused = false;
            Time.timeScale = 1f;
            PlayerFreeze.Set(false);           // the flag survives scene changes
            ScreenFader.Instance.SetAlpha(0f);
            HospitalStory.IsNight = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(mainMenuScene);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        static void EnsureEventSystem()
        {
            if (EventSystem.current == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        // ------------------------------------------------------------------ building the UI
        static readonly Color Accent = new Color32(150, 59, 62, 255);   // Abid's menu red (#963B3E)

        /// <summary>Builds the pause canvas. Used by the setup tool (saved in the scene).</summary>
        public static PauseMenu Build(Transform parent, TMP_FontAsset titleFont)
        {
            var go = new GameObject("UI_PauseMenu", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 31000;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var menu = go.AddComponent<PauseMenu>();

            var dim = Box(go.transform, "Panel", new Color(0f, 0f, 0f, 0.78f), Vector2.zero, Vector2.one);
            menu.panel = dim;
            var card = Box(dim.transform, "Card", new Color(0.05f, 0.06f, 0.07f, 0.95f), new Vector2(0.35f, 0.2f), new Vector2(0.65f, 0.8f));
            Box(card.transform, "AccentLine", Accent, new Vector2(0.1f, 0.78f), new Vector2(0.9f, 0.785f));

            var title = Text(card.transform, "Title", "PAUSED", 64, new Vector2(0f, 0.8f), new Vector2(1f, 0.97f));
            if (titleFont) title.font = titleFont;

            menu.MakeButton(card.transform, "ResumeButton", "RESUME", 0.62f, titleFont, menu.Resume);
            menu.MakeButton(card.transform, "MainMenuButton", "MAIN MENU", 0.49f, titleFont, menu.MainMenu);
            menu.MakeButton(card.transform, "QuitButton", "QUIT", 0.36f, titleFont, menu.Quit);

            var help = Text(card.transform, "Controls",
                "W A S D  chalna   ·   Shift  bhaagna   ·   Mouse  dekhna\nE  baat karna / use karna   ·   Esc  pause",
                20, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.25f));
            help.color = new Color(0.75f, 0.75f, 0.75f);
            dim.SetActive(false);
            return menu;
        }

        void MakeButton(Transform parent, string name, string label, float y, TMP_FontAsset font, UnityEngine.Events.UnityAction action)
        {
            var b = Box(parent, name, new Color(0.12f, 0.13f, 0.14f, 1f), new Vector2(0.2f, y), new Vector2(0.8f, y + 0.1f));
            var img = b.GetComponent<Image>();
            img.raycastTarget = true;
            var button = b.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.6f, 0.75f, 0.75f);
            colors.pressedColor = new Color(0.7f, 0.7f, 0.7f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.targetGraphic = img;
#if UNITY_EDITOR
            UnityEditor.Events.UnityEventTools.AddPersistentListener(button.onClick, action);
#else
            button.onClick.AddListener(action);
#endif
            var t = Text(b.transform, "Label", label, 30, Vector2.zero, Vector2.one);
            if (font) t.font = font;
        }

        static GameObject Box(Transform parent, string name, Color color, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = name == "Panel";
            return go;
        }

        static TextMeshProUGUI Text(Transform parent, string name, string text, float size, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.raycastTarget = false;
            return t;
        }
    }
}
