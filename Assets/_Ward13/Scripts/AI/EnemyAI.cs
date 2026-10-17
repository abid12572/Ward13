using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.Profiling;

namespace Ward13.AI
{
    /// <summary>
    /// Reusable enemy brain: a finite state machine
    /// (Patrol -> Alert -> Chase -> Search -> Return -> Patrol)
    /// that decides WHAT to do, while Unity's NavMeshAgent handles HOW to get there.
    /// All tuning lives in an EnemyProfile asset, so Dr. Hale, the Burned Nurse and the
    /// Crawling Patient share this code and differ only by their profile.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(EnemyPerception))]
    public class EnemyAI : MonoBehaviour
    {
        [Header("Data")]
        [Tooltip("Tuning asset (Create > Ward 13 > Enemy Profile). Defaults are used if empty.")]
        public EnemyProfile profile;

        [Header("Scene references")]
        [Tooltip("Patrol route to walk. If empty, the enemy guards its start position.")]
        public PatrolRoute patrolRoute;
        [Tooltip("Animator on the character model. Found automatically in children if empty.")]
        public Animator animator;
        [Tooltip("Animator float parameter set to the current movement speed in m/s (same as the player's).")]
        public string speedParameter = "Speed";

        [Header("Events (hook audio, music, voice lines, checkpoint reload here)")]
        public UnityEvent<string> onStateChanged;
        public UnityEvent onChaseStarted;
        public UnityEvent onPlayerLost;
        public UnityEvent onPlayerCaught;

        [Header("Debug")]
        public bool showStateLabel = true;

        // ---------- Global registry & events (code-side "event bus" for feedback systems) ----------

        /// <summary>All active enemies. Feedback systems read this instead of using Find calls.</summary>
        public static readonly List<EnemyAI> Active = new List<EnemyAI>();
        /// <summary>Raised when any enemy starts chasing.</summary>
        public static event Action<EnemyAI> AnyChaseStarted;
        /// <summary>Raised when any enemy catches the player.</summary>
        public static event Action<EnemyAI> AnyPlayerCaught;

        public bool IsChasing => CurrentState == Chase;
        public bool IsInvestigating => CurrentState == Alert || CurrentState == Search;

        public EnemyProfile Profile { get; private set; }
        public NavMeshAgent Agent { get; private set; }
        public EnemyPerception Perception { get; private set; }
        public EnemyState CurrentState { get; private set; }
        public Vector3 HomePosition { get; private set; }
        public Vector3 LastKnownPlayerPosition { get; set; }
        public int PatrolIndex { get; set; }
        public bool HasPatrolRoute => patrolRoute != null && patrolRoute.Count > 0;
        public bool IsStuck => stuckTime >= Profile.stuckTimeout;

        // States are created once and reused: changing state allocates nothing.
        public PatrolState Patrol { get; private set; }
        public AlertState Alert { get; private set; }
        public ChaseState Chase { get; private set; }
        public SearchState Search { get; private set; }
        public ReturnState Return { get; private set; }

        float stuckTime;
        float lastCatchTime = -999f;
        int speedHash;
        bool animatorHasSpeed;

        void Awake()
        {
            // Cache every component reference once (never GetComponent in Update).
            Agent = GetComponent<NavMeshAgent>();
            Perception = GetComponent<EnemyPerception>();
            HomePosition = transform.position;

            if (profile == null)
            {
                Debug.LogWarning($"{name}: no EnemyProfile assigned, using default values.", this);
                profile = ScriptableObject.CreateInstance<EnemyProfile>();
            }
            Profile = profile;
            Perception.Profile = profile;

            if (animator == null) animator = GetComponentInChildren<Animator>();
            speedHash = Animator.StringToHash(speedParameter);
            if (animator != null)
            {
                foreach (AnimatorControllerParameter p in animator.parameters)
                    if (p.nameHash == speedHash && p.type == AnimatorControllerParameterType.Float)
                        animatorHasSpeed = true;
            }

            Patrol = new PatrolState(this);
            Alert = new AlertState(this);
            Chase = new ChaseState(this);
            Search = new SearchState(this);
            Return = new ReturnState(this);
        }

        void OnEnable() => Active.Add(this);

        void OnDisable() => Active.Remove(this);

        void Start()
        {
            if (HasPatrolRoute) PatrolIndex = patrolRoute.NearestIndex(transform.position);
            ChangeState(Patrol);
        }

        void Update()
        {
            Profiler.BeginSample("Ward13.EnemyAI");
            float dt = Time.deltaTime;

            Perception.Tick(dt);
            UpdateStuckTimer(dt);

            EnemyState next = CurrentState.Tick(dt);
            if (next != null) ChangeState(next);

            if (animatorHasSpeed) animator.SetFloat(speedHash, Agent.velocity.magnitude, 0.1f, dt);
            Profiler.EndSample();
        }

        public void ChangeState(EnemyState next)
        {
            CurrentState?.Exit();
            CurrentState = next;
            stuckTime = 0f;
            CurrentState.Enter();
            onStateChanged?.Invoke(CurrentState.Name);
            if (next == Chase) AnyChaseStarted?.Invoke(this);
        }

        /// <summary>Send the enemy to investigate a point (glimpse, noise, scripted event).</summary>
        public EnemyState InvestigateState(Vector3 point)
        {
            Alert.SetPoint(point);
            return Alert;
        }

        // ---------- Movement helpers used by the states ----------

        /// <summary>Walk to a point (snapped onto the NavMesh). Returns false if no reachable point nearby.</summary>
        public bool MoveTo(Vector3 target, float speed)
        {
            if (!Agent.isOnNavMesh) return false;   // no baked NavMesh under the enemy
            Agent.isStopped = false;
            Agent.speed = speed;
            if (NavMesh.SamplePosition(target, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                stuckTime = 0f;
                return Agent.SetDestination(hit.position);
            }
            return false;
        }

        public void Stop()
        {
            if (!Agent.isOnNavMesh) return;
            Agent.isStopped = true;
            Agent.ResetPath();
        }

        public bool HasArrived(float tolerance = 0.3f)
        {
            if (!Agent.isOnNavMesh) return true;
            if (Agent.pathPending) return false;
            if (!Agent.hasPath) return true;
            return Agent.remainingDistance <= Agent.stoppingDistance + tolerance;
        }

        /// <summary>Turn smoothly toward a point (used while standing still and investigating).</summary>
        public void FaceTowards(Vector3 point, float dt, float degreesPerSecond = 180f)
        {
            Vector3 dir = point - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) return;
            Quaternion target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, degreesPerSecond * dt);
        }

        /// <summary>Random reachable point within radius of center (for searching).</summary>
        public bool RandomPointNear(Vector3 center, float radius, out Vector3 result)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 random = center + UnityEngine.Random.insideUnitSphere * radius;
                if (NavMesh.SamplePosition(random, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                {
                    result = hit.position;
                    return true;
                }
            }
            result = center;
            return false;
        }

        /// <summary>Catches the player if close enough and not hidden. Fires onPlayerCaught.</summary>
        public bool TryCatchPlayer()
        {
            Transform player = Perception.Player;
            if (player == null || Perception.PlayerIsHidden) return false;
            if (Time.time - lastCatchTime < Profile.catchCooldown) return false;

            Vector3 flat = player.position - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude > Profile.catchDistance * Profile.catchDistance) return false;

            lastCatchTime = Time.time;
            onPlayerCaught?.Invoke();
            AnyPlayerCaught?.Invoke(this);
            return true;
        }

        void UpdateStuckTimer(float dt)
        {
            if (!Agent.isOnNavMesh) { stuckTime = 0f; return; }
            bool shouldBeMoving = Agent.hasPath && !Agent.isStopped && !HasArrived();
            if (shouldBeMoving && Agent.velocity.sqrMagnitude < 0.01f) stuckTime += dt;
            else stuckTime = 0f;
        }

        void OnDrawGizmos()
        {
            if (!Application.isPlaying || Agent == null) return;

            // Current path (draw the path and state while tuning).
            if (Agent.hasPath)
            {
                Gizmos.color = Color.green;
                Vector3[] corners = Agent.path.corners;   // editor gizmo only
                for (int i = 0; i < corners.Length - 1; i++) Gizmos.DrawLine(corners[i], corners[i + 1]);
            }

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, Profile.catchDistance);

#if UNITY_EDITOR
            if (showStateLabel && CurrentState != null)
                UnityEditor.Handles.Label(transform.position + Vector3.up * 2.3f,
                    CurrentState.Name + "  suspicion " + Perception.Suspicion01.ToString("0.00"));
#endif
        }
    }
}
