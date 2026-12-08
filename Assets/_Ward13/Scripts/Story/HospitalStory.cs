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
        TextMeshProUGUI objectiveText;
        CanvasGroup objectiveGroup;
        string currentObjective;

        public bool RumoursHeard => rahimDone && ayeshaDone;

        void Awake()
        {
            Instance = this;
            IsNight = false;
            BuildObjectiveHud();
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

        /// <summary>Called by NightTransition once it is night.</summary>
        public void OnNightStarted() => Refresh();

        // ---------------------------------------------------------------- objective + markers
        void Refresh()
        {
            string objective;
            NPCInteractable a = null, b = null;
            if (IsNight) objective = "Something is calling the elevator…";
            else if (!saraWakeDone) { objective = "Talk to Nurse Sara"; a = sara; }
            else if (!malikDone) { objective = "See Dr. Malik in the Consultation Room (Clinical Wing)"; a = malik; }
            else if (!RumoursHeard)
            {
                int n = (rahimDone ? 1 : 0) + (ayeshaDone ? 1 : 0);
                objective = $"Look around – the patients and visitors talk ({n}/2)\n<size=80%>Patient Room 02 · Waiting Area</size>";
                if (!rahimDone) a = rahim;
                if (!ayeshaDone) b = ayesha;
            }
            else if (!saraWardDone) { objective = "Ask Nurse Sara about Ward 13 (Nurse Station)"; a = sara; }
            else if (!kareemDone) { objective = "Ask the security guard by the elevators"; a = kareem; }
            else objective = "Go back to your room and rest (your bed, Patient Room 01)";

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

        void SetObjective(string text)
        {
            if (text == currentObjective) return;
            currentObjective = text;
            objectiveText.text = text;
            StopCoroutine(nameof(FlashObjective));
            StartCoroutine(nameof(FlashObjective));
        }

        IEnumerator FlashObjective()
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime * 2f)
            {
                objectiveGroup.alpha = t;
                yield return null;
            }
            objectiveGroup.alpha = 1f;
        }

        void BuildObjectiveHud()
        {
            var go = new GameObject("Ward13_ObjectiveHUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            go.transform.SetParent(transform, false);
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            go.GetComponent<Canvas>().sortingOrder = 20;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            objectiveGroup = go.GetComponent<CanvasGroup>();
            objectiveGroup.alpha = 0f;
            objectiveGroup.blocksRaycasts = false;

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)panel.transform;
            rt.SetParent(go.transform, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(36f, -36f);
            rt.sizeDelta = new Vector2(640f, 110f);
            var img = panel.GetComponent<Image>();
            img.color = new Color(0.02f, 0.04f, 0.05f, 0.6f);
            img.raycastTarget = false;

            var head = NewText(rt, "Heading", 20, new Vector2(18, -10), new Vector2(600, 26));
            head.text = "OBJECTIVE";
            head.color = new Color32(242, 196, 92, 255);
            head.fontStyle = FontStyles.Bold;
            objectiveText = NewText(rt, "Objective", 27, new Vector2(18, -38), new Vector2(610, 66));
        }

        static TextMeshProUGUI NewText(RectTransform parent, string name, float size, Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            var t = go.GetComponent<TextMeshProUGUI>();
            t.fontSize = size;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal;
            return t;
        }

        static bool IsVisible(GameObject go)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>()) if (r.isVisible) return true;
            return false;
        }
    }

    /// <summary>Full-screen text drawn above Abid's ScreenFader (used for the time cards and the end card).</summary>
    public class TitleCard : MonoBehaviour
    {
        TextMeshProUGUI text;
        public TextMeshProUGUI Text => text;

        public static TitleCard Show(string message, float alpha, float size = 64f)
        {
            var go = new GameObject("Ward13_TitleCard", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            go.GetComponent<Canvas>().sortingOrder = 32010;   // above ScreenFader (32000)
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var card = go.AddComponent<TitleCard>();
            var t = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            var rt = (RectTransform)t.transform;
            rt.SetParent(go.transform, false);
            rt.anchorMin = new Vector2(0.1f, 0.1f); rt.anchorMax = new Vector2(0.9f, 0.9f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            card.text = t.GetComponent<TextMeshProUGUI>();
            card.text.alignment = TextAlignmentOptions.Center;
            card.text.fontSize = size;
            card.text.textWrappingMode = TextWrappingModes.Normal;
            card.text.text = message;
            card.text.alpha = alpha;
            card.text.raycastTarget = false;
            return card;
        }

        public IEnumerator FadeText(float to, float seconds)
        {
            float from = text.alpha;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                text.alpha = Mathf.Lerp(from, to, t / seconds);
                yield return null;
            }
            text.alpha = to;
        }

        public void Close() => Destroy(gameObject);
    }
}
