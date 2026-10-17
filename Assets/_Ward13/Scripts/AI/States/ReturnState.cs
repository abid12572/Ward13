using UnityEngine;

namespace Ward13.AI
{
    /// <summary>Give up and walk back to the nearest patrol point (or home), then Patrol.</summary>
    public class ReturnState : EnemyState
    {
        public ReturnState(EnemyAI ai) : base(ai) { }

        public override void Enter()
        {
            ai.Perception.ResetSuspicion();

            Vector3 target = ai.HomePosition;
            if (ai.HasPatrolRoute)
            {
                ai.PatrolIndex = ai.patrolRoute.NearestIndex(ai.transform.position);
                target = ai.patrolRoute.GetPoint(ai.PatrolIndex);
            }
            ai.MoveTo(target, Profile.patrolSpeed);
        }

        public override EnemyState Tick(float dt)
        {
            EnemyPerception p = ai.Perception;

            if (p.Suspicion01 >= 1f) return ai.Chase;
            if (p.CanSeePlayer && p.Suspicion01 >= Profile.alertThreshold) return ai.InvestigateState(p.LastSeenPosition);
            if (p.ConsumeNoise(out Vector3 noise)) return ai.InvestigateState(noise);

            if (ai.HasArrived() || ai.IsStuck) return ai.Patrol;
            return null;
        }
    }
}
