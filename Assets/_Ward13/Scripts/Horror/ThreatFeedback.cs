using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Ward13.AI;

namespace Ward13.Horror
{
    /// <summary>
    /// Horror "game feel": the screen reacts to how close danger is.
    ///  - Enemy investigating: a little tension (slight vignette, slow heartbeat).
    ///  - Enemy chasing: vignette tightens and pulses with a heartbeat that speeds up as
    ///    he closes in, chromatic aberration grows, and the camera trembles when he is close.
    ///  - Caught: shake, red vignette, brief slow motion, fade to black, then onCaughtSequenceFinished
    ///    (hook the checkpoint reload there), then fade back in.
    /// Reacts only to enemy events/registry; it never changes gameplay values.
    /// Usage: put it on the same object as HorrorAtmosphere. Optional heartbeat AudioSource.
    /// </summary>
    public class ThreatFeedback : MonoBehaviour
    {
        public HorrorFeelProfile profile;
        [Tooltip("Optional looping heartbeat. Volume and pitch follow the threat level.")]
        public AudioSource heartbeat;
        [Tooltip("Optional one-shot sting played when a chase starts.")]
        public AudioSource chaseSting;

        [Header("Events")]
        [Tooltip("Called while the screen is black after being caught. Reload the checkpoint here.")]
        public UnityEvent onCaughtSequenceFinished;

        /// <summary>Current smoothed threat level 0-1 (other systems, e.g. music, can read it).</summary>
        public float Threat { get; private set; }

        Volume volume;
        VolumeProfile runtimeProfile;
        Vignette vignette;
        ChromaticAberration chromatic;
        Transform player;
        float heartbeatPhase;
        bool inCaughtSequence;
        float baseVignette;

        void Awake()
        {
            if (profile == null)
            {
                HorrorAtmosphere atmosphere = GetComponent<HorrorAtmosphere>();
                if (atmosphere != null) profile = atmosphere.profile;
            }
            if (profile == null) profile = ScriptableObject.CreateInstance<HorrorFeelProfile>();
            baseVignette = profile.vignette;

            // Own volume above the atmosphere volume: it only overrides vignette + aberration,
            // every other setting falls through to the atmosphere look underneath.
            var go = new GameObject("Ward13_ThreatVolume");
            go.transform.SetParent(transform, false);
            volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 20f;
            runtimeProfile = ScriptableObject.CreateInstance<VolumeProfile>();
            volume.sharedProfile = runtimeProfile;

            vignette = runtimeProfile.Add<Vignette>(false);
            vignette.intensity.Override(baseVignette);
            vignette.color.Override(Color.black);
            vignette.smoothness.Override(0.45f);

            chromatic = runtimeProfile.Add<ChromaticAberration>(false);
            chromatic.intensity.Override(0f);
        }

        void OnEnable()
        {
            EnemyAI.AnyChaseStarted += HandleChaseStarted;
            EnemyAI.AnyPlayerCaught += HandlePlayerCaught;
        }

        void OnDisable()
        {
            EnemyAI.AnyChaseStarted -= HandleChaseStarted;
            EnemyAI.AnyPlayerCaught -= HandlePlayerCaught;
            if (CameraShake.Instance != null) CameraShake.Instance.Sustained = 0f;
        }

        void OnDestroy()
        {
            if (runtimeProfile != null) Destroy(runtimeProfile);
        }

        void Update()
        {
            if (inCaughtSequence) return;

            if (player == null && PlayerStealth.Current != null) player = PlayerStealth.Current.transform;

            float target = player != null ? ComputeTargetThreat() : 0f;
            Threat = Mathf.MoveTowards(Threat, target, profile.threatResponse * Time.deltaTime);

            // Heartbeat: BPM rises with threat; the vignette "thumps" on each beat.
            float bpm = Mathf.Lerp(profile.heartbeatBpmCalm, profile.heartbeatBpmPanic, Threat);
            heartbeatPhase += Time.deltaTime * bpm / 60f;
            float beat = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(heartbeatPhase * Mathf.PI * 2f)), 8f);   // sharp pulse

            vignette.intensity.value = baseVignette + profile.threatExtraVignette * Threat + profile.heartbeatPulse * Threat * beat;
            chromatic.intensity.value = profile.threatChromaticAberration * Threat * Threat;

            if (CameraShake.Instance != null)
            {
                float close = Mathf.InverseLerp(profile.shakeThreshold, 1f, Threat);
                CameraShake.Instance.Sustained = close * profile.maxSustainedShake;
            }

            if (heartbeat != null)
            {
                heartbeat.volume = Threat;
                heartbeat.pitch = Mathf.Lerp(0.9f, 1.4f, Threat);
                if (Threat > 0.01f && !heartbeat.isPlaying) heartbeat.Play();
                else if (Threat <= 0.01f && heartbeat.isPlaying) heartbeat.Stop();
            }
        }

        float ComputeTargetThreat()
        {
            float threat = 0f;
            Vector3 p = player.position;
            float range = Mathf.Max(0.01f, profile.threatFarDistance - profile.threatNearDistance);

            for (int i = 0; i < EnemyAI.Active.Count; i++)   // no allocation, no Find calls
            {
                EnemyAI enemy = EnemyAI.Active[i];
                if (enemy.IsChasing)
                {
                    float d = Vector3.Distance(p, enemy.transform.position);
                    float t = 1f - Mathf.Clamp01((d - profile.threatNearDistance) / range);
                    threat = Mathf.Max(threat, Mathf.Max(t, profile.alertThreat));
                }
                else if (enemy.IsInvestigating)
                {
                    threat = Mathf.Max(threat, profile.alertThreat);
                }
            }
            return threat;
        }

        void HandleChaseStarted(EnemyAI enemy)
        {
            CameraShake.AddTrauma(profile.chaseStartShake);
            if (chaseSting != null) chaseSting.Play();
        }

        void HandlePlayerCaught(EnemyAI enemy)
        {
            if (!inCaughtSequence) StartCoroutine(CaughtSequence());
        }

        IEnumerator CaughtSequence()
        {
            inCaughtSequence = true;
            ScreenFader fader = ScreenFader.Instance;

            // The grab: violent shake, red vignette, slow motion.
            CameraShake.AddTrauma(1f);
            vignette.color.value = profile.caughtVignetteColor;
            vignette.intensity.value = 0.6f;
            chromatic.intensity.value = 1f;
            float previousTimeScale = Time.timeScale;
            Time.timeScale = profile.caughtTimeScale;
            yield return new WaitForSecondsRealtime(profile.caughtSlowMoSeconds);
            Time.timeScale = previousTimeScale;

            // Blackout.
            fader.SetColor(Color.black);
            yield return fader.FadeTo(1f, profile.caughtFadeOutSeconds);
            if (heartbeat != null) heartbeat.Stop();
            onCaughtSequenceFinished?.Invoke();   // checkpoint reload happens behind the black screen
            yield return new WaitForSecondsRealtime(profile.caughtHoldBlackSeconds);

            // Reset the look and come back.
            Threat = 0f;
            vignette.color.value = Color.black;
            vignette.intensity.value = baseVignette;
            chromatic.intensity.value = 0f;
            if (CameraShake.Instance != null) CameraShake.Instance.Sustained = 0f;
            yield return fader.FadeTo(0f, profile.caughtFadeInSeconds);
            inCaughtSequence = false;
        }
    }
}
