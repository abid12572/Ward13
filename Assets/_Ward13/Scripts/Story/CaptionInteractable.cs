using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// Shows one or two caption lines when the player presses E on it. Used for the easter eggs, clue props,
    /// signs and "Staff only" door hints. Optional different lines at night. Easter eggs glow softly until found
    /// and count up ("Easter egg found 2/6").
    /// </summary>
    public class CaptionInteractable : MonoBehaviour, IStoryInteractable
    {
        public DialogueLine[] lines = { new DialogueLine("Thought", "…") };
        public DialogueLine[] nightLines;
        public bool isEasterEgg;
        [Tooltip("Soft light that pulses until the egg is found.")]
        public Light glow;
        [Tooltip("Small twinkling star above the egg (child object Sparkle), hidden once found.")]
        public Transform sparkle;

        static int found;
        bool foundThis;
        float glowBase;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCount() => found = 0;

        Vector3 sparkleBase;

        void Start()
        {
            if (glow) glowBase = glow.intensity;
            if (sparkle) sparkleBase = sparkle.localPosition;
            if (isEasterEgg) ObjectiveHUD.Instance.SetEggs(found, Total());
        }

        void Update()
        {
            if (foundThis) return;
            float w = Mathf.Sin(Time.time * 2.2f + transform.position.x);
            if (glow) glow.intensity = glowBase * (0.55f + 0.45f * w);
            if (sparkle)
            {
                sparkle.localPosition = sparkleBase + Vector3.up * (0.03f * w);
                sparkle.localScale = Vector3.one * (0.8f + 0.25f * Mathf.Abs(w));
                var cam = Camera.main;
                if (cam) sparkle.rotation = Quaternion.LookRotation(sparkle.position - cam.transform.position);
            }
        }

        static int Total()
        {
            int total = 0;
            foreach (var c in FindObjectsByType<CaptionInteractable>(FindObjectsSortMode.None)) if (c.isEasterEgg) total++;
            return total;
        }

        public void Interact()
        {
            if (DialogueUI.IsOpen || PlayerFreeze.Frozen) return;
            var use = HospitalStory.IsNight && nightLines != null && nightLines.Length > 0 ? nightLines : lines;
            bool firstFind = isEasterEgg && !foundThis;
            int total = 0;
            if (firstFind)
            {
                foundThis = true;
                found++;
                if (glow) glow.enabled = false;
                if (sparkle) sparkle.gameObject.SetActive(false);
                total = Total();
                ObjectiveHUD.Instance.SetEggs(found, total);
            }
            DialogueUI.Instance.Play(use, firstFind ? () => DialogueUI.Instance.Thought($"Easter egg found  ({found}/{total})", 2.5f) : (System.Action)null);
        }
    }
}
