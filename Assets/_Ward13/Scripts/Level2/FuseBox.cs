using UnityEngine;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>Puzzle 1: with all fuses in, the treatment wing has power again (and Dr. Hale wakes up, see WardIntro).</summary>
    public class FuseBox : MonoBehaviour, IStoryInteractable
    {
        public GameObject[] fuses;          // shown in the slots when the player puts them in
        public Renderer statusLight;
        public Material greenLight;

        void Start()
        {
            foreach (GameObject fuse in fuses) fuse.SetActive(false);
        }

        public void Interact()
        {
            WardProgress progress = WardProgress.Instance;
            if (progress.PowerOn) { WardProgress.Say("The power is on."); return; }

            int missing = progress.fusesNeeded - progress.FusesFound;
            if (missing > 0) { WardProgress.Say($"The fuse box is dead. {missing} more fuse(s) needed."); return; }

            foreach (GameObject fuse in fuses) fuse.SetActive(true);
            statusLight.sharedMaterial = greenLight;
            progress.RestorePower();
        }
    }
}
