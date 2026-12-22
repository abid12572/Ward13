using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ward13.AI;

namespace Ward13.Level2
{
    /// <summary>
    /// One-time scare: when the player comes close the lamps go out, the character appears,
    /// moves to the end point, the lamps go out again and it is gone. It cannot hurt the player.
    /// </summary>
    public class ScareWalk : MonoBehaviour
    {
        public Transform endPoint;
        public float triggerDistance = 12f;
        public float speed = 1f;
        public float vanishDistance = 2.5f;    // also vanishes when the player gets this close
        public float darkSeconds = 0.35f;
        public float lampRadius = 14f;

        public bool Started { get; private set; }

        void Start() => Show(false);

        void Update()
        {
            if (!Started && PlayerStealth.Current != null && PlayerDistance() < triggerDistance) StartCoroutine(Play());
        }

        float PlayerDistance()
        {
            Vector3 d = PlayerStealth.Current.transform.position - transform.position; d.y = 0f;
            return d.magnitude;
        }

        IEnumerator Play()
        {
            Started = true;
            Vector3 end = endPoint.position;
            yield return Blackout(true);
            while (Vector3.Distance(transform.position, end) > 0.05f && PlayerDistance() > vanishDistance)
            {
                transform.position = Vector3.MoveTowards(transform.position, end, speed * Time.deltaTime);
                yield return null;
            }
            yield return Blackout(false);
            gameObject.SetActive(false);
        }

        IEnumerator Blackout(bool visibleAfter)
        {
            var lamps = new List<FlickerLight>();
            foreach (var lamp in FindObjectsByType<FlickerLight>(FindObjectsSortMode.None))
                if (lamp.enabled && Vector3.Distance(lamp.transform.position, transform.position) < lampRadius) lamps.Add(lamp);
            foreach (var lamp in lamps) { lamp.enabled = false; lamp.GetComponent<Light>().enabled = false; }
            yield return new WaitForSeconds(darkSeconds);
            Show(visibleAfter);
            foreach (var lamp in lamps) lamp.enabled = true;       // FlickerLight switches its light back on
        }

        void Show(bool on)
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = on;
            foreach (var l in GetComponentsInChildren<Light>(true)) l.enabled = on;
        }
    }
}
