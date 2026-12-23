using UnityEngine;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>A story document. Press E to read it on screen.</summary>
    public class ReadablePaper : MonoBehaviour, IStoryInteractable
    {
        public string title;
        [TextArea(4, 14)] public string text;

        public bool WasRead { get; private set; }

        public void Interact()
        {
            WasRead = true;
            WardUI.Instance.Read(title, text);
            WardProgress.Instance.ShowObjective();
        }
    }
}
