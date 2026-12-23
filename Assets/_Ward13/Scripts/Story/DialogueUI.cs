using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Ward13.Story
{
    /// <summary>
    /// Caption-style dialogue box at the bottom of the screen (speaker name + typed line + "E" hint) and a small
    /// non-blocking "thought" subtitle. Created automatically the first time it is used, like Abid's ScreenFader.
    /// While a conversation is open the player is frozen; E / Space / left click shows the next line.
    /// </summary>
    public class DialogueUI : MonoBehaviour
    {
        const float CharsPerSecond = 48f;
        static readonly Color NameColor = new Color32(242, 196, 92, 255);
        static readonly Color HintColor = new Color32(140, 205, 196, 255);

        static DialogueUI instance;
        public static DialogueUI Instance
        {
            get
            {
                if (instance == null) instance = FindFirstObjectByType<DialogueUI>(FindObjectsInactive.Include);
                if (instance == null) instance = Build(null);
                return instance;
            }
        }
        public static bool IsOpen => instance != null && instance.open;
        /// <summary>True while a line of the player is on screen (he plays the talking animation, the NPC listens).</summary>
        public static bool PlayerSpeaks => IsOpen && instance.index < instance.lines.Count && instance.lines[instance.index].speaker == "{player}";
        /// <summary>True while somebody else speaks.</summary>
        public static bool OtherSpeaks => IsOpen && !PlayerSpeaks;

        [SerializeField] GameObject box, thoughtBox;
        [SerializeField] TextMeshProUGUI nameText, lineText, continueText, thoughtText;
        readonly List<DialogueLine> lines = new List<DialogueLine>();
        Action onDone;
        bool open;
        int index;
        float shown, inputDelay, thoughtTimer;

        void Awake()
        {
            instance = this;
            if (box) box.SetActive(false);
            if (thoughtBox) thoughtBox.SetActive(false);
        }

        /// <summary>Builds the dialogue canvas. Used by the setup tool (saved in the scene as UI_Dialogue) and as a fallback.</summary>
        public static DialogueUI Build(Transform parent, TMP_FontAsset titleFont = null)
        {
            var go = new GameObject("UI_Dialogue", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 40;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var ui = go.AddComponent<DialogueUI>();
            ui.BuildChildren();
            if (titleFont) ui.nameText.font = titleFont;
            return ui;
        }

        void BuildChildren()
        {
            // Caption box: bottom centre, 60% of the screen wide.
            box = Panel(transform, "Dialogue Box", new Color(0.03f, 0.05f, 0.06f, 0.86f),
                new Vector2(0.2f, 0.04f), new Vector2(0.8f, 0.22f));
            nameText = Label(box.transform, "Speaker", 30, FontStyles.Bold, TextAlignmentOptions.TopLeft,
                new Vector2(0.03f, 0.70f), new Vector2(0.97f, 0.95f));
            nameText.color = NameColor;
            lineText = Label(box.transform, "Line", 32, FontStyles.Normal, TextAlignmentOptions.TopLeft,
                new Vector2(0.03f, 0.12f), new Vector2(0.97f, 0.70f));
            continueText = Label(box.transform, "Continue", 22, FontStyles.Normal, TextAlignmentOptions.BottomRight,
                new Vector2(0.70f, 0.04f), new Vector2(0.985f, 0.2f));
            continueText.text = "[E]";
            continueText.color = new Color(1f, 1f, 1f, 0.6f);
            box.SetActive(false);

            // Thought subtitle: a single line above the caption box, does not stop the player.
            thoughtBox = Panel(transform, "Thought", new Color(0f, 0f, 0f, 0.55f),
                new Vector2(0.25f, 0.25f), new Vector2(0.75f, 0.31f));
            thoughtText = Label(thoughtBox.transform, "Text", 28, FontStyles.Italic, TextAlignmentOptions.Center,
                new Vector2(0.02f, 0f), new Vector2(0.98f, 1f));
            thoughtBox.SetActive(false);
        }

        /// <summary>Plays a conversation. onDone runs after the last line (the player is free again a frame later).</summary>
        public void Play(IList<DialogueLine> conversation, Action done = null)
        {
            if (conversation == null || conversation.Count == 0) { done?.Invoke(); return; }
            lines.Clear();
            lines.AddRange(conversation);
            onDone = done;
            index = 0;
            open = true;
            inputDelay = 0.2f;          // the E that opened the talk must not skip the first line
            thoughtBox.SetActive(false);
            box.SetActive(true);
            PlayerFreeze.Set(true);
            ShowLine();
        }

        public void Play(DialogueData data, Action done = null) => Play(data != null ? data.lines : null, done);

        /// <summary>Short italic line that disappears by itself (player keeps control).</summary>
        public void Thought(string text, float seconds = 4f)
        {
            if (open) return;
            thoughtText.text = Fill(text);
            thoughtTimer = seconds;
            thoughtBox.SetActive(true);
        }

        void ShowLine()
        {
            var line = lines[index];
            string who = string.IsNullOrEmpty(line.speaker) ? "" : line.speaker.Trim();
            bool aside = who == "" || who == "Thought" || who == "Hint";
            nameText.text = aside ? "" : Fill(who);
            lineText.fontStyle = aside ? FontStyles.Italic : FontStyles.Normal;
            lineText.color = who == "Hint" ? HintColor : aside ? new Color(0.85f, 0.85f, 0.85f) : Color.white;
            lineText.text = Fill(line.text);
            lineText.ForceMeshUpdate();      // so characterCount is for this line, not the previous one
            lineText.maxVisibleCharacters = 0;
            shown = 0f;
        }

        static string Fill(string s) => string.IsNullOrEmpty(s) ? "" : s.Replace("{player}", PlayerFreeze.PlayerName);

        void Update()
        {
            if (thoughtBox.activeSelf && (thoughtTimer -= Time.unscaledDeltaTime) <= 0f) thoughtBox.SetActive(false);
            if (!open) return;

            int total = lineText.textInfo.characterCount;
            bool typing = lineText.maxVisibleCharacters < total;
            if (typing)
            {
                shown += CharsPerSecond * Time.unscaledDeltaTime;
                lineText.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(shown));
            }
            continueText.enabled = !typing;

            if (PauseMenu.IsPaused) { inputDelay = Mathf.Max(inputDelay, 0.2f); return; }     // the click on Resume must not skip a line
            if (inputDelay > 0f) { inputDelay -= Time.unscaledDeltaTime; return; }
            bool next = (Keyboard.current != null && (Keyboard.current.eKey.wasPressedThisFrame ||
                         Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame)) ||
                        (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
            if (!next) return;

            if (typing) { lineText.maxVisibleCharacters = total; shown = total; return; }
            if (++index < lines.Count) { ShowLine(); return; }
            Close();
        }

        void Close()
        {
            open = false;
            box.SetActive(false);
            var done = onDone;
            onDone = null;
            StartCoroutine(Release(done));
        }

        IEnumerator Release(Action done)
        {
            yield return null;   // let this frame's E press pass before PlayerInteraction listens again
            if (!open)
            {
                PlayerFreeze.Set(false);
            }
            done?.Invoke();
        }

        // ---------- small UI helpers ----------
        static GameObject Panel(Transform parent, string name, Color color, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return go;
        }

        static TextMeshProUGUI Label(Transform parent, string name, float size, FontStyles style,
            TextAlignmentOptions align, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var t = go.GetComponent<TextMeshProUGUI>();
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = align;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.raycastTarget = false;
            return t;
        }
    }
}
