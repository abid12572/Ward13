#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using Ward13.AI;
using Ward13.Horror;

namespace Ward13.EditorTools
{
    /// <summary>
    /// One-click setup for testing Dr. Hale's AI in the currently open scene.
    /// Menu: Ward 13 > 1. Prepare Mixamo Animations, then Ward 13 > 2. Setup Hale AI Test (current scene).
    /// Only adds new objects to the open scene; never touches other scenes.
    /// </summary>
    public static class Ward13HaleTestSetup
    {
        const string MixamoRoot = "Assets/_Ward13/Animations/Mixamo";
        const string YBotPath = MixamoRoot + "/Shared/YBot_Reference_WithSkin_BreathingIdle.fbx";
        const string DataFolder = "Assets/_Ward13/Data";
        const string ControllerPath = "Assets/_Ward13/Animations/Mixamo/DrHale/DrHale_Locomotion.controller";

        // ---------- Step 1: make every Mixamo FBX a Humanoid with looping clips ----------
        [MenuItem("Ward 13/1. Prepare Mixamo Animations (Humanoid + loops)")]
        public static void PrepareMixamo()
        {
            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { MixamoRoot });
            int changed = 0;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer == null) continue;

                importer.animationType = ModelImporterAnimationType.Human;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.SaveAndReimport();   // reimport so defaultClipAnimations exist as Humanoid

                ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
                bool loop = ShouldLoop(path);
                foreach (ModelImporterClipAnimation clip in clips)
                {
                    clip.loopTime = loop;
                    clip.loopPose = loop;
                    // Bake root motion into the pose: Unity code (CharacterController / NavMeshAgent) moves characters.
                    clip.lockRootRotation = true;
                    clip.lockRootHeightY = true;
                    clip.lockRootPositionXZ = true;
                    clip.keepOriginalOrientation = true;
                    clip.keepOriginalPositionY = true;
                    clip.keepOriginalPositionXZ = true;
                }
                importer.clipAnimations = clips;
                importer.SaveAndReimport();
                changed++;
            }
            Debug.Log($"[Ward 13] Prepared {changed} Mixamo files as Humanoid (loops set on idle/walk/run/crawl/talk/sit).");
            EditorUtility.DisplayDialog("Ward 13", $"Prepared {changed} Mixamo animation files.\n\nNext: Ward 13 > 2. Setup Hale AI Test.", "OK");
        }

        static bool ShouldLoop(string path)
        {
            string n = System.IO.Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            string[] loopWords = { "idle", "walk", "run", "crawl", "talking", "sitting", "search" };
            return loopWords.Any(n.Contains);
        }

        // ---------- Step 2: build the test setup in the open scene ----------
        [MenuItem("Ward 13/2. Setup Hale AI Test (current scene)")]
        public static void SetupHaleTest()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (!scene.name.ToLowerInvariant().Contains("test") &&
                !EditorUtility.DisplayDialog("Ward 13",
                    $"The open scene is '{scene.name}', not a test scene.\nAdd Dr. Hale here anyway?", "Yes, add", "Cancel"))
                return;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                EditorUtility.DisplayDialog("Ward 13", "No object tagged 'Player' in this scene. Open Haider_AITest (copy of Prototype_ThirdPerson) first.", "OK");
                return;
            }

            EnsureFolder(DataFolder);
            EnemyProfile haleProfile = LoadOrCreate<EnemyProfile>(DataFolder + "/DrHale_Profile.asset");
            HorrorFeelProfile feel = LoadOrCreate<HorrorFeelProfile>(DataFolder + "/Ward13_Feel.asset");
            AnimatorController controller = BuildHaleController();

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();

            // Player: stealth flags so Hale can read hiding/crouching.
            if (player.GetComponent<PlayerStealth>() == null) Undo.AddComponent<PlayerStealth>(player);

            // NavMesh surface over the whole scene.
            NavMeshSurface surface = Object.FindFirstObjectByType<NavMeshSurface>();
            if (surface == null)
            {
                var surfaceGo = new GameObject("Ward13_NavMeshSurface");
                Undo.RegisterCreatedObjectUndo(surfaceGo, "NavMesh Surface");
                surface = surfaceGo.AddComponent<NavMeshSurface>();
                surface.collectObjects = CollectObjects.All;
            }
            surface.BuildNavMesh();   // in-memory, used to place patrol points; click Bake afterwards to save it

            // Dr. Hale root: 8 m in front of the player.
            Vector3 start = SnapToNavMesh(player.transform.position + player.transform.forward * 8f);
            var hale = new GameObject("DrHale");
            Undo.RegisterCreatedObjectUndo(hale, "Dr Hale");
            hale.transform.position = start;
            hale.transform.rotation = Quaternion.LookRotation(-player.transform.forward);

            var eyes = new GameObject("Eyes");
            eyes.transform.SetParent(hale.transform, false);
            eyes.transform.localPosition = new Vector3(0f, 1.6f, 0.1f);

            // Visual: Mixamo Y Bot with Hale's animator (stand-in until the Tripo model exists).
            var ybotAsset = AssetDatabase.LoadAssetAtPath<GameObject>(YBotPath);
            Animator animator = null;
            if (ybotAsset != null)
            {
                var visual = (GameObject)PrefabUtility.InstantiatePrefab(ybotAsset);
                visual.name = "Visual_YBot (placeholder)";
                visual.transform.SetParent(hale.transform, false);
                animator = visual.GetComponent<Animator>();
                if (animator == null) animator = visual.AddComponent<Animator>();
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
            }
            else
            {
                var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                capsule.name = "Visual_Capsule (placeholder)";
                Object.DestroyImmediate(capsule.GetComponent<Collider>());
                capsule.transform.SetParent(hale.transform, false);
                capsule.transform.localPosition = Vector3.up;
            }

            EnemyAI ai = hale.AddComponent<EnemyAI>();   // also adds NavMeshAgent + EnemyPerception
            ai.profile = haleProfile;
            ai.animator = animator;
            hale.GetComponent<EnemyPerception>().eyes = eyes.transform;
            NavMeshAgent agent = hale.GetComponent<NavMeshAgent>();
            agent.radius = 0.35f;
            agent.height = 1.9f;
            agent.angularSpeed = 240f;
            agent.acceleration = 10f;

            // Patrol route: a square around Hale's start.
            var route = new GameObject("DrHale_PatrolRoute");
            Undo.RegisterCreatedObjectUndo(route, "Patrol Route");
            PatrolRoute patrol = route.AddComponent<PatrolRoute>();
            Vector3[] offsets = { new Vector3(4, 0, 4), new Vector3(-4, 0, 4), new Vector3(-4, 0, -4), new Vector3(4, 0, -4) };
            for (int i = 0; i < offsets.Length; i++)
            {
                var p = new GameObject("Point_" + (i + 1));
                p.transform.SetParent(route.transform, false);
                p.transform.position = SnapToNavMesh(start + offsets[i]);
            }
            ai.patrolRoute = patrol;

            // Horror look and threat feedback.
            if (Object.FindFirstObjectByType<HorrorAtmosphere>() == null)
            {
                var fx = new GameObject("HorrorFX");
                Undo.RegisterCreatedObjectUndo(fx, "Horror FX");
                fx.AddComponent<HorrorAtmosphere>().profile = feel;
                fx.AddComponent<ThreatFeedback>().profile = feel;
            }

            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(scene);
            Selection.activeGameObject = surface.gameObject;

            EditorUtility.DisplayDialog("Ward 13",
                "Dr. Hale is set up.\n\n" +
                "1. In the Inspector (NavMesh Surface is selected) click 'Bake'.\n" +
                "2. Save the scene (Ctrl+S).\n" +
                "3. Press Play. Turn on Gizmos in the Scene view to see his state, path and view cone.", "OK");
        }

        static AnimatorController BuildHaleController()
        {
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (existing != null) return existing;

            AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            c.AddParameter("Speed", AnimatorControllerParameterType.Float);
            c.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;

            AddClip(tree, MixamoRoot + "/DrHale/Hale_Idle.fbx", 0f);
            AddClip(tree, MixamoRoot + "/DrHale/Hale_StalkWalk_InPlace.fbx", 1.1f);
            AddClip(tree, MixamoRoot + "/Shared/Walk_InPlace.fbx", 2.2f);
            AddClip(tree, MixamoRoot + "/Shared/Run_InPlace.fbx", 5f);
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

        static Vector3 SnapToNavMesh(Vector3 p)
        {
            return NavMesh.SamplePosition(p, out NavMeshHit hit, 6f, NavMesh.AllAreas) ? hit.position : p;
        }

        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            return asset;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }
    }
}
#endif
