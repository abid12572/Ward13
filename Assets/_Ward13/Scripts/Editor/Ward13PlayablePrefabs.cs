#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Builds the playable character prefabs (Player 1-3) for the vertical slice and points the PlayerSpawner in
    /// Abid's game scenes at them (replacing the capsule placeholders, which are left in the project untouched).
    /// The prefab root matches the placeholders: pivot at the capsule centre, CharacterController, ThirdPersonMovement,
    /// PlayerInteraction and a CameraTarget child. The model child carries the Animator, foot IK and our controller.
    /// </summary>
    public static class Ward13PlayablePrefabs
    {
        const string Chars = "Assets/_Ward13/Models/Characters";
        const string OutDir = "Assets/_Ward13/Prefabs/Player/PlayableCharacters";
        const string Controller = "Assets/_Ward13/Animations/Mixamo/Shared/Character_TestLocomotion.controller";
        static readonly string[] Scenes =
        {
            "Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity",
            "Assets/_Ward13/Scenes/VerticalSlice/Hospital.unity",
            "Assets/_Ward13/Scenes/VerticalSlice/Ward13.unity",
        };
        // PlayerSpawner field -> our character, in the selection card order (Haider, Areeba, Abid = Player 1, 2, 3).
        static readonly (string field, string player, float height)[] Map =
        {
            ("haiderPrefab", "Player1", 1.75f), ("areebaPrefab", "Player2", 1.78f), ("abidPrefab", "Player3", 1.62f),
        };

        [MenuItem("Ward 13/6. Build Playable Prefabs + Use Them In Game Scenes")]
        static void Run()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller);
            if (controller == null) { EditorUtility.DisplayDialog("Ward 13", "Run 5. Build Character Test Scene first (it builds the animator controller).", "OK"); return; }
            if (!AssetDatabase.IsValidFolder(OutDir)) AssetDatabase.CreateFolder("Assets/_Ward13/Prefabs/Player", "PlayableCharacters");

            var refs = new Dictionary<string, (long id, string guid)>();
            var log = new List<string>();
            foreach (var (field, player, h) in Map)
            {
                var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{Chars}/{player}/{player}_rigged.fbx");
                if (model == null) { log.Add("MISSING model " + player); continue; }

                var root = new GameObject(player) { layer = 6 };
                var cc = root.AddComponent<CharacterController>();
                cc.height = h; cc.radius = 0.3f; cc.center = Vector3.zero;
                cc.stepOffset = 0.3f; cc.slopeLimit = 45f; cc.skinWidth = 0.05f;
                root.AddComponent<ThirdPersonMovement>();
                root.AddComponent<PlayerInteraction>();
                root.AddComponent<Ward13.Characters.PlayableCharacterAnimator>();

                var visual = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
                visual.name = player + "_Model";
                visual.transform.localPosition = new Vector3(0f, -h * 0.5f - cc.skinWidth * 0.5f, 0f);
                visual.transform.localRotation = Quaternion.identity;
                var anim = visual.GetComponent<Animator>();
                if (anim == null) anim = visual.AddComponent<Animator>();
                anim.runtimeAnimatorController = controller;
                anim.applyRootMotion = false;
                anim.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
                visual.AddComponent<Ward13.Characters.FootIKGrounder>();
                foreach (var t in visual.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 6;

                // Same camera framing as the placeholders: 2.5 m above the feet.
                var camTarget = new GameObject("CameraTarget") { layer = 6 };
                camTarget.transform.SetParent(root.transform, false);
                camTarget.transform.localPosition = new Vector3(0f, -h * 0.5f + 2.5f, 0f);

                string path = $"{OutDir}/{player}.prefab";
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
                Object.DestroyImmediate(root);
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(prefab, out string guid, out long id);
                refs[field] = (id, guid);
                log.Add($"prefab {path} (guid {guid})");
            }

            // Point the spawners at the new prefabs: change only the three prefab reference lines in each scene.
            foreach (string scene in Scenes)
            {
                string full = Path.GetFullPath(scene);
                if (!File.Exists(full)) { log.Add("scene not found " + scene); continue; }
                string text = File.ReadAllText(full);
                int n = 0;
                foreach (var kv in refs)
                {
                    var rx = new Regex(@"(\n\s*" + kv.Key + @": )\{fileID: -?\d+, guid: [0-9a-f]{32}, type: 3\}");
                    text = rx.Replace(text, m => { n++; return m.Groups[1].Value + "{fileID: " + kv.Value.id + ", guid: " + kv.Value.guid + ", type: 3}"; });
                }
                File.WriteAllText(full, text);
                log.Add($"{scene}: {n} spawner references set");
            }
            AssetDatabase.Refresh();
            string report = string.Join("\n", log);
            Debug.Log("[Ward 13] Playable prefabs:\n" + report);
            File.WriteAllText(Path.GetFullPath("../CharacterWork/playable_prefabs.txt"), report);
            EditorUtility.DisplayDialog("Ward 13", report + "\n\nPlay MainMenu (or CharacterSelection) and pick a character.\nRun 8 to label the selection cards Player 1, 2, 3.", "OK");
        }
    }
}
#endif
