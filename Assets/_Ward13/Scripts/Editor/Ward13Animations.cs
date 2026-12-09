#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Ward13.Characters;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Ward 13 > 1. Prepare Animation Clips  – import settings for every Mixamo clip (Humanoid, loops, root motion).
    /// Ward 13 > 3. Build Player Animator Controller – Animations/Player/Player_Locomotion.controller:
    ///   Locomotion blend tree (Idle / Walk / Run on "Speed") and Crouch blend tree (idle pose / sneak on "Speed"),
    ///   switched by the "Crouch" bool, IK pass on for FootIKGrounder.
    /// </summary>
    public static class Ward13Animations
    {
        const string Mixamo = "Assets/_Ward13/Animations/Mixamo";
        public const string PlayerController = "Assets/_Ward13/Animations/Player/Player_Locomotion.controller";

        // Player clips (Mixamo "Y Bot", exported without skin, played in place).
        const string Loco = Mixamo + "/Locomotion";
        const string BreathingIdle = Mixamo + "/Shared/YBot_Reference_WithSkin_BreathingIdle.fbx";
        const string WalkClip = Mixamo + "/Shared/Walk_InPlace.fbx";
        const string RunFbx = Loco + "/W13_Run_InPlace.fbx";
        const string CrouchWalkFbx = Loco + "/W13_CrouchSneak_InPlace.fbx";
        const string PickUpFbx = Mixamo + "/Player/Player_PickUp.fbx";
        const string OpenDoorFbx = Mixamo + "/Player/Player_OpenDoor.fbx";
        const float CrouchIdlePhase = 0.61f;   // frame of the sneak walk used as the crouch idle (both feet flat)

        // NPC + enemy clip folders (each clip gets its own Humanoid avatar).
        static readonly string[] OwnAvatarFolders =
        {
            Mixamo + "/NPC", Mixamo + "/DrHale", Mixamo + "/BurnedNurse", Mixamo + "/CrawlingPatient", Mixamo + "/Patient27",
        };

        // =====================================================================================================
        [MenuItem("Ward 13/1. Prepare Animation Clips (Humanoid + loops)")]
        public static void PrepareClips()
        {
            int n = PrepareNpcAndEnemyClips();
            PreparePlayerClips();
            EditorUtility.DisplayDialog("Ward 13", $"Prepared {n} NPC / enemy clips and the player locomotion clips.\n\nNext: Ward 13 > 2. Import Rigged Characters.", "OK");
        }

        /// <summary>NPC and enemy clips: Humanoid, loop the idle / walk / talk / sit ones, root motion baked into the pose.</summary>
        static int PrepareNpcAndEnemyClips()
        {
            int changed = 0;
            foreach (string path in AssetDatabase.FindAssets("t:Model", OwnAvatarFolders.Where(AssetDatabase.IsValidFolder).ToArray())
                         .Select(AssetDatabase.GUIDToAssetPath))
            {
                if (!(AssetImporter.GetAtPath(path) is ModelImporter imp)) continue;
                imp.animationType = ModelImporterAnimationType.Human;
                imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                imp.SaveAndReimport();   // so defaultClipAnimations exist as Humanoid
                string name = System.IO.Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                bool loop = new[] { "idle", "walk", "run", "crawl", "talking", "sitting", "search" }.Any(name.Contains);
                var clips = imp.defaultClipAnimations;
                foreach (var clip in clips)
                {
                    clip.loopTime = clip.loopPose = loop;
                    clip.lockRootRotation = clip.lockRootHeightY = clip.lockRootPositionXZ = true;
                    clip.keepOriginalOrientation = clip.keepOriginalPositionY = clip.keepOriginalPositionXZ = true;
                }
                imp.clipAnimations = clips;
                imp.SaveAndReimport();
                changed++;
            }
            return changed;
        }

        /// <summary>
        /// Player clips. The reference Y Bot (exported WITH its mesh) is in a true T-pose; the other clips were exported
        /// without the mesh, so their own "rest pose" is just their first frame. Building an avatar from that bakes the
        /// first frame's foot angles into every clip, so every player clip borrows the reference avatar instead.
        /// </summary>
        public static void PreparePlayerClips()
        {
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
                if (!(AssetImporter.GetAtPath(path) is ModelImporter imp)) continue;
                imp.animationType = ModelImporterAnimationType.Human;
                if (path == BreathingIdle || refAvatar == null) imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                else { imp.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; imp.sourceAvatar = refAvatar; }
                imp.SaveAndReimport();

                ModelImporterClipAnimation[] clips = imp.defaultClipAnimations;
                if (path == CrouchWalkFbx && clips.Length > 0)
                {
                    // Crouch idle = one held frame of the sneak walk (same height and posture as the walk, feet flat).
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
                    clip.lockRootRotation = true;   clip.keepOriginalOrientation = false;   // body orientation
                    clip.lockRootHeightY = true;    clip.keepOriginalPositionY = true;      // keep crouch height
                    clip.lockRootPositionXZ = true; clip.keepOriginalPositionXZ = false;    // played in place
                    clip.heightFromFeet = false;
                    clip.rotationOffset = 0f;
                }
                imp.clipAnimations = clips;
                imp.SaveAndReimport();
            }
        }

        // =====================================================================================================
        [MenuItem("Ward 13/3. Build Player Animator Controller")]
        public static void BuildPlayerControllerMenu()
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(PlayerController) != null &&
                !EditorUtility.DisplayDialog("Ward 13", "Player_Locomotion.controller already exists.\nRebuild it from scratch? (Then run 4. Build Player Prefabs again.)", "Rebuild", "Cancel"))
                return;
            BuildPlayerController();
            EditorUtility.DisplayDialog("Ward 13", "Built " + PlayerController + "\n\nNext: Ward 13 > 4. Build Player Prefabs.", "OK");
        }

        public static AnimatorController BuildPlayerController()
        {
            PreparePlayerClips();
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(PlayerController) != null) AssetDatabase.DeleteAsset(PlayerController);
            EnsureFolder("Assets/_Ward13/Animations/Player");

            var c = AnimatorController.CreateAnimatorControllerAtPath(PlayerController);
            c.AddParameter("Speed", AnimatorControllerParameterType.Float);      // reference speed (m/s / humanScale)
            c.AddParameter("Crouch", AnimatorControllerParameterType.Bool);
            c.AddParameter("IdleVariant", AnimatorControllerParameterType.Float);

            // Standing: idle (3 variants) -> walk -> run, blended by Speed.
            c.CreateBlendTreeInController("Locomotion", out BlendTree loco, 0);
            loco.blendType = BlendTreeType.Simple1D;
            loco.blendParameter = "Speed";
            loco.useAutomaticThresholds = false;
            BlendTree idle = loco.CreateBlendTreeChild(0f);
            idle.name = "Idle"; idle.blendType = BlendTreeType.Simple1D; idle.blendParameter = "IdleVariant"; idle.useAutomaticThresholds = false;
            AddClip(idle, BreathingIdle, 0f);
            AddClip(idle, Loco + "/W13_IdleA.fbx", 1f);
            AddClip(idle, Loco + "/W13_IdleB.fbx", 2f);
            AddClip(loco, WalkClip, PlayableCharacterAnimator.RefWalk);
            AddClip(loco, RunFbx, PlayableCharacterAnimator.RefRun);

            // Crouching: held sneak pose -> sneak walk (slowed down), blended by Speed.
            c.CreateBlendTreeInController("Crouch", out BlendTree crouch, 0);
            crouch.blendType = BlendTreeType.Simple1D;
            crouch.blendParameter = "Speed";
            crouch.useAutomaticThresholds = false;
            AddClip(crouch, CrouchWalkFbx, 0f, "SneakIdlePose");
            AddClip(crouch, CrouchWalkFbx, PlayableCharacterAnimator.RefCrouch, "SneakWalk");
            ChildMotion[] cc = crouch.children;
            if (cc.Length > 1) { cc[1].timeScale = PlayableCharacterAnimator.CrouchClipTimeScale; crouch.children = cc; }

            AnimatorStateMachine sm = c.layers[0].stateMachine;
            AnimatorState locoState = sm.states.First(s => s.state.name == "Locomotion").state;
            AnimatorState crouchState = sm.states.First(s => s.state.name == "Crouch").state;
            locoState.iKOnFeet = crouchState.iKOnFeet = true;
            sm.defaultState = locoState;

            AnimatorControllerLayer[] layers = c.layers;
            layers[0].iKPass = true;        // FootIKGrounder plants the feet on stairs / slopes
            c.layers = layers;

            var toCrouch = locoState.AddTransition(crouchState);
            toCrouch.hasExitTime = false; toCrouch.duration = 0.25f;
            toCrouch.AddCondition(AnimatorConditionMode.If, 0f, "Crouch");
            var toStand = crouchState.AddTransition(locoState);
            toStand.hasExitTime = false; toStand.duration = 0.25f;
            toStand.AddCondition(AnimatorConditionMode.IfNot, 0f, "Crouch");

            AssetDatabase.SaveAssets();
            return c;
        }

        static void AddClip(BlendTree tree, string fbxPath, float threshold, string clipName = null)
        {
            AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(fbxPath).OfType<AnimationClip>()
                .FirstOrDefault(a => !a.name.StartsWith("__preview__") && (clipName == null || a.name == clipName));
            if (clip == null) { Debug.LogWarning("[Ward 13] Missing clip: " + fbxPath); return; }
            tree.AddChild(clip, threshold);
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
