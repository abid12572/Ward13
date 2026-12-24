using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ward13.Sound;

namespace Ward13.Level2
{
    /// <summary>The lamps near a place go out for a moment. Ghosts appear and disappear in that darkness.</summary>
    public static class LampFlicker
    {
        public static IEnumerator Blackout(Vector3 place, float radius, float seconds, Action inTheDark)
        {
            var lamps = new List<FlickerLight>();
            foreach (var lamp in UnityEngine.Object.FindObjectsByType<FlickerLight>(FindObjectsSortMode.None))
                if (lamp.enabled && Vector3.Distance(lamp.transform.position, place) < radius) lamps.Add(lamp);

            if (lamps.Count > 0) Sfx.At("lamp_flicker", place + Vector3.up * 2f, 0.8f, 16f);
            for (int i = 0; i < 3; i++)                    // short - long - short
            {
                foreach (var lamp in lamps) { lamp.enabled = false; lamp.GetComponent<Light>().enabled = false; }
                yield return new WaitForSeconds(i == 1 ? seconds : 0.08f);
                if (i == 1) inTheDark?.Invoke();
                foreach (var lamp in lamps) lamp.enabled = true;     // FlickerLight switches its light back on
                yield return new WaitForSeconds(0.07f);
            }
        }
    }
}
