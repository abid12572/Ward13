#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Checks Level 2 without playing: takes pictures and tests that a player-sized capsule can walk from the
    /// elevator to every room (doors count as open). Results go to CharacterWork/ward13_shots.
    /// </summary>
    static class Ward13Level2Check
    {
        internal static string Dir => Path.GetFullPath("../CharacterWork/ward13_shots");

        [MenuItem("Ward 13/Tools/Check Ward 13 (pictures + walk test)")]
        static void Run()
        {
            Directory.CreateDirectory(Dir);
            var sb = new StringBuilder();
            Physics.SyncTransforms();
            WalkTest(sb);
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                if (r.sharedMaterials.Any(m => !m || !m.shader || m.shader.name.Contains("Error") || !m.shader.isSupported)) sb.AppendLine("BAD MATERIAL " + r.name);
            foreach (var g in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g.gameObject) > 0) sb.AppendLine("MISSING SCRIPT " + g.name);
            var sh = Shader.Find("Ward13/World Dirt Lit");
            foreach (var m in ShaderUtil.GetShaderMessages(sh)) sb.AppendLine($"SHADER {m.severity}: {m.message} line {m.line}");

            var go = new GameObject("QA") { hideFlags = HideFlags.HideAndDontSave };
            var cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.fieldOfView = 65; cam.nearClipPlane = .05f; cam.farClipPlane = 90;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            foreach (var line in File.ReadAllLines(Path.Combine(Dir, "views.txt")))
            {
                var p = line.Split(' ');
                if (p.Length < 7) continue;
                float N(int i) => float.Parse(p[i], System.Globalization.CultureInfo.InvariantCulture);
                Vector3 eye = new Vector3(N(1), N(2), N(3)), look = new Vector3(N(4), N(5), N(6));
                go.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye));
                Save(cam, 960, 540, p[0]);
            }
            var fog = RenderSettings.fog; var amb = RenderSettings.ambientLight;
            RenderSettings.fog = false; RenderSettings.ambientLight = Color.white * .7f;
            cam.orthographic = true; cam.orthographicSize = 12.6f; cam.nearClipPlane = .1f; cam.farClipPlane = 10;
            for (int i = 0; i < 4; i++)
            {
                go.transform.SetPositionAndRotation(new Vector3(0, 3.05f, 15 + i * 38), Quaternion.Euler(90, 90, 0));
                Save(cam, 1500, 945, "plan_" + i);
            }
            RenderSettings.fog = fog; RenderSettings.ambientLight = amb;
            Object.DestroyImmediate(go);
            File.WriteAllText(Path.Combine(Dir, "report.txt"), sb.ToString());
        }

        static void WalkTest(StringBuilder sb)
        {
            const float cell = .1f;
            var seen = new HashSet<(int, int)>(); var open = new Queue<(int, int)>();
            var hits = new Collider[24];
            bool Free(int i, int j)
            {
                var p = new Vector3(i * cell, 0, j * cell);
                int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * .72f, p + Vector3.up * 1.5f, .4f, hits, ~0, QueryTriggerInteraction.Ignore);
                for (int k = 0; k < n; k++) if (hits[k].GetComponentInParent<IInteractable>() == null) return false;
                return Physics.Raycast(p + Vector3.up, Vector3.down, 1.3f);
            }
            open.Enqueue((0, 16)); seen.Add((0, 16));
            while (open.Count > 0)
            {
                var (i, j) = open.Dequeue();
                foreach (var (a, b) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    if (!seen.Contains((i + a, j + b)) && Mathf.Abs(i + a) < 160 && Free(i + a, j + b)) { seen.Add((i + a, j + b)); open.Enqueue((i + a, j + b)); }
            }
            sb.AppendLine($"walkable cells {seen.Count}, farthest z {seen.Max(s => s.Item2) * cell:0.0}, west {seen.Min(s => s.Item1) * cell:0.0}, east {seen.Max(s => s.Item1) * cell:0.0}");
            foreach (var d in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => (t.name.StartsWith("Door_") && t.parent.name == "Walls") || t.name == "PF_Door_Single_Wood_2m"))
            {
                float s = Mathf.Sign(d.position.x), z = d.position.z;
                int inside = seen.Count(c => c.Item1 * cell * s > 2.6f && Mathf.Abs(c.Item2 * cell - z) < 2.4f);
                bool through = seen.Any(c => Mathf.Abs(c.Item1 * cell - d.position.x) < .15f && Mathf.Abs(c.Item2 * cell - z) < .8f);
                sb.AppendLine($"{d.name} x{d.position.x:0.0} z{z:0.0}: through door {(through ? "yes" : "NO")}, floor inside {inside * cell * cell:0.0} m2");
            }
        }

        internal static void Save(Camera cam, int w, int h, string file)
        {
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var req = new RenderPipeline.StandardRequest { destination = rt };
            RenderPipeline.SubmitRenderRequest(cam, req);
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(Path.Combine(Dir, file + ".jpg"), tex.EncodeToJPG(88));
            Object.DestroyImmediate(tex); rt.Release();
        }

        // ------------------------------------------------------------ Play mode test
        [MenuItem("Ward 13/Tools/Play Test Ward 13 (automatic)")]
        static void PlayTest() { SessionState.SetBool("W13_PlayTest", true); EditorApplication.EnterPlaymode(); }

        static IEnumerator<bool> test;
        static StringBuilder log;

        [InitializeOnLoadMethod]
        static void Hook() => EditorApplication.update += () =>
        {
            if (!SessionState.GetBool("W13_PlayTest", false) || !EditorApplication.isPlaying) return;
            if (test == null) { log = new StringBuilder(); Application.logMessageReceived += (m, st, t) => { if (t != LogType.Log) log.AppendLine($"[{t}] {m.Split('\n')[0]}"); }; test = Steps(); }
            bool more; try { more = test.MoveNext(); } catch (System.Exception e) { log.AppendLine("EXCEPTION " + e); more = false; }
            if (more) return;
            test = null; Application.runInBackground = false; SessionState.SetBool("W13_PlayTest", false);
            File.WriteAllText(Path.Combine(Dir, "playtest.txt"), log.ToString());
            EditorApplication.ExitPlaymode();
        };

        static IEnumerator<bool> Steps()
        {
            Application.runInBackground = true;
            var intro = Object.FindFirstObjectByType<Ward13.Level2.WardIntro>(); if (intro) { intro.StopAllCoroutines(); intro.enabled = false; }
            float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < 4) yield return true;
            var move = Object.FindFirstObjectByType<ThirdPersonMovement>();
            if (!move) { log.AppendLine("NO PLAYER SPAWNED"); yield break; }
            log.AppendLine($"player {move.name} at {move.transform.position}, camera target {(Camera.main.GetComponent<ThirdPersonCamera>().target ? "ok" : "MISSING")}");
            var body = move.GetComponent<CharacterController>(); move.enabled = false;
            Save(Camera.main, 960, 540, "play_start");
            int frames = 0; float worst = 0, began = Time.realtimeSinceStartup;
            foreach (var (x, z, door) in new[] { (0f, 15f, "PatientRoom01"), (-6f, 15f, ""), (0f, 15f, ""), (0f, 43.5f, "STAFF LOCKERS"), (-5f, 43.5f, ""), (0f, 43.5f, ""), (0f, 64.5f, "CONTROL ROOM"),
                (7f, 64.5f, ""), (7f, 71f, ""), (7f, 76.5f, ""), (4f, 78f, "WARD"), (0f, 78f, ""), (0f, 104.5f, "DR. V. HALE"), (-4.4f, 104.5f, ""), (0f, 104.5f, ""), (0f, 118.5f, "GENERATOR"), (4.2f, 118.5f, ""), (0f, 118.5f, ""), (0f, 141f, "") })
            {
                float start = Time.realtimeSinceStartup, best = 999, bestAt = start;
                while (true)
                {
                    var d = new Vector3(x - body.transform.position.x, 0, z - body.transform.position.z);
                    if (d.magnitude < .15f) break;
                    if (d.magnitude < best - .05f) { best = d.magnitude; bestAt = Time.realtimeSinceStartup; }
                    if (Time.realtimeSinceStartup - bestAt > 2.5f) { log.AppendLine($"STUCK at {body.transform.position} going to {x},{z}"); body.enabled = false; body.transform.position = new Vector3(x, body.transform.position.y, z); body.enabled = true; break; }
                    // walk around things standing in the way, like a player would
                    var dir = d.normalized;
                    if (d.magnitude > 1.2f) foreach (float a in new[] { 0f, 25f, -25f, 50f, -50f, 75f, -75f })
                    {
                        var q = Quaternion.Euler(0, a, 0) * d.normalized;
                        if (!Physics.CapsuleCast(body.transform.TransformPoint(body.center) + Vector3.down * .4f, body.transform.TransformPoint(body.center) + Vector3.up * .5f, .42f, q, .9f, ~LayerMask.GetMask("Player"), QueryTriggerInteraction.Ignore)) { dir = q; break; }
                    }
                    body.transform.rotation = Quaternion.LookRotation(d);
                    body.Move((dir * 7f + Vector3.down * 3f) * Time.deltaTime);
                    frames++; worst = Mathf.Max(worst, Time.unscaledDeltaTime);
                    yield return true;
                }
                log.AppendLine($"reached {body.transform.position:0.0}");
                if (door != "")
                {
                    var frame = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).First(t => door == "PatientRoom01" ? t.name == "PF_Door_Single_Wood_2m" : t.name == "Door_" + door);
                    var it = frame.GetComponentInChildren<IInteractable>(); it.Interact();
                    float w = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - w < 2f) yield return true;
                    log.AppendLine($"opened door {door}");
                }
                if (Mathf.Abs(x) > 4 || z > 140) Save(Camera.main, 960, 540, $"play_{(int)z}_{(int)x}");
            }
            log.AppendLine($"average {frames / (Time.realtimeSinceStartup - began - 14):0} fps while walking (roughly), slowest frame {worst * 1000:0} ms");
        }
    }
}
#endif
