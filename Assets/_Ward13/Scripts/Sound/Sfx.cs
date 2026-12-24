using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using Ward13.Story;

namespace Ward13.Sound
{
    /// <summary>
    /// Plays the sounds in Resources/Sounds by file name. "At" plays in the world (quieter when far away),
    /// "Play" plays everywhere, "Loop" repeats. A name ending in _# picks one of the numbered variations.
    /// All of them follow the SFX slider of the settings menu.
    /// </summary>
    public static class Sfx
    {
        static readonly Dictionary<string, AudioClip[]> clips = new Dictionary<string, AudioClip[]>();
        static AudioSource everywhere;

        public static void Play(string name, float volume = 1f)
        {
            AudioClip clip = Clip(name);
            if (!clip) return;
            if (!everywhere)
            {
                everywhere = new GameObject("Sfx").AddComponent<AudioSource>();
                Object.DontDestroyOnLoad(everywhere.gameObject);
                everywhere.ignoreListenerPause = true;          // menu clicks are heard while the game is paused
                everywhere.outputAudioMixerGroup = Group();
            }
            everywhere.PlayOneShot(clip, volume);
        }

        public static void At(string name, Vector3 place, float volume = 1f, float range = 20f, float delay = 0f)
        {
            AudioClip clip = Clip(name);
            if (!clip) return;
            AudioSource source = Source(new GameObject("Sound " + name), clip, volume, range);
            source.transform.position = place;
            source.pitch = Random.Range(0.96f, 1.04f);
            source.PlayDelayed(delay);
            Object.Destroy(source.gameObject, delay + clip.length * 1.1f + 0.2f);
        }

        /// <summary>range 0 = heard everywhere at the same loudness.</summary>
        public static AudioSource Loop(string name, Transform parent, float volume, float range = 0f, float delay = 0f)
        {
            var go = new GameObject("Loop " + name);
            go.transform.SetParent(parent, false);
            AudioSource source = Source(go, Clip(name), volume, range);
            source.loop = true;
            source.PlayDelayed(delay);
            return source;
        }

        static AudioSource Source(GameObject go, AudioClip clip, float volume, float range)
        {
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = clip;
            source.volume = volume;
            source.outputAudioMixerGroup = Group();
            source.dopplerLevel = 0f;
            source.spatialBlend = range > 0f ? 1f : 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 2f;
            source.maxDistance = Mathf.Max(3f, range);
            return source;
        }

        static AudioClip Clip(string name)
        {
            if (!clips.TryGetValue(name, out AudioClip[] found))
            {
                var list = new List<AudioClip>();
                for (int i = 1; i < 10; i++)
                {
                    var clip = Resources.Load<AudioClip>("Sounds/" + name.Replace("#", i.ToString()));
                    if (clip) list.Add(clip);
                    if (!clip || !name.EndsWith("#")) break;
                }
                if (list.Count == 0) Debug.LogWarning("Sound not found: " + name);
                clips[name] = found = list.ToArray();
            }
            return found.Length == 0 ? null : found[Random.Range(0, found.Length)];
        }

        static AudioMixerGroup Group()
        {
            AudioMixer mixer = GameSettings.Mixer;
            AudioMixerGroup[] groups = mixer ? mixer.FindMatchingGroups("SFX") : null;
            return groups != null && groups.Length > 0 ? groups[0] : null;
        }
    }
}
