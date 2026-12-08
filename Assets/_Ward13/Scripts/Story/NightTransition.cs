using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Ward13.Horror;

namespace Ward13.Story
{
    /// <summary>
    /// Day → night when the player rests in bed: fade to black, "3:13 AM" card, the daytime NPCs leave, Patient 27
    /// appears, all lights go dim except around the elevator, a night colour grade and an electrical hum start,
    /// then fade back in. ElevatorPanel takes over from there (ding + the 13 button).
    /// </summary>
    public class NightTransition : MonoBehaviour
    {
        public GameObject[] hideAtNight;
        public GameObject[] showAtNight;
        [Tooltip("Lights within this distance of the elevator stay bright (the only bright thing at night).")]
        public Transform elevatorPoint;
        public float keepBrightRadius = 6f;
        [Range(0f, 1f)] public float lightScale = 0.18f;
        public float elevatorLightBoost = 1.4f;
        [TextArea] public string timeCard = "3:13 AM";
        [Tooltip("Lines shown just after waking at night.")]
        public DialogueData wakeThought;

        public IEnumerator Run(HospitalStory story)
        {
            PlayerFreeze.Set(true);
            var fader = ScreenFader.Instance;
            fader.SetColor(Color.black);
            yield return fader.FadeTo(1f, 1.6f);

            var card = TitleCard.Show(timeCard, 0f, 72f);
            yield return card.FadeText(1f, 0.6f);
            ApplyNight();
            HospitalStory.IsNight = true;
            story.OnNightStarted();
            yield return new WaitForSecondsRealtime(2f);
            yield return card.FadeText(0f, 0.6f);
            card.Close();

            yield return fader.FadeTo(0f, 2.2f);
            PlayerFreeze.Set(false);
            yield return new WaitForSeconds(1.5f);
            ElevatorPanel.PlayDingNow();
            yield return new WaitForSeconds(1.2f);
            if (wakeThought != null && wakeThought.lines.Count > 0) DialogueUI.Instance.Thought(wakeThought.lines[0].text, 4f);
        }

        void ApplyNight()
        {
            foreach (var go in hideAtNight) if (go) go.SetActive(false);
            foreach (var go in showAtNight) if (go) go.SetActive(true);

            Vector3 keep = elevatorPoint ? elevatorPoint.position : Vector3.positiveInfinity;
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                bool nearLift = elevatorPoint && (l.transform.position - keep).sqrMagnitude < keepBrightRadius * keepBrightRadius;
                l.intensity *= nearLift ? elevatorLightBoost : lightScale;
            }
            RenderSettings.ambientIntensity *= 0.35f;
            RenderSettings.ambientLight *= 0.35f;
            RenderSettings.reflectionIntensity *= 0.4f;

            // Colour grade: darker, colder, a vignette. Works even where the lighting is baked.
            var vol = new GameObject("Ward13_NightVolume").AddComponent<Volume>();
            vol.transform.SetParent(transform, false);
            vol.isGlobal = true;
            vol.priority = 100f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var grade = profile.Add<ColorAdjustments>(true);
            grade.postExposure.Override(-1.4f);
            grade.saturation.Override(-35f);
            grade.colorFilter.Override(new Color(0.72f, 0.82f, 1f));
            var vig = profile.Add<Vignette>(true);
            vig.intensity.Override(0.42f);
            vig.smoothness.Override(0.5f);
            vol.sharedProfile = profile;
            if (Camera.main) Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing = true;

            var hum = gameObject.AddComponent<AudioSource>();
            hum.clip = Ward13Audio.Hum;
            hum.loop = true;
            hum.volume = 0.22f;
            hum.spatialBlend = 0f;
            hum.Play();
        }
    }
}
