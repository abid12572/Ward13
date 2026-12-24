using System.Collections.Generic;
using UnityEngine;
using Ward13.Sound;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>A fuse lying in a room. Press E to take it.</summary>
    public class FusePickup : MonoBehaviour, IStoryInteractable
    {
        public static readonly List<FusePickup> All = new List<FusePickup>();

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        public void Interact()
        {
            WardProgress progress = WardProgress.Instance;
            Sfx.Play("fuse_pickup", 0.8f);
            progress.FoundFuse();
            if (progress.FusesFound == 1) AdamGuide.Speak("Pehla mil gaya. Teen aur hain, mere nishaan ke peeche aao.");
            if (progress.FusesFound == progress.fusesNeeded) AdamGuide.Speak("Yeh aakhri tha. Lekin har fuse ki apni jagah hai… pehle Staff Room ka note parh lo.", 6f);
            Destroy(gameObject);
        }
    }
}
