using System.Collections;
using UnityEngine;
using Ward13.Sound;
using UnityEngine.AI;
using Ward13.AI;
using Ward13.Horror;

namespace Ward13.Level2
{
    /// <summary>
    /// The Burned Nurse. She pushes an empty wheelchair up and down the burned section, still doing her night round.
    /// She does not attack, but when she sees the player she screams, and Dr. Hale comes to that place.
    /// Pass behind her back or through the side rooms.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class NurseAlarm : MonoBehaviour
    {
        public Transform[] round;
        public Animator animator;
        public float seeDistance = 7f;
        public float seeAngle = 110f;
        public float screamSeconds = 2.5f;
        public float screamRadius = 80f;       // metres, how far Dr. Hale hears it
        public float quietAfterScream = 20f;
        public float introDistance = 13f;

        NavMeshAgent agent;
        int next, step = 1;
        float quiet;
        bool introduced, screaming;

        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.SetDestination(round[0].position);
        }

        void Update()
        {
            if (screaming) return;
            if (!agent.pathPending && agent.remainingDistance < 0.4f)
            {
                if (next + step < 0 || next + step >= round.Length) step = -step;
                next += step;
                agent.SetDestination(round[next].position);
            }

            quiet -= Time.deltaTime;
            agent.isStopped = PlayerInTheWay();
            PlayerStealth player = PlayerStealth.Current;
            if (player == null || player.IsHidden || WardProgress.Instance.Escaped) return;
            Vector3 to = player.transform.position - transform.position; to.y = 0f;
            if (!introduced && to.magnitude < introDistance)
            {
                introduced = true;
                AdamGuide.Speak("Sister Zubaida… us raat bhi duty pe thi. Us ki nazar se bacho, warna cheekhegi aur Hale aa jaye ga.", 6f);
            }
            if (quiet <= 0f && Sees(player.transform, to)) StartCoroutine(Scream(player.transform.position));
        }

        /// <summary>She waits instead of pushing the wheelchair through the player.</summary>
        bool PlayerInTheWay()
        {
            if (PlayerStealth.Current == null || PlayerStealth.Current.IsHidden) return false;
            Vector3 to = PlayerStealth.Current.transform.position - transform.position; to.y = 0f;
            return to.magnitude < 1.9f && Vector3.Angle(transform.forward, to) < 50f;
        }

        bool Sees(Transform player, Vector3 to)
        {
            if (to.magnitude > seeDistance || Vector3.Angle(transform.forward, to) > seeAngle * 0.5f) return false;
            Vector3 eyes = transform.position + Vector3.up * 1.4f, target = player.position + Vector3.up * 0.4f;
            return !Physics.Linecast(eyes, target, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore) || hit.transform.IsChildOf(player);
        }

        IEnumerator Scream(Vector3 playerPosition)
        {
            screaming = true;
            agent.isStopped = true;
            animator.speed = 0f;
            Sfx.At("nurse_scream", transform.position + Vector3.up * 1.5f, 1f, 60f);
            CameraShake.AddTrauma(0.8f);
            WardProgress.MakeNoise(playerPosition, screamRadius);
            AdamGuide.SpeakOnce("Us ne tumhein dekh liya! Hale aa raha hai, chhup jao!");
            StartCoroutine(LampFlicker.Blackout(transform.position, 10f, 0.4f, null));

            Transform body = animator.transform;
            Vector3 rest = body.localPosition;
            for (float t = 0f; t < screamSeconds; t += Time.deltaTime)
            {
                Vector3 look = playerPosition - transform.position; look.y = 0f;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(look), 160f * Time.deltaTime);
                body.localPosition = rest + Random.insideUnitSphere * 0.02f;      // she shakes
                yield return null;
            }
            body.localPosition = rest;
            animator.speed = 1f;
            agent.isStopped = false;
            quiet = quietAfterScream;
            screaming = false;
        }
    }
}
