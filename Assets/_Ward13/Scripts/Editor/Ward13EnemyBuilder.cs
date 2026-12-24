#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Ward13.AI;
using Ward13.Horror;
using Ward13.Level2;
using Ward13.Story;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Step 2 of Level 2: bakes the NavMesh and places Dr. Hale, the checkpoints, the Burned Nurse and the Crawling Patient.
    /// Only the object "Ward13_Characters" is replaced when it runs again; the level itself is not touched.
    /// </summary>
    public static class Ward13EnemyBuilder
    {
        const string ScenePath = "Assets/_Ward13/Scenes/Ward13.unity";
        const string Data = "Assets/_Ward13/Environment/Ward13_Level2/Enemies";
        const string Models = "Assets/_Ward13/Models/Characters";
        const string Mixamo = "Assets/_Ward13/Animations/Mixamo";
        const string RootName = "Ward13_Characters";

        // ------------------------------------------------------------------ the plan (metres: X across, Z along the ward)
        static readonly Vector2 HaleStart = new Vector2(-4.6f, 63.5f);     // in the surgery
        static readonly Vector2[] HaleRoute =
        {
            new Vector2(0, 43.5f), new Vector2(0, 56f), new Vector2(-3.8f, 63.5f), new Vector2(0, 66f), new Vector2(0, 78f), new Vector2(3.8f, 78f),
            new Vector2(0, 85f), new Vector2(0, 97.5f), new Vector2(-4.4f, 104.5f), new Vector2(0, 111f), new Vector2(0, 118.5f), new Vector2(0, 124.5f),
        };

        [MenuItem("Ward 13/8. Place Enemies (Level 2)")]
        public static void Build()
        {
            if (Application.isPlaying) return;
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            var level = GameObject.Find("Ward13_Generated");
            if (level) level.name = Ward13LevelBuilder.ProtectedName;       // from now on a rebuild cannot wipe it
            if (!AssetDatabase.IsValidFolder(Data)) AssetDatabase.CreateFolder("Assets/_Ward13/Environment/Ward13_Level2", "Enemies");

            var old = GameObject.Find(RootName);
            if (old) Object.DestroyImmediate(old);
            var root = new GameObject(RootName).transform;

            BakeNavMesh(root);
            PlaceRules(root);
            PlaceCheckpoints(root);
            PlaceHale(root);
            PlaceGhosts(root);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        // ------------------------------------------------------------------ NavMesh
        const string NavName = "NavMesh (where enemies can walk)";

        /// <summary>Bake again after something big was moved or added.</summary>
        [MenuItem("Ward 13/Tools/Bake Ward 13 NavMesh again")]
        public static void Rebake()
        {
            var root = GameObject.Find(RootName).transform;
            var old = root.Find(NavName);
            if (old) Object.DestroyImmediate(old.gameObject);
            BakeNavMesh(root);
            EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
        }

        static void BakeNavMesh(Transform root)
        {
            Physics.SyncTransforms();
            // Doors count as open: their moving leaves are left out, Dr. Hale opens them himself.
            var leaves = new HashSet<Transform>();
            foreach (var a in Object.FindObjectsByType<NavMeshAgent>(FindObjectsInactive.Include, FindObjectsSortMode.None)) leaves.Add(a.transform);     // the enemies are not walls
            foreach (var d in Object.FindObjectsByType<DoorInteractable>(FindObjectsSortMode.None)) leaves.Add(d.doorPivot);
            foreach (var d in Object.FindObjectsByType<DoubleDoorInteractable>(FindObjectsSortMode.None)) { leaves.Add(d.leftDoorPivot); leaves.Add(d.rightDoorPivot); }
            bool Skip(Component c)
            {
                if (c is Collider col && col.isTrigger) return true;
                for (var t = c ? c.transform : null; t; t = t.parent) if (leaves.Contains(t)) return true;
                return false;
            }

            var bounds = new Bounds(new Vector3(0, .8f, 72), new Vector3(30, 3.6f, 156));
            var sources = new List<NavMeshBuildSource>();
            UnityEngine.AI.NavMeshBuilder.CollectSources(bounds, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), sources);
            sources.RemoveAll(s => Skip(s.component));

            var settings = NavMesh.GetSettingsByID(0);          // a copy: the project settings stay as they are
            settings.agentRadius = .3f; settings.agentHeight = 1.9f; settings.agentClimb = .2f; settings.minRegionArea = 4f;
            settings.overrideVoxelSize = true; settings.voxelSize = .075f;
            var data = UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
            data.name = "Ward13_NavMesh";
            string path = Data + "/Ward13_NavMesh.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(data, path);

            var go = new GameObject(NavName);
            go.transform.SetParent(root, false);
            var surface = go.AddComponent<Unity.AI.Navigation.NavMeshSurface>();
            surface.navMeshData = data;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        }

        // ------------------------------------------------------------------ rules: noise, screen feedback, checkpoints
        static void PlaceRules(Transform root)
        {
            var go = new GameObject("Rules (noise + danger feedback)");
            go.transform.SetParent(root, false);
            go.AddComponent<PlayerNoise>();
            var health = go.AddComponent<PlayerHealth>();
            health.bloodScreen = BloodScreen();
            health.bloodPool = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Ward13/Environment/Ward13_Level2/Materials/Generated/W13_Decal_BloodPool.mat");
            var feedback = go.AddComponent<ThreatFeedback>();
            feedback.profile = Asset<HorrorFeelProfile>("Ward13_HorrorFeel", p => { p.vignette = .38f; p.threatFarDistance = 15f; });
            var cam = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(c => c.CompareTag("MainCamera"));
            if (!cam.GetComponent<CameraShake>()) cam.gameObject.AddComponent<CameraShake>();
        }

        static Sprite BloodScreen()
        {
            string path = Data + "/W13_BloodScreen.png";
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            if (imp.textureType != TextureImporterType.Sprite)
            {
                imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single; imp.alphaIsTransparency = true; imp.mipmapEnabled = false;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static void PlaceCheckpoints(Transform root)
        {
            var go = new GameObject("Checkpoints (every finished objective)");
            go.transform.SetParent(root, false);
            go.AddComponent<CheckpointRespawn>();
        }

        // ------------------------------------------------------------------ Dr. Hale
        static void PlaceHale(Transform root)
        {
            var routeObject = new GameObject("DrHale_PatrolRoute");
            routeObject.transform.SetParent(root, false);
            var route = routeObject.AddComponent<PatrolRoute>();
            route.points = HaleRoute.Select((p, i) => Point(routeObject.transform, "Point_" + (i + 1), p)).ToArray();
            route.waitAtPoint = 2f; route.pingPong = true;

            var hale = new GameObject("DrHale");
            hale.transform.SetParent(root, false);
            hale.transform.position = new Vector3(HaleStart.x, 0, HaleStart.y);
            var agent = hale.AddComponent<NavMeshAgent>();
            agent.radius = .3f; agent.height = 1.9f; agent.acceleration = 10f; agent.angularSpeed = 360f;
            var ai = hale.AddComponent<EnemyAI>();                         // adds EnemyPerception too
            ai.profile = Asset<EnemyProfile>("DrHale_Profile", p =>
            {
                // The player really walks at about 1.6 m/s and runs at about 4 m/s, so Hale is in between.
                p.patrolSpeed = 1.25f; p.alertSpeed = 1.4f; p.searchSpeed = 2f; p.chaseSpeed = 3.2f;
                p.viewDistance = 13f; p.viewAngle = 100f; p.closeSenseRadius = 1.6f;
                p.playerTargetHeight = .45f;                               // the player's pivot is at his waist
                p.catchDistance = 1f; p.searchDuration = 14f;
            });
            ai.profile.catchDistance = 0f;                 // reaching the player is handled by EnemyAttack (hits), not by the instant catch
            EditorUtility.SetDirty(ai.profile);
            ai.patrolRoute = route;
            hale.AddComponent<EnemyDoorOpener>();
            hale.AddComponent<EnemyAttack>();
            Solid(hale, new Vector3(0, .95f, 0), 1.9f, 1);
            ai.animator = Model("DrHale", hale.transform, HaleController());
            ai.onStateChanged = new UnityEngine.Events.UnityEvent<string>();
            ai.onChaseStarted = new UnityEngine.Events.UnityEvent(); ai.onPlayerLost = new UnityEngine.Events.UnityEvent(); ai.onPlayerCaught = new UnityEngine.Events.UnityEvent();
        }

        static AnimatorController HaleController()
        {
            string path = Data + "/W13_DrHale.controller";
            AssetDatabase.DeleteAsset(path);
            var c = AnimatorController.CreateAnimatorControllerAtPath(path);
            c.AddParameter("Speed", AnimatorControllerParameterType.Float);
            var move = c.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
            tree.blendParameter = "Speed"; tree.useAutomaticThresholds = false;
            // Measured on his body: the walk clip travels 1.49 m/s and the run clip 3.84 m/s. Each clip is played faster or
            // slower so that its feet match the real speed at that point, otherwise he slides over the floor.
            tree.AddChild(Clip("DrHale/Hale_Idle"), 0f);
            tree.AddChild(Clip("Shared/Walk_InPlace"), 1.25f);
            tree.AddChild(Clip("Shared/Walk_InPlace"), 2f);
            tree.AddChild(Clip("Locomotion/W13_Run_InPlace"), 3.2f);
            var steps = tree.children;
            steps[1].timeScale = 1.25f / 1.49f; steps[2].timeScale = 2f / 1.49f; steps[3].timeScale = 3.2f / 3.84f;
            tree.children = steps;
            var swing = c.layers[0].stateMachine.AddState("Catch");
            swing.motion = Clip("DrHale/Hale_Catch"); swing.speed = 1.4f;
            c.layers[0].stateMachine.defaultState = move;
            return c;
        }

        // ------------------------------------------------------------------ the other ghosts
        static void PlaceGhosts(Transform root)
        {
            // Burned Nurse: her night round through the burned section, up and down
            var nurse = Ghost(root, "BurnedNurse", new Vector2(-.3f, 77f), 0, "BurnedNurse/Nurse_PushWalk_InPlace", 1.5f, 0f, .42f, 45f);
            var alarm = nurse.AddComponent<NurseAlarm>();
            alarm.animator = nurse.GetComponentInChildren<Animator>();
            var round = new GameObject("BurnedNurse_Round").transform; round.SetParent(root, false);
            alarm.round = new[] { Point(round, "Point_1", new Vector2(-.3f, 77f)), Point(round, "Point_2", new Vector2(.2f, 82f)), Point(round, "Point_3", new Vector2(-.2f, 87.5f)) };
            var chair = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("PF_Wheelchair"), nurse.transform);
            chair.transform.localPosition = new Vector3(0, 0, .85f);
            Solid(nurse, new Vector3(0, .85f, 0), 1.7f, 1);

            // Crawling Patient: waits in the dark in front of the generator
            var crawler = Ghost(root, "CrawlingPatient", new Vector2(.3f, 127.5f), 180, "CrawlingPatient/Crawler_FastCrawl_InPlace", 1f, -13f, 1.85f, 200f);
            crawler.AddComponent<CrawlerHunt>();
            Solid(crawler, new Vector3(0, .32f, 0), 1.1f, 2);
            var glow = new GameObject("Glow").AddComponent<Light>();     // otherwise nobody sees it in the dark corridor
            glow.transform.SetParent(crawler.transform, false);
            glow.transform.localPosition = new Vector3(.4f, 1.7f, 1.1f);
            glow.color = new Color(1f, .62f, .38f); glow.intensity = 3.5f; glow.range = 4.5f; glow.shadows = LightShadows.None;
        }

        /// <summary>A ghost that moves on the NavMesh. clipSpeed and turn make the feet match the movement.</summary>
        static GameObject Ghost(Transform root, string model, Vector2 at, float angle, string clip, float clipSpeed, float turn, float speed, float turnSpeed)
        {
            var go = new GameObject(model);
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(new Vector3(at.x, 0, at.y), Quaternion.Euler(0, angle, 0));
            var agent = go.AddComponent<NavMeshAgent>();
            agent.radius = .3f; agent.height = 1.6f; agent.speed = speed; agent.angularSpeed = turnSpeed; agent.acceleration = 8f;
            string path = $"{Data}/W13_{model}.controller";
            AssetDatabase.DeleteAsset(path);
            var c = AnimatorController.CreateAnimatorControllerAtPath(path);
            var move = c.layers[0].stateMachine.AddState("Move");
            move.motion = Clip(clip); move.speed = clipSpeed;
            Model(model, go.transform, c).transform.localRotation = Quaternion.Euler(0, turn, 0);
            return go;
        }

        // ------------------------------------------------------------------ helpers
        /// <summary>A solid body, so the player cannot walk through. direction: 1 = standing, 2 = lying.
        /// "Ignore Raycast" keeps the player's camera from jumping when an enemy is behind him.</summary>
        internal static void Solid(GameObject go, Vector3 centre, float length, int direction)
        {
            if (!go.TryGetComponent(out CapsuleCollider body)) body = go.AddComponent<CapsuleCollider>();
            body.center = centre; body.height = length; body.radius = .32f; body.direction = direction;
            if (!go.TryGetComponent(out Rigidbody rb)) rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true; rb.useGravity = false;
            foreach (var c in go.GetComponentsInChildren<Collider>(true)) { c.enabled = true; c.gameObject.layer = 2; }
        }

        static Transform Point(Transform parent, string name, Vector2 at)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.position = new Vector3(at.x, 0, at.y);
            return t;
        }

        internal static Animator Model(string name, Transform parent, RuntimeAnimatorController controller)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Models}/{name}/{name}_rigged.fbx"), parent);
            go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.identity;
            var animator = go.GetComponent<Animator>();
            if (!animator) animator = go.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            return animator;
        }

        internal static AnimationClip Clip(string file)
        {
            var clip = AssetDatabase.LoadAllAssetsAtPath($"{Mixamo}/{file}.fbx").OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));
            if (!clip) Debug.LogError("[Ward 13] Animation not found: " + file);
            return clip;
        }

        static GameObject Prefab(string name) => AssetDatabase.FindAssets(name + " t:Prefab", new[] { "Assets/_Ward13/Environment" })
            .Select(AssetDatabase.GUIDToAssetPath).Where(p => System.IO.Path.GetFileNameWithoutExtension(p) == name).Select(AssetDatabase.LoadAssetAtPath<GameObject>).First();

        /// <summary>Settings assets are only created once, so values changed by hand in the Inspector are kept.</summary>
        static T Asset<T>(string name, System.Action<T> setup) where T : ScriptableObject
        {
            string path = $"{Data}/{name}.asset";
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a) return a;
            a = ScriptableObject.CreateInstance<T>();
            setup(a);
            AssetDatabase.CreateAsset(a, path);
            return a;
        }
    }
}
#endif
