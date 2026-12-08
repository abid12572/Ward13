#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using Ward13.Tools;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Imports the Mixamo-rigged Tripo characters and drops a moving preview into the open scene.
    /// Menu: Ward 13 > 3. Import Rigged Characters, then Ward 13 > 4. Character Preview (current scene).
    /// Works on every Assets/_Ward13/Models/Characters/&lt;Name&gt;/&lt;Name&gt;_rigged.fbx.
    /// </summary>
    public static class Ward13CharacterSetup
    {
        const string CharactersRoot = "Assets/_Ward13/Models/Characters";
        const string MixamoRoot = "Assets/_Ward13/Animations/Mixamo";
        const string PreviewControllerPath = MixamoRoot + "/Shared/Character_LocomotionPreview.controller";

        // Target standing height in metres (art direction brief: adults 1.60-1.85 m, Hale about 1.90 m).
        static readonly Dictionary<string, float> TargetHeights = new Dictionary<string, float>
        {
            { "Player1", 1.75f }, { "Player2", 1.78f }, { "Player3", 1.62f }, { "DrHale", 1.90f },
            { "Patient27_Adam", 1.72f }, { "BurnedNurse", 1.62f }, { "CrawlingPatient", 1.70f },
            { "Kareem_Guard", 1.80f }, { "NurseSara", 1.60f }, { "DrFarhanMalik", 1.74f },
            { "MrRahim", 1.68f }, { "Ayesha_Visitor", 1.60f },
        };

        // ---------- Step 3: Humanoid avatar, real-world height, textures pulled out of the FBX ----------
        [MenuItem("Ward 13/3. Import Rigged Characters (Humanoid + height + textures)")]
        public static void ImportRiggedCharacters()
        {
            string[] paths = AssetDatabase.FindAssets("t:Model", new[] { CharactersRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.EndsWith("_rigged.fbx"))
                .ToArray();

            if (paths.Length == 0)
            {
                EditorUtility.DisplayDialog("Ward 13", "No *_rigged.fbx files found under " + CharactersRoot, "OK");
                return;
            }

            var report = new List<string>();
            foreach (string path in paths)
            {
                string name = Path.GetFileNameWithoutExtension(path).Replace("_rigged", "");
                var importer = (ModelImporter)AssetImporter.GetAtPath(path);

                // Pass 1 (Generic, scale 1): only used to measure the real height.
                // The Humanoid avatar is built AFTER scaling, otherwise it keeps the old bone lengths
                // and the hips fly off ("Avatar Rig Configuration mis-match").
                importer.animationType = ModelImporterAnimationType.Generic;
                importer.importAnimation = false;           // T-pose only; clips come from Animations/Mixamo
                importer.useFileScale = true;
                importer.globalScale = 1f;
                importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription; // URP Lit
                importer.SaveAndReimport();

                // Textures: pull the embedded maps out so materials and the normal map can be edited.
                string texFolder = Path.GetDirectoryName(path).Replace('\\', '/') + "/Textures";
                if (!AssetDatabase.IsValidFolder(texFolder))
                    AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), "Textures");
                importer.ExtractTextures(texFolder);
                AssetDatabase.Refresh();
                MarkNormalMaps(texFolder);

                // Height: measure at scale 1, then scale to the target height.
                float measured = MeasureHeight(path);
                float target = TargetHeights.TryGetValue(name, out float t) ? t : 1.75f;
                if (measured > 0.01f) importer.globalScale = target / measured;

                // Pass 2: fresh Humanoid avatar at the final size (empty description = Unity auto-maps the Mixamo bones).
                importer.humanDescription = new HumanDescription();
                importer.animationType = ModelImporterAnimationType.Human;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.SaveAndReimport();

                // Pass 2b: keep the toes MAPPED (Unity uses the toe bone to work out which way each foot points;
                // without it one foot twisted outward when it flexed during the run) but LOCK their bend to ~0:
                // Tripo shoes are solid blocks weighted partly to the toe bone, and bending it folds the shoe in half.
                HumanDescription hd = importer.humanDescription;
                hd.human = LockToes(hd.human);
                // Shoulder fix chosen by A/B test (see Ward13ShoulderLab): limit how far the upper arms drop.
                hd = Ward13ShoulderLab.Apply(hd, Ward13ShoulderLab.GameDefault);
                importer.humanDescription = hd;
                importer.SaveAndReimport();

                // Pass 3: Mixamo rigs made from Tripo meshes get their avatar rest pose stored at a
                // wildly wrong size (hips ~1e8 too far up), which throws the body off-screen in Play mode.
                // Rewrite the rest pose from the model's real bone transforms.
                FixAvatarRestPose(importer, path);

                bool humanOk = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().Any(a => a.isValid && a.isHuman);
                float finalH = MeasureHeight(path);
                report.Add($"{name}: {finalH:0.00} m, Humanoid {(humanOk ? "OK" : "FAILED")}");
                Debug.Log($"[Ward 13] {name}: measured {measured:0.000} m at scale 1 -> scale {importer.globalScale:0.###} -> {finalH:0.00} m. Humanoid avatar valid: {humanOk}");
            }

            EditorUtility.DisplayDialog("Ward 13",
                "Imported " + paths.Length + " character(s):\n\n" + string.Join("\n", report) +
                "\n\nNext: run Ward 13 > 5. Build Character Test Scene.", "OK");
        }

        static HumanBone[] LockToes(HumanBone[] bones)
        {
            bones = bones.ToArray();
            for (int i = 0; i < bones.Length; i++)
            {
                if (bones[i].humanName != "LeftToes" && bones[i].humanName != "RightToes") continue;
                // Toes have one muscle (Up-Down); a 1-degree range keeps the toe at its rest angle.
                int boneIndex = System.Array.IndexOf(HumanTrait.BoneName, bones[i].humanName);
                Vector3 min = Vector3.zero, max = Vector3.zero;
                for (int dof = 0; dof < 3; dof++)
                    if (HumanTrait.MuscleFromBone(boneIndex, dof) >= 0) { min[dof] = -0.5f; max[dof] = 0.5f; }
                bones[i].limit = new HumanLimit { useDefaultValues = false, min = min, max = max, center = Vector3.zero };
            }
            return bones;
        }

        static void FixAvatarRestPose(ModelImporter importer, string fbxPath)
        {
            HumanDescription desc = importer.humanDescription;
            if (desc.skeleton == null || desc.skeleton.Length == 0) return;

            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            var go = (GameObject)Object.Instantiate(asset);
            go.hideFlags = HideFlags.HideAndDontSave;
            var byName = new Dictionary<string, Transform>();
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
                if (!byName.ContainsKey(t.name)) byName[t.name] = t;

            int fixedCount = 0;
            SkeletonBone[] bones = desc.skeleton;
            for (int i = 0; i < bones.Length; i++)
            {
                Transform t = (i == 0) ? go.transform : (byName.TryGetValue(bones[i].name, out var found) ? found : null);
                if (t == null) continue;
                // Only the bone POSITIONS are wrong (stored ~1e8 too large). Keep Unity's generated
                // rotations: they hold the T-pose reference. Copying the model's A-pose rotations here
                // makes every animation bend the arms an extra ~45 degrees (arms cross the body, hands twist).
                bones[i].position = i == 0 ? Vector3.zero : t.localPosition;
                bones[i].scale = i == 0 ? Vector3.one : t.localScale;
                fixedCount++;
            }
            // Feet / legs: the T-pose reference must have the feet pointing straight ahead and the legs straight down,
            // otherwise every animation keeps the model's own stance on top (feet splayed / twisted at the ankle).
            string legReport = StraightenLegsAndFeet(go.transform, bones, desc.human, byName);
            Object.DestroyImmediate(go);
            LogRest(Path.GetFileNameWithoutExtension(fbxPath) + legReport);

            desc.skeleton = bones;
            importer.humanDescription = desc;
            importer.SaveAndReimport();

            Transform hips = null;
            var check = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            foreach (Transform t in check.GetComponentsInChildren<Transform>(true)) if (t.name.EndsWith("Hips")) { hips = t; break; }
            Debug.Log($"[Ward 13] Avatar rest pose rewritten for {Path.GetFileNameWithoutExtension(fbxPath)}: {fixedCount} bones, hips height {(hips != null ? hips.localPosition.y.ToString("0.000") : "?")} m.");
        }

        static void LogRest(string line)
        {
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../CharacterWork/_QA"));
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "restpose_" + System.DateTime.Now.ToString("yyyyMMdd") + ".txt"),
                System.DateTime.Now.ToString("HH:mm:ss ") + line + "\n");
        }

        /// <summary>
        /// Poses the instantiated model in the avatar's reference pose (skeleton rotations + positions), measures each leg
        /// and foot, and corrects the reference so the upper/lower legs point straight down and each foot points straight
        /// ahead (toes forward). Returns a before/after report.
        /// </summary>
        static string StraightenLegsAndFeet(Transform root, SkeletonBone[] bones, HumanBone[] human, Dictionary<string, Transform> byName)
        {
            // Put the model into the reference pose.
            var idx = new Dictionary<string, int>();
            for (int i = 0; i < bones.Length; i++) idx[bones[i].name] = i;
            for (int i = 1; i < bones.Length; i++)
                if (byName.TryGetValue(bones[i].name, out var t)) { t.localPosition = bones[i].position; t.localRotation = bones[i].rotation; }

            Transform B(string humanName)
            {
                var hb = human.FirstOrDefault(h => h.humanName == humanName);
                return hb.boneName != null && byName.TryGetValue(hb.boneName, out var t) ? t : null;
            }
            var sb = new StringBuilder();
            Transform lUp = B("LeftUpperLeg"), rUp = B("RightUpperLeg");
            if (lUp == null || rUp == null) return " (no legs)";
            Vector3 right = rUp.position - lUp.position; right.y = 0f; right.Normalize();
            Vector3 fwd = Vector3.Cross(right, Vector3.up);

            foreach (string side in new[] { "Left", "Right" })
            {
                Transform up = B(side + "UpperLeg"), low = B(side + "LowerLeg"), foot = B(side + "Foot"), toe = B(side + "Toes");
                if (up == null || low == null || foot == null) continue;
                if (toe == null && foot.childCount > 0) toe = foot.GetChild(0);
                float Side(Vector3 d) => Mathf.Atan2(Vector3.Dot(d, right), -d.y) * Mathf.Rad2Deg;   // leg lean sideways (+ = outward right)
                float Fwd(Vector3 d) => Mathf.Atan2(Vector3.Dot(d, fwd), -d.y) * Mathf.Rad2Deg;
                float Yaw(Vector3 d) { d.y = 0f; return Mathf.Atan2(Vector3.Dot(d, right), Vector3.Dot(d, fwd)) * Mathf.Rad2Deg; }

                Vector3 thigh = low.position - up.position, shin = foot.position - low.position;
                Vector3 footDir = toe != null ? toe.position - foot.position : fwd;
                sb.Append($" | {side}: thigh side {Side(thigh):0.0} fwd {Fwd(thigh):0.0}, shin side {Side(shin):0.0} fwd {Fwd(shin):0.0}, foot yaw {Yaw(footDir):0.0}");

                // Correct top-down: thigh straight down, shin straight down, then foot yaw to straight ahead.
                AlignBone(up, low.position - up.position, Vector3.down, bones, idx);
                AlignBone(low, foot.position - low.position, Vector3.down, bones, idx);
                if (toe != null)
                {
                    Vector3 fd = toe.position - foot.position; fd.y = 0f;
                    if (fd.sqrMagnitude > 1e-8f)
                    {
                        float yaw = Vector3.SignedAngle(fd, fwd, Vector3.up);
                        RotateBone(foot, Quaternion.AngleAxis(yaw, Vector3.up), bones, idx);
                    }
                    Vector3 fd2 = toe.position - foot.position;
                    sb.Append($" -> foot yaw {Yaw(fd2):0.0}");
                }
            }
            return sb.ToString();
        }

        static void AlignBone(Transform bone, Vector3 from, Vector3 to, SkeletonBone[] bones, Dictionary<string, int> idx)
        {
            if (from.sqrMagnitude < 1e-8f) return;
            RotateBone(bone, Quaternion.FromToRotation(from, to), bones, idx);
        }

        static void RotateBone(Transform bone, Quaternion worldDelta, SkeletonBone[] bones, Dictionary<string, int> idx)
        {
            bone.rotation = worldDelta * bone.rotation;
            if (idx.TryGetValue(bone.name, out int i)) bones[i].rotation = bone.localRotation;
        }

        static void MarkNormalMaps(string folder)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var ti = AssetImporter.GetAtPath(p) as TextureImporter;
                if (ti == null) continue;
                bool isNormal = Path.GetFileNameWithoutExtension(p).ToLowerInvariant().Contains("normal");
                if (isNormal && ti.textureType != TextureImporterType.NormalMap)
                {
                    ti.textureType = TextureImporterType.NormalMap;
                    ti.SaveAndReimport();
                }
                if (ti.maxTextureSize > 2048) { ti.maxTextureSize = 2048; ti.SaveAndReimport(); }
            }
        }

        static float MeasureHeight(string fbxPath)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (asset == null) return 0f;
            var go = (GameObject)Object.Instantiate(asset);
            go.hideFlags = HideFlags.HideAndDontSave;
            float minY = float.MaxValue, maxY = float.MinValue;
            var baked = new Mesh();
            foreach (var smr in go.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                // useScale: true -> vertices are already scaled; only rotation and position are left to apply.
                smr.BakeMesh(baked, true);
                foreach (Vector3 v in baked.vertices)
                {
                    float y = (smr.transform.position + smr.transform.rotation * v).y;
                    minY = Mathf.Min(minY, y);
                    maxY = Mathf.Max(maxY, y);
                }
            }
            Object.DestroyImmediate(baked);
            Object.DestroyImmediate(go);
            return maxY > minY ? maxY - minY : 0f;
        }

        // ---------- Step 4: put a character in the open scene, cycling idle -> walk -> run ----------
        [MenuItem("Ward 13/4. Character Preview (current scene)")]
        public static void CharacterPreview()
        {
            string[] paths = AssetDatabase.FindAssets("t:Model", new[] { CharactersRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.EndsWith("_rigged.fbx"))
                .OrderBy(p => p)
                .ToArray();
            if (paths.Length == 0)
            {
                EditorUtility.DisplayDialog("Ward 13", "Run Ward 13 > 3. Import Rigged Characters first.", "OK");
                return;
            }

            AnimatorController controller = BuildPreviewController();
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Vector3 origin = player != null ? player.transform.position + player.transform.right * 2f : Vector3.zero;
            Vector3 right = player != null ? player.transform.right : Vector3.right;
            Quaternion faceCamera = player != null ? Quaternion.LookRotation(-player.transform.forward) : Quaternion.identity;

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            GameObject parent = GameObject.Find("CharacterPreview");
            if (parent == null)
            {
                parent = new GameObject("CharacterPreview");
                Undo.RegisterCreatedObjectUndo(parent, "Character Preview");
            }

            GameObject last = null;
            for (int i = 0; i < paths.Length; i++)
            {
                string name = Path.GetFileNameWithoutExtension(paths[i]).Replace("_rigged", "");
                if (parent.transform.Find(name) != null) continue;   // already placed

                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]);
                var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent.transform);
                go.name = name;
                // Two rows of up to 6, then drop onto whatever floor is below.
                Vector3 back = Vector3.Cross(right, Vector3.up).normalized;
                Vector3 pos = origin + right * (1.2f * (i % 6)) + back * (1.8f * (i / 6));
                if (Physics.Raycast(pos + Vector3.up * 3f, Vector3.down, out RaycastHit hit, 10f,
                        ~0, QueryTriggerInteraction.Ignore))
                    pos.y = hit.point.y;
                go.transform.position = pos;
                go.transform.rotation = faceCamera;

                Animator anim = go.GetComponent<Animator>();
                if (anim == null) anim = go.AddComponent<Animator>();
                anim.runtimeAnimatorController = controller;
                anim.applyRootMotion = false;
                var cycler = go.AddComponent<CharacterPreviewCycler>();
                cycler.phaseOffset = i * 0.7f;
                last = go;
            }

            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            if (last != null) { Selection.activeGameObject = last; SceneView.FrameLastActiveSceneView(); }

            EditorUtility.DisplayDialog("Ward 13",
                "Characters placed under 'CharacterPreview', 2 m to the right of the player.\n\n" +
                "Press Play: each one cycles Idle (3 s) -> Walk (3 s) -> Run (3 s).\n" +
                "Delete the 'CharacterPreview' object when you are done; do not save it into a shared scene.", "OK");
        }

        // ---------- Helper: point the Scene view at the selected character from the side ----------
        [MenuItem("Ward 13/Tools/Scene View: Side Of Selection _F8")]
        public static void SideViewOfSelection()
        {
            var sel = Selection.activeTransform;
            var view = SceneView.lastActiveSceneView;
            if (sel == null || view == null) return;
            Transform root = sel.GetComponentInParent<Animator>() ? sel.GetComponentInParent<Animator>().transform : sel;
            Vector3 target = root.position + Vector3.up * 0.9f;
            Quaternion look = Quaternion.LookRotation(-root.right, Vector3.up) * Quaternion.Euler(8f, 0f, 0f);
            view.LookAt(target, look, 1.4f, false, false);
        }

        // ---------- Helper: in Play mode, check every preview character's hips stay near its feet ----------
        [MenuItem("Ward 13/Tools/Check Character Preview (Play mode)")]
        public static void CheckPreview()
        {
            GameObject parent = GameObject.Find("CharacterPreview");
            if (parent == null || !Application.isPlaying)
            {
                EditorUtility.DisplayDialog("Ward 13", "Run Ward 13 > 4. Character Preview, press Play, then run this.", "OK");
                return;
            }
            var lines = new List<string>();
            int bad = 0;
            foreach (Animator a in parent.GetComponentsInChildren<Animator>())
            {
                Transform hips = a.isHuman ? a.GetBoneTransform(HumanBodyBones.Hips) : null;
                Transform head = a.isHuman ? a.GetBoneTransform(HumanBodyBones.Head) : null;
                if (hips == null) { lines.Add($"{a.name}: NO HUMANOID HIPS"); bad++; continue; }
                Vector3 local = hips.position - a.transform.position;
                float headY = head != null ? head.position.y - a.transform.position.y : 0f;
                bool ok = local.y > 0.6f && local.y < 1.3f && new Vector2(local.x, local.z).magnitude < 0.5f && headY > 1.2f;
                if (!ok) bad++;
                lines.Add($"{a.name}: hips {local.y:0.00} m, head {headY:0.00} m  {(ok ? "OK" : "PROBLEM")}");
            }
            string msg = string.Join("\n", lines);
            Debug.Log("[Ward 13] Character check:\n" + msg);
            EditorUtility.DisplayDialog("Ward 13", (bad == 0 ? "All characters OK\n\n" : bad + " problem(s)\n\n") + msg, "OK");
        }

        static AnimatorController BuildPreviewController()
        {
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(PreviewControllerPath);
            if (existing != null) return existing;

            AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath(PreviewControllerPath);
            c.AddParameter("Speed", AnimatorControllerParameterType.Float);
            c.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            AddClip(tree, MixamoRoot + "/Shared/YBot_Reference_WithSkin_BreathingIdle.fbx", 0f);
            AddClip(tree, MixamoRoot + "/Shared/Walk_InPlace.fbx", 4f);   // player walk speed
            AddClip(tree, MixamoRoot + "/Shared/Run_InPlace.fbx", 7f);    // player sprint speed
            AssetDatabase.SaveAssets();
            return c;
        }

        static void AddClip(BlendTree tree, string fbxPath, float threshold)
        {
            AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(fbxPath)
                .OfType<AnimationClip>()
                .FirstOrDefault(a => !a.name.StartsWith("__preview__"));
            if (clip == null) { Debug.LogWarning("[Ward 13] Missing clip: " + fbxPath); return; }
            tree.AddChild(clip, threshold);
        }
    }
}
#endif
