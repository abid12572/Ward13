#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Ward13.Story;

namespace Ward13.EditorTools
{
    /// <summary>
    /// QA pictures of the hospital level without playing: one shot of every easter egg from where a player would
    /// stand, and a top-down map with the guide-line routes drawn on it. Saved to CharacterWork/shots.
    /// </summary>
    public static class Ward13LevelShots
    {
        static string OutDir => Path.GetFullPath("../CharacterWork/shots");

        [MenuItem("Ward 13/Tools/Capture Level Shots (eggs + route map)")]
        static void Run()
        {
            Directory.CreateDirectory(OutDir);
            var report = new List<string>();
            var camGo = new GameObject("QA Shot Camera") { hideFlags = HideFlags.HideAndDontSave };
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            cam.nearClipPlane = 0.05f;
            try
            {
                // ---- easter eggs and signs ----
                foreach (var c in Object.FindObjectsByType<CaptionInteractable>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                {
                    var col = c.GetComponent<Collider>();
                    Vector3 target = col ? col.bounds.center : c.transform.position;
                    if (!BestView(target, c.transform, out Vector3 eye)) report.Add($"{c.name}: no clear view found");
                    cam.transform.position = eye;
                    cam.transform.rotation = Quaternion.LookRotation(target - eye);
                    Save(cam, 960, 540, c.name + ".png");
                    report.Add($"{c.name}: at {target}  (egg: {c.isEasterEgg})");
                }

                // ---- NPCs (run in Play mode to see the real poses) ----
                foreach (var npc in Object.FindObjectsByType<NPCInteractable>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                {
                    Vector3 target = npc.transform.position + Vector3.up * 1.0f;
                    Vector3 eye = target + npc.transform.forward * 2.2f + npc.transform.right * 0.8f + Vector3.up * 0.4f;
                    cam.transform.position = eye;
                    cam.transform.rotation = Quaternion.LookRotation(target - eye);
                    Save(cam, 960, 540, "NPC_" + npc.npcId + (Application.isPlaying ? "_play" : "") + ".png");
                }

                // ---- top-down map with routes ----
                var story = Object.FindFirstObjectByType<HospitalStory>();
                var lines = new List<GameObject>();
                if (story)
                {
                    var stops = new List<Vector3>();
                    var sp = GameObject.Find("PlayerSpawnPoint");
                    if (sp) stops.Add(sp.transform.position);
                    foreach (var t in new Transform[] { story.sara ? story.sara.transform : null, story.malik ? story.malik.transform : null,
                                 story.rahim ? story.rahim.transform : null, story.ayesha ? story.ayesha.transform : null, story.saraNurseStation,
                                 story.kareem ? story.kareem.transform : null, story.bed, story.elevatorPoint })
                        if (t) stops.Add(t.position);
                    var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color"));
                    var colors = new[] { Color.cyan, Color.yellow, Color.magenta, Color.green, new Color(1f, 0.5f, 0f), Color.red, Color.white, Color.blue };
                    var path = new NavMeshPath();
                    for (int i = 0; i + 1 < stops.Count; i++)
                    {
                        if (!StoryGuide.SampleFloor(stops[i], out var a) || !StoryGuide.SampleFloor(stops[i + 1], out var b)) continue;
                        NavMesh.CalculatePath(a, b, NavMesh.AllAreas, path);
                        var go = new GameObject("QA Route " + i) { hideFlags = HideFlags.HideAndDontSave };
                        var lr = go.AddComponent<LineRenderer>();
                        var m = new Material(mat) { color = colors[i % colors.Length] };
                        m.SetColor("_BaseColor", colors[i % colors.Length]);
                        lr.sharedMaterial = m;
                        lr.widthMultiplier = 0.35f;
                        lr.alignment = LineAlignment.TransformZ;
                        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                        lr.positionCount = path.corners.Length;
                        for (int k = 0; k < path.corners.Length; k++) lr.SetPosition(k, path.corners[k] + Vector3.up * 0.3f);
                        lines.Add(go);
                    }
                }
                cam.orthographic = true;
                cam.orthographicSize = 26f;
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 10f;
                cam.transform.position = new Vector3(0f, 2.3f, 2f);       // below the ceiling, looking down
                cam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                Save(cam, 1600, 1600, "_RouteMap.png");
                foreach (var g in lines) Object.DestroyImmediate(g);
            }
            finally { Object.DestroyImmediate(camGo); }
            File.WriteAllText(Path.Combine(OutDir, "_shots.txt"), string.Join("\n", report));
            Debug.Log("[Ward 13] Level shots saved to " + OutDir);
        }

        [MenuItem("Ward 13/Tools/QA Skip To Night (Play mode)")]
        static void SkipToNight() { var s = Object.FindFirstObjectByType<HospitalStory>(); if (Application.isPlaying && s) s.SkipToNight(); }

        [MenuItem("Ward 13/Tools/QA Press 13 (Play mode)")]
        static void Press13() { var e = Object.FindFirstObjectByType<ElevatorPanel>(); if (Application.isPlaying && e) e.Press13(); }

        /// <summary>A spot 1.4-2.2 m away at eye height from which the object is not hidden behind a wall.</summary>
        static bool BestView(Vector3 target, Transform obj, out Vector3 eye)
        {
            eye = target + Vector3.back * 1.8f + Vector3.up * 0.5f;
            float best = -1f;
            bool found = false;
            for (int k = 0; k < 16; k++)
            {
                Vector3 dir = Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward;
                foreach (float d in new[] { 1.6f, 2.2f, 1.2f })
                {
                    Vector3 e = target + dir * d;
                    e.y = Mathf.Max(target.y + 0.45f, 1.55f);
                    if (Physics.Linecast(e, target, out var hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                        !hit.transform.IsChildOf(obj) && hit.distance < Vector3.Distance(e, target) - 0.25f) continue;
                    if (Physics.CheckSphere(e, 0.2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;
                    float score = d == 1.6f ? 2f : 1f;
                    if (score > best) { best = score; eye = e; found = true; }
                }
            }
            return found;
        }

        static void Save(Camera cam, int w, int h, string file)
        {
            var rt = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.ARGB32);
            var req = new RenderPipeline.StandardRequest { destination = rt };
            if (RenderPipeline.SupportsRenderRequest(cam, req)) RenderPipeline.SubmitRenderRequest(cam, req);
            else { cam.targetTexture = rt; cam.Render(); cam.targetTexture = null; }
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(OutDir, file), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }
}
#endif
