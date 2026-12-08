using UnityEngine;

namespace Ward13.Tools
{
    /// <summary>
    /// Test-only helper: drives the Animator "Speed" parameter through Idle -> Walk -> Run
    /// so a freshly rigged character can be checked in Play mode. Not used in the real game.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class CharacterPreviewCycler : MonoBehaviour
    {
        static readonly int SpeedId = Animator.StringToHash("Speed");

        [Tooltip("Speeds to cycle through (0 = idle, 4 = walk, 7 = run).")]
        public float[] speeds = { 0f, 4f, 7f };
        [Tooltip("Seconds spent at each speed.")]
        public float secondsPerStep = 3f;
        [Tooltip("Offsets the cycle so several characters do not move in sync.")]
        public float phaseOffset;

        Animator _animator;
        float _current;

        void Awake() => _animator = GetComponent<Animator>();

        void Update()
        {
            if (speeds == null || speeds.Length == 0) return;
            int step = Mathf.FloorToInt((Time.time + phaseOffset) / secondsPerStep) % speeds.Length;
            _current = Mathf.MoveTowards(_current, speeds[step], 6f * Time.deltaTime);
            _animator.SetFloat(SpeedId, _current);
        }
    }
}
