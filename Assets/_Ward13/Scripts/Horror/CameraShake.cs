using UnityEngine;

namespace Ward13.Horror
{
    /// <summary>
    /// Trauma-based camera shake. Put it on the Main Camera (HorrorAtmosphere adds it automatically).
    /// Runs after every other camera script, adds a small offset on top of wherever the
    /// camera was placed this frame, and removes it again if nothing re-placed the camera
    /// (e.g. while the inspection view holds the camera still), so it never drifts.
    /// Shake strength = trauma squared, which feels natural: small hits stay subtle.
    /// </summary>
    [DefaultExecutionOrder(10000)]
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        [Tooltip("Max positional offset in metres at full trauma.")]
        public float maxOffset = 0.12f;
        [Tooltip("Max roll in degrees at full trauma.")]
        public float maxRoll = 2.5f;
        public float frequency = 18f;
        [Tooltip("Trauma lost per second.")]
        public float recovery = 1.3f;

        /// <summary>Continuous shake floor set by systems such as ThreatFeedback (0-1).</summary>
        public float Sustained { get; set; }

        float trauma;
        float seed;
        Vector3 lastOffset;
        Quaternion lastRoll = Quaternion.identity;
        Vector3 lastAppliedPosition;
        Quaternion lastAppliedRotation;
        bool applied;

        void OnEnable()
        {
            Instance = this;
            seed = Random.value * 100f;
        }

        void OnDisable()
        {
            RemoveLastOffset();
            if (Instance == this) Instance = null;
        }

        /// <summary>Add a one-off shake impulse (0-1). Safe to call when no camera shake exists.</summary>
        public static void AddTrauma(float amount)
        {
            if (Instance != null) Instance.trauma = Mathf.Clamp01(Instance.trauma + amount);
        }

        void LateUpdate()
        {
            // If no other script moved the camera since our last offset, take the old offset off first.
            if (applied && transform.position == lastAppliedPosition && transform.rotation == lastAppliedRotation)
                RemoveLastOffset();
            applied = false;

            trauma = Mathf.Max(0f, trauma - recovery * Time.unscaledDeltaTime);
            float t = Mathf.Max(trauma, Sustained);
            if (t <= 0.001f) return;

            float shake = t * t;
            float time = Time.unscaledTime * frequency;
            float x = (Mathf.PerlinNoise(seed, time) * 2f - 1f) * maxOffset * shake;
            float y = (Mathf.PerlinNoise(seed + 1f, time) * 2f - 1f) * maxOffset * shake;
            float roll = (Mathf.PerlinNoise(seed + 2f, time) * 2f - 1f) * maxRoll * shake;

            lastOffset = transform.right * x + transform.up * y;
            lastRoll = Quaternion.AngleAxis(roll, Vector3.forward);

            transform.position += lastOffset;
            transform.rotation = transform.rotation * lastRoll;

            lastAppliedPosition = transform.position;
            lastAppliedRotation = transform.rotation;
            applied = true;
        }

        void RemoveLastOffset()
        {
            if (!applied) return;
            transform.rotation = transform.rotation * Quaternion.Inverse(lastRoll);
            transform.position -= lastOffset;
            applied = false;
        }
    }
}
