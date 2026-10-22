namespace Ward13.AI
{
    /// <summary>
    /// Full pursuit. Repaths on a timer (not every frame) toward the player while
    /// visible, or toward the last known position after losing sight.
    /// Catch -> Return (the checkpoint system reloads via onPlayerCaught).
    /// Lost for loseSightGrace and reached last known position -> Search.
    /// </summary>
    public class ChaseState : EnemyState
    {
        float repathTimer;
        float lostTimer;

        public ChaseState(EnemyAI ai) : base(ai) { }

        public override void Enter()
        {
            repathTimer = 0f;
            lostTimer = 0f;
            ai.Perception.ForceFullSuspicion();
            ai.LastKnownPlayerPosition = ai.Perception.LastSeenPosition;
            ai.MoveTo(ai.LastKnownPlayerPosition, Profile.chaseSpeed);
            ai.onChaseStarted?.Invoke();
        }

        public override EnemyState Tick(float dt)
        {
            EnemyPerception p = ai.Perception;

            if (p.CanSeePlayer)
            {
                lostTimer = 0f;
                ai.LastKnownPlayerPosition = p.Player.position;
                p.ForceFullSuspicion();
            }
            else
            {
                lostTimer += dt;
            }

            if (ai.TryCatchPlayer()) return ai.Return;

            repathTimer -= dt;
            if (repathTimer <= 0f)
            {
                repathTimer = Profile.chaseRepathInterval;
                ai.MoveTo(ai.LastKnownPlayerPosition, Profile.chaseSpeed);
            }

            if (lostTimer >= Profile.loseSightGrace)
            {
                bool reachedLastKnown = ai.HasArrived();
                bool givingUp = lostTimer >= Profile.loseSightGrace + 4f;   // safety net
                if (reachedLastKnown || ai.IsStuck || givingUp) return ai.Search;
            }
            return null;
        }
    }
}
