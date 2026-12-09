using UnityEngine;

namespace Ward13.AI
{
    /// <summary>
    /// "Did I see something?" Slowly walks toward the glimpse/noise.
    /// Suspicion filling up -> Chase. Nothing found for alertDuration -> Return.
    /// Enter via ai.InvestigateState(point).
    /// </summary>
    public class AlertState : EnemyState
    {
        Vector3 point;
        float timer;
        float repathTimer;

        public AlertState(EnemyAI ai) : base(ai) { }

        public void SetPoint(Vector3 newPoint) => point = newPoint;

        public override void Enter()
        {
            timer = 0f;
            repathTimer = 0f;
            ai.MoveTo(point, Profile.alertSpeed);
        }

        public override EnemyState Tick(float dt)
        {
            EnemyPerception p = ai.Perception;

            if (p.Suspicion01 >= 1f) return ai.Chase;

            repathTimer -= dt;
            if (p.CanSeePlayer)
            {
                timer = 0f;
                point = p.LastSeenPosition;
                if (repathTimer <= 0f)
                {
                    repathTimer = 0.5f;
                    ai.MoveTo(point, Profile.alertSpeed);
                }
            }
            else
            {
                timer += dt;
            }

            if (p.ConsumeNoise(out Vector3 noise))
            {
                timer = 0f;
                point = noise;
                ai.MoveTo(point, Profile.alertSpeed);
            }

            // Standing at the spot: keep looking toward where the player was.
            if (ai.HasArrived() && p.Player != null)
                ai.FaceTowards(p.CanSeePlayer ? p.Player.position : point, dt, 120f);

            if (timer >= Profile.alertDuration) return ai.Return;
            return null;
        }
    }
}
