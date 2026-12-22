using UnityEngine;
using Ward13.AI;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// The state of the Ward 13 puzzles in one place. The puzzle objects change it, the objective text reads it.
    /// Chain: Adam's story -> 4 fuses -> power -> X-rays give the code -> locker 13 -> keycard -> generator -> exit.
    /// Being caught does not reset it.
    /// </summary>
    public class WardProgress : MonoBehaviour
    {
        public static WardProgress Instance { get; private set; }

        public int fusesNeeded = 4;

        [Header("Where the guide line points")]
        public Transform adamsRoom;
        public Transform fuseBox;
        public Transform xrayBoard, locker13, generator, exit;

        public bool KnowsStory { get; private set; }
        public int FusesFound { get; private set; }
        public bool PowerOn { get; private set; }
        public bool SawXRays { get; private set; }
        public bool HasKeycard { get; private set; }
        public bool GeneratorOn { get; private set; }
        public bool Escaped { get; private set; }
        public bool CanEscape => HasKeycard && GeneratorOn;

        void Awake() => Instance = this;
        void Start() => ShowObjective();

        public void HeardStory() { KnowsStory = true; ShowObjective(); }
        public void FoundFuse() { FusesFound++; ShowObjective(); }
        public void RestorePower() { PowerOn = true; ShowObjective(); }
        public void LookedAtXRays() { SawXRays = true; ShowObjective(); }
        public void FoundKeycard() { HasKeycard = true; ShowObjective(); }
        public void StartedGenerator() { GeneratorOn = true; ShowObjective(); }
        public void Escape() { Escaped = true; ObjectiveHUD.Instance.gameObject.SetActive(false); }

        public string Objective()
        {
            if (!KnowsStory) return "Find a way out. Follow the bloody footprints";
            if (!PowerOn)
                return FusesFound < fusesNeeded
                    ? $"The exit needs power. Find the fuses Adam hid ({FusesFound}/{fusesNeeded})"
                    : "Put Adam's fuses back in the fuse box (Utility room)";
            if (!HasKeycard)
                return SawXRays ? "Get Dr. Hale's keycard: open locker 13 in the staff lockers"
                                : "Adam's X-rays hide the locker code. Look at them in the Examination room";
            if (!GeneratorOn)
                return "The exit door has its own generator. Start it, but he will hear it";
            return "RUN! Get out through the emergency exit";
        }

        /// <summary>The place that belongs to the current objective.</summary>
        public Transform Target(Vector3 player)
        {
            if (Escaped) return null;
            if (!KnowsStory) return adamsRoom;
            if (!PowerOn) return FusesFound < fusesNeeded ? NearestFuse(player) : fuseBox;
            if (!HasKeycard) return SawXRays ? locker13 : xrayBoard;
            return GeneratorOn ? exit : generator;
        }

        static Transform NearestFuse(Vector3 player)
        {
            Transform best = null;
            foreach (FusePickup fuse in FusePickup.All)
                if (!best || Vector3.Distance(fuse.transform.position, player) < Vector3.Distance(best.position, player)) best = fuse.transform;
            return best;
        }

        void ShowObjective() => ObjectiveHUD.Instance.SetObjective(Objective());

        /// <summary>A short line on screen that disappears by itself.</summary>
        public static void Say(string text) => DialogueUI.Instance.Thought(text, 4f);

        /// <summary>Loud things (generator, wrong code) can bring an enemy.</summary>
        public static void MakeNoise(Vector3 position, float radius)
        {
            foreach (EnemyAI enemy in EnemyAI.Active) enemy.Perception.HearNoise(position, radius);
        }
    }
}
