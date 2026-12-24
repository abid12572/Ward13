using System.Collections;
using UnityEngine;
using Ward13.Sound;
using UnityEngine.AI;
using Ward13.AI;
using Ward13.Horror;

namespace Ward13.Level2
{
    /// <summary>
    /// The Crawling Patient guards the way to the generator. It waits in the dark, crawls after the player when he
    /// comes close and grabs him once (one hit, never the last one). Faster than walking, slower than running.
    /// A locker or some distance shakes it off; after a while it is back.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class CrawlerHunt : MonoBehaviour
    {
        public float wakeDistance = 9f;
        public float giveUpDistance = 16f;
        public float grabDistance = 1.05f;
        public float huntSeconds = 25f;
        public float restSeconds = 40f;

        NavMeshAgent agent;
        Vector3 home;
        float rest;
        bool hunting;

        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            home = transform.position;
            Show(false);
        }

        void Update()
        {
            rest -= Time.deltaTime;
            if (hunting || rest > 0f || WardProgress.Instance.GeneratorOn || HaleIsChasing()) return;
            if (Distance() < wakeDistance) StartCoroutine(Hunt());
        }

        static bool HaleIsChasing()
        {
            foreach (EnemyAI enemy in EnemyAI.Active) if (enemy.IsChasing) return true;
            return false;
        }

        float Distance()
        {
            PlayerStealth player = PlayerStealth.Current;
            if (player == null || player.IsHidden) return float.MaxValue;
            Vector3 d = player.transform.position - transform.position; d.y = 0f;
            return d.magnitude;
        }

        IEnumerator Hunt()
        {
            hunting = true;
            Sfx.At("crawler_growl", transform.position, 1f, 25f, 0.3f);
            yield return LampFlicker.Blackout(transform.position, 14f, 0.35f, () => Show(true));
            AdamGuide.SpeakOnce("Neeche dekho! Bilal… Hale ne us ki taangein tor di thin. Paas mat aane dena!", 5f);

            for (float t = 0f; t < huntSeconds && !WardProgress.Instance.Escaped && Distance() < giveUpDistance; t += Time.deltaTime)
            {
                agent.SetDestination(PlayerStealth.Current.transform.position);
                if (Distance() < grabDistance) { Grab(); break; }
                yield return null;
            }

            agent.ResetPath();
            yield return LampFlicker.Blackout(transform.position, 14f, 0.35f, () => Show(false));
            agent.Warp(home);
            rest = restSeconds;
            hunting = false;
        }

        static void Grab()
        {
            PlayerHealth health = PlayerHealth.Instance;
            if (health.Hits < health.maxHits - 1) health.Hit(null);
            else CameraShake.AddTrauma(1f);
        }

        void Show(bool on)
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = on;
            foreach (var l in GetComponentsInChildren<Light>(true)) l.enabled = on;
            foreach (var c in GetComponentsInChildren<Collider>(true)) c.enabled = on;      // nobody bumps into it while it is invisible
        }
    }
}
