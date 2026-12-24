using UnityEngine;
using Ward13.Sound;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// A keypad lock with four digits. Used twice:
    /// Puzzle 3: locker 13, code from the X-rays (screws on day 1-4), holds Dr. Hale's keycard.
    /// Puzzle 4: the safe in his office, code from his diary (Ward 13 + Patient 27), holds the generator key.
    /// </summary>
    public class CodeLock : MonoBehaviour, IStoryInteractable
    {
        public enum Item { Keycard, GeneratorKey }

        public string title = "LOCKER 13";
        public string code = "2714";
        public Item holds = Item.Keycard;
        [TextArea] public string clue;       // shown on the keypad
        [TextArea] public string help;       // Adam says it after three wrong codes
        [TextArea] public string foundLine, emptyLine;
        public float wrongCodeNoise = 18f;  // metres
        public Renderer statusLight;
        public Material greenLight;

        public bool IsOpen { get; private set; }
        public int WrongTries { get; private set; }

        public void Interact()
        {
            if (IsOpen) { WardProgress.Say(emptyLine); return; }
            WardUI.Instance.AskCode(this);
        }

        /// <summary>Called by the keypad when four digits were typed.</summary>
        public bool TryCode(string typed)
        {
            if (typed != code)
            {
                WrongTries++;
                Sfx.At("code_wrong", transform.position);
                WardProgress.MakeNoise(transform.position, wrongCodeNoise);     // the lock buzzes loudly
                return false;
            }
            IsOpen = true;
            Sfx.At("code_right", transform.position);
            statusLight.sharedMaterial = greenLight;
            if (holds == Item.Keycard) WardProgress.Instance.FoundKeycard(); else WardProgress.Instance.FoundGeneratorKey();
            AdamGuide.Speak(foundLine);
            return true;
        }
    }
}
