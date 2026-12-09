using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// Shows one or two caption lines when the player presses E on it. Used for the easter eggs, signs and the
    /// "Staff only" door hints. Optional different lines at night. Easter eggs are not marked in any way:
    /// the player has to notice them.
    /// </summary>
    public class CaptionInteractable : MonoBehaviour, IStoryInteractable
    {
        public DialogueLine[] lines = { new DialogueLine("Thought", "…") };
        public DialogueLine[] nightLines;

        public void Interact()
        {
            if (DialogueUI.IsOpen || PlayerFreeze.Frozen) return;
            var use = HospitalStory.IsNight && nightLines != null && nightLines.Length > 0 ? nightLines : lines;
            DialogueUI.Instance.Play(use);
        }
    }
}
