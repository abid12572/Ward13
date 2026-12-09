using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// Conversation camera. While the player talks to an NPC the follow camera (Abid's ThirdPersonCamera) is off,
    /// and this moves the Main Camera to a two-shot from the side. The player and the NPC turn half towards each
    /// other and half towards the camera ("cheating to camera", like on a stage), so both faces are seen.
    /// When the talk ends the follow camera takes over again.
    /// </summary>
    public class DialogueCamera : MonoBehaviour
    {
        [Tooltip("How much the two characters turn towards the camera (0 = face each other, 1 = face the camera).")]
        [Range(0f, 1f)] public float cheatToCamera = 0.45f;
        public float blendSpeed = 5f;

        static DialogueCamera instance;
        static DialogueCamera Instance
        {
            get
            {
                if (instance == null) instance = new GameObject("Ward13_DialogueCamera").AddComponent<DialogueCamera>();
                return instance;
            }
        }

        Transform cam, player, npc, npcLook;
        Vector3 shotPos, focus;
        bool active, npcTurns;

        /// <summary>Starts the two-shot. Returns the point the NPC should face (pass it to NPCInteractable).</summary>
        public static Transform Begin(Transform player, Transform npc, bool npcTurns)
        {
            var c = Camera.main;
            if (c == null || player == null || npc == null) return player;
            return Instance.Setup(c.transform, player, npc, npcTurns);
        }

        public static void End()
        {
            if (instance != null) instance.active = false;
        }

        Transform Setup(Transform c, Transform p, Transform n, bool turns)
        {
            cam = c; player = p; npc = n; npcTurns = turns;
            if (npcLook == null) npcLook = new GameObject("NPC Look Point").transform;
            npcLook.SetParent(transform, false);

            Vector3 pHead = Head(p, 1.6f), nHead = Head(n, 1.6f);
            focus = (pHead + nHead) * 0.5f - Vector3.up * 0.1f;
            Vector3 between = Vector3.ProjectOnPlane(nHead - pHead, Vector3.up);
            float gap = Mathf.Max(0.5f, between.magnitude);
            Vector3 side = Vector3.Cross(Vector3.up, between.normalized);
            float dist = Mathf.Max(2.2f, gap * 1.2f + 1f);

            // Pick the side with room for the camera (prefer the side the camera is on already).
            int mask = Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player");
            float best = -1f;
            Vector3 chosen = focus + side * dist;
            foreach (float s in new[] { 1f, -1f })
            {
                Vector3 dir = (side * s * dist + Vector3.up * 0.25f);
                float free = Physics.SphereCast(focus, 0.25f, dir.normalized, out RaycastHit hit, dir.magnitude, mask, QueryTriggerInteraction.Ignore)
                    ? hit.distance - 0.2f : dir.magnitude;
                if (Vector3.Dot(cam.position - focus, side * s) > 0f) free += 0.3f;
                if (free > best) { best = free; chosen = focus + dir.normalized * Mathf.Max(0.8f, free); }
            }
            shotPos = chosen;

            // Both characters turn partly towards the camera.
            Vector3 toCamFlat = Vector3.ProjectOnPlane(shotPos - focus, Vector3.up).normalized;
            npcLook.position = n.position + (Vector3.Lerp(-between.normalized, toCamFlat, cheatToCamera)).normalized * 2f;
            active = true;
            return npcLook;
        }

        void LateUpdate()
        {
            if (!active || cam == null) return;
            float k = 1f - Mathf.Exp(-blendSpeed * Time.unscaledDeltaTime);
            cam.position = Vector3.Lerp(cam.position, shotPos, k);
            cam.rotation = Quaternion.Slerp(cam.rotation, Quaternion.LookRotation(focus - cam.position), k);

            if (player != null && npc != null)
            {
                Vector3 toNpc = Vector3.ProjectOnPlane(npc.position - player.position, Vector3.up).normalized;
                Vector3 toCam = Vector3.ProjectOnPlane(shotPos - player.position, Vector3.up).normalized;
                Vector3 face = Vector3.Lerp(toNpc, toCam, cheatToCamera);
                if (face.sqrMagnitude > 0.001f)
                    player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(face), k);
            }
        }

        static Vector3 Head(Transform t, float fallback)
        {
            var a = t.GetComponentInChildren<Animator>();
            if (a != null && a.isHuman)
            {
                var h = a.GetBoneTransform(HumanBodyBones.Head);
                if (h != null) return h.position;
            }
            return t.position + Vector3.up * fallback;
        }
    }
}
