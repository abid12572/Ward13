using System.Collections.Generic;
using UnityEngine;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>A fuse lying in a room. Press E to take it.</summary>
    public class FusePickup : MonoBehaviour, IStoryInteractable
    {
        public static readonly List<FusePickup> All = new List<FusePickup>();

        // what the player reads or thinks, in the order the fuses are found
        static readonly string[] lines =
        {
            "A fuse. Somebody scratched \"27\" into it.",
            "A note is wrapped around this one: \"He counts our screams.\"",
            "Another note: \"Do not let him put you on the table.\"",
            "That was the last one. The fuse box is in the Utility room.",
        };

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        public void Interact()
        {
            WardProgress progress = WardProgress.Instance;
            progress.FoundFuse();
            WardProgress.Say(lines[Mathf.Min(progress.FusesFound, lines.Length) - 1]);
            Destroy(gameObject);
        }
    }
}
