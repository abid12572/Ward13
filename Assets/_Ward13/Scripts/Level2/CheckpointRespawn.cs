using System.Collections;
using UnityEngine;
using Ward13.AI;
using Ward13.Horror;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// Remembers the last checkpoint the player walked past (the child objects of this one).
    /// When he dies: the view falls to the floor, black screen, then he is put back at the checkpoint
    /// with full health and the enemy far away. Puzzle progress is kept.
    /// </summary>
    public class CheckpointRespawn : MonoBehaviour
    {
        public float touchDistance = 1.5f;     // along the corridor
        public string deathText = "He got you.";

        public Transform Current { get; private set; }
        bool dying;

        void OnEnable() => PlayerHealth.Died += Die;
        void OnDisable() => PlayerHealth.Died -= Die;

        void Update()
        {
            if (!Current) Current = transform.GetChild(0);
            if (dying || PlayerStealth.Current == null) return;
            float z = PlayerStealth.Current.transform.position.z;
            foreach (Transform point in transform)
                if (Mathf.Abs(point.position.z - z) < touchDistance) Current = point;
        }

        void Die(EnemyAI enemy)
        {
            if (!dying) StartCoroutine(Death(enemy));
        }

        IEnumerator Death(EnemyAI enemy)
        {
            dying = true;
            PlayerFreeze.Set(true);

            // the view falls to the floor, looking up at the enemy
            Transform cam = Camera.main.transform;
            Vector3 fromPosition = cam.position, floor = PlayerStealth.Current.transform.position + Vector3.down * 0.65f;
            Quaternion fromRotation = cam.rotation;
            foreach (Renderer r in PlayerStealth.Current.GetComponentsInChildren<Renderer>()) r.forceRenderingOff = true;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.9f)
            {
                Quaternion up = Quaternion.LookRotation(enemy.transform.position + Vector3.up * 1.4f - floor) * Quaternion.Euler(0f, 0f, 35f);
                float k = t * t;
                cam.SetPositionAndRotation(Vector3.Lerp(fromPosition, floor, k), Quaternion.Slerp(fromRotation, up, k));
                yield return null;
            }
            yield return new WaitForSeconds(0.9f);

            ScreenFader fader = ScreenFader.Instance;
            fader.SetColor(Color.black);
            yield return fader.FadeTo(1f, 0.8f);
            TitleCard card = TitleCard.Show(deathText, 0f, 60f);
            yield return card.FadeText(1f, 0.5f);
            Respawn(enemy);
            yield return new WaitForSecondsRealtime(1.2f);
            yield return card.FadeText(0f, 0.4f);
            card.Close();
            PlayerFreeze.Set(false);
            dying = false;
            yield return fader.FadeTo(0f, 1f);
        }

        void Respawn(EnemyAI enemy)
        {
            Transform player = PlayerStealth.Current.transform;
            foreach (Renderer r in player.GetComponentsInChildren<Renderer>()) r.forceRenderingOff = false;
            var body = player.GetComponent<CharacterController>();
            body.enabled = false;              // a CharacterController ignores teleports while it is on
            player.SetPositionAndRotation(new Vector3(Current.position.x, player.position.y, Current.position.z), Current.rotation);
            body.enabled = true;
            PlayerHealth.Instance.HealFully();

            // Enemy goes to the patrol point furthest from the checkpoint.
            PatrolRoute route = enemy.patrolRoute;
            Vector3 far = route.GetPoint(0);
            for (int i = 1; i < route.Count; i++)
                if (Vector3.Distance(route.GetPoint(i), Current.position) > Vector3.Distance(far, Current.position)) far = route.GetPoint(i);
            enemy.Agent.Warp(far);
            enemy.Perception.ConsumeNoise(out _);
            enemy.GetComponent<EnemyAttack>().Continue();
            enemy.ChangeState(enemy.Return);
        }
    }
}
