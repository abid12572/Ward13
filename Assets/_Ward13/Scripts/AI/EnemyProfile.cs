using UnityEngine;

namespace Ward13.AI
{
    /// <summary>
    /// All tuning for one enemy type, stored as an asset instead of hardcoded values.
    /// Create via: Project window > right-click > Create > Ward 13 > Enemy Profile.
    /// One asset per enemy type: DrHale_Profile, BurnedNurse_Profile, CrawlingPatient_Profile.
    /// Tweaking the asset changes every enemy using it, even during Play mode.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyProfile", menuName = "Ward 13/Enemy Profile")]
    public class EnemyProfile : ScriptableObject
    {
        [Header("Speeds (m/s) - player walks at 4 and sprints at 7")]
        public float patrolSpeed = 1.1f;
        public float alertSpeed = 0.9f;
        public float searchSpeed = 2.2f;
        [Tooltip("Keep between player walk (4) and sprint (7) so only sprinting escapes.")]
        public float chaseSpeed = 5.0f;

        [Header("Sight")]
        public float viewDistance = 14f;
        [Range(10f, 360f)] public float viewAngle = 110f;
        [Tooltip("Within this radius the enemy senses the player in any direction (unless hidden).")]
        public float closeSenseRadius = 2.0f;
        [Range(0.1f, 1f)] public float crouchViewMultiplier = 0.6f;
        [Tooltip("Height on the player the line-of-sight ray aims at.")]
        public float playerTargetHeight = 1.4f;
        [Tooltip("Seconds between line-of-sight raycasts. 0.1 = 10 checks per second, plenty for horror pacing.")]
        public float sightCheckInterval = 0.1f;

        [Header("Suspicion")]
        [Tooltip("Suspicion gained per second at the edge of view range. Close range fills up to 3x faster.")]
        public float suspicionRiseRate = 0.8f;
        [Tooltip("Suspicion lost per second while the player is not visible.")]
        public float suspicionDecayRate = 0.25f;
        [Tooltip("Suspicion (0-1) needed to start investigating.")]
        [Range(0f, 1f)] public float alertThreshold = 0.15f;

        [Header("Alert")]
        [Tooltip("Seconds of investigating without seeing the player before giving up.")]
        public float alertDuration = 4f;

        [Header("Chase")]
        [Tooltip("How often the chase path is recalculated (never every frame).")]
        public float chaseRepathInterval = 0.25f;
        [Tooltip("Seconds the enemy keeps chasing the last known position after losing sight.")]
        public float loseSightGrace = 2f;
        public float catchDistance = 1.3f;
        public float catchCooldown = 3f;

        [Header("Search")]
        public float searchDuration = 12f;
        public float searchRadius = 6f;
        public float searchPointPause = 1.5f;

        [Header("Safety")]
        [Tooltip("If the agent barely moves for this long while it should be walking, it counts as stuck.")]
        public float stuckTimeout = 3f;
    }
}
