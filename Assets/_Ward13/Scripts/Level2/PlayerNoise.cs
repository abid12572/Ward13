using UnityEngine;
using Ward13.AI;
using Ward13.Characters;

namespace Ward13.Level2
{
    /// <summary>
    /// Connects the spawned player to the enemies: adds PlayerStealth (so they can see him),
    /// passes on crouching, and makes noise when he runs. Walking and crouching are silent.
    /// </summary>
    public class PlayerNoise : MonoBehaviour
    {
        public float runNoiseRadius = 11f;     // how far away running is heard (metres)
        public float noisySpeed = 2.4f;        // faster than this counts as running (m/s)
        public float noiseInterval = 0.5f;

        PlayableCharacterAnimator character;
        CharacterController body;
        PlayerStealth stealth;
        float timer;

        void Update()
        {
            if (!character)
            {
                character = FindFirstObjectByType<PlayableCharacterAnimator>();   // the player is spawned after the scene starts
                if (!character) return;
                body = character.GetComponent<CharacterController>();
                if (!character.TryGetComponent(out stealth)) stealth = character.gameObject.AddComponent<PlayerStealth>();
            }

            stealth.IsCrouching = character.Crouching;

            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = noiseInterval;

            Vector3 speed = body.velocity; speed.y = 0f;
            if (speed.magnitude < noisySpeed) return;
            foreach (EnemyAI enemy in EnemyAI.Active)
                enemy.Perception.HearNoise(character.transform.position, runNoiseRadius);
        }
    }
}
