using UnityEngine;
using Ward13.Story;

namespace Ward13.Characters
{
    /// <summary>
    /// Connects a playable character model (Player 1-3) to the team's ThirdPersonMovement controller.
    /// It feeds the Animator (Player_Locomotion) from the real CharacterController speed, sets the walk / sprint
    /// speeds to the speeds the walk and run animations were made for (so the feet do not slide), and plays the
    /// talking animation while it is the player's turn to speak in a conversation.
    /// Sits on the root of the PlayerN prefab, next to ThirdPersonMovement.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayableCharacterAnimator : MonoBehaviour
    {
        // Reference speeds of the clips for a humanScale-1 body (m/s the feet actually travel in each clip).
        // Also used as the blend-tree thresholds of Player_Locomotion.controller.
        public const float RefWalk = 1.61f, RefRun = 4.02f;

        [Tooltip("Set ThirdPersonMovement's walk / sprint speeds from the animations so the feet stay planted.")]
        public bool matchAnimationSpeeds = true;

        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int TalkId = Animator.StringToHash("Talk");

        CharacterController _cc;
        ThirdPersonMovement _move;
        Animator _anim;
        float _hs = 1f, _refSpeed;

        void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _move = GetComponent<ThirdPersonMovement>();
            _anim = GetComponentInChildren<Animator>();
        }

        void Start()
        {
            if (_anim != null && _anim.isHuman) _hs = _anim.humanScale;
            if (_move != null && matchAnimationSpeeds) { _move.walkSpeed = RefWalk * _hs; _move.sprintSpeed = RefRun * _hs; }
        }

        void Update()
        {
            // While the controls are off (conversation, cutscene) the CharacterController keeps its last velocity,
            // so the speed is taken as zero: the character stands still instead of walking on the spot.
            Vector3 v = _move != null && !_move.enabled ? Vector3.zero : _cc.velocity; v.y = 0f;
            float target = v.magnitude / Mathf.Max(0.01f, _hs);
            _refSpeed = Mathf.MoveTowards(_refSpeed, target, 10f * Time.deltaTime);
            if (_refSpeed < 0.05f && target < 0.05f) _refSpeed = 0f;

            if (_anim == null) return;
            _anim.SetFloat(SpeedId, _refSpeed);
            _anim.SetBool(TalkId, DialogueUI.PlayerSpeaks);
        }
    }
}
