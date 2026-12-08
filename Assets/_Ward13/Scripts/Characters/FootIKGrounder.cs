using UnityEngine;

namespace Ward13.Characters
{
    /// <summary>
    /// Plants a Humanoid's feet on the real ground (stairs, ramps, uneven terrain) instead of the flat plane the
    /// animation was recorded on. Each frame it ray-casts under both feet, moves each foot to the surface while keeping
    /// the animation's lift (so swing steps still lift), tilts the foot to the surface normal, and lowers the hips by
    /// the lower foot so the leg can reach it.
    ///
    /// Put it on the same GameObject as the Animator. The Animator Controller layer must have "IK Pass" enabled.
    /// Reusable for the player, NPCs and enemies.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class FootIKGrounder : MonoBehaviour
    {
        [Tooltip("What counts as ground.")]
        public LayerMask groundMask = ~0;
        [Tooltip("Ray starts this far above the animated foot.")]
        public float rayUp = 0.55f;
        [Tooltip("Ray length below the animated foot.")]
        public float rayDown = 0.75f;
        [Tooltip("The hips are never lowered more than this (metres).")]
        public float maxBodyDrop = 0.45f;
        [Tooltip("How quickly the hips follow the ground (higher = snappier).")]
        public float bodySmoothing = 12f;
        [Range(0f, 1f)] public float weight = 1f;
        [Tooltip("Extra amount (metres) to lower the hips, e.g. to deepen a crouch walk. Feet stay planted, so the knees bend more.")]
        public float crouchDrop;
        [Tooltip("0..1: how much of the crouch torso correction to apply (set by the movement script).")]
        public float crouchPosture;
        [Tooltip("Degrees the torso is tilted back up while crouching (spread over spine, chest, upper chest).")]
        public float crouchTorsoLift = 16f;
        [Tooltip("Degrees the head is tilted up while crouching, so the character looks ahead instead of at the floor.")]
        public float crouchHeadLift = 12f;

        Animator _anim;
        float _bodyOffset, _crouchOffset, _posture;
        Transform _spine, _chest, _upperChest, _head;
        readonly RaycastHit[] _hits = new RaycastHit[8];

        void Awake()
        {
            _anim = GetComponent<Animator>();
            if (_anim != null && _anim.isHuman)
            {
                _spine = _anim.GetBoneTransform(HumanBodyBones.Spine);
                _chest = _anim.GetBoneTransform(HumanBodyBones.Chest);
                _upperChest = _anim.GetBoneTransform(HumanBodyBones.UpperChest);
                _head = _anim.GetBoneTransform(HumanBodyBones.Head);
            }
        }

        // After the Animator has posed the body: tilt the torso and head back up while crouching. The Animator rewrites
        // these bones every frame, so this never accumulates.
        void LateUpdate()
        {
            _posture = Mathf.Lerp(_posture, crouchPosture, 1f - Mathf.Exp(-8f * Time.deltaTime));
            if (_posture < 0.001f) return;
            Vector3 right = transform.right;
            float lift = crouchTorsoLift * _posture;
            int n = (_spine ? 1 : 0) + (_chest ? 1 : 0) + (_upperChest ? 1 : 0);
            if (n > 0)
            {
                float per = lift / n;
                if (_spine) _spine.rotation = Quaternion.AngleAxis(-per, right) * _spine.rotation;
                if (_chest) _chest.rotation = Quaternion.AngleAxis(-per, right) * _chest.rotation;
                if (_upperChest) _upperChest.rotation = Quaternion.AngleAxis(-per, right) * _upperChest.rotation;
            }
            if (_head) _head.rotation = Quaternion.AngleAxis(-crouchHeadLift * _posture, right) * _head.rotation;
        }

        void OnAnimatorIK(int layerIndex)
        {
            if (_anim == null || !_anim.isHuman || weight <= 0f) return;

            float rootY = transform.position.y;
            bool lHit = Solve(AvatarIKGoal.LeftFoot, rootY, out Vector3 lPos, out Quaternion lRot, out float lOff);
            bool rHit = Solve(AvatarIKGoal.RightFoot, rootY, out Vector3 rPos, out Quaternion rRot, out float rOff);

            // Lower the body by whichever foot needs to reach further down (never raise it: the capsule holds it up).
            float target = 0f;
            if (lHit) target = Mathf.Min(target, lOff);
            if (rHit) target = Mathf.Min(target, rOff);
            target = Mathf.Max(target, -maxBodyDrop);
            _bodyOffset = Mathf.Lerp(_bodyOffset, target, 1f - Mathf.Exp(-bodySmoothing * Time.deltaTime));
            _crouchOffset = Mathf.Lerp(_crouchOffset, crouchDrop, 1f - Mathf.Exp(-8f * Time.deltaTime));
            _anim.bodyPosition += Vector3.up * ((_bodyOffset - _crouchOffset) * weight);

            Apply(AvatarIKGoal.LeftFoot, lHit, lPos, lRot);
            Apply(AvatarIKGoal.RightFoot, rHit, rPos, rRot);
        }

        bool Solve(AvatarIKGoal goal, float rootY, out Vector3 pos, out Quaternion rot, out float offset)
        {
            Vector3 animPos = _anim.GetIKPosition(goal);
            Quaternion animRot = _anim.GetIKRotation(goal);
            pos = animPos; rot = animRot; offset = 0f;

            float lift = animPos.y - rootY;   // how high the animation holds this foot above its floor
            Vector3 origin = new Vector3(animPos.x, rootY + rayUp, animPos.z);
            int n = Physics.RaycastNonAlloc(origin, Vector3.down, _hits, rayUp + rayDown, groundMask, QueryTriggerInteraction.Ignore);

            // Nearest hit that is real ground (skip character capsules, including our own).
            float best = float.MaxValue; int idx = -1;
            for (int i = 0; i < n; i++)
            {
                if (_hits[i].collider is CharacterController) continue;
                if (_hits[i].distance < best) { best = _hits[i].distance; idx = i; }
            }
            if (idx < 0) return false;

            RaycastHit hit = _hits[idx];
            offset = hit.point.y - rootY;   // negative = ground under this foot is lower than the body's floor
            pos = new Vector3(animPos.x, hit.point.y + lift, animPos.z);
            rot = Quaternion.FromToRotation(Vector3.up, hit.normal) * animRot;
            return true;
        }

        void Apply(AvatarIKGoal goal, bool hit, Vector3 pos, Quaternion rot)
        {
            float w = hit ? weight : 0f;
            _anim.SetIKPositionWeight(goal, w);
            _anim.SetIKRotationWeight(goal, w);
            if (!hit) return;
            _anim.SetIKPosition(goal, pos);
            _anim.SetIKRotation(goal, rot);
        }
    }
}
