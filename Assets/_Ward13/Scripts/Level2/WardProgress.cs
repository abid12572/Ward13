using UnityEngine;
using Ward13.AI;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// The state of the Ward 13 puzzles in one place. The puzzle objects change it, the objective text reads it.
    /// Chain: Adam's story -> 4 fuses -> fuse box (logic) -> X-rays give the code -> locker 13 (keycard)
    /// -> safe in Dr. Hale's office (generator key) -> four breakers -> generator -> exit.
    /// Being caught does not reset it: every step is a checkpoint (CheckpointRespawn).
    /// </summary>
    public class WardProgress : MonoBehaviour
    {
        public static WardProgress Instance { get; private set; }

        public int fusesNeeded = 4;

        [Header("Where the guide line points")]
        public Transform adamsRoom;
        public ReadablePaper fuseNote;
        public Transform fuseBox;
        public Transform xrayBoard, locker13, safe, breakers, generator, exit;

        public bool KnowsStory { get; private set; }
        public int FusesFound { get; private set; }
        public bool PowerOn { get; private set; }
        public bool SawXRays { get; private set; }
        public bool HasKeycard { get; private set; }
        public bool HasGeneratorKey { get; private set; }
        public bool BreakersOn { get; private set; }
        public bool GeneratorOn { get; private set; }
        public bool Escaped { get; private set; }
        public bool CanEscape => HasKeycard && GeneratorOn;

        /// <summary>Raised after every finished step.</summary>
        public static event System.Action StepDone;

        void Awake() => Instance = this;
        void Start() => ShowObjective();

        public void HeardStory() { KnowsStory = true; Done(); }
        public void FoundFuse() { FusesFound++; Done(); }
        public void RestorePower() { PowerOn = true; Done(); }
        public void LookedAtXRays() { SawXRays = true; Done(); }
        public void FoundKeycard() { HasKeycard = true; Done(); }
        public void FoundGeneratorKey() { HasGeneratorKey = true; Done(); }
        public void SetBreakers() { BreakersOn = true; Done(); }
        public void StartedGenerator() { GeneratorOn = true; Done(); }
        public void Escape() { Escaped = true; ObjectiveHUD.Instance.gameObject.SetActive(false); }

        public string Objective()
        {
            if (!KnowsStory) return "Khoon ke qadmon ke nishaan ka peecha karo";
            if (!PowerOn)
                return FusesFound < fusesNeeded
                    ? $"Exit ko power chahiye. Adam ke chhupaye hue fuse dhoondo ({FusesFound}/{fusesNeeded})"
                    : fuseNote.WasRead ? "Har fuse sahi circuit mein lagao (Utility room)" : "Noticeboard ka note parho: kaun sa fuse kahan lagega (Staff Room)";
            if (!HasKeycard)
                return SawXRays ? "Locker 13 kholo aur Dr. Hale ka keycard lo (Staff Lockers)"
                                : "Adam ke X-rays dekho, locker ka code un mein chhupa hai (Examination room)";
            if (!HasGeneratorKey)
                return "Hale ki safe kholo. Code samajhne ke liye saath lagi diary parho (Dr. V. Hale)";
            if (!BreakersOn)
                return "Charon breaker sahi tarteeb se on karo, note saath hai (Electrical Control)";
            if (!GeneratorOn)
                return "Exit ka generator chalao. Awaz hogi, Hale sun lega (Generator room)";
            return "BHAAGO! Emergency exit se bahar niklo";
        }

        /// <summary>The place that belongs to the current objective.</summary>
        public Transform Target(Vector3 player)
        {
            if (Escaped) return null;
            if (!KnowsStory) return adamsRoom;
            if (!PowerOn) return FusesFound < fusesNeeded ? NearestFuse(player) : fuseNote.WasRead ? fuseBox : fuseNote.transform;
            if (!HasKeycard) return SawXRays ? locker13 : xrayBoard;
            if (!HasGeneratorKey) return safe;
            if (!BreakersOn) return breakers;
            return GeneratorOn ? exit : generator;
        }

        static Transform NearestFuse(Vector3 player)
        {
            Transform best = null;
            foreach (FusePickup fuse in FusePickup.All)
                if (!best || Vector3.Distance(fuse.transform.position, player) < Vector3.Distance(best.position, player)) best = fuse.transform;
            return best;
        }

        void Done() { ShowObjective(); StepDone?.Invoke(); }
        public void ShowObjective() => ObjectiveHUD.Instance.SetObjective(Objective());

        /// <summary>A short line on screen that disappears by itself.</summary>
        public static void Say(string text) => DialogueUI.Instance.Thought(text, 4f);

        /// <summary>Loud things (generator, wrong code) can bring an enemy.</summary>
        public static void MakeNoise(Vector3 position, float radius)
        {
            foreach (EnemyAI enemy in EnemyAI.Active) enemy.Perception.HearNoise(position, radius);
        }
    }
}
