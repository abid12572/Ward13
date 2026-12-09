using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ward13.Story
{
    /// <summary>
    /// Live brightness preview on the menu screens: a full-screen layer right above the background that dims it
    /// (below the middle) or lifts it (above the middle), the same direction as the in-game exposure change.
    /// Reads the saved value every frame, so dragging the slider shows the change at once.
    /// </summary>
    public class MenuBrightnessPreview : MonoBehaviour
    {
        Image layer;
        float shown = -1f;

        public static void AddTo(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var canvas = root.GetComponent<Canvas>();
                if (canvas == null || canvas.GetComponentInChildren<MenuBrightnessPreview>(true) != null) continue;
                // Abid's menus keep every button and panel inside BackgroundPanel, so the layer goes in as its
                // FIRST child: drawn right after the background picture and under all the text and buttons.
                Transform bg = canvas.transform.Find("BackgroundPanel");
                if (bg == null && canvas.transform.childCount > 0) bg = canvas.transform.GetChild(0);
                if (bg == null) continue;

                var go = new GameObject("BrightnessPreview", typeof(RectTransform), typeof(Image), typeof(MenuBrightnessPreview));
                var rt = (RectTransform)go.transform;
                rt.SetParent(bg, false);
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                rt.SetAsFirstSibling();
                var img = go.GetComponent<Image>();
                img.raycastTarget = false;
                go.GetComponent<MenuBrightnessPreview>().layer = img;
                return;
            }
        }

        void Update()
        {
            float b = GameSettings.Brightness;
            if (Mathf.Approximately(b, shown)) return;
            shown = b;
            float gain = Mathf.Pow(2f, GameSettings.ExposureFor(b));   // 0.5 .. 2, like the in-game exposure
            layer.color = gain < 1f
                ? new Color(0f, 0f, 0f, 1f - gain)                          // darker: up to 50% black
                : new Color(0.9f, 0.88f, 0.84f, (gain - 1f) * 0.16f);      // brighter: a soft lift, up to 16%
        }

        /// <summary>Current overlay colour (for the settings QA report).</summary>
        public Color LayerColor => layer ? layer.color : Color.clear;
    }
}
