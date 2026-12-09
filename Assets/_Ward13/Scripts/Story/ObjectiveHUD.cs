using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ward13.Story
{
    /// <summary>
    /// Top-left objective panel ("OBJECTIVE" + the current goal) and the easter egg counter under it.
    /// Lives in the scene as UI_Objective; HospitalStory calls SetObjective, CaptionInteractable calls SetEggs.
    /// </summary>
    public class ObjectiveHUD : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] TextMeshProUGUI objectiveText;
        [SerializeField] TextMeshProUGUI eggText;

        static ObjectiveHUD instance;
        public static ObjectiveHUD Instance
        {
            get
            {
                if (instance == null) instance = FindFirstObjectByType<ObjectiveHUD>(FindObjectsInactive.Include);
                if (instance == null) instance = Build(null);
                return instance;
            }
        }

        string current;

        void Awake()
        {
            instance = this;
            if (group) group.alpha = 0f;
            if (eggText) eggText.text = "";
        }

        public void SetObjective(string text)
        {
            if (text == current) return;
            current = text;
            objectiveText.text = text;
            StopAllCoroutines();
            StartCoroutine(Flash());
        }

        public void SetEggs(int found, int total) => eggText.text = $"Easter eggs found: {found}/{total}";

        IEnumerator Flash()
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime * 2f) { group.alpha = t; yield return null; }
            group.alpha = 1f;
        }

        /// <summary>Builds the panel. Used by the setup tool (saved in the scene) and as a fallback.</summary>
        public static ObjectiveHUD Build(Transform parent)
        {
            var go = new GameObject("UI_Objective", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var hud = go.AddComponent<ObjectiveHUD>();
            hud.group = go.GetComponent<CanvasGroup>();
            hud.group.alpha = 0f;
            hud.group.blocksRaycasts = false;

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)panel.transform;
            rt.SetParent(go.transform, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(36f, -36f);
            rt.sizeDelta = new Vector2(640f, 150f);
            var img = panel.GetComponent<Image>();
            img.color = new Color(0.02f, 0.04f, 0.05f, 0.6f);
            img.raycastTarget = false;

            var head = NewText(rt, "Heading", 20, new Vector2(18, -10), new Vector2(600, 26));
            head.text = "OBJECTIVE";
            head.color = new Color32(242, 196, 92, 255);
            head.fontStyle = FontStyles.Bold;
            hud.objectiveText = NewText(rt, "Objective", 26, new Vector2(18, -36), new Vector2(610, 72));
            hud.eggText = NewText(rt, "EasterEggs", 19, new Vector2(18, -116), new Vector2(610, 26));
            hud.eggText.color = new Color32(255, 214, 120, 220);
            return hud;
        }

        static TextMeshProUGUI NewText(RectTransform parent, string name, float size, Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            var t = go.GetComponent<TextMeshProUGUI>();
            t.fontSize = size;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal;
            return t;
        }
    }
}
