using UnityEngine;

namespace Ward13.AI
{
    /// <summary>Walk the patrol route, pausing at each point. Glimpses and noises send him to Alert.</summary>
    public class PatrolState : EnemyState
    {
        bool waiting;
        float waitTimer;

        public PatrolState(EnemyAI ai) : base(ai) { }

        public override void Enter()
        {
            GoToCurrentPoint();
        }

        public override EnemyState Tick(float dt)
        {
            EnemyPerception p = ai.Perception;

            if (p.Suspicion01 >= 1f) return ai.Chase;
            if (p.CanSeePlayer && p.Suspicion01 >= Profile.alertThreshold) return ai.InvestigateState(p.LastSeenPosition);
            if (p.ConsumeNoise(out Vector3 noise)) return ai.InvestigateState(noise);

            if (!ai.HasPatrolRoute) return null;   // no route: stand guard at home

            if (waiting)
            {
                waitTimer -= dt;
                if (waitTimer <= 0f)
                {
                    ai.PatrolIndex = ai.patrolRoute.NextIndex(ai.PatrolIndex);
                    GoToCurrentPoint();
                }
                return null;
            }

            if (ai.HasArrived() || ai.IsStuck)
            {
                waiting = true;
                waitTimer = ai.patrolRoute.waitAtPoint;
                ai.Stop();
            }
            return null;
        }

        void GoToCurrentPoint()
        {
            waiting = false;
            waitTimer = 0f;
            Vector3 target = ai.HasPatrolRoute ? ai.patrolRoute.GetPoint(ai.PatrolIndex) : ai.HomePosition;
            ai.MoveTo(target, Profile.patrolSpeed);
        }
    }
}
