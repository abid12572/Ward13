using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Ward13.Story
{
    /// <summary>
    /// Plays a video over the whole screen, then runs what comes next. Space, Enter or Esc skips it.
    /// The videos are in Resources/Cutscenes:
    ///  - "Intro" plays once when the game starts in the main menu;
    ///  - "Crash_Haider", "Crash_Areeba" and "Crash_Abid" play after the character was chosen (CharacterSelectionManager);
    ///  - "Elevator" plays after button 13 was pressed (ElevatorPanel).
    /// </summary>
    public class Cutscene : MonoBehaviour
    {
        public static bool Playing { get; private set; }

        VideoPlayer player;
        CanvasGroup group;
        RawImage screen;
        TextMeshProUGUI hint;
        RenderTexture picture;
        Action whenDone;
        bool finished;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetFlag() => Playing = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void PlayIntro()
        {
            if (SceneManager.GetActiveScene().name == "MainMenu") Play("Intro", null);
        }

        /// <summary>Plays a video by name. If it is missing, the game simply goes on.</summary>
        public static void Play(string video, Action whenDone)
        {
            if (Playing) return;
            var clip = Resources.Load<VideoClip>("Cutscenes/" + video);
            if (clip == null)
            {
                Debug.LogWarning("Cutscene not found: " + video);
                whenDone?.Invoke();
                return;
            }
            Playing = true;
            var cutscene = new GameObject("Cutscene " + video).AddComponent<Cutscene>();
            cutscene.whenDone = whenDone;
            cutscene.StartCoroutine(cutscene.Run(clip));
        }

        IEnumerator Run(VideoClip clip)
        {
            BuildScreen(clip);
            CursorLockMode cursor = Cursor.lockState;
            Cursor.visible = false;
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);     // Space must not press a button behind the video

            player.Prepare();
            for (float t = 0f; !player.isPrepared && !finished && t < 6f; t += Time.unscaledDeltaTime) yield return null;
            if (player.isPrepared)
            {
                player.Play();
                while (player.frame < 1 && !finished) yield return null;
                screen.enabled = true;
            }
            else finished = true;                      // this computer cannot play the video

            while (!finished)
            {
                if (GameSettings.MusicSource) GameSettings.MusicSource.mute = true;       // the video has its own sound
                Keyboard keys = Keyboard.current;
                if (keys != null && (keys.spaceKey.wasPressedThisFrame || keys.enterKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame)) finished = true;
                yield return null;
            }

            player.Stop();
            screen.enabled = hint.enabled = false;     // black
            if (GameSettings.MusicSource) GameSettings.MusicSource.mute = false;
            Cursor.lockState = cursor;
            Cursor.visible = true;
            Playing = false;
            if (whenDone != null) { whenDone(); yield break; }     // loads the next scene, the black screen goes away with this one

            for (group.alpha = 1f; group.alpha > 0f; group.alpha -= Time.unscaledDeltaTime) yield return null;
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            Playing = false;
            if (picture) picture.Release();
        }

        void BuildScreen(VideoClip clip)
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32500;               // above everything else
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            gameObject.AddComponent<GraphicRaycaster>();           // so the buttons behind it cannot be clicked
            group = gameObject.AddComponent<CanvasGroup>();

            Full(new GameObject("Black", typeof(Image))).GetComponent<Image>().color = Color.black;

            picture = new RenderTexture((int)clip.width, (int)clip.height, 0);
            screen = Full(new GameObject("Video", typeof(RawImage), typeof(AspectRatioFitter))).GetComponent<RawImage>();
            screen.texture = picture;
            screen.enabled = false;
            var fit = screen.GetComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = (float)clip.width / clip.height;

            hint = Full(new GameObject("Skip", typeof(TextMeshProUGUI))).GetComponent<TextMeshProUGUI>();
            hint.text = "[SPACE]  skip";
            hint.fontSize = 24;
            hint.color = new Color(1f, 1f, 1f, 0.55f);
            hint.alignment = TextAlignmentOptions.BottomRight;
            hint.margin = new Vector4(0, 0, 40, 28);
            hint.raycastTarget = false;

            var sound = gameObject.AddComponent<AudioSource>();
            player = gameObject.AddComponent<VideoPlayer>();
            player.playOnAwake = false;
            player.source = VideoSource.VideoClip;
            player.clip = clip;
            player.renderMode = VideoRenderMode.RenderTexture;
            player.targetTexture = picture;
            player.audioOutputMode = VideoAudioOutputMode.AudioSource;
            player.EnableAudioTrack(0, true);
            player.SetTargetAudioSource(0, sound);
            player.loopPointReached += _ => finished = true;
            player.errorReceived += (_, message) => { Debug.LogWarning("Cutscene: " + message); finished = true; };
        }

        GameObject Full(GameObject go)
        {
            var rt = (RectTransform)go.transform;
            rt.SetParent(transform, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return go;
        }
    }
}
