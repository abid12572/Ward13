using UnityEngine;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// Puzzle 2: dark until the power is back, then shows four X-rays of Patient 27.
    /// Counting the screws in the order of the days gives the code of locker 13.
    /// </summary>
    public class XRayBoard : MonoBehaviour, IStoryInteractable
    {
        public Renderer[] films;
        public Light glow;
        public Transform view;              // where the camera goes when the player looks closely

        void Start() => Show(false);

        void Update()
        {
            if (!glow.enabled && WardProgress.Instance.PowerOn) Show(true);
        }

        void Show(bool on)
        {
            foreach (Renderer film in films) film.enabled = on;
            glow.enabled = on;
        }

        public void Interact()
        {
            if (!glow.enabled) { WardProgress.Say("X-ray board hai, lekin power nahi hai."); return; }
            WardProgress.Instance.LookedAtXRays();
            WardUI.Instance.LookAt(view, AdamGuide.Voice("Meri haddiyon mein lage screw gino… din ki tarteeb se. DAY 1 se DAY 4 tak."));
        }
    }
}
