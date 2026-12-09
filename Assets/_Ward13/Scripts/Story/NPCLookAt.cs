using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// Turns an NPC's head and upper body towards the player when the player is close (Animator look-at IK).
    /// Sits on the model object next to the Animator; the NPC animator controller has IK Pass switched on.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class NPCLookAt : MonoBehaviour
    {
        public float range = 4.5f;
        [Range(0f, 1f)] public float maxWeight = 0.85f;
        [Range(0f, 1f)] public float bodyWeight = 0.15f;

        Animator anim;
        Transform head;
        float weight, nextSearch;

        void Awake() => anim = GetComponent<Animator>();

        void OnAnimatorIK(int layer)
        {
            if (head == null && Time.time >= nextSearch)
            {
                nextSearch = Time.time + 1f;
                var player = PlayerFreeze.FindPlayer();
                if (player)
                {
                    var pa = player.GetComponentInChildren<Animator>();
                    head = pa && pa.isHuman ? pa.GetBoneTransform(HumanBodyBones.Head) : player.transform;
                }
            }

            float target = 0f;
            if (head)
            {
                Vector3 to = head.position - transform.position;
                Vector3 flat = Vector3.ProjectOnPlane(to, Vector3.up);
                if (flat.magnitude < range && Vector3.Dot(transform.forward, flat.normalized) > -0.2f) target = maxWeight;
            }
            weight = Mathf.MoveTowards(weight, target, Time.deltaTime * 1.5f);
            anim.SetLookAtWeight(weight, bodyWeight, 0.8f, 1f, 0.6f);
            if (head) anim.SetLookAtPosition(head.position);
        }
    }
}
