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
    /// Looks at the animations without playing: draws 8 frames of every character + clip next to each other and measures
    /// how fast the feet really travel, so the walking speed can be matched (no sliding). Reads only, changes nothing.
    /// </summary>
    static class Ward13AnimationCheck
    {
        const string Models = "Assets/_Ward13/Models/Characters", Mixamo = "Assets/_Ward13/Animations/Mixamo";

        static readonly (string model, string clip)[] List =
        {
            ("DrHale", "DrHale/Hale_Idle"), ("DrHale", "DrHale/Hale_StalkWalk_InPlace"), ("DrHale", "Shared/Walk_InPlace"), ("DrHale", "Shared/Run_InPlace"), ("DrHale", "Locomotion/W13_Run_InPlace"),
            ("DrHale", "DrHale/Hale_Catch"), ("DrHale", "DrHale/Hale_Search"), ("BurnedNurse", "BurnedNurse/Nurse_PushWalk_InPlace"),
            ("CrawlingPatient", "CrawlingPatient/Crawler_FastCrawl_InPlace"), ("CrawlingPatient", "CrawlingPatient/Crawler_Crawl_InPlace"), ("CrawlingPatient", "CrawlingPatient/Crawler_SlowCrawl_InPlace"),
            ("Patient27_Adam", "Patient27/Adam_CreepyIdle"), ("Patient27_Adam", "Patient27/Adam_StareIdle"),
            ("Kareem_Guard", "NPC/NPC_TalkingStanding"), ("NurseSara", "NPC/NPC_Idle"), ("DrFarhanMalik", "NPC/NPC_TalkingStanding"), ("MrRahim", "NPC/NPC_SittingIdle"), ("Ayesha_Visitor", "NPC/NPC_SittingIdle"),
        };

        [MenuItem("Ward 13/Tools/Check Animations (pictures + speeds)")]
        static void Run()
        {
            job = Steps();
            EditorApplication.update += Next;
        }

        static IEnumerator<bool> job;

        static void Next()
        {
            EditorApplication.QueuePlayerLoopUpdate();
            bool more = false;
            try { more = job.MoveNext(); } catch (System.Exception e) { File.WriteAllText(Path.Combine(Ward13Level2Check.Dir, "animations.txt"), e.ToString()); }
            if (!more) EditorApplication.update -= Next;
        }

        static IEnumerator<bool> Steps()
        {
            var sb = new StringBuilder();
            var far = new Vector3(60, 0, 72);
            var camGo = new GameObject("QA_Cam");
            var cam = camGo.AddComponent<Camera>(); cam.GetUniversalAdditionalCameraData().renderPostProcessing = false; cam.nearClipPlane = .05f; cam.cullingMask = ~0; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.35f, .37f, .4f); cam.fieldOfView = 13f; cam.farClipPlane = 60;
            var sun = new GameObject("QA_Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.6f; sun.transform.rotation = Quaternion.Euler(35, 40, 0);
            bool fog = RenderSettings.fog; RenderSettings.fog = false;
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube); floor.transform.position = far + Vector3.down * .05f; floor.transform.localScale = new Vector3(40, .1f, 40);
            foreach (var (model, file) in List)
            {
                var clip = AssetDatabase.LoadAllAssetsAtPath($"{Mixamo}/{file}.fbx").OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"{Models}/{model}/{model}_rigged.fbx");
                if (!clip || !asset) { sb.AppendLine("MISSING " + model + " " + file); continue; }
                string name = $"a_{model}_{file.Substring(file.IndexOf('/') + 1)}";
                var made = new List<GameObject>();
                for (int i = 0; i < 8; i++)
                {
                    var go = Object.Instantiate(asset); made.Add(go);
                    go.transform.SetPositionAndRotation(far + new Vector3(i * 1.7f - 6f, 0, 0), Quaternion.Euler(0, 65, 0));
                    clip.SampleAnimation(go, clip.length * i / 8f); go.transform.SetPositionAndRotation(far + new Vector3(i * 1.7f - 6f, 0, 0), Quaternion.Euler(0, 65, 0));
                }
                foreach (var go in made.ToArray())
                    foreach (var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>())
                    {
                        var mesh = new Mesh(); skin.BakeMesh(mesh, true);
                        var still = new GameObject("Still");
                        still.transform.SetPositionAndRotation(skin.transform.position, skin.transform.rotation); still.transform.localScale = skin.transform.lossyScale;
                        still.AddComponent<MeshFilter>().sharedMesh = mesh; still.AddComponent<MeshRenderer>().sharedMaterials = skin.sharedMaterials;
                        skin.enabled = false; made.Add(still);
                    }
                camGo.transform.SetPositionAndRotation(far + new Vector3(0, .95f, -9.6f), Quaternion.identity);
                for (int wait = 0; wait < 4; wait++) yield return true;
                Shot(cam, 1960, 300, name);
                foreach (var go in made) Object.DestroyImmediate(go);
                sb.AppendLine($"{model,-16} {file,-44} length {clip.length:0.00}s loop {clip.isLooping}  {Speed(asset, clip, far)}");
            }
            RenderSettings.fog = fog;
            Object.DestroyImmediate(camGo); Object.DestroyImmediate(sun.gameObject); Object.DestroyImmediate(floor);
            File.WriteAllText(Path.Combine(Ward13Level2Check.Dir, "animations.txt"), sb.ToString());
        }

        /// <summary>Speed the body would need so that the foot on the ground stands still.</summary>
        static string Speed(GameObject asset, AnimationClip clip, Vector3 at)
        {
            var go = Object.Instantiate(asset, at, Quaternion.identity);
            var an = go.GetComponent<Animator>();
            var parts = new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot, HumanBodyBones.LeftHand, HumanBodyBones.RightHand }.Select(an.GetBoneTransform).ToArray();
            const int n = 90; float dt = clip.length / n;
            var pos = new Vector3[4, n + 1]; float hipLow = 9, hipHigh = -9, low = 9;
            var hips = an.GetBoneTransform(HumanBodyBones.Hips);
            for (int k = 0; k <= n; k++)
            {
                clip.SampleAnimation(go, k * dt); go.transform.SetPositionAndRotation(at, Quaternion.identity);
                for (int p = 0; p < 4; p++) { pos[p, k] = parts[p].position - at; low = Mathf.Min(low, pos[p, k].y); }
                hipLow = Mathf.Min(hipLow, hips.position.y); hipHigh = Mathf.Max(hipHigh, hips.position.y);
            }
            string Of(int a, int b)
            {
                var x = new List<float>(); var z = new List<float>(); float floor = 9;
                for (int p = a; p <= b; p++) for (int k = 0; k <= n; k++) floor = Mathf.Min(floor, pos[p, k].y);
                for (int p = a; p <= b; p++) for (int k = 0; k < n; k++) if (pos[p, k].y < floor + .035f && pos[p, k + 1].y < floor + .035f)
                    { x.Add(-(pos[p, k + 1].x - pos[p, k].x) / dt); z.Add(-(pos[p, k + 1].z - pos[p, k].z) / dt); }
                x.Sort(); z.Sort();
                return z.Count == 0 ? "-" : $"forward {z[z.Count / 2]:0.00} sideways {x[x.Count / 2]:0.00}";
            }
            string s = $"foot speed {Of(0, 1)} m/s, hand speed {Of(2, 3)} m/s, hips {hipLow:0.00}-{hipHigh:0.00} m, lowest foot/hand bone {low:0.00}, body scale {an.humanScale:0.00}";
            Object.DestroyImmediate(go);
            return s;
        }

        static void Shot(Camera cam, int w, int h, string file) => Ward13Level2Check.Save(cam, w, h, file);
    }
}
#endif
