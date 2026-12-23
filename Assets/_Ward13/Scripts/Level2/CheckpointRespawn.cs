using System.Collections;
using UnityEngine;
using Ward13.AI;
using Ward13.Horror;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// Every finished objective is a checkpoint: the place where the player stood at that moment is remembered.
    /// When he dies: the view falls to the floor, black screen, then he is put back there
    /// with full health and the enemy far away. Puzzle progress is kept.
    /// </summary>
    public class CheckpointRespawn : MonoBehaviour
    {
        [TextArea] public string deathText = "Dr. Hale ne tumhein pakar liya.\n<size=45%><color=#999999>Aakhri checkpoint se dobara…</color></size>";

        Vector3 place;                         // the checkpoint
        Quaternion facing;
        bool saved, dying;

        void OnEnable() { PlayerHealth.Died += Die; WardProgress.StepDone += Save; }
        void OnDisable() { PlayerHealth.Died -= Die; WardProgress.StepDone -= Save; }

        void Update()
        {
            if (!saved && PlayerStealth.Current != null) Save();      // the start of the ward
        }

        void Save()
        {
            Transform player = PlayerStealth.Current.transform;
            place = player.position; facing = player.rotation;
            saved = true;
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
            player.SetPositionAndRotation(place, facing);
            body.enabled = true;
            PlayerHealth.Instance.HealFully();

            // Enemy goes to the patrol point furthest from the checkpoint.
            PatrolRoute route = enemy.patrolRoute;
            Vector3 far = route.GetPoint(0);
            for (int i = 1; i < route.Count; i++)
                if (Vector3.Distance(route.GetPoint(i), place) > Vector3.Distance(far, place)) far = route.GetPoint(i);
            enemy.Agent.Warp(far);
            enemy.Perception.ConsumeNoise(out _);
            enemy.GetComponent<EnemyAttack>().Continue();
            enemy.ChangeState(enemy.Return);
        }
    }
}
