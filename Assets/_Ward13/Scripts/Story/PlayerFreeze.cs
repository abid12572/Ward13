using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// Stops and restarts the player's movement, camera and E-interaction (Abid's ThirdPersonMovement,
    /// ThirdPersonCamera and PlayerInteraction) while a dialogue, the night fade or the end card is on screen.
    /// Same idea as Abid's InspectionManager and ElevatorControl.
    /// </summary>
    public static class PlayerFreeze
    {
        public static bool Frozen { get; private set; }

        public static PlayerInteraction FindPlayer() => Object.FindFirstObjectByType<PlayerInteraction>();

        public static void Set(bool frozen)
        {
            Frozen = frozen;
            var player = FindPlayer();
            if (player == null) return;
            var move = player.GetComponent<ThirdPersonMovement>();
            if (move) move.enabled = !frozen;
            player.enabled = !frozen;
            var cam = Camera.main ? Camera.main.GetComponent<ThirdPersonCamera>() : null;
            if (cam) cam.enabled = !frozen;
        }

        /// <summary>Display name of the selected character ("Player 1/2/3").</summary>
        public static string PlayerName
        {
            get
            {
                switch (CharacterSelectionManager.SelectedCharacter)
                {
                    case "Haider": return "Player 1";
                    case "Areeba": return "Player 2";
                    case "Abid": return "Player 3";
                    default: return "Player";
                }
            }
        }
    }
}
