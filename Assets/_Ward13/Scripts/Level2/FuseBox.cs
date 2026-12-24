using UnityEngine;
using Ward13.Sound;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// Puzzle 1: four fuses (5, 10, 15 and 20 ampere) and four circuits. The note in the staff room says which circuit
    /// needs how much. When all are right the ward has power again (and Dr. Hale wakes up, see WardIntro).
    /// </summary>
    public class FuseBox : MonoBehaviour, IStoryInteractable
    {
        public string[] circuits = { "SURGERY", "WARD", "CORRIDOR", "X-RAY" };
        public int[] correct = { 20, 5, 10, 15 };       // ampere, same order as the circuits
        public GameObject[] fuses;          // shown in the slots when the power is on
        public Renderer statusLight;
        public Material greenLight;

        /// <summary>What the player has put in, ampere per circuit.</summary>
        public int[] Placed { get; } = { 5, 10, 15, 20 };

        public int WrongTries { get; private set; }

        void Start()
        {
            foreach (GameObject fuse in fuses) fuse.SetActive(false);
        }

        public void Interact()
        {
            WardProgress progress = WardProgress.Instance;
            if (progress.PowerOn) { WardProgress.Say("Power aa chuki hai."); return; }

            if (!progress.KnowsStory) { WardProgress.Say("Abhi nahi. Pehle dekhna hai yeh khoon ke nishaan kahan ja rahe hain."); return; }

            int missing = progress.fusesNeeded - progress.FusesFound;
            if (missing > 0) { WardProgress.Say($"Fuse box khaali hai. {missing} fuse aur chahiye."); return; }
            WardUI.Instance.AskFuses(this);
        }

        /// <summary>Two circuits exchange their fuses.</summary>
        public void Swap(int a, int b) => (Placed[a], Placed[b]) = (Placed[b], Placed[a]);

        public int RightOnes()
        {
            int right = 0;
            for (int i = 0; i < correct.Length; i++) if (Placed[i] == correct[i]) right++;
            return right;
        }

        /// <summary>The player pulls the lever.</summary>
        public bool TryPower()
        {
            if (RightOnes() < correct.Length)
            {
                WrongTries++;
                Sfx.At("short_circuit", transform.position);
                StartCoroutine(LampFlicker.Blackout(transform.position, 15f, 0.5f, null));      // short circuit
                WardProgress.MakeNoise(transform.position, 25f);
                return false;
            }
            foreach (GameObject fuse in fuses) fuse.SetActive(true);
            statusLight.sharedMaterial = greenLight;
            Sfx.Play("power_on", 0.9f);
            WardProgress.Instance.RestorePower();
            return true;
        }
    }
}
