#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Ward13.Horror;
using Ward13.Level2;
using Ward13.Story;

namespace Ward13.EditorTools
{
    /// <summary>Rides the elevator from the hospital to Ward 13 with each character. Results: CharacterWork/ward13_shots/elevatortest.txt</summary>
    static class Ward13ElevatorTest
    {
        const string Key = "W13_ElevatorTest";
        static IEnumerator<bool> test;
        static StringBuilder log;

        [MenuItem("Ward 13/Tools/Play Test Elevator (automatic)")]
        static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene("Assets/_Ward13/Scenes/Hospital_V2.unity");
            SessionState.SetInt(Key, 1); EditorApplication.EnterPlaymode();
        }

        [InitializeOnLoadMethod]
        static void Hook() => EditorApplication.update += () =>
        {
            int step = SessionState.GetInt(Key, 0);
            if (step == 2 && !EditorApplication.isPlayingOrWillChangePlaymode) { SessionState.SetInt(Key, 0); EditorSceneManager.OpenScene("Assets/_Ward13/Scenes/Ward13.unity"); return; }
            if (step != 1 || !EditorApplication.isPlaying) return;
            if (test == null) { log = new StringBuilder(); Application.logMessageReceived += (m, st, t) => { if (t != LogType.Log) log.AppendLine($"[{t}] {m.Split('\n')[0]}"); }; test = Steps(); }
            bool more; try { more = test.MoveNext(); } catch (System.Exception e) { log.AppendLine("EXCEPTION " + e); more = false; }
            if (more) return;
            test = null; Application.runInBackground = false; HospitalStory.IsNight = false; CharacterSelectionManager.SelectedCharacter = null; SessionState.SetInt(Key, 2);
            File.WriteAllText(Path.Combine(Ward13Level2Check.Dir, "elevatortest.txt"), log.ToString());
            EditorApplication.ExitPlaymode();
        };

        static void Check(string what, bool ok, string more = "") => log.AppendLine($"{(ok ? "PASS" : "FAIL")}  {what}  {more}");

        static IEnumerator<bool> Steps()
        {
            Application.runInBackground = true;
            foreach (string who in new[] { "Haider", "Abid", "Areeba" })
            {
                CharacterSelectionManager.SelectedCharacter = who;
                HospitalStory.IsNight = false;
                SceneManager.LoadScene("Hospital_V2");
                float t = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t < 4) yield return true;
                HospitalStory.IsNight = true;
                Object.FindFirstObjectByType<ElevatorPanel>().Press13();
                t = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t < 20 && SceneManager.GetActiveScene().name != "Ward13") yield return true;
                Check($"{who}: button 13 loads Ward 13", SceneManager.GetActiveScene().name == "Ward13", $"after {Time.realtimeSinceStartup - t:0.0} s");
                t = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t < 4.5f) yield return true;
                var move = Object.FindFirstObjectByType<ThirdPersonMovement>();
                Check($"{who}: player is there, screen is clear, opening plays", move && ScreenFader.Instance.Alpha < .01f && DialogueUI.IsOpen, move ? $"{move.name} at {move.transform.position}" : "no player");
                ScreenCapture.CaptureScreenshot(Path.Combine(Ward13Level2Check.Dir, $"l_{who}_ui.png"));
                t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < 1) yield return true;
                typeof(DialogueUI).GetMethod("Close", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(DialogueUI.Instance, null);
                t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < 1.5f) yield return true;
                int prints = Object.FindFirstObjectByType<WardGuide>().GetComponentsInChildren<Renderer>().Count(r => r.enabled);
                Check($"{who}: can move, footprints are shown", move && move.enabled && !PlayerFreeze.Frozen && Time.timeScale == 1 && prints > 5, $"{prints} prints, walk {move.walkSpeed:0.00} run {move.sprintSpeed:0.00} m/s");
            }
        }
    }
}
#endif
