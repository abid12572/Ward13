using UnityEngine;

namespace Ward13.Level2
{
    /// <summary>
    /// A broken hospital lamp: the light trembles and sometimes cuts out for a moment.
    /// It also switches itself off when the player is far away, so the long ward stays fast.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class FlickerLight : MonoBehaviour
    {
        [Range(0f, 1f)] public float tremble = 0.15f;        // 0 = steady light
        [Range(0f, 1f)] public float cutOutChance = 0.1f;    // chance per second to go dark
        public float cutOutTime = 0.12f;
        public float visibleDistance = 38f;

        Light lamp;
        float baseIntensity, seed, darkUntil;

        void Awake()
        {
            lamp = GetComponent<Light>();
            baseIntensity = lamp.intensity;
            seed = Random.value * 100f;
        }

        void Update()
        {
            var cam = Camera.main;
            if (cam)
            {
                lamp.enabled = (cam.transform.position - transform.position).sqrMagnitude < visibleDistance * visibleDistance;
                if (!lamp.enabled) return;
            }

            if (Random.value < cutOutChance * Time.deltaTime)
                darkUntil = Time.time + cutOutTime * Random.Range(0.5f, 2.5f);

            float noise = Mathf.PerlinNoise(seed, Time.time * 7f);
            lamp.intensity = Time.time < darkUntil ? baseIntensity * 0.05f
                                                   : baseIntensity * (1f - tremble * noise);
        }
    }
}
