using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Ward13.Horror
{
    /// <summary>
    /// Full-screen fade to/from black, created automatically the first time it is used.
    /// Uses unscaled time so it still works during slow motion or pause.
    /// Usage: StartCoroutine(ScreenFader.Instance.FadeTo(1f, 0.5f));
    /// </summary>
    public class ScreenFader : MonoBehaviour
    {
        static ScreenFader instance;

        public static ScreenFader Instance
        {
            get
            {
                if (instance == null) instance = Create();
                return instance;
            }
        }

        CanvasGroup group;
        Image image;

        public float Alpha => group.alpha;

        static ScreenFader Create()
        {
            var go = new GameObject("Ward13_ScreenFader");
            DontDestroyOnLoad(go);

            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;   // above every other UI

            var fader = go.AddComponent<ScreenFader>();
            fader.group = go.AddComponent<CanvasGroup>();
            fader.group.blocksRaycasts = false;
            fader.group.interactable = false;
            fader.group.alpha = 0f;

            var imageGo = new GameObject("Black");
            imageGo.transform.SetParent(go.transform, false);
            fader.image = imageGo.AddComponent<Image>();
            fader.image.color = Color.black;
            fader.image.raycastTarget = false;
            var rect = fader.image.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return fader;
        }

        public void SetColor(Color color) => image.color = color;

        public void SetAlpha(float alpha) => group.alpha = Mathf.Clamp01(alpha);

        /// <summary>Fade to the given alpha (0 = clear, 1 = black) over duration seconds.</summary>
        public IEnumerator FadeTo(float target, float duration)
        {
            float start = group.alpha;
            if (duration <= 0f)
            {
                group.alpha = target;
                yield break;
            }
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                // Smoothstep easing: no abrupt start or stop.
                float k = Mathf.SmoothStep(0f, 1f, t / duration);
                group.alpha = Mathf.Lerp(start, target, k);
                yield return null;
            }
            group.alpha = target;
        }
    }
}
