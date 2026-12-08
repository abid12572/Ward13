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

        static int found;
        bool foundThis;
        float glowBase;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCount() => found = 0;

        void Start() { if (glow) glowBase = glow.intensity; }

        void Update()
        {
            if (glow && !foundThis) glow.intensity = glowBase * (0.55f + 0.45f * Mathf.Sin(Time.time * 2.2f + transform.position.x));
        }

        public void Interact()
        {
            if (DialogueUI.IsOpen || PlayerFreeze.Frozen) return;
            var use = HospitalStory.IsNight && nightLines != null && nightLines.Length > 0 ? nightLines : lines;
            bool firstFind = isEasterEgg && !foundThis;
            if (firstFind) { foundThis = true; found++; if (glow) glow.enabled = false; }
            int total = 0;
            if (firstFind)
                foreach (var c in FindObjectsByType<CaptionInteractable>(FindObjectsSortMode.None)) if (c.isEasterEgg) total++;
            DialogueUI.Instance.Play(use, firstFind ? () => DialogueUI.Instance.Thought($"Easter egg found  ({found}/{total})", 2.5f) : (System.Action)null);
        }
    }
}
