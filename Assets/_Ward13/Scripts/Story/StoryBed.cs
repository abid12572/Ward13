using UnityEngine;

namespace Ward13.Story
{
    /// <summary>The player's bed in Patient Room 01. E on it starts the night once Kareem has warned the player.</summary>
    public class StoryBed : MonoBehaviour, IStoryInteractable
    {
        public void Interact()
        {
            if (DialogueUI.IsOpen || PlayerFreeze.Frozen) return;
            if (HospitalStory.Instance != null) HospitalStory.Instance.TryRest();
        }
    }
}
