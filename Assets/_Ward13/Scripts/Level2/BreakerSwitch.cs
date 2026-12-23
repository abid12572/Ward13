using UnityEngine;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>One breaker of the BreakerPanel. Press E to switch it.</summary>
    public class BreakerSwitch : MonoBehaviour, IStoryInteractable
    {
        public BreakerPanel panel;
        public int index;

        public void Interact() => panel.Switch(index);
    }
}
