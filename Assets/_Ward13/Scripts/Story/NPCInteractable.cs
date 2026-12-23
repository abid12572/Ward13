using TMPro;
using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// Makes a hospital NPC talkable with Abid's E interaction (it is an IInteractable, so PlayerInteraction's
    /// camera SphereCast finds it through the capsule collider). Which conversation plays is decided by
    /// HospitalStory. While talking, a standing NPC turns to the player and plays the Talk animation;
    /// NPCLookAt on the model turns the head. A floating "!" marks the NPC the player should talk to next.
    /// </summary>
    [RequireComponent(typeof(CapsuleCollider))]
    public class NPCInteractable : MonoBehaviour, IStoryInteractable
    {
        [Tooltip("Sara, Malik, Rahim, Ayesha or Kareem – HospitalStory uses this to pick the conversation.")]
        public string npcId = "Sara";
        public string displayName = "Nurse Sara";
        [Tooltip("Sitting NPCs play the sitting idle and do not turn around.")]
        public bool sitting;
        public float turnSpeed = 4f;
        public Vector3 markerOffset = new Vector3(0f, 2.15f, 0f);

        static readonly int TalkId = Animator.StringToHash("Talk");
        static readonly int SitId = Animator.StringToHash("Sit");

        [Tooltip("Floating \"!\" shown when this is the person to talk to next (child object TalkMarker).")]
        public Transform marker;

        Animator anim;
        Transform faceTarget;
        bool markerOn;

        public bool IsTalking { get; private set; }

        void Awake()
        {
            anim = GetComponentInChildren<Animator>();
            if (marker == null) marker = BuildMarker(transform);
            marker.gameObject.SetActive(false);
        }

        void Start()
        {
            if (anim)
            {
                anim.SetBool(SitId, sitting);
                if (sitting) anim.Play("Sit", 0, Random.value);   // start seated, no stand-to-sit blend
            }
        }

        public void Interact()
        {
            if (DialogueUI.IsOpen || PlayerFreeze.Frozen) return;
            if (HospitalStory.Instance != null) HospitalStory.Instance.TalkTo(this);
        }

        public void SetTalking(bool on, Transform player)
        {
            IsTalking = on;
            faceTarget = on ? player : null;
            if (anim) anim.SetBool(TalkId, on && !sitting);
        }

        public void ShowMarker(bool on) => markerOn = on;

        /// <summary>Moves the NPC to a story anchor (e.g. Sara goes to the Nurse Station).</summary>
        public void PlaceAt(Transform anchor)
        {
            if (anchor == null) return;
            transform.SetPositionAndRotation(anchor.position, anchor.rotation);
        }

        void Update()
        {
            if (anim) anim.SetBool(TalkId, IsTalking && !sitting && DialogueUI.OtherSpeaks);   // listen while the player speaks
            if (faceTarget != null && !sitting)
            {
                Vector3 to = faceTarget.position - transform.position;
                to.y = 0f;
                if (to.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to),
                        1f - Mathf.Exp(-turnSpeed * Time.deltaTime));
            }

            if (marker == null) return;
            bool visible = markerOn && !IsTalking;
            if (marker.gameObject.activeSelf != visible) marker.gameObject.SetActive(visible);
            if (!visible) return;
            marker.position = transform.position + markerOffset + Vector3.up * (Mathf.Sin(Time.time * 2.5f) * 0.06f);
            var cam = Camera.main;
            if (cam) marker.rotation = Quaternion.LookRotation(marker.position - cam.transform.position);
        }

        /// <summary>Builds the "!" marker. Used by the setup tool (saved in the NPC prefab) and as a fallback.</summary>
        public static Transform BuildMarker(Transform parent)
        {
            var go = new GameObject("TalkMarker");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshPro>();
            t.text = "!";
            t.fontSize = 5f;
            t.fontStyle = FontStyles.Bold;
            t.alignment = TextAlignmentOptions.Center;
            t.color = new Color32(255, 205, 80, 255);
            t.rectTransform.sizeDelta = new Vector2(1f, 1f);
            go.SetActive(false);
            return go.transform;
        }
    }
}
