using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Ward13.Horror;

namespace Ward13.Story
{
    /// <summary>
    /// The hospital level's story (GDD Level 1). Keeps track of which conversations are done, picks the right
    /// conversation for each NPC, shows the objective line and the "!" markers, moves Sara to the Nurse Station
    /// and starts the night when the player goes back to bed.
    /// Order: Sara (wake) → Dr. Malik → Rahim + Ayesha (any order) → Sara (Nurse Station) → Kareem → bed → night → elevator.
    /// </summary>
    public class HospitalStory : MonoBehaviour
    {
        public static HospitalStory Instance { get; private set; }
        public static bool IsNight { get; set; }

        [Header("NPCs")]
        public NPCInteractable sara;
        public NPCInteractable malik, rahim, ayesha, kareem;
        [Tooltip("Where Sara goes after the first talk (behind the Nurse Station desk).")]
        public Transform saraNurseStation;

        [Header("Conversations (Assets/_Ward13/Data/Dialogue)")]
        public DialogueData opening;
        public DialogueData saraWake, saraWard13, saraIdle;
        public DialogueData malikCheckup, malikWard13, malikIdle;
        public DialogueData rahimStory, rahimIdle;
        public DialogueData ayeshaFire, ayeshaIdle;
        public DialogueData kareemEarly, kareemWarning, kareemIdle;
        public DialogueData bedNotYet;

        [Header("Opening")]
        public float wakeTalkDelay = 3f;
        [TextArea] public string openingCard = "City General Hospital\n<size=55%>Patient Room 01  ·  8:40 PM</size>";

        [Header("Night")]
        public NightTransition night;

        [Header("Guide line targets")]
        public Transform bed;
        public Transform elevatorPoint;

        /// <summary>Where the guide line points: the next person, the bed or the elevator.</summary>
        public Transform CurrentTarget { get; private set; }

        bool saraWakeDone, malikDone, malikWard13Done, rahimDone, ayeshaDone, saraWardDone, kareemDone;
        bool saraMoved, talkBusy;

        public bool RumoursHeard => rahimDone && ayeshaDone;

        void Awake()
        {
            Instance = this;
            IsNight = false;
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        IEnumerator Start()
        {
            // Wake up: start black, show the place and time, fade in, then Sara talks.
            var fader = ScreenFader.Instance;
            fader.SetColor(Color.black);
            fader.SetAlpha(1f);
            yield return null;                 // PlayerSpawner spawns the player in its Start
            PlayerFreeze.Set(true);
            var card = TitleCard.Show(openingCard, 0f);
            yield return card.FadeText(1f, 0.8f);
            yield return new WaitForSecondsRealtime(1.6f);
            yield return card.FadeText(0f, 0.8f);
            card.Close();
            Refresh();
            yield return fader.FadeTo(0f, 2f);
            PlayerFreeze.Set(false);
            yield return new WaitForSeconds(wakeTalkDelay - 2f > 0 ? wakeTalkDelay - 2f : 0.2f);
            if (opening != null) DialogueUI.Instance.Play(opening);
            while (DialogueUI.IsOpen) yield return null;
            if (!saraWakeDone && sara) TalkTo(sara);
        }

        void Update()
        {
            if (Time.frameCount % 15 == 0) UpdateTarget();   // two people to find: point at the nearer one

            // Sara leaves Patient Room 01 for the Nurse Station once the player is out of sight.
            if (saraWakeDone && !saraMoved && sara && saraNurseStation && !sara.IsTalking)
            {
                var p = PlayerFreeze.FindPlayer();
                if (p)
                {
                    float d = Vector3.Distance(p.transform.position, sara.transform.position);
                    if ((d > 5f && !IsVisible(sara.gameObject)) || d > 12f)
                    {
                        sara.PlaceAt(saraNurseStation);
                        saraMoved = true;
                    }
                }
            }
        }

        // ---------------------------------------------------------------- conversations
        public void TalkTo(NPCInteractable npc)
        {
            if (talkBusy || DialogueUI.IsOpen) return;
            DialogueData data = null;
            System.Action done = null;
            switch (npc.npcId)
            {
                case "Sara":
                    if (!saraWakeDone) { data = saraWake; done = () => saraWakeDone = true; }
                    else if (RumoursHeard && !saraWardDone) { data = saraWard13; done = () => saraWardDone = true; }
                    else data = saraIdle;
                    break;
                case "Malik":
                    if (!malikDone) { data = malikCheckup; done = () => malikDone = true; }
                    else if ((rahimDone || ayeshaDone) && !malikWard13Done) { data = malikWard13; done = () => malikWard13Done = true; }
                    else data = malikIdle;
                    break;
                case "Rahim":
                    if (!rahimDone) { data = rahimStory; done = () => rahimDone = true; }
                    else data = rahimIdle;
                    break;
                case "Ayesha":
                    if (!ayeshaDone) { data = ayeshaFire; done = () => ayeshaDone = true; }
                    else data = ayeshaIdle;
                    break;
                case "Kareem":
                    if (kareemDone) data = kareemIdle;
                    else if (saraWardDone) { data = kareemWarning; done = () => kareemDone = true; }
                    else data = kareemEarly;
                    break;
            }
            if (data == null) return;

            var player = PlayerFreeze.FindPlayer();
            talkBusy = true;
            // Two-shot camera: both characters seen from the front, then back to the follow camera.
            Transform npcFaces = player ? DialogueCamera.Begin(player.transform, npc.transform, !npc.sitting) : null;
            npc.SetTalking(true, npcFaces);
            DialogueUI.Instance.Play(data, () =>
            {
                DialogueCamera.End();
                npc.SetTalking(false, null);
                talkBusy = false;
                done?.Invoke();
                Refresh();
            });
        }

        public void TryRest()
        {
            if (IsNight) return;
            if (!kareemDone) { DialogueUI.Instance.Play(bedNotYet); return; }
            if (night != null) StartCoroutine(night.Run(this));
        }

        /// <summary>Testing / demo shortcut: marks every conversation as done and starts the night.
        /// Right-click the HospitalStory component in Play mode, or Ward 13 > Tools > QA Skip To Night.</summary>
        [ContextMenu("QA: Skip To Night")]
        public void SkipToNight()
        {
            if (!Application.isPlaying || IsNight) return;
            saraWakeDone = malikDone = malikWard13Done = rahimDone = ayeshaDone = saraWardDone = kareemDone = true;
            saraMoved = true;
            TryRest();
        }

        /// <summary>Called by NightTransition once it is night.</summary>
        public void OnNightStarted() => Refresh();

        // ---------------------------------------------------------------- objective + markers
        void Refresh()
        {
            string objective;
            NPCInteractable a = null, b = null;
            if (IsNight) objective = "Lift se awaz aa rahi hai… jaa kar dekho";
            else if (!saraWakeDone) { objective = "Nurse Sara se baat karo"; a = sara; }
            else if (!malikDone) { objective = "Dr. Malik se milo (Clinical Wing, Consultation Room)"; a = malik; }
            else if (!RumoursHeard)
            {
                int n = (rahimDone ? 1 : 0) + (ayeshaDone ? 1 : 0);
                objective = $"Logon se baat karo, yahan kuch to chhupaya ja raha hai ({n}/2)\n<size=80%>Patient Room 02 · Waiting Area</size>";
                if (!rahimDone) a = rahim;
                if (!ayeshaDone) b = ayesha;
            }
            else if (!saraWardDone) { objective = "Nurse Sara se Ward 13 ka poocho (Nurse Station)"; a = sara; }
            else if (!kareemDone) { objective = "Lift ke paas security guard Kareem se poocho"; a = kareem; }
            else objective = "Apne kamre mein ja kar so jao (Patient Room 01)";

            foreach (var npc in new[] { sara, malik, rahim, ayesha, kareem })
                if (npc) npc.ShowMarker(npc == a || npc == b);
            SetObjective(objective);
            nextA = a; nextB = b;
            UpdateTarget();
        }

        NPCInteractable nextA, nextB;

        void UpdateTarget()
        {
            if (IsNight) { CurrentTarget = elevatorPoint; return; }
            if (kareemDone) { CurrentTarget = bed; return; }
            NPCInteractable pick = nextA;
            var p = PlayerFreeze.FindPlayer();
            if (nextA && nextB && p)
                pick = (nextA.transform.position - p.transform.position).sqrMagnitude <=
                       (nextB.transform.position - p.transform.position).sqrMagnitude ? nextA : nextB;
            else if (!nextA) pick = nextB;
            CurrentTarget = pick ? pick.transform : null;
        }

        void SetObjective(string text) => ObjectiveHUD.Instance.SetObjective(text);

        static bool IsVisible(GameObject go)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>()) if (r.isVisible) return true;
            return false;
        }
    }
}
