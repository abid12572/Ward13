using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ward13.Story
{
    /// <summary>
    /// Full-screen text drawn above Abid's ScreenFader: the opening "City General Hospital" card, "3:13 AM" and the
    /// "WARD 13 – Under development" end card. Lives in the scene as UI_TitleCard (Canvas sort order 32010).
    /// </summary>
    public class TitleCard : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI text;
        static TitleCard instance;

        public TextMeshProUGUI Text => text;

        void Awake()
        {
            instance = this;
            if (text) text.alpha = 0f;
        }

        public static TitleCard Show(string message, float alpha, float size = 64f)
        {
            if (instance == null) instance = FindFirstObjectByType<TitleCard>(FindObjectsInactive.Include);
            if (instance == null) instance = Build(null);
            instance.gameObject.SetActive(true);
            instance.text.fontSize = size;
            instance.text.text = message;
            instance.text.alpha = alpha;
            return instance;
        }

        public IEnumerator FadeText(float to, float seconds)
        {
            float from = text.alpha;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                text.alpha = Mathf.Lerp(from, to, t / seconds);
                yield return null;
            }
            text.alpha = to;
        }

        public void Close()
        {
            text.alpha = 0f;
            gameObject.SetActive(false);
        }

        /// <summary>Builds the card canvas. Used by the setup tool (saved in the scene) and as a fallback.</summary>
        public static TitleCard Build(Transform parent, TMP_FontAsset font = null)
        {
            var go = new GameObject("UI_TitleCard", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32010;   // above ScreenFader (32000)
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var card = go.AddComponent<TitleCard>();
            var t = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            var rt = (RectTransform)t.transform;
            rt.SetParent(go.transform, false);
            rt.anchorMin = new Vector2(0.1f, 0.1f); rt.anchorMax = new Vector2(0.9f, 0.9f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            card.text = t.GetComponent<TextMeshProUGUI>();
            card.text.alignment = TextAlignmentOptions.Center;
            card.text.textWrappingMode = TextWrappingModes.Normal;
            card.text.raycastTarget = false;
            card.text.alpha = 0f;
            if (font) card.text.font = font;
            return card;
        }
    }
}
