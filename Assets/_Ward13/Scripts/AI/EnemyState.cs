namespace Ward13.AI
{
    /// <summary>
    /// One behaviour of an enemy (Patrol, Chase, ...).
    /// Each state owns its own transitions: Tick() returns the next state,
    /// or null to stay in this one. States are created once per enemy and reused,
    /// so changing state allocates no memory. Reset per-visit data in Enter().
    /// </summary>
    public abstract class EnemyState
    {
        protected readonly EnemyAI ai;

        /// <summary>Readable name used for events, debug labels and audio hooks (cached, no per-frame strings).</summary>
        public string Name { get; }

        protected EnemyState(EnemyAI ai)
        {
            this.ai = ai;
            Name = GetType().Name.Replace("State", "");
        }

        protected EnemyProfile Profile => ai.Profile;

        public virtual void Enter() { }

        /// <summary>Called once per frame. Return a new state to transition, or null to stay.</summary>
        public abstract EnemyState Tick(float dt);

        public virtual void Exit() { }
    }
}
