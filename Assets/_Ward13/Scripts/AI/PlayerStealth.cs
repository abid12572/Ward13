using UnityEngine;

namespace Ward13.AI
{
    /// <summary>
    /// Put this on the player root (the object tagged "Player").
    /// The player controller / hiding spots set these flags; enemies only read them.
    /// It also registers the active player, so enemies never need Find calls,
    /// even when character selection spawns the player at runtime.
    /// </summary>
    public class PlayerStealth : MonoBehaviour
    {
        /// <summary>The currently active player, or null. Set automatically.</summary>
        public static PlayerStealth Current { get; private set; }

        [Tooltip("True while the player is inside a locker or other hiding spot. Enemies cannot see or catch a hidden player.")]
        public bool IsHidden;

        [Tooltip("True while crouching. Enemies see a crouching player from a shorter distance.")]
        public bool IsCrouching;

        void OnEnable() => Current = this;

        void OnDisable()
        {
            if (Current == this) Current = null;
        }
    }
}
