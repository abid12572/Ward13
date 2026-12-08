#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using Ward13.Tools;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Ward 13 > 5. Build Character Test Scene
    /// Creates Assets/_Ward13/Scenes/CharacterTest/CharacterTest.unity: a daylight terrain with a ramp and
    /// steps, every rigged character in a row, and a rig that lets you play as any of them.
    /// Safe to run again: it rebuilds the test scene and its controller, nothing else.
    /// </summary>
    public static class Ward13CharacterTestScene
    {
        const string Folder = "Assets/_Ward13/Scenes/CharacterTest";
        const string ScenePath = Folder + "/CharacterTest.unity";
        const string CharactersRoot = "Assets/_Ward13/Models/Characters";
        const string Mixamo = "Assets/_Ward13/Animations/Mixamo";
        const string ControllerPath = Mixamo + "/Shared/Character_TestLocomotion.controller";

        static readonly string[] Order =
        {
            "Player1", "Player2", "Player3", "DrHale", "Patient27_Adam", "BurnedNurse", "CrawlingPatient",
            "Kareem_Guard", "NurseSara", "DrFarhanMalik", "MrRahim", "Ayesha_Visitor",
        };

        static readonly Dictionary<string, string> Pretty = new Dictionary<string, string>
        {
            { "Player1", "Player 1" }, { "Player2", "Player 2" }, { "Player3", "Player 3" }, { "DrHale", "Dr. Hale" },
            { "Patient27_Adam", "Patient 27 (Adam)" }, { "BurnedNurse", "Burned Nurse" },
            { "CrawlingPatient", "Crawling Patient" }, { "Kareem_Guard", "Kareem (Guard)" },
            { "NurseSara", "Nurse Sara" }, { "DrFarhanMalik", "Dr. Farhan Malik" },
            { "MrRahim", "Mr. Rahim" }, { "Ayesha_Visitor", "Ayesha (Visitor)" },
        };

        static readonly Dictionary<string, float> Heights = new Dictionary<string, float>
        {
            { "Player1", 1.75f }, { "Player2", 1.78f }, { "Player3", 1.62f }, { "DrHale", 1.90f },
            { "Patient27_Adam", 1.72f }, { "BurnedNurse", 1.62f }, { "CrawlingPatient", 1.70f },
            { "Kareem_Guard", 1.80f }, { "NurseSara", 1.60f }, { "DrFarhanMalik", 1.74f },
            { "MrRahim", 1.68f }, { "Ayesha_Visitor", 1.60f },
        };

        [MenuItem("Ward 13/5. Build Character Test Scene")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            List<(string name, GameObject model)> models = FindModels();
            if (models.Count == 0)
            {
                EditorUtility.DisplayDialog("Ward 13", "No rigged characters found. Run Ward 13 > 3. Import Rigged Characters first.", "OK");
                return;
            }

            EnsureFolder(Folder);
            AnimatorController controller = BuildController();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Daylight so the models are easy to judge (the horror look lives in the real scenes).
            Light sun = Object.FindAnyObjectByType<Light>();
            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
                sun.intensity = 1.3f;
                sun.shadows = LightShadows.Soft;
            }

            BuildTerrain();
            BuildProps();

            // Characters in a row, facing the ramp and steps.
            var rigGo = new GameObject("CharacterTestRig");
            var rig = rigGo.AddComponent<CharacterTestRig>();
            rig.cam = Camera.main;
            var charsParent = new GameObject("Characters").transform;

            float spacing = 1.6f;
            float startX = -(models.Count - 1) * spacing * 0.5f;
            for (int i = 0; i < models.Count; i++)
            {
                (string name, GameObject model) = models[i];
                float h = Heights.TryGetValue(name, out float hh) ? hh : 1.75f;

                var root = new GameObject(name);
                root.transform.SetParent(charsParent, false);
                root.transform.position = new Vector3(startX + i * spacing, 0.05f, 0f);

                var cc = root.AddComponent<CharacterController>();
                cc.height = h;
                cc.radius = 0.28f;
                cc.center = new Vector3(0f, h * 0.5f + 0.02f, 0f);
                cc.stepOffset = 0.35f;
                cc.slopeLimit = 50f;

                var visual = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.identity;
                Animator anim = visual.GetComponent<Animator>();
                if (anim == null) anim = visual.AddComponent<Animator>();
                anim.runtimeAnimatorController = controller;
                anim.applyRootMotion = false;
                anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                visual.AddComponent<Ward13.Characters.FootIKGrounder>();

                var mover = root.AddComponent<TestCharacterMover>();
                mover.displayName = Pretty.TryGetValue(name, out string p) ? p : name;
                rig.characters.Add(mover);
            }

            if (Camera.main != null)
                Camera.main.transform.SetPositionAndRotation(new Vector3(0f, 2.5f, -6f), Quaternion.Euler(12f, 0f, 0f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            Selection.activeGameObject = rigGo;

            EditorUtility.DisplayDialog("Ward 13",
                $"Character Test scene built with {models.Count} characters:\n{ScenePath}\n\n" +
                "Press Play, then:\n" +
                "WASD move, Shift run, C crouch, mouse = camera, scroll = zoom\n" +
                "Tab or 1-9 / 0 / - = switch character\n" +
                "N = others wander, R = reset, Esc = free the mouse, H = hide help", "OK");
        }

        [MenuItem("Ward 13/Tools/QA Capture All Characters (Play mode)")]
        public static void QACaptureAll() => StartQA(false);

        [MenuItem("Ward 13/Tools/QA Capture Selected Character (Play mode)")]
        public static void QACaptureSelected() => StartQA(true);

        [MenuItem("Ward 13/Tools/QA Quick Player 1 (Play mode)")]
        public static void QAQuickPlayer1() => StartQA(false, "Player1");

        [MenuItem("Ward 13/Tools/QA Terrain + Transitions All (Play mode)")]
        public static void QATerrainAll() => StartTerrainQA(null);

        [MenuItem("Ward 13/Tools/QA Terrain + Transitions Player 1 (Play mode)")]
        public static void QATerrainPlayer1() => StartTerrainQA("Player1");

        [MenuItem("Ward 13/Tools/QA Filmstrip Players 1-3 + Sara (Play mode)")]
        public static void QAFilmstrip()
        {
            var rig = Object.FindAnyObjectByType<CharacterTestRig>();
            if (!Application.isPlaying || rig == null) { EditorUtility.DisplayDialog("Ward 13", "Press Play first.", "OK"); return; }
            var names = new[] { "Player1", "Player2", "Player3", "NurseSara" };
            var list = rig.characters.Where(c => c != null && names.Contains(c.name)).ToList();
            var qa = rig.gameObject.GetComponent<CharacterTerrainQA>();
            if (qa == null) qa = rig.gameObject.AddComponent<CharacterTerrainQA>();
            if (qa.running) return;
            qa.rig = rig;
            qa.outputFolder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../CharacterWork/_QA", "Film_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss")));
            qa.StartCoroutine(qa.Filmstrip(list));
            Debug.Log("[Ward 13] Filmstrip started -> " + qa.outputFolder);
        }

        [MenuItem("Ward 13/Tools/QA Posture Report All (Play mode)")]
        public static void QAPosture()
        {
            var rig = Object.FindAnyObjectByType<CharacterTestRig>();
            if (!Application.isPlaying || rig == null) { EditorUtility.DisplayDialog("Ward 13", "Press Play first.", "OK"); return; }
            var qa = rig.gameObject.GetComponent<CharacterTerrainQA>();
            if (qa == null) qa = rig.gameObject.AddComponent<CharacterTerrainQA>();
            if (qa.running) return;
            qa.rig = rig;
            qa.outputFolder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../CharacterWork/_QA", "Posture_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss")));
            qa.StartCoroutine(qa.Posture(rig.characters.Where(c => c != null).ToList()));
            Debug.Log("[Ward 13] Posture report started -> " + qa.outputFolder);
        }

        [MenuItem("Ward 13/Tools/QA Joint Audit Players 1-3 + Enemies (Play mode)")]
        public static void QAJoints()
        {
            var rig = Object.FindAnyObjectByType<CharacterTestRig>();
            if (!Application.isPlaying || rig == null) { EditorUtility.DisplayDialog("Ward 13", "Press Play first.", "OK"); return; }
            var names = new[] { "Player1", "Player2", "Player3", "DrHale", "Patient27_Adam", "BurnedNurse", "CrawlingPatient" };
            var qa = rig.gameObject.GetComponent<CharacterTerrainQA>();
            if (qa == null) qa = rig.gameObject.AddComponent<CharacterTerrainQA>();
            if (qa.running) return;
            qa.rig = rig;
            qa.outputFolder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../CharacterWork/_QA", "Joints_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss")));
            qa.StartCoroutine(qa.JointAudit(rig.characters.Where(c => c != null && names.Contains(c.name)).ToList()));
            Debug.Log("[Ward 13] Joint audit started -> " + qa.outputFolder);
        }

        [MenuItem("Ward 13/Tools/QA Bend + Reach Stress Players 1-3 + Enemies (Play mode)")]
        public static void QABend()
        {
            var rig = Object.FindAnyObjectByType<CharacterTestRig>();
            if (!Application.isPlaying || rig == null) { EditorUtility.DisplayDialog("Ward 13", "Press Play first.", "OK"); return; }
            var names = new[] { "Player1", "Player2", "Player3", "DrHale", "Patient27_Adam", "BurnedNurse", "CrawlingPatient" };
            var qa = rig.gameObject.GetComponent<CharacterTerrainQA>();
            if (qa == null) qa = rig.gameObject.AddComponent<CharacterTerrainQA>();
            if (qa.running) return;
            qa.rig = rig;
            qa.outputFolder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../CharacterWork/_QA", "Bend_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss")));
            qa.StartCoroutine(qa.BendStress(rig.characters.Where(c => c != null && names.Contains(c.name)).ToList()));
            Debug.Log("[Ward 13] Bend + reach stress started -> " + qa.outputFolder);
        }

        static void StartTerrainQA(string onlyName)
        {
            var rig = Object.FindAnyObjectByType<CharacterTestRig>();
            if (!Application.isPlaying || rig == null)
            {
                EditorUtility.DisplayDialog("Ward 13", "Open the Character Test scene and press Play first.", "OK");
                return;
            }
            var list = rig.characters.Where(c => c != null && (onlyName == null || c.name == onlyName)).ToList();
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../CharacterWork/_QA",
                "Terrain_" + (onlyName ?? "All") + "_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss")));
            var qa = rig.gameObject.GetComponent<CharacterTerrainQA>();
            if (qa == null) qa = rig.gameObject.AddComponent<CharacterTerrainQA>();
            if (qa.running) return;
            qa.rig = rig;
            qa.outputFolder = folder;
            qa.StartCoroutine(qa.Run(list));
            Debug.Log($"[Ward 13] Terrain QA started for {list.Count} character(s) -> {folder}");
        }

        static void StartQA(bool selectedOnly) => StartQA(selectedOnly, null);

        static void StartQA(bool selectedOnly, string onlyName)
        {
            var rig = Object.FindAnyObjectByType<CharacterTestRig>();
            if (!Application.isPlaying || rig == null)
            {
                EditorUtility.DisplayDialog("Ward 13", "Open the Character Test scene and press Play first.", "OK");
                return;
            }
            var list = rig.characters.Where(c => c != null).ToList();
            if (selectedOnly)
            {
                var sel = Selection.activeTransform != null ? Selection.activeTransform.GetComponentInParent<TestCharacterMover>() : null;
                if (sel == null) { EditorUtility.DisplayDialog("Ward 13", "Select a character in the Hierarchy first.", "OK"); return; }
                list = new List<TestCharacterMover> { sel };
            }
            if (onlyName != null) list = list.Where(c => c.name == onlyName).ToList();
            string stamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
            if (onlyName != null) stamp = "Quick_" + onlyName + "_" + EditorPrefs.GetString(Ward13ShoulderLab.PrefKey, "current") + "_" + stamp;
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../CharacterWork/_QA", stamp));
            var qa = rig.gameObject.GetComponent<CharacterQACapture>();
            if (qa == null) qa = rig.gameObject.AddComponent<CharacterQACapture>();
            if (qa.running) return;
            qa.quick = onlyName != null;
            qa.rig = rig;
            qa.outputFolder = folder;
            qa.StartCoroutine(qa.Run(list));
            Debug.Log($"[Ward 13] QA capture started for {list.Count} character(s) -> {folder}");
        }

        static List<(string, GameObject)> FindModels()
        {
            var found = AssetDatabase.FindAssets("t:Model", new[] { CharactersRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.EndsWith("_rigged.fbx"))
                .ToDictionary(p => Path.GetFileNameWithoutExtension(p).Replace("_rigged", ""), p => p);

            var list = new List<(string, GameObject)>();
            foreach (string n in Order.Concat(found.Keys.Except(Order)))
            {
                if (!found.TryGetValue(n, out string path)) continue;
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                bool human = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().Any(a => a.isValid && a.isHuman);
                if (go != null && human) list.Add((n, go));
                else Debug.LogWarning($"[Ward 13] Skipped {n}: not imported as Humanoid yet (run Ward 13 > 3).");
            }
            return list;
        }

        const string Loco = Mixamo + "/Locomotion";
        const string BreathingIdle = Mixamo + "/Shared/YBot_Reference_WithSkin_BreathingIdle.fbx";
        const string WalkClip = Mixamo + "/Shared/Walk_InPlace.fbx";
        // Interaction clips used to test bending and reaching (pick up from the floor, open a door).
        const string PickUpFbx = Mixamo + "/Player/Player_PickUp.fbx";
        const string OpenDoorFbx = Mixamo + "/Player/Player_OpenDoor.fbx";

        /// <summary>
        /// Import settings for every locomotion clip: Humanoid, looping, root motion baked into the pose.
        /// Root rotation is based on BODY ORIENTATION (not "Original"), so a clip that was recorded slightly
        /// turned (the old crouch clips were 16-21 degrees off) still faces straight ahead.
        /// </summary>
        // Clips tried and rejected (Mixamo "Torch" pack: one arm stays raised holding a torch). Moved to the trash.
        static readonly string[] Rejected =
        {
            Loco + "/W13_CrouchIdle.fbx", Loco + "/W13_CrouchWalk_InPlace.fbx", Loco + "/W13_RunB_InPlace.fbx",
        };
        // Locomotion clips chosen on 2 Dec after comparing candidates: Mixamo "Medium Run" and "Sneaking Forward".
        const string RunFbx = Loco + "/W13_Run_InPlace.fbx";
        const string CrouchWalkFbx = Loco + "/W13_CrouchSneak_InPlace.fbx";
        // Phase of the sneak walk held as the crouch idle (QA scan: both feet flat).
        const float CrouchIdlePhase = 0.61f;

        public static void PrepareLocomotionClips()
        {
            foreach (string r in Rejected)
                if (AssetDatabase.LoadAssetAtPath<Object>(r) != null) AssetDatabase.MoveAssetToTrash(r);

            // The reference Y Bot (exported WITH its mesh) is in a true T-pose. The animation files were exported
            // without the mesh, so their own skeleton "rest pose" is just the first animation frame; building an avatar
            // from that bakes the first frame's foot angles into every clip (the left foot came out pointed down and
            // twisted, past its joint limit, in walk / run / crouch). So every clip borrows the reference avatar.
            var refImp = AssetImporter.GetAtPath(BreathingIdle) as ModelImporter;
            if (refImp != null && (refImp.animationType != ModelImporterAnimationType.Human || refImp.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel))
            {
                refImp.animationType = ModelImporterAnimationType.Human;
                refImp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                refImp.SaveAndReimport();
            }
            Avatar refAvatar = AssetDatabase.LoadAllAssetsAtPath(BreathingIdle).OfType<Avatar>().FirstOrDefault(a => a.isValid && a.isHuman);
            if (refAvatar == null) Debug.LogError("[Ward 13] Reference Y Bot avatar missing: " + BreathingIdle);

            var paths = AssetDatabase.FindAssets("t:Model", new[] { Loco }).Select(AssetDatabase.GUIDToAssetPath)
                .Concat(new[] { BreathingIdle, WalkClip, PickUpFbx, OpenDoorFbx }).Distinct();
            foreach (string path in paths)
            {
                var imp = AssetImporter.GetAtPath(path) as ModelImporter;
                if (imp == null) continue;
                imp.animationType = ModelImporterAnimationType.Human;
                if (path == BreathingIdle || refAvatar == null) imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                else { imp.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; imp.sourceAvatar = refAvatar; }
                imp.SaveAndReimport();

                ModelImporterClipAnimation[] clips = imp.defaultClipAnimations;
                if (path == CrouchWalkFbx && clips.Length > 0)
                {
                    // Crouch idle = one held frame of the sneak walk (same height, posture and arms as the walk, both
                    // feet flat: QA phase scan 0.61). Replaces Mixamo "Crouching Idle", which squatted on its toes
                    // tipping forward.
                    var walk = clips[0];
                    walk.name = "SneakWalk";
                    int f = Mathf.RoundToInt(walk.firstFrame + CrouchIdlePhase * (walk.lastFrame - walk.firstFrame));
                    var pose = new ModelImporterClipAnimation { name = "SneakIdlePose", takeName = walk.takeName, firstFrame = f, lastFrame = f + 1 };
                    clips = new[] { walk, pose };
                }
                foreach (var clip in clips)
                {
                    bool action = path == PickUpFbx || path == OpenDoorFbx;
                    clip.loopTime = !action;
                    clip.loopPose = !action;
                    clip.lockRootRotation = true;        clip.keepOriginalOrientation = false;   // body orientation
                    clip.lockRootHeightY = true;         clip.keepOriginalPositionY = true;      // keep crouch height
                    // Locomotion is played in place. Actions keep their own travel (a step through the door, a step
                    // towards the object) as root motion, which ActionRootMotion applies to the character controller,
                    // so the body does not drift off the capsule and snap back when the action ends.
                    clip.lockRootPositionXZ = !action;   clip.keepOriginalPositionXZ = false;    // centre of mass
                    clip.heightFromFeet = false;
                    clip.rotationOffset = 0f;
                }
                imp.clipAnimations = clips;
                imp.SaveAndReimport();
            }
        }

        static AnimatorController BuildController()
        {
            PrepareLocomotionClips();
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
                AssetDatabase.DeleteAsset(ControllerPath);

            var c = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            c.AddParameter("Speed", AnimatorControllerParameterType.Float);      // reference speed (m/s / humanScale)
            c.AddParameter("Crouch", AnimatorControllerParameterType.Bool);
            c.AddParameter("IdleVariant", AnimatorControllerParameterType.Float);
            c.AddParameter("RunVariant", AnimatorControllerParameterType.Float);
            c.AddParameter("CrouchVariant", AnimatorControllerParameterType.Float);
            c.AddParameter("PickUp", AnimatorControllerParameterType.Trigger);
            c.AddParameter("OpenDoor", AnimatorControllerParameterType.Trigger);

            c.CreateBlendTreeInController("Locomotion", out BlendTree loco, 0);
            loco.blendType = BlendTreeType.Simple1D;
            loco.blendParameter = "Speed";
            loco.useAutomaticThresholds = false;

            BlendTree idle = loco.CreateBlendTreeChild(0f);
            idle.name = "Idle"; idle.blendType = BlendTreeType.Simple1D; idle.blendParameter = "IdleVariant"; idle.useAutomaticThresholds = false;
            AddClip(idle, BreathingIdle, 0f);
            AddClip(idle, Loco + "/W13_IdleA.fbx", 1f);
            AddClip(idle, Loco + "/W13_IdleB.fbx", 2f);

            AddClip(loco, WalkClip, TestCharacterMover.RefWalk);

            // Run: Mixamo "Medium Run" (athletic run: knees lift, feet land flat, short airborne phase), played at its
            // natural speed. Picked on 2 Dec over the old jog (feet dangled toes-down in the air) and Standard / Fast runs.
            AddClip(loco, RunFbx, TestCharacterMover.RefRun);

            c.CreateBlendTreeInController("Crouch", out BlendTree crouch, 0);
            crouch.blendType = BlendTreeType.Simple1D;
            crouch.blendParameter = "Speed";
            crouch.useAutomaticThresholds = false;
            // Crouch: Mixamo "Sneaking Forward" slowed down (+ one held frame of it as the idle), hips lowered further by
            // FootIKGrounder.crouchDrop and the torso lifted by crouchTorsoLift so the crouch is low but upright.
            AddClip(crouch, CrouchWalkFbx, 0f, "SneakIdlePose");
            AddClip(crouch, CrouchWalkFbx, TestCharacterMover.RefCrouch, "SneakWalk");
            ChildMotion[] cc = crouch.children;
            cc[1].timeScale = TestCharacterMover.CrouchClipTimeScale;
            crouch.children = cc;

            AnimatorStateMachine sm = c.layers[0].stateMachine;
            AnimatorState locoState = sm.states.First(s => s.state.name == "Locomotion").state;
            AnimatorState crouchState = sm.states.First(s => s.state.name == "Crouch").state;
            locoState.iKOnFeet = true;     // feet follow the source animation's foot positions (no sinking / floating)
            crouchState.iKOnFeet = true;
            sm.defaultState = locoState;

            // IK pass on: FootIKGrounder plants the feet on stairs / slopes in OnAnimatorIK.
            AnimatorControllerLayer[] layers = c.layers;
            layers[0].iKPass = true;
            c.layers = layers;

            // Interaction actions (tag "Action"): from standing, play once, then back to locomotion.
            foreach (var (stateName, fbx, trigger) in new[] { ("PickUp", PickUpFbx, "PickUp"), ("OpenDoor", OpenDoorFbx, "OpenDoor") })
            {
                AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().FirstOrDefault(a => !a.name.StartsWith("__preview__"));
                if (clip == null) { Debug.LogWarning("[Ward 13] Missing action clip: " + fbx); continue; }
                AnimatorState st = sm.AddState(stateName);
                st.motion = clip; st.tag = "Action"; st.iKOnFeet = true;
                AnimatorStateTransition into = locoState.AddTransition(st);
                into.hasExitTime = false; into.duration = 0.15f;
                into.AddCondition(AnimatorConditionMode.If, 0f, trigger);
                AnimatorStateTransition back = st.AddTransition(locoState);
                back.hasExitTime = true; back.exitTime = 0.92f; back.duration = 0.2f;
            }

            AnimatorStateTransition toCrouch = locoState.AddTransition(crouchState);
            toCrouch.hasExitTime = false; toCrouch.duration = 0.25f;
            toCrouch.AddCondition(AnimatorConditionMode.If, 0f, "Crouch");
            AnimatorStateTransition toStand = crouchState.AddTransition(locoState);
            toStand.hasExitTime = false; toStand.duration = 0.25f;
            toStand.AddCondition(AnimatorConditionMode.IfNot, 0f, "Crouch");

            AssetDatabase.SaveAssets();
            return c;
        }

        static void AddClip(BlendTree tree, string fbxPath, float threshold, string clipName = null)
        {
            AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(fbxPath)
                .OfType<AnimationClip>()
                .FirstOrDefault(a => !a.name.StartsWith("__preview__") && (clipName == null || a.name == clipName));
            if (clip == null) { Debug.LogWarning("[Ward 13] Missing clip: " + fbxPath); return; }
            tree.AddChild(clip, threshold);
        }

        static void BuildTerrain()
        {
            // Ground texture: a soft green-grey noise, generated so the scene needs no downloads.
            string texPath = Folder + "/CT_Ground.png";
            var tex = new Texture2D(128, 128, TextureFormat.RGB24, false);
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.09f, y * 0.09f) * 0.7f + Mathf.PerlinNoise(x * 0.4f, y * 0.4f) * 0.3f;
                    tex.SetPixel(x, y, Color.Lerp(new Color(0.27f, 0.34f, 0.20f), new Color(0.43f, 0.47f, 0.31f), n));
                }
            File.WriteAllBytes(texPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(texPath);
            var groundTex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);

            string layerPath = Folder + "/CT_Ground.terrainlayer";
            AssetDatabase.DeleteAsset(layerPath);
            var layer = new TerrainLayer { diffuseTexture = groundTex, tileSize = new Vector2(5f, 5f) };
            AssetDatabase.CreateAsset(layer, layerPath);

            // 100 x 100 m: flat 22 m circle in the middle, gentle hills (up to ~7 m) towards the edges.
            const int res = 257;
            var data = new TerrainData { heightmapResolution = res, size = new Vector3(100f, 8f, 100f) };
            var h = new float[res, res];
            for (int z = 0; z < res; z++)
                for (int x = 0; x < res; x++)
                {
                    float wx = x / (res - 1f) * 100f - 50f, wz = z / (res - 1f) * 100f - 50f;
                    float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(22f, 48f, Mathf.Sqrt(wx * wx + wz * wz)));
                    h[z, x] = t * (0.35f + 0.6f * Mathf.PerlinNoise(x * 0.035f, z * 0.035f));
                }
            data.SetHeights(0, 0, h);
            data.terrainLayers = new[] { layer };

            string dataPath = Folder + "/CT_Terrain.asset";
            AssetDatabase.DeleteAsset(dataPath);
            AssetDatabase.CreateAsset(data, dataPath);

            GameObject terrain = Terrain.CreateTerrainGameObject(data);
            terrain.name = "Terrain";
            terrain.transform.position = new Vector3(-50f, 0f, -50f);
        }

        static void BuildProps()
        {
            var props = new GameObject("TestProps").transform;

            // Ramp (13 degrees) up to a platform, to check feet on a slope.
            Box(props, "Ramp", new Vector3(6f, 0.9f, 9f), new Vector3(3f, 0.2f, 8f), Quaternion.Euler(-13f, 0f, 0f));
            Box(props, "Ramp_Top", new Vector3(6f, 0.9f, 14.4f), new Vector3(3f, 1.8f, 3f), Quaternion.identity);

            // Steps (15 cm each) up to a platform.
            for (int i = 0; i < 6; i++)
            {
                float stepH = 0.15f * (i + 1);
                Box(props, "Step_" + (i + 1), new Vector3(-6f, stepH * 0.5f, 6f + i * 0.6f), new Vector3(3f, stepH, 0.6f), Quaternion.identity);
            }
            Box(props, "Steps_Top", new Vector3(-6f, 0.45f, 10.8f), new Vector3(3f, 0.9f, 3f), Quaternion.identity);

            // A doorway-sized frame (2.1 m) to judge character height against.
            Box(props, "Door_Left", new Vector3(-0.7f, 1.05f, 8f), new Vector3(0.2f, 2.1f, 0.2f), Quaternion.identity);
            Box(props, "Door_Right", new Vector3(0.7f, 1.05f, 8f), new Vector3(0.2f, 2.1f, 0.2f), Quaternion.identity);
            Box(props, "Door_Top", new Vector3(0f, 2.15f, 8f), new Vector3(1.6f, 0.1f, 0.2f), Quaternion.identity);
        }

        static void Box(Transform parent, string name, Vector3 pos, Vector3 size, Quaternion rot)
        {
            GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            b.name = name;
            b.transform.SetParent(parent, false);
            b.transform.SetPositionAndRotation(pos, rot);
            b.transform.localScale = size;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
#endif
