using UnityEngine;

namespace Ward13.AI
{
    /// <summary>
    /// Sight + hearing for an enemy. Pure sensing: it never moves the enemy,
    /// it only exposes facts (CanSeePlayer, Suspicion01, heard noise) that the
    /// states read. Suspicion fills while the player is visible (faster when close)
    /// and drains when not, so a brief glimpse makes the enemy suspicious
    /// instead of instantly chasing.
    /// Tuning values come from the EnemyProfile asset on EnemyAI.
    /// </summary>
    public class EnemyPerception : MonoBehaviour
    {
        [Tooltip("Where the enemy looks from. Use a child object at head height. Defaults to this transform + 1.6m.")]
        public Transform eyes;
        [Tooltip("Layers that block sight (walls, doors). Leave as Everything if unsure.")]
        public LayerMask obstacleMask = ~0;

        /// <summary>Set by EnemyAI in Awake.</summary>
        public EnemyProfile Profile { get; set; }

        public Transform Player { get; private set; }
        public bool CanSeePlayer { get; private set; }
        public bool PlayerIsHidden => stealth != null && stealth.IsHidden;
        public float Suspicion01 { get; private set; }
        public Vector3 LastSeenPosition { get; private set; }

        PlayerStealth stealth;
        float sightTimer;
        float lastSeenDistance;
        bool hasNoise;
        Vector3 noisePosition;

        void Start()
        {
            // Stagger raycasts so several enemies don't all cast on the same frame.
            sightTimer = Random.Range(0f, 0.1f);

            // One-time lookup at startup only (never in Update).
            if (Player == null && PlayerStealth.Current == null)
            {
                GameObject go = GameObject.FindGameObjectWithTag("Player");
                if (go != null) SetPlayer(go.transform);
            }
        }

        /// <summary>Assign the player explicitly (e.g. from a spawner after character selection).</summary>
        public void SetPlayer(Transform player)
        {
            Player = player;
            stealth = null;
            if (player == null) return;
            stealth = player.GetComponentInParent<PlayerStealth>();
            if (stealth == null) stealth = player.GetComponentInChildren<PlayerStealth>();
        }

        /// <summary>Called by EnemyAI once per frame.</summary>
        public void Tick(float dt)
        {
            // Bind to the registered player without any Find calls (handles runtime spawning).
            if (Player == null && PlayerStealth.Current != null) SetPlayer(PlayerStealth.Current.transform);

            if (Player == null)
            {
                CanSeePlayer = false;
                return;
            }

            // Raycast on an interval; suspicion still integrates smoothly every frame.
            sightTimer -= dt;
            if (sightTimer <= 0f)
            {
                sightTimer = Profile.sightCheckInterval;
                CanSeePlayer = CheckVisible(out lastSeenDistance);
                if (CanSeePlayer) LastSeenPosition = Player.position;
            }

            if (CanSeePlayer)
            {
                float range = Mathf.Max(EffectiveViewDistance(), 0.01f);
                float closeness = 1f - Mathf.Clamp01(lastSeenDistance / range);   // 0 at edge, 1 touching
                Suspicion01 += Profile.suspicionRiseRate * (1f + closeness * 2f) * dt;
            }
            else
            {
                Suspicion01 -= Profile.suspicionDecayRate * dt;
            }
            Suspicion01 = Mathf.Clamp01(Suspicion01);
        }

        /// <summary>Instantly max out suspicion (e.g. when a chase starts from a scripted event).</summary>
        public void ForceFullSuspicion() => Suspicion01 = 1f;

        public void ResetSuspicion() => Suspicion01 = 0f;

        /// <summary>
        /// Let other systems make the enemy hear something: a dropped object,
        /// a slammed door, the player sprinting nearby. Only noises inside
        /// <paramref name="radius"/> of the enemy are heard.
        /// </summary>
        public void HearNoise(Vector3 position, float radius)
        {
            if ((position - transform.position).sqrMagnitude > radius * radius) return;
            hasNoise = true;
            noisePosition = position;
        }

        /// <summary>Returns true once per heard noise.</summary>
        public bool ConsumeNoise(out Vector3 position)
        {
            position = noisePosition;
            if (!hasNoise) return false;
            hasNoise = false;
            return true;
        }

        float EffectiveViewDistance()
        {
            return Profile.viewDistance * (stealth != null && stealth.IsCrouching ? Profile.crouchViewMultiplier : 1f);
        }

        Vector3 EyePosition => eyes != null ? eyes.position : transform.position + Vector3.up * 1.6f;

        bool CheckVisible(out float distance)
        {
            distance = float.MaxValue;
            if (PlayerIsHidden) return false;

            Vector3 eye = EyePosition;
            Vector3 target = Player.position + Vector3.up * Profile.playerTargetHeight;
            Vector3 toTarget = target - eye;
            distance = toTarget.magnitude;

            if (distance > EffectiveViewDistance()) return false;

            if (distance > Profile.closeSenseRadius &&
                Vector3.Angle(transform.forward, toTarget) > Profile.viewAngle * 0.5f)
                return false;

            // Line of sight: the first thing the ray hits must be the player.
            if (Physics.Raycast(eye, toTarget / distance, out RaycastHit hit, distance + 0.5f,
                                obstacleMask, QueryTriggerInteraction.Ignore))
            {
                return hit.transform == Player || hit.transform.IsChildOf(Player);
            }
            // Nothing hit at all (player has no collider on these layers): treat as visible.
            return true;
        }

        void OnDrawGizmosSelected()
        {
            EnemyProfile p = Profile;
            if (p == null)
            {
                EnemyAI ai = GetComponent<EnemyAI>();   // editor-only gizmo, not gameplay code
                if (ai != null) p = ai.profile;
            }
            if (p == null) return;

            Vector3 eye = EyePosition;
            Gizmos.color = CanSeePlayer ? Color.red : new Color(1f, 0.85f, 0.2f);
            float half = p.viewAngle * 0.5f;
            Vector3 left = Quaternion.Euler(0f, -half, 0f) * transform.forward * p.viewDistance;
            Vector3 right = Quaternion.Euler(0f, half, 0f) * transform.forward * p.viewDistance;
            Gizmos.DrawLine(eye, eye + left);
            Gizmos.DrawLine(eye, eye + right);
            Gizmos.DrawLine(eye + left, eye + right);

            Gizmos.color = new Color(1f, 0.5f, 0f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, p.closeSenseRadius);

            if (Application.isPlaying && Suspicion01 > 0f)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawWireSphere(LastSeenPosition, 0.3f);
            }
        }
    }
}
