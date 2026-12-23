using System.Collections.Generic;
using UnityEngine;
using Ward13.AI;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// Adam's voice. After his story scene (WardIntro) he is never seen again, only heard, and the bloody footprints
    /// (WardGuide) are his. He speaks when it matters; small warnings keep quiet if he has just spoken.
    /// </summary>
    public class AdamGuide : MonoBehaviour
    {
        public float quietBetweenHints = 60f;  // seconds without a word before a small warning is allowed
        public float remindAfter = 150f;       // seconds without coming closer to the goal

        [TextArea] public string[] reminders =
        {
            "Idhar… mere qadmon ke nishaan dekho.",
            "Nishaan ke peeche aao. Yahan zyada der rukna theek nahi.",
        };

        static readonly HashSet<string> said = new HashSet<string>();
        static float lastSpoke;

        string objective;
        float noProgress, bestDistance;
        int reminder;
        bool wasChasing;

        void Awake() { said.Clear(); lastSpoke = Time.time; }
        void OnEnable() => EnemyAI.AnyChaseStarted += ChaseStarted;
        void OnDisable() => EnemyAI.AnyChaseStarted -= ChaseStarted;

        // ------------------------------------------------------------ three ways to speak
        /// <summary>Always said: part of the story or a new goal.</summary>
        public static void Speak(string text, float seconds = 4.5f)
        {
            lastSpoke = Time.time;
            DialogueUI.Instance.Thought(Voice(text), seconds);
        }

        /// <summary>Said only the first time in a game.</summary>
        public static void SpeakOnce(string text, float seconds = 4.5f)
        {
            if (said.Add(text)) Speak(text, seconds);
        }

        void Hint(string text)
        {
            if (Time.time - lastSpoke > quietBetweenHints) Speak(text);
        }

        public static string Voice(string text) => "<color=#9FD8C8>Adam:</color>  " + text;

        // ------------------------------------------------------------ what he notices
        void ChaseStarted(EnemyAI enemy) => SpeakOnce("Us ne tumhein dekh liya. BHAAGO!", 3f);

        void Update()
        {
            WardProgress progress = WardProgress.Instance;
            if (!progress.KnowsStory || progress.Escaped || WardIntro.Playing || PlayerFreeze.Frozen || PlayerStealth.Current == null) return;
            Vector3 player = PlayerStealth.Current.transform.position;
            Transform goal = progress.Target(player);
            if (!goal) return;

            EnemyAI hale = EnemyAI.Active.Count > 0 ? EnemyAI.Active[0] : null;
            if (hale) WatchHale(hale, player);

            float distance = Vector3.Distance(player, goal.position);
            if (progress.Objective() != objective) { objective = progress.Objective(); bestDistance = distance; noProgress = 0f; }
            if (distance < bestDistance - 1f) { bestDistance = distance; noProgress = 0f; }
            noProgress += Time.deltaTime;
            if (noProgress > remindAfter && distance > 6f && !(hale && hale.IsChasing))      // next to the puzzle he lets the player think
            {
                noProgress = 0f;
                Hint(reminders[reminder++ % reminders.Length]);
            }
        }

        void WatchHale(EnemyAI hale, Vector3 player)
        {
            if (wasChasing && !hale.IsChasing && hale.IsInvestigating) SpeakOnce("Us ne tumhein kho diya. Jaldi, kahin chhup jao!");
            wasChasing = hale.IsChasing;

            Vector3 toHale = hale.transform.position - player; toHale.y = 0f;
            if (hale.IsChasing || toHale.magnitude > 12f || Mathf.Abs(toHale.x) > 3f) return;
            bool behind = Vector3.Dot(Camera.main.transform.forward, toHale) < 0f;
            Hint(behind ? "Mur kar mat dekho… woh tumhare peeche hai." : "Ruko! Aage Hale hai.");
        }
    }
}
