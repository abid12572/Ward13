using UnityEngine;
using UnityEngine.InputSystem;

namespace Ward13.Characters
{
    /// <summary>
    /// Connects a playable character model (Player 1-3) to the team's ThirdPersonMovement controller.
    /// It feeds the Animator (Character_TestLocomotion) from the real CharacterController speed, sets the walk / sprint
    /// speeds to the speeds the walk and run animations were made for (so the feet do not slide), and adds crouch (C).
    /// Sits on the root of the PlayerN prefab, next to ThirdPersonMovement.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayableCharacterAnimator : MonoBehaviour
    {
        // Reference speeds of the clips for a humanScale-1 body (m/s the feet actually travel in each clip).
        // Also used as the blend-tree thresholds of Player_Locomotion.controller.
        public const float RefWalk = 1.61f, RefRun = 4.02f;
        public const float CrouchClipTimeScale = 0.6f;                  // the sneak walk is played at 60% speed
        public const float RefCrouch = 1.90f * CrouchClipTimeScale;     // = 1.14

        [Tooltip("Set ThirdPersonMovement's walk / sprint speeds from the animations so the feet stay planted.")]
        public bool matchAnimationSpeeds = true;
        [Tooltip("C toggles crouch (slower, quieter).")]
        public bool allowCrouch = true;

        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int CrouchId = Animator.StringToHash("Crouch");

        CharacterController _cc;
        ThirdPersonMovement _move;
        Animator _anim;
        FootIKGrounder _grounder;
        float _hs = 1f, _refSpeed, _walk, _sprint;
        bool _crouch;

        public bool Crouching => _crouch;

        void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _move = GetComponent<ThirdPersonMovement>();
            _anim = GetComponentInChildren<Animator>();
            _grounder = GetComponentInChildren<FootIKGrounder>();
        }

        void Start()
        {
            if (_anim != null && _anim.isHuman) _hs = _anim.humanScale;
            if (_move != null)
            {
                if (matchAnimationSpeeds) { _move.walkSpeed = RefWalk * _hs; _move.sprintSpeed = RefRun * _hs; }
                _walk = _move.walkSpeed; _sprint = _move.sprintSpeed;
            }
        }

        void Update()
        {
            if (allowCrouch && Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame) SetCrouch(!_crouch);

            Vector3 v = _cc.velocity; v.y = 0f;
            float target = v.magnitude / Mathf.Max(0.01f, _hs);
            _refSpeed = Mathf.MoveTowards(_refSpeed, target, 10f * Time.deltaTime);
            if (_refSpeed < 0.05f && target < 0.05f) _refSpeed = 0f;

            if (_anim != null) { _anim.SetFloat(SpeedId, _refSpeed); _anim.SetBool(CrouchId, _crouch); }
            if (_grounder != null) { _grounder.crouchPosture = _crouch ? 1f : 0f; _grounder.crouchDrop = 0f; }
        }

        public void SetCrouch(bool on)
        {
            _crouch = on;
            if (_move == null) return;
            _move.walkSpeed = on ? RefCrouch * _hs : _walk;
            _move.sprintSpeed = on ? RefCrouch * _hs : _sprint;   // no sprinting while crouched
        }
    }
}
