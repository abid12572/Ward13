#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Ward13.Story;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Ward 13 > 6. Build Menu Music + Character Portraits
    ///  1. Background music: imports Audio/Music/W13_Ambience.wav and makes Resources/W13_Music.prefab
    ///     (an AudioSource on the mixer's Music group). GameSettings plays it in every scene.
    ///  2. Character portraits: renders the in-game Player 1/2/3 characters (head and shoulders, dark studio light
    ///     with a red rim like the menu) and puts them on the selection cards (Haider = Player 1, Abid = Player 2,
    ///     Areeba = Player 3). Abid's original portraits are left in the project untouched.
    ///  3. Main menu Keyboard Controls: Esc now reads "PAUSE / CLOSE".
    /// Re-running is safe: everything is rebuilt in place.
    /// </summary>
    public static class Ward13MenuSetup
    {
        const string MixerPath = "Assets/_Ward13/Audio/Ward13AudioMixer.mixer";
        const string MusicPath = "Assets/_Ward13/Audio/Music/W13_Ambience.wav";
        const string MusicPrefabPath = "Assets/_Ward13/Resources/W13_Music.prefab";
        const string PortraitDir = "Assets/_Ward13/UI/Backgrounds/CharacterPortraits/";
        const string PlayerDir = "Assets/_Ward13/Prefabs/Player/PlayableCharacters/";
        const string SelectionScene = "Assets/_Ward13/Scenes/VerticalSlice/CharacterSelection.unity";
        const string MainMenuScene = "Assets/_Ward13/Scenes/VerticalSlice/MainMenu.unity";
        const int Width = 1050, Height = 1320;    // same 700:880 shape as Abid's portraits, 1.5x the size

        static readonly List<string> log = new List<string>();

        [MenuItem("Ward 13/6. Build Menu Music + Character Portraits")]
        static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            log.Clear();
            BuildMusic();

            var portraits = new Dictionary<string, Sprite>();
            foreach (var (card, player) in new[] { ("Haider", "Player1"), ("Abid", "Player2"), ("Areeba", "Player3") })
            {
                var s = RenderPortrait(card, player);
                if (s != null) portraits[card] = s;
            }

            var sel = EditorSceneManager.OpenScene(SelectionScene, OpenSceneMode.Single);
            foreach (var kv in portraits)
            {
                var go = sel.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Image>(true))
                            .FirstOrDefault(i => i.name == kv.Key + "Image");
                if (go == null) { log.Add("WARNING: " + kv.Key + "Image not found"); continue; }
                Undo.RecordObject(go, "Portrait");
                go.sprite = kv.Value;
                go.preserveAspect = true;
                EditorUtility.SetDirty(go);
                log.Add($"{kv.Key} card now shows {kv.Value.name}");
            }
            EditorSceneManager.MarkSceneDirty(sel);
            EditorSceneManager.SaveScene(sel);

            var menu = EditorSceneManager.OpenScene(MainMenuScene, OpenSceneMode.Single);
            foreach (var t in menu.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TMP_Text>(true)))
            {
                if (t.text != "CLOSE / CANCEL") continue;
                Undo.RecordObject(t, "Esc label");
                t.text = "PAUSE / CLOSE";
                EditorUtility.SetDirty(t);
                log.Add("Keyboard Controls: Esc = PAUSE / CLOSE");
            }
            EditorSceneManager.MarkSceneDirty(menu);
            EditorSceneManager.SaveScene(menu);
            AssetDatabase.SaveAssets();
            Report("menu_setup.txt", "Menu setup done");
        }

        // ------------------------------------------------------------------------------------------ music
        static void BuildMusic()
        {
            var imp = AssetImporter.GetAtPath(MusicPath) as AudioImporter;
            if (imp == null) { log.Add("WARNING: music file missing: " + MusicPath); return; }
            var s = imp.defaultSampleSettings;
            s.loadType = AudioClipLoadType.Streaming;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = 0.6f;
            imp.defaultSampleSettings = s;
            imp.forceToMono = true;
            imp.SaveAndReimport();

            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(MusicPath);
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
            var group = mixer ? mixer.FindMatchingGroups("Music").FirstOrDefault() : null;

            Directory.CreateDirectory(Path.GetDirectoryName(MusicPrefabPath));
            var go = new GameObject("W13_Music");
            var src = go.AddComponent<AudioSource>();
            src.clip = clip;
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            src.priority = 0;
            src.volume = 0.55f;
            src.outputAudioMixerGroup = group;
            PrefabUtility.SaveAsPrefabAsset(go, MusicPrefabPath);
            Object.DestroyImmediate(go);
            log.Add($"music: {MusicPath} -> {MusicPrefabPath} (group {(group ? group.name : "NONE")})");
        }

        // ------------------------------------------------------------------------------------------ portraits
        static Sprite RenderPortrait(string card, string player)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerDir + player + ".prefab");
            if (prefab == null) { log.Add("WARNING: missing " + player); return null; }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.11f, 0.12f, 0.14f);
            RenderSettings.fog = false;
            DynamicGI.UpdateEnvironment();

            var ch = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            ch.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, -14f, 0f));   // slight three-quarter turn
            var anim = ch.GetComponentInChildren<Animator>();
            if (anim != null)
            {
                anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                anim.Rebind();
                for (int i = 0; i < 12; i++) anim.Update(0.1f);   // settle into the idle pose
            }
            Transform head = anim != null && anim.isHuman ? anim.GetBoneTransform(HumanBodyBones.Head) : null;
            Vector3 h = head ? head.position : new Vector3(0f, 1.6f, 0f);

            // Frame: top of the hair near the top edge, shoulders and upper chest at the bottom.
            const float span = 0.80f, fov = 14f;
            float centreY = h.y + 0.40f - span * 0.5f;   // frame top 0.40 m above the head bone (room for hair)
            float dist = span * 0.5f / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
            var camGo = new GameObject("PortraitCamera");
            SceneManager.MoveGameObjectToScene(camGo, scene);
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = fov;
            cam.nearClipPlane = 0.1f; cam.farClipPlane = 20f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
            cam.allowHDR = false;
            var camData = cam.GetUniversalAdditionalCameraData();
            camData.renderPostProcessing = false;
            camData.renderShadows = true;
            camGo.transform.position = new Vector3(h.x, centreY + 0.08f, dist);
            camGo.transform.LookAt(new Vector3(h.x, centreY, 0f));

            Light(scene, "Key", new Vector3(28f, 160f, 0f), new Color(1f, 0.92f, 0.82f), 1.5f, true);
            Light(scene, "Rim", new Vector3(12f, 25f, 0f), new Color(0.95f, 0.28f, 0.26f), 2.6f, false);
            Light(scene, "RimL", new Vector3(18f, -35f, 0f), new Color(0.45f, 0.55f, 0.75f), 0.9f, false);
            Light(scene, "Fill", new Vector3(4f, 215f, 0f), new Color(0.55f, 0.65f, 0.85f), 0.35f, false);

            var desc = new RenderTextureDescriptor(Width, Height, RenderTextureFormat.ARGB32, 24)
            { sRGB = true, msaaSamples = 8 };
            var rt = new RenderTexture(desc);
            cam.targetTexture = rt;
            cam.Render();
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(Width, Height, TextureFormat.RGBA32, false, false);
            tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            cam.targetTexture = null;
            rt.Release();

            Vector2 headPx = cam.WorldToViewportPoint(h);
            Grade(tex, headPx);

            string path = PortraitDir + card + "_InGame.png";
            File.WriteAllBytes(Path.GetFullPath(path), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = false;
            ti.maxTextureSize = 2048;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.SaveAndReimport();
            log.Add($"{card}: rendered {player} -> {path} (head at {headPx.x:0.00},{headPx.y:0.00} of the frame, pose {(anim != null ? "idle" : "none")})");
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static void Light(Scene scene, string name, Vector3 euler, Color c, float intensity, bool shadows)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.rotation = Quaternion.Euler(euler);
            var l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = c;
            l.intensity = intensity;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        }

        /// <summary>
        /// Puts the render on a dark, slightly lit backdrop and gives it the same mood as the menu art:
        /// cool shadows, a soft glow behind the head, a strong vignette and fine film grain.
        /// </summary>
        static void Grade(Texture2D tex, Vector2 head)
        {
            var px = tex.GetPixels();
            var rng = new System.Random(13);
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                int i = y * Width + x;
                float u = x / (float)Width, v = y / (float)Height;
                // backdrop: near-black blue-grey, lifted behind the head
                float g = Mathf.Exp(-(((u - head.x) * (u - head.x)) / 0.09f + ((v - head.y - 0.02f) * (v - head.y - 0.02f)) / 0.16f));
                var bg = new Color(0.035f, 0.042f, 0.05f) + new Color(0.07f, 0.08f, 0.085f) * g;
                var c = px[i];
                float a = Mathf.Clamp01(c.a);
                var col = Color.Lerp(bg, new Color(c.r, c.g, c.b), a);
                // grade: slightly desaturated, cool shadows
                float lum = col.r * 0.299f + col.g * 0.587f + col.b * 0.114f;
                col = Color.Lerp(new Color(lum, lum, lum), col, 0.82f);
                col += new Color(-0.008f, 0.004f, 0.012f) * (1f - lum);
                // vignette
                float dx = (u - 0.5f) / 0.62f, dy = (v - 0.52f) / 0.7f;
                float vig = Mathf.Clamp01(1f - 0.62f * Mathf.Pow(dx * dx + dy * dy, 1.15f));
                col *= vig;
                // grain
                float n = ((float)rng.NextDouble() - 0.5f) * 0.035f;
                col += new Color(n, n, n);
                col.a = 1f;
                px[i] = col;
            }
            tex.SetPixels(px);
            tex.Apply();
        }

        // ------------------------------------------------------------------------------------------ QA
        [MenuItem("Ward 13/Tools/QA Settings Report (Play mode)")]
        static void SettingsReport()
        {
            log.Clear();
            log.Add($"scene: {SceneManager.GetActiveScene().name}   playing: {Application.isPlaying}   timeScale: {Time.timeScale}");
            log.Add($"saved  master {GameSettings.Master:0.00}  music {GameSettings.Music:0.00}  sfx {GameSettings.Sfx:0.00}  brightness {GameSettings.Brightness:0.00}  sensitivity {GameSettings.Sensitivity:0.00}");
            log.Add($"AudioListener.volume = {AudioListener.volume:0.00}");
            var mixer = GameSettings.Mixer ? GameSettings.Mixer : AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
            if (mixer != null)
            {
                mixer.GetFloat("MusicVolume", out float m);
                mixer.GetFloat("SFXVolume", out float s);
                log.Add($"mixer MusicVolume = {m:0.0} dB (expected {GameSettings.ToDb(GameSettings.Music):0.0})   SFXVolume = {s:0.0} dB (expected {GameSettings.ToDb(GameSettings.Sfx):0.0})");
            }
            var music = GameSettings.MusicSource;
            log.Add(music
                ? $"music: playing={music.isPlaying} time={music.time:0.0}s volume={music.volume:0.00} group={(music.outputAudioMixerGroup ? music.outputAudioMixerGroup.name : "none")}"
                : "music: no music player");
            foreach (var src in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                log.Add($"  source {src.name}: group={(src.outputAudioMixerGroup ? src.outputAudioMixerGroup.name : "none")} clip={(src.clip ? src.clip.name : "-")}");
            var prev = Object.FindFirstObjectByType<MenuBrightnessPreview>();
            if (prev) log.Add($"menu brightness layer colour = {prev.LayerColor}");
            foreach (var gb in Object.FindObjectsByType<GameplayBrightness>(FindObjectsSortMode.None))
            {
                var vol = gb.GetComponent<Volume>();
                if (vol && vol.profile && vol.profile.TryGet(out ColorAdjustments ca))
                    log.Add($"gameplay exposure = {ca.postExposure.value:0.00} EV (volume weight {vol.weight:0.00}, priority {vol.priority})");
            }
            var tpc = Object.FindFirstObjectByType<ThirdPersonCamera>();
            if (tpc) log.Add($"camera mouseSensitivity = {tpc.mouseSensitivity:0.000} (0.15 x {Mathf.Lerp(1f / 3f, 5f / 3f, GameSettings.Sensitivity):0.00})");
            Report("settings_report.txt", "Settings report");
        }

        static void Report(string file, string title)
        {
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../CharacterWork"));
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, file), title + "\n" + string.Join("\n", log) + "\n");
            Debug.Log($"[Ward 13] {title}:\n" + string.Join("\n", log));
        }
    }
}
#endif
