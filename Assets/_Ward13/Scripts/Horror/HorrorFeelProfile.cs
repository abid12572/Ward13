using UnityEngine;

namespace Ward13.Horror
{
    /// <summary>
    /// Every look-and-feel value for Ward 13's horror presentation in one asset
    /// (the Unity equivalent of a design "Constants" file).
    /// Create via: Project window > right-click > Create > Ward 13 > Horror Feel Profile.
    /// Make two: one for the Normal Hospital (safe) and one for Ward 13 (danger).
    /// </summary>
    [CreateAssetMenu(fileName = "HorrorFeelProfile", menuName = "Ward 13/Horror Feel Profile")]
    public class HorrorFeelProfile : ScriptableObject
    {
        [Header("Atmosphere - fog & ambient")]
        public bool enableFog = true;
        public Color fogColor = new Color(0.035f, 0.04f, 0.045f);
        [Range(0f, 0.3f)] public float fogDensity = 0.08f;
        public Color ambientColor = new Color(0.06f, 0.065f, 0.075f);
        [Tooltip("Replace the default sky with the fog colour (blockouts have no ceilings).")]
        public bool hideSkybox = true;
        [Tooltip("Multiply any directional (sun) light by this. 0.05 = almost off, indoor horror.")]
        [Range(0f, 1f)] public float directionalLightMultiplier = 0.05f;

        [Header("Atmosphere - post-processing (colour grade)")]
        [Range(0f, 1f)] public float vignette = 0.38f;
        [Range(0f, 1f)] public float filmGrain = 0.35f;
        [Range(-100f, 100f)] public float saturation = -45f;
        [Range(-100f, 100f)] public float contrast = 18f;
        [Range(-3f, 3f)] public float postExposure = -0.2f;
        [Tooltip("Sickly hospital green-cyan tint. White = no tint.")]
        public Color colorFilter = new Color(0.86f, 0.97f, 0.93f);
        [Range(0f, 3f)] public float bloomIntensity = 0.6f;
        public float bloomThreshold = 1.0f;

        [Header("Ambient motion - dust motes around the player")]
        public bool dustMotes = true;
        public int dustMaxParticles = 250;
        public float dustPerSecond = 25f;
        public Vector3 dustArea = new Vector3(10f, 4f, 10f);
        [Tooltip("Optional. If empty, URP's Particles/Unlit shader is used.")]
        public Material dustMaterial;

        [Header("Opening moment")]
        [Tooltip("Seconds to fade in from black when the scene starts. 0 = no fade.")]
        public float openingFadeSeconds = 2.5f;

        [Header("Threat feedback (driven by enemies)")]
        [Tooltip("Distance where threat feedback starts while an enemy is chasing.")]
        public float threatFarDistance = 18f;
        [Tooltip("Distance where threat feedback is at maximum.")]
        public float threatNearDistance = 2.5f;
        [Tooltip("Base threat level while any enemy is suspicious/investigating.")]
        [Range(0f, 1f)] public float alertThreat = 0.2f;
        [Tooltip("How fast the feedback rises and falls (per second).")]
        public float threatResponse = 1.5f;
        [Tooltip("Extra vignette at full threat (added to the base vignette).")]
        [Range(0f, 0.6f)] public float threatExtraVignette = 0.22f;
        [Range(0f, 1f)] public float threatChromaticAberration = 0.6f;
        [Tooltip("Heartbeat-synced vignette pulse amount at full threat.")]
        [Range(0f, 0.3f)] public float heartbeatPulse = 0.08f;
        public float heartbeatBpmCalm = 70f;
        public float heartbeatBpmPanic = 150f;
        [Tooltip("Camera shake only when the enemy is really close (threat above this).")]
        [Range(0f, 1f)] public float shakeThreshold = 0.75f;
        [Range(0f, 1f)] public float maxSustainedShake = 0.25f;

        [Header("Caught sequence")]
        public Color caughtVignetteColor = new Color(0.35f, 0f, 0f);
        [Tooltip("Slow motion right at the grab, for drama.")]
        [Range(0.05f, 1f)] public float caughtTimeScale = 0.3f;
        public float caughtSlowMoSeconds = 0.5f;
        public float caughtFadeOutSeconds = 0.6f;
        public float caughtHoldBlackSeconds = 1.2f;
        public float caughtFadeInSeconds = 1.2f;

        [Header("Chase sting")]
        [Tooltip("Short shake impulse when a chase starts.")]
        [Range(0f, 1f)] public float chaseStartShake = 0.35f;
    }
}
