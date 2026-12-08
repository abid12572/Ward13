using UnityEngine;

namespace Ward13.Tools
{
    /// <summary>
    /// Test-only: moves one character with a CharacterController and feeds its Animator.
    /// Driven by the player (CharacterTestRig) or by a simple wander behaviour. Not used in the real game.
    ///
    /// Speeds are in "reference" units (a humanScale-1 body) and multiplied by Animator.humanScale, so a 1.6 m
    /// nurse and a 1.9 m doctor both move exactly as fast as their legs do in the animation (no foot sliding).
    /// The Animator "Speed" parameter always receives the reference speed, so blend thresholds are the same for all.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class TestCharacterMover : MonoBehaviour
    {
        // Reference (humanScale = 1) speeds of the clips, MEASURED by the QA tool from planted-foot speed
        // (identical across all 11 bodies once divided by humanScale). Blend-tree thresholds use the same numbers.
        public const float RefWalk = 1.61f;
        // Mixamo "Medium Run" at its natural speed (measured 3.97-4.08 m/s planted-foot speed on 3 bodies).
        public const float RefRun = 4.02f;
        // Mixamo "Sneaking Forward" measured 1.87-1.93 m/s; played at 60% speed for a careful crouch walk.
        public const float CrouchClipTimeScale = 0.6f;
        public const float RefCrouch = 1.90f * CrouchClipTimeScale;   // = 1.14
        // How much lower the hips go while crouching (reference body), feet stay planted by IK -> knees bend more.
        public const float CrouchWalkExtraDrop = 0f;   // any extra drop pushed the ankles past their limit (joint audit 2 Dec)

        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int CrouchId = Animator.StringToHash("Crouch");
        static readonly int IdleVarId = Animator.StringToHash("IdleVariant");
        static readonly int RunVarId = Animator.StringToHash("RunVariant");
        static readonly int CrouchVarId = Animator.StringToHash("CrouchVariant");
        static readonly int PickUpId = Animator.StringToHash("PickUp");
        static readonly int OpenDoorId = Animator.StringToHash("OpenDoor");

        [Header("Turning")]
        public float turnSpeed = 600f;

        [Header("Wander (when not controlled)")]
        public bool wander;
        public float wanderRadius = 12f;

        [Header("Variants (for comparing clips)")]
        public float idleVariant;
        public float runVariant;
        public float crouchVariant;

        [HideInInspector] public string displayName;
        [HideInInspector] public Vector3 home;

        // World speeds for this body (set in Start from humanScale).
        [HideInInspector] public float walkSpeed, runSpeed, crouchSpeed, humanScale = 1f;

        CharacterController _cc;
        Animator _anim;
        Ward13.Characters.FootIKGrounder _grounder;
        float _vy, _refSpeed;
        bool _crouch;
        Vector3 _wanderTarget;
        float _wanderWait;

        Vector3 _inputDir;
        bool _inputRun;
        bool _controlled;

        public bool Crouching => _crouch;
        public bool IsControlled => _controlled;

        // QA capture: drive the Animator directly without moving the character.
        [HideInInspector] public bool qaOverride;
        [HideInInspector] public float qaRefSpeed;
        [HideInInspector] public bool qaCrouch;

        void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _anim = GetComponentInChildren<Animator>();
            _grounder = GetComponentInChildren<Ward13.Characters.FootIKGrounder>();
            if (_anim != null && _anim.GetComponent<ActionRootMotion>() == null) _anim.gameObject.AddComponent<ActionRootMotion>();
            home = transform.position;
            PickWanderTarget();
        }

        void Start()
        {
            humanScale = _anim != null && _anim.isHuman ? _anim.humanScale : 1f;
            walkSpeed = RefWalk * humanScale;
            runSpeed = RefRun * humanScale;
            crouchSpeed = RefCrouch * humanScale;
        }

        public void SetControlled(bool on)
        {
            _controlled = on;
            _inputDir = Vector3.zero;
        }

        public void Drive(Vector3 worldDir, bool run) { _inputDir = worldDir; _inputRun = run; }
        public void ToggleCrouch() => _crouch = !_crouch;

        /// <summary>1 = pick something up from the floor (deep bend), 2 = reach out and open a door.</summary>
        public void PlayAction(int action)
        {
            if (_anim == null || InAction) return;
            if (_crouch) _crouch = false;
            _anim.SetTrigger(action == 1 ? PickUpId : OpenDoorId);
        }

        /// <summary>True while a pick-up / open-door action plays (the character stands still).</summary>
        public bool InAction => _anim != null && (_anim.GetCurrentAnimatorStateInfo(0).IsTag("Action") || _anim.GetNextAnimatorStateInfo(0).IsTag("Action"));

        void Update()
        {
            if (_anim != null)
            {
                _anim.SetFloat(IdleVarId, idleVariant);
                _anim.SetFloat(RunVarId, runVariant);
                _anim.SetFloat(CrouchVarId, crouchVariant);
            }

            if (qaOverride)
            {
                if (_anim != null) { _anim.SetFloat(SpeedId, qaRefSpeed); _anim.SetBool(CrouchId, qaCrouch); }
                SetCrouchDrop(qaCrouch, qaRefSpeed);
                return;
            }

            Vector3 dir = Vector3.zero;
            bool run = false;
            if (_controlled) { dir = _inputDir; run = _inputRun && !_crouch; }
            else if (wander) dir = WanderDirection();

            if (InAction) dir = Vector3.zero;
            bool moving = dir.sqrMagnitude > 0.01f;
            float targetRef = moving ? (_crouch ? RefCrouch : run ? RefRun : RefWalk) : 0f;
            // Accelerate in reference units so every body ramps up the same way.
            _refSpeed = Mathf.MoveTowards(_refSpeed, targetRef, (run ? 8f : 6f) * Time.deltaTime);

            if (moving)
            {
                Quaternion look = Quaternion.LookRotation(new Vector3(dir.x, 0f, dir.z));
                transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
            }

            // Move only as fast as the animation is playing, in the direction the body faces (no moonwalking
            // sideways while turning).
            float worldSpeed = _refSpeed * humanScale;
            Vector3 heading = moving ? Vector3.Lerp(transform.forward, dir.normalized, 0.35f).normalized : transform.forward;
            // Grounded: push down firmly so running down the ramp / hills sticks instead of hopping off each frame.
            _vy = _cc.isGrounded ? -6f : _vy + Physics.gravity.y * Time.deltaTime;
            _cc.Move((heading * worldSpeed + Vector3.up * _vy) * Time.deltaTime);

            if (_anim != null)
            {
                _anim.SetFloat(SpeedId, _refSpeed);
                _anim.SetBool(CrouchId, _crouch);
            }
            SetCrouchDrop(_crouch, _refSpeed);
        }

        /// <summary>Called by ActionRootMotion: moves the capsule with the action clip's own travel.</summary>
        public void ApplyActionMotion(Vector3 delta)
        {
            if (!InAction || _cc == null || !_cc.enabled) return;
            delta.y = 0f;
            _cc.Move(delta);
        }

        void SetCrouchDrop(bool crouch, float refSpeed)
        {
            if (_grounder == null) return;
            _grounder.crouchDrop = crouch ? CrouchWalkExtraDrop * humanScale : 0f;
            _grounder.crouchPosture = crouch ? 1f : 0f;
        }

        Vector3 WanderDirection()
        {
            if (_wanderWait > 0f) { _wanderWait -= Time.deltaTime; return Vector3.zero; }
            Vector3 to = _wanderTarget - transform.position; to.y = 0f;
            if (to.magnitude < 0.6f)
            {
                _wanderWait = Random.Range(1f, 3f);
                PickWanderTarget();
                return Vector3.zero;
            }
            return to.normalized;
        }

        void PickWanderTarget()
        {
            Vector2 r = Random.insideUnitCircle * wanderRadius;
            _wanderTarget = home + new Vector3(r.x, 0f, r.y);
        }
    }
}
