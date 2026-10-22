using UnityEngine;

namespace Ward13.AI
{
    /// <summary>
    /// Lost the player: check the last known spot, then random nearby points,
    /// pausing to look around at each. Re-spotting the player goes straight back
    /// to Chase. After searchDuration -> Return.
    /// </summary>
    public class SearchState : EnemyState
    {
        float timer;
        float pauseTimer;
        bool pausing;

        public SearchState(EnemyAI ai) : base(ai) { }

        public override void Enter()
        {
            timer = 0f;
            pauseTimer = 0f;
            pausing = false;
            ai.onPlayerLost?.Invoke();
            ai.MoveTo(ai.LastKnownPlayerPosition, Profile.searchSpeed);   // first: the exact last known spot
        }

        public override EnemyState Tick(float dt)
        {
            EnemyPerception p = ai.Perception;
            timer += dt;

            // Already hunting, so he reacts faster than when patrolling.
            if (p.CanSeePlayer && p.Suspicion01 >= Profile.alertThreshold) return ai.Chase;

            if (p.ConsumeNoise(out Vector3 noise))
            {
                ai.LastKnownPlayerPosition = noise;
                pausing = false;
                ai.MoveTo(noise, Profile.searchSpeed);
            }

            if (timer >= Profile.searchDuration) return ai.Return;

            if (pausing)
            {
                pauseTimer -= dt;
                ai.transform.Rotate(0f, 70f * dt, 0f);   // look around
                if (pauseTimer <= 0f) GoToNextSearchPoint();
                return null;
            }

            if (ai.HasArrived() || ai.IsStuck)
            {
                pausing = true;
                pauseTimer = Profile.searchPointPause;
                ai.Stop();
            }
            return null;
        }

        void GoToNextSearchPoint()
        {
            pausing = false;
            if (ai.RandomPointNear(ai.LastKnownPlayerPosition, Profile.searchRadius, out Vector3 point))
                ai.MoveTo(point, Profile.searchSpeed);
        }
    }
}
