using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ward13.Story
{
    /// <summary>
    /// Makes the settings saved by Abid's main menu (MainMenuUI) take effect everywhere:
    ///  - starts the background music (Resources/W13_Music, routed to the mixer's Music group) and keeps it playing
    ///    across scenes, quieter in the hospital;
    ///  - applies Master / Music / SFX volume from PlayerPrefs in every scene (also when a scene is played directly);
    ///  - shows the Brightness setting live on the menu screens (a full-screen dim / lift layer over the background).
    /// In the hospital, brightness is applied by GameplayBrightness on the "Gameplay Brightness" volume,
    /// and mouse sensitivity by ThirdPersonCamera.
    /// </summary>
    public static class GameSettings
    {
        public const string MasterKey = "MasterVolume", MusicKey = "MusicVolume", SfxKey = "SFXVolume";
        public const string BrightnessKey = "Brightness", SensitivityKey = "MouseSensitivity";
        const string MusicResource = "W13_Music";

        // Music level per scene (multiplied by the Music slider through the mixer).
        const float MenuMusicLevel = 0.55f, GameMusicLevel = 0.2f;

        public static float Master => PlayerPrefs.GetFloat(MasterKey, 1f);
        public static float Music => PlayerPrefs.GetFloat(MusicKey, 0.5f);
        public static float Sfx => PlayerPrefs.GetFloat(SfxKey, 0.75f);
        public static float Brightness => Mathf.Clamp01(PlayerPrefs.GetFloat(BrightnessKey, 0.5f));
        public static float Sensitivity => Mathf.Clamp01(PlayerPrefs.GetFloat(SensitivityKey, 0.5f));

        public static AudioSource MusicSource { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var prefab = Resources.Load<GameObject>(MusicResource);
            if (prefab != null && MusicSource == null)
            {
                var go = Object.Instantiate(prefab);
                go.name = "W13_Music";
                Object.DontDestroyOnLoad(go);
                MusicSource = go.GetComponent<AudioSource>();
            }
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyAudio();
            bool menu = scene.name == "MainMenu" || scene.name == "CharacterSelection";
            if (MusicSource != null)
            {
                MusicSource.volume = menu ? MenuMusicLevel : GameMusicLevel;
                if (!MusicSource.isPlaying) MusicSource.Play();
            }
            if (menu) MenuBrightnessPreview.AddTo(scene);
        }

        /// <summary>Same maths as MainMenuUI: master on the AudioListener, music / SFX on the mixer in dB.</summary>
        public static void ApplyAudio()
        {
            AudioListener.volume = Master;
            var mixer = Mixer;
            if (mixer == null) return;
            mixer.SetFloat("MusicVolume", ToDb(Music));
            mixer.SetFloat("SFXVolume", ToDb(Sfx));
        }

        public static AudioMixer Mixer
        {
            get
            {
                var group = MusicSource ? MusicSource.outputAudioMixerGroup : null;
                return group ? group.audioMixer : null;
            }
        }

        public static float ToDb(float v) => Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f;

        /// <summary>Gameplay exposure offset for a brightness value (as GameplayBrightness: -1 .. +1 EV).</summary>
        public static float ExposureFor(float brightness) => Mathf.Lerp(-1f, 1f, Mathf.Clamp01(brightness));
    }
}
