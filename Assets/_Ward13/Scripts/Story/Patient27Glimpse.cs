using System.Collections;
using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// Night-only scare: Patient 27 stands at the far end of the corridor and vanishes (with a whisper and a
    /// light flicker) when the player gets close. Turned on by NightTransition.
    /// </summary>
    public class Patient27Glimpse : MonoBehaviour
    {
        public float vanishDistance = 8f;
        public float flickerRadius = 7f;
        [Tooltip("Whisper played when he vanishes.")]
        public AudioSource whisperSource;

        Transform player;
        bool gone;

        void Update()
        {
            if (gone) return;
            if (player == null) { var p = PlayerFreeze.FindPlayer(); if (p) player = p.transform; else return; }
            var flat = player.position - transform.position; flat.y = 0f;
            if (flat.magnitude < vanishDistance) StartCoroutine(Vanish());
        }

        IEnumerator Vanish()
        {
            gone = true;
            if (whisperSource != null && whisperSource.clip != null)
            {
                whisperSource.transform.SetParent(null, true);   // keep playing after he is gone
                whisperSource.Play();
            }
            else AudioSource.PlayClipAtPoint(Ward13Audio.Whisper, transform.position + Vector3.up * 1.6f, 0.9f);
            var lights = new System.Collections.Generic.List<(Light l, float i)>();
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type != LightType.Directional && (l.transform.position - transform.position).sqrMagnitude < flickerRadius * flickerRadius)
                    lights.Add((l, l.intensity));
            for (int k = 0; k < 6; k++)
            {
                foreach (var x in lights) x.l.intensity = k % 2 == 0 ? 0f : x.i;
                if (k == 3) foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
                yield return new WaitForSeconds(0.08f + Random.value * 0.1f);
            }
            foreach (var x in lights) x.l.intensity = x.i;
            gameObject.SetActive(false);
        }
    }
}
