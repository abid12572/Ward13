using UnityEngine;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>Puzzle 3: locker 13 opens with the code from the X-rays and holds Dr. Hale's keycard.</summary>
    public class CodeLock : MonoBehaviour, IStoryInteractable
    {
        public string code = "2714";        // screws on day 1, 2, 3 and 4
        public float wrongCodeNoise = 18f;  // metres
        public Renderer statusLight;
        public Material greenLight;

        public bool IsOpen { get; private set; }

        public void Interact()
        {
            if (IsOpen) { WardProgress.Say("Locker 13. Empty now."); return; }
            WardUI.Instance.AskCode(this);
        }

        /// <summary>Called by the keypad when four digits were typed.</summary>
        public bool TryCode(string typed)
        {
            if (typed != code)
            {
                WardProgress.MakeNoise(transform.position, wrongCodeNoise);     // the lock buzzes loudly
                return false;
            }
            IsOpen = true;
            statusLight.sharedMaterial = greenLight;
            WardProgress.Instance.FoundKeycard();
            WardProgress.Say("Dr. Hale's keycard. Adam was right. Now the generator.");
            return true;
        }
    }
}
