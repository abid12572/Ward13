using UnityEngine;

namespace Ward13.Horror
{
    /// <summary>
    /// Dying fluorescent tube: constant subtle flicker plus occasional short blackouts.
    /// Add to any Light. Optionally link an AudioSource with a buzz loop; its volume
    /// follows the light so the sound cuts out with the blackouts.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class FlickeringLight : MonoBehaviour
    {
        [Tooltip("How fast the subtle flicker changes.")]
        public float flickerSpeed = 9f;
        [Tooltip("Lowest brightness during normal flicker (fraction of the original intensity).")]
        [Range(0f, 1f)] public float minBrightness = 0.75f;
        [Tooltip("Chance per second of a short blackout.")]
        [Range(0f, 1f)] public float blackoutChancePerSecond = 0.08f;
        public Vector2 blackoutDuration = new Vector2(0.05f, 0.4f);
        [Tooltip("Optional buzz loop that follows the light.")]
        public AudioSource buzz;

        Light lightSource;
        float baseIntensity;
        float baseBuzzVolume;
        float seed;
        float blackoutTimer;

        void Awake()
        {
            lightSource = GetComponent<Light>();
            baseIntensity = lightSource.intensity;
            if (buzz != null) baseBuzzVolume = buzz.volume;
            seed = Random.value * 100f;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            float brightness;

            if (blackoutTimer > 0f)
            {
                blackoutTimer -= dt;
                brightness = 0f;
            }
            else
            {
                if (Random.value < blackoutChancePerSecond * dt)
                    blackoutTimer = Random.Range(blackoutDuration.x, blackoutDuration.y);

                float noise = Mathf.PerlinNoise(seed, Time.time * flickerSpeed);
                brightness = Mathf.Lerp(minBrightness, 1f, noise);
            }

            lightSource.intensity = baseIntensity * brightness;
            if (buzz != null) buzz.volume = baseBuzzVolume * brightness;
        }

        void OnDisable()
        {
            if (lightSource != null) lightSource.intensity = baseIntensity;
        }
    }
}
