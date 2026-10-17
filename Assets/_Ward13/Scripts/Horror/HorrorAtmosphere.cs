using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Ward13.AI;

namespace Ward13.Horror
{
    /// <summary>
    /// Drop-in horror look for any scene: fog, dark ambient, dimmed sun, colour grade,
    /// vignette, film grain, dust motes and an opening fade from black.
    /// Everything is applied at runtime from a HorrorFeelProfile asset, so the scene file
    /// itself is never modified (no merge conflicts) and leaving Play mode restores it.
    /// Usage: empty GameObject "HorrorAtmosphere" > add this > assign a profile.
    /// </summary>
    public class HorrorAtmosphere : MonoBehaviour
    {
        public HorrorFeelProfile profile;
        [Tooltip("Camera to grade. Defaults to Camera.main.")]
        public Camera targetCamera;
        [Tooltip("Volume priority. Higher than any designer-placed volume so this look wins.")]
        public float volumePriority = 10f;

        public VolumeProfile RuntimeVolumeProfile { get; private set; }

        Volume volume;
        ParticleSystem dust;
        Transform player;

        void Awake()
        {
            if (profile == null)
            {
                Debug.LogWarning($"{name}: no HorrorFeelProfile assigned, using defaults.", this);
                profile = ScriptableObject.CreateInstance<HorrorFeelProfile>();
            }
            if (targetCamera == null) targetCamera = Camera.main;

            ApplyFogAndAmbient();
            DimDirectionalLights();
            SetupCamera();
            BuildVolume();
        }

        void Start()
        {
            player = FindPlayer();
            if (profile.dustMotes) BuildDust();
            if (profile.openingFadeSeconds > 0f) StartCoroutine(OpeningFade());
        }

        void LateUpdate()
        {
            // Dust follows the player so there is always motion in view (cheap: one transform write).
            if (dust != null && player != null) dust.transform.position = player.position + Vector3.up * 1.5f;
        }

        void OnDestroy()
        {
            if (volume != null) Destroy(volume.gameObject);
            if (RuntimeVolumeProfile != null) Destroy(RuntimeVolumeProfile);
        }

        void ApplyFogAndAmbient()
        {
            RenderSettings.fog = profile.enableFog;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = profile.fogColor;
            RenderSettings.fogDensity = profile.fogDensity;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = profile.ambientColor;
        }

        void DimDirectionalLights()
        {
            // One-time search at startup (not per frame).
            foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional) l.intensity *= profile.directionalLightMultiplier;
        }

        void SetupCamera()
        {
            if (targetCamera == null) return;

            UniversalAdditionalCameraData data = targetCamera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            if (profile.hideSkybox)
            {
                targetCamera.clearFlags = CameraClearFlags.SolidColor;
                targetCamera.backgroundColor = profile.fogColor;
            }

            if (targetCamera.GetComponent<CameraShake>() == null)
                targetCamera.gameObject.AddComponent<CameraShake>();
        }

        void BuildVolume()
        {
            var go = new GameObject("Ward13_AtmosphereVolume");
            go.transform.SetParent(transform, false);
            volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = volumePriority;

            RuntimeVolumeProfile = ScriptableObject.CreateInstance<VolumeProfile>();
            volume.sharedProfile = RuntimeVolumeProfile;

            Tonemapping tone = RuntimeVolumeProfile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            ColorAdjustments color = RuntimeVolumeProfile.Add<ColorAdjustments>(true);
            color.postExposure.Override(profile.postExposure);
            color.contrast.Override(profile.contrast);
            color.saturation.Override(profile.saturation);
            color.colorFilter.Override(profile.colorFilter);

            Vignette vignette = RuntimeVolumeProfile.Add<Vignette>(true);
            vignette.intensity.Override(profile.vignette);
            vignette.smoothness.Override(0.45f);
            vignette.color.Override(Color.black);

            FilmGrain grain = RuntimeVolumeProfile.Add<FilmGrain>(true);
            grain.type.Override(FilmGrainLookup.Medium3);
            grain.intensity.Override(profile.filmGrain);

            Bloom bloom = RuntimeVolumeProfile.Add<Bloom>(true);
            bloom.intensity.Override(profile.bloomIntensity);
            bloom.threshold.Override(profile.bloomThreshold);
        }

        void BuildDust()
        {
            Material mat = profile.dustMaterial;
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (shader == null)
                {
                    Debug.LogWarning("HorrorAtmosphere: no dust material and URP particle shader not found; skipping dust.", this);
                    return;
                }
                // Editor fallback. For builds, assign a dust material in the profile
                // (URP Particles/Unlit, Surface Type: Transparent) so the shader is included.
                mat = new Material(shader);
                mat.SetFloat("_Surface", 1f);                                   // transparent
                mat.SetFloat("_Blend", 0f);                                     // alpha blend
                mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetFloat("_ZWrite", 0f);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                mat.SetColor("_BaseColor", Color.white);
            }

            var go = new GameObject("Ward13_DustMotes");
            go.transform.SetParent(transform, false);
            dust = go.AddComponent<ParticleSystem>();
            dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = dust.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 10f);
            main.startSpeed = 0.02f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.025f);
            main.startColor = new Color(1f, 0.98f, 0.9f, 0.35f);
            main.maxParticles = profile.dustMaxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = -0.002f;

            ParticleSystem.EmissionModule emission = dust.emission;
            emission.rateOverTime = profile.dustPerSecond;

            ParticleSystem.ShapeModule shape = dust.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = profile.dustArea;

            ParticleSystem.NoiseModule noise = dust.noise;
            noise.enabled = true;
            noise.strength = 0.06f;
            noise.frequency = 0.25f;

            ParticleSystem.ColorOverLifetimeModule fade = dust.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.8f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;

            var psRenderer = go.GetComponent<ParticleSystemRenderer>();
            psRenderer.material = mat;
            psRenderer.shadowCastingMode = ShadowCastingMode.Off;
            psRenderer.receiveShadows = false;

            dust.Play();
        }

        IEnumerator OpeningFade()
        {
            ScreenFader fader = ScreenFader.Instance;
            fader.SetColor(Color.black);
            fader.SetAlpha(1f);
            yield return null;   // let the first frame render underneath
            yield return fader.FadeTo(0f, profile.openingFadeSeconds);
        }

        static Transform FindPlayer()
        {
            if (PlayerStealth.Current != null) return PlayerStealth.Current.transform;
            GameObject go = GameObject.FindGameObjectWithTag("Player");   // once, at Start
            return go != null ? go.transform : null;
        }
    }
}
