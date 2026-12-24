using UnityEngine;

namespace Ward13.AI
{
    /// <summary>
    /// Give up and walk back to the nearest patrol point (or home), then Patrol.
    /// If the player is hiding, he goes to a point further away, so that the player can come out again.
    /// </summary>
    public class ReturnState : EnemyState
    {
        public ReturnState(EnemyAI ai) : base(ai) { }

        public override void Enter()
        {
            ai.Perception.ResetSuspicion();

            Vector3 target = ai.HomePosition;
            if (ai.HasPatrolRoute)
            {
                ai.PatrolIndex = ai.Perception.PlayerIsHidden ? IndexAwayFrom(ai.Perception.Player.position) : ai.patrolRoute.NearestIndex(ai.transform.position);
                target = ai.patrolRoute.GetPoint(ai.PatrolIndex);
            }
            ai.MoveTo(target, Profile.patrolSpeed);
        }

        /// <summary>The nearest patrol point that is at least 10 metres away from this place.</summary>
        int IndexAwayFrom(Vector3 place)
        {
            int best = ai.patrolRoute.NearestIndex(ai.transform.position);
            float shortest = float.MaxValue;
            for (int i = 0; i < ai.patrolRoute.Count; i++)
            {
                Vector3 point = ai.patrolRoute.GetPoint(i);
                float walk = Vector3.Distance(point, ai.transform.position);
                if (Vector3.Distance(point, place) >= 10f && walk < shortest) { shortest = walk; best = i; }
            }
            return best;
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
