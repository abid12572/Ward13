using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ward13.Sound;
using Ward13.AI;

namespace Ward13.Level2
{
    /// <summary>
    /// What a chasing enemy does when he reaches the player: he swings (the player can still step away),
    /// then needs a moment to recover. That moment is the player's chance to run or hide.
    /// </summary>
    [RequireComponent(typeof(EnemyAI))]
    public class EnemyAttack : MonoBehaviour
    {
        public float attackDistance = 1.3f;
        public float hitDistance = 1.9f;       // the swing misses when the player is further away by then
        public float swingTime = 0.6f;         // from the start of the swing to the hit
        public float recoverTime = 3f;         // standing still after the swing

        public bool Busy { get; private set; }

        static readonly List<EnemyAttack> all = new List<EnemyAttack>();
        EnemyAI ai;

        void Awake() => ai = GetComponent<EnemyAI>();
        void OnEnable() => all.Add(this);
        void OnDisable() { all.Remove(this); Busy = false; }

        /// <summary>True when an enemy who just attacked is still standing right next to this place.</summary>
        public static bool AnyBusyNear(Vector3 place, float metres)
        {
            foreach (EnemyAttack attack in all)
                if (attack.Busy && Vector3.Distance(attack.transform.position, place) < metres) return true;
            return false;
        }

        void Update()
        {
            if (!Busy && ai.IsChasing && ai.Perception.CanSeePlayer && Distance() < attackDistance) StartCoroutine(Swing());
        }

        float Distance()
        {
            if (PlayerStealth.Current == null || PlayerStealth.Current.IsHidden) return float.MaxValue;
            Vector3 d = PlayerStealth.Current.transform.position - transform.position; d.y = 0f;
            return d.magnitude;
        }

        IEnumerator Swing()
        {
            Busy = true;
            ai.Stop();
            ai.enabled = false;                        // the brain pauses while he attacks and recovers
            Sfx.At("hale_swing", transform.position + Vector3.up * 1.4f, 1f, 15f, 0.3f);
            ai.animator.CrossFadeInFixedTime("Catch", 0.12f, 0, 0.75f);

            for (float t = 0f; t < swingTime; t += Time.deltaTime)
            {
                ai.FaceTowards(PlayerStealth.Current.transform.position, Time.deltaTime, 400f);
                yield return null;
            }
            if (Distance() < hitDistance)
            {
                PlayerHealth.Instance.Hit(ai);
                if (PlayerHealth.Instance.Hits >= PlayerHealth.Instance.maxHits) yield break;      // CheckpointRespawn takes over
                AdamGuide.SpeakOnce(PlayerHealth.Instance.Hits == 1 ? "Waar ke baad woh ruk jata hai. BHAAGO!" : "Ek aur laga to sab khatam! BHAAGO!");
            }

            yield return new WaitForSeconds(recoverTime * 0.4f);
            ai.animator.SetFloat("Speed", 0f);
            ai.animator.CrossFadeInFixedTime("Locomotion", 0.4f);
            yield return new WaitForSeconds(recoverTime * 0.6f);
            Continue();
        }

        /// <summary>Back to normal: he goes on chasing, or searches when he lost the player.</summary>
        public void Continue()
        {
            StopAllCoroutines();
            ai.animator.Play("Locomotion");
            ai.enabled = true;
            Busy = false;
        }
    }
}
