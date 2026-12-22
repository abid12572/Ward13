#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Ward13.Level2;
using Ward13.Story;
using static Ward13.EditorTools.Ward13LevelBuilder;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Step 3 of Level 2: places the puzzles, the hiding lockers and the readable papers.
    /// Only the object "Ward13_Puzzles" is replaced when it runs again.
    /// </summary>
    public static class Ward13PuzzleBuilder
    {
        const string Art = "Assets/_Ward13/Environment/Ward13_Level2", Data = Art + "/Puzzles", RootName = "Ward13_Puzzles";

        // where the fuses lie: X, Z (they are dropped onto the table, shelf or floor below)
        static readonly Vector2[] Fuses = { new Vector2(11.25f, 15.1f), new Vector2(-5.2f, 24.6f), new Vector2(-6.75f, 38.05f), new Vector2(5.2f, 36.9f) };

        // hiding lockers: side of the corridor (-1 west, +1 east) and Z
        static readonly (int side, float z)[] Lockers = { (1, 33.2f), (-1, 50.9f), (1, 72.6f), (-1, 92.7f), (1, 111f), (-1, 131f) };

        static Transform root, level;
        static Material green;

        [MenuItem("Ward 13/9. Place Puzzles (Level 2)")]
        public static void Build()
        {
            if (Application.isPlaying) return;
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "Ward13")
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene("Assets/_Ward13/Scenes/Ward13.unity", OpenSceneMode.Single);
            }
            if (!AssetDatabase.IsValidFolder(Data)) AssetDatabase.CreateFolder(Art, "Puzzles");
            level = GameObject.Find(ProtectedName).transform;
            var old = GameObject.Find(RootName);
            if (old) Object.DestroyImmediate(old);
            root = new GameObject(RootName).transform;
            green = Unlit("W13_GlowGreen", new Color(.15f, 1.8f, .4f), null);

            var progress = root.gameObject.AddComponent<WardProgress>();
            PlaceStory(progress);
            PlaceFuses();
            PlaceFuseBox();
            PlaceXRays();
            PlaceLocker13();
            PlaceGenerator();
            PlaceExit();
            PlacePapers();
            PlaceHidingLockers();
            progress.fuseBox = root.Find("FuseBox"); progress.xrayBoard = root.Find("XRayBoard"); progress.locker13 = root.Find("Locker13_CodeLock");
            progress.generator = root.Find("Generator_Starter"); progress.exit = root.Find("EmergencyExit");
            PlaceFootprints();
            if (!Object.FindFirstObjectByType<PauseMenu>(FindObjectsInactive.Include)) PauseMenu.Build(root, null);
            Ward13EnemyBuilder.Rebake();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Without this the elevator (and the finished build) cannot load the Ward13 scene.</summary>
        [MenuItem("Ward 13/Tools/Add Ward13 to the build scene list")]
        static void AddToBuild()
        {
            const string path = "Assets/_Ward13/Scenes/Ward13.unity";
            if (EditorBuildSettings.scenes.All(s => s.path != path))
                EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(path, true)).ToArray();
            AssetDatabase.SaveAssets();
        }

        // ------------------------------------------------------------------ story scenes
        static void PlaceStory(WardProgress progress)
        {
            var story = root.gameObject.AddComponent<WardIntro>();
            // Adam waits in Patient Room 01, opposite the door
            var adam = Child(root, "Story_Adam", new Vector3(-8.6f, 0, 14.9f), 90);
            string path = Data + "/W13_Adam.controller";
            AssetDatabase.DeleteAsset(path);
            var c = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(path);
            c.layers[0].stateMachine.AddState("Stare").motion = Ward13EnemyBuilder.Clip("Patient27/Adam_StareIdle");
            Ward13EnemyBuilder.Model("Patient27_Adam", adam, c);
            story.adam = adam.gameObject;
            progress.adamsRoom = adam;
            story.adamView = View("Story_AdamView", new Vector3(-6.3f, 1.5f, 13.9f), new Vector3(-8.6f, 1.38f, 14.9f));

            story.hale = GameObject.Find("Ward13_Characters").GetComponentsInChildren<Ward13.AI.EnemyAI>(true).First();
            story.haleView = View("Story_HaleView", new Vector3(.8f, 1.5f, 59.4f), new Vector3(-1.9f, 1.35f, 63.5f));
        }

        static Transform View(string name, Vector3 eye, Vector3 look)
        {
            var t = Child(root, name, eye, 0);
            t.rotation = Quaternion.LookRotation(look - eye);
            return t;
        }

        // ------------------------------------------------------------------ puzzles
        static void PlaceFuses()
        {
            Physics.SyncTransforms();
            for (int i = 0; i < Fuses.Length; i++)
            {
                var p = new Vector3(Fuses[i].x, 0, Fuses[i].y);
                if (Physics.Raycast(new Vector3(p.x, 2.1f, p.z), Vector3.down, out var hit, 3f)) p.y = hit.point.y;
                Debug.Log($"[Ward 13] fuse {i + 1} lies on {(hit.collider ? hit.collider.name : "nothing")} at height {p.y:0.00}");
                var fuse = Thing<FusePickup>("Fuse_" + (i + 1), p + Vector3.up * .05f, new Vector3(.34f, .24f, .34f));
                FuseModel(fuse.transform, Vector3.zero, new Vector3(0, 30 + i * 50, 90), 1f);
                Glow(fuse.transform, new Vector3(0, .35f, 0), new Color(1f, .55f, .2f), 1.6f, 1.8f);
            }
        }

        static void PlaceFuseBox()
        {
            // The box from the electrical room moves to the utility room, close to the places where the fuses are.
            var box = level.Find("W07/Electrical/Fuse_Box");
            var at = new Vector3(5f, 1.45f, 45.6f);
            if (box) box.position = at;
            var target = Thing<FuseBox>("FuseBox", at, new Vector3(.8f, 1f, .2f));
            target.fuses = new GameObject[4];
            for (int i = 0; i < 4; i++)
            {
                var slot = level.Find("W07/Electrical/Fuse_Slot_" + (i + 1));
                var p = new Vector3(4.8f + i * .135f, 1.5f, 45.51f);
                if (slot) slot.position = p;
                target.fuses[i] = FuseModel(target.transform, p - at + Vector3.back * .03f, Vector3.zero, .8f);
            }
            Box(target.transform, "Status_Light", new Vector3(0, .37f, -.1f), new Vector3(.09f, .05f, .03f), "GlowRed");
            target.statusLight = target.transform.Find("Status_Light").GetComponent<Renderer>();
            target.greenLight = green;
            Box(target.transform, "Plate", new Vector3(0, .62f, .06f), new Vector3(.9f, .2f, .03f), "Black");
            Label(target.transform, "Sign", "FUSE BOX", new Vector3(0, .62f, .03f), 0, new Vector2(.8f, .16f), new Color(.95f, .8f, .35f), true);
            Glow(target.transform, new Vector3(0, .8f, -.9f), new Color(1f, .75f, .45f), 4f, 4.5f);
        }

        static void PlaceXRays()
        {
            var at = new Vector3(-6.4f, 1.65f, 58.72f);
            var board = Thing<XRayBoard>("XRayBoard", at, new Vector3(2.3f, 1f, .16f));
            board.films = new Renderer[4];
            for (int i = 0; i < 4; i++)
            {
                var plain = level.Find("W04/XRay_Board/XRay_Panel_" + (i + 1));
                if (plain) plain.gameObject.SetActive(false);        // replaced by the real films
                var film = GameObject.CreatePrimitive(PrimitiveType.Quad);
                film.name = "Film_" + (i + 1);
                Object.DestroyImmediate(film.GetComponent<Collider>());
                film.transform.SetParent(board.transform, false);
                film.transform.position = new Vector3(-7.2f + i * .54f, 1.65f, 58.765f);
                film.transform.localScale = new Vector3(.46f, .68f, 1);
                film.GetComponent<Renderer>().sharedMaterial = Unlit("W13_XRay_" + (i + 1), Color.white * 1.15f, AssetDatabase.LoadAssetAtPath<Texture2D>($"{Data}/W13_XRay_{i + 1}.png"));
                board.films[i] = film.GetComponent<Renderer>();
            }
            board.glow = Glow(board.transform, new Vector3(0, .1f, -.9f), new Color(.62f, .85f, 1f), 6f, 5f);
            board.view = Child(board.transform, "View", new Vector3(0, 0, -1.3f), 0);
        }

        static void PlaceLocker13()
        {
            // the first bank of lockers in the staff locker room gets an electronic lock
            var near = new Vector3(-5.6f, 0, 41.4f);
            var bank = level.Find("Props/Room_W_41").Cast<Transform>().Where(t => t.name.StartsWith("PF_HV2_StaffLockers")).OrderBy(t => (t.position - near).sqrMagnitude).First();
            var b = BoundsOf(bank);
            var target = Thing<CodeLock>("Locker13_CodeLock", new Vector3(b.center.x, 1.3f, b.max.z + .04f), new Vector3(.55f, .75f, .14f));
            var t = target.transform;
            Box(t, "Lock", Vector3.zero, new Vector3(.2f, .28f, .05f), "DarkSteel");
            Box(t, "Status_Light", new Vector3(0, .09f, .03f), new Vector3(.12f, .04f, .02f), "GlowRed");
            target.statusLight = t.Find("Status_Light").GetComponent<Renderer>();
            target.greenLight = green;
            Label(t, "Number", "13", new Vector3(0, .36f, .02f), 180, new Vector2(.4f, .3f), new Color(1f, .2f, .12f), true);
            Glow(t, new Vector3(0, .6f, .8f), new Color(1f, .45f, .3f), 2.5f, 3f);
        }

        static void PlaceGenerator()
        {
            var target = Thing<GeneratorSwitch>("Generator_Starter", new Vector3(5.45f, 1.3f, 119.4f), new Vector3(.3f, .8f, 1f));
            target.statusLight = level.Find("W07/Generator/Control_Light").GetComponent<Renderer>();
            target.greenLight = green;
            target.exitLights = new[] { 130.5f, 136.5f, 141f }.Select(z =>
            {
                var l = Glow(target.transform, Vector3.zero, new Color(.75f, 1f, .85f), 9f, 8f);
                l.name = "Exit_Light"; l.transform.position = new Vector3(0, 2.7f, z);
                return l;
            }).ToArray();
        }

        static void PlaceExit()
        {
            var target = Thing<WardExit>("EmergencyExit", new Vector3(0, 1.2f, 142.02f), new Vector3(2.3f, 2.2f, .12f));
            var panel = target.gameObject.AddComponent<BoxCollider>();
            panel.center = new Vector3(1.5f, .1f, 0); panel.size = new Vector3(.45f, .7f, .14f);
            var door = level.Find("W08/ExitDoor");
            target.leftDoor = new[] { door.Find("Leaf_Left"), door.Find("Bar_Left") };
            target.rightDoor = new[] { door.Find("Leaf_Right"), door.Find("Bar_Right") };
            target.statusLight = door.Find("Lock_Light").GetComponent<Renderer>();
            target.greenLight = green;
        }

        static void PlacePapers()
        {
            void Paper(string decal, string title, string text)
            {
                var sheet = level.Find("Decals/" + decal);
                var paper = Thing<ReadablePaper>(decal.Replace("STORY_", "Paper_"), sheet.position + Vector3.up * .05f, new Vector3(.4f, .14f, .4f));
                paper.title = title; paper.text = text;
                Glow(paper.transform, new Vector3(0, .5f, 0), new Color(1f, .9f, .7f), 1.5f, 1.6f);
            }
            Paper("STORY_Patient27_Record", "PATIENT RECORD No. 27", "Name:   Adam\nWard:   13\nDoctor: V. Hale\n\nTreatment 1 ..... no change\nTreatment 4 ..... screaming\nTreatment 9 ..... silent\n\nFamily not informed.\nContinue.\n\n<color=#8A1C14><b>CONFIDENTIAL</b></color>");
            Paper("STORY_Fire_Report", "INCIDENT REPORT", "Fire started: 3:13 AM\nLocation: Ward 13\n\nDoors were locked from the outside.\n\nStaff lost:     9\nPatients lost: 26\n\nOne patient not found.\n\n<color=#8A1C14><b>DESTROY</b></color>");
            Paper("STORY_Closure_Order", "CLOSURE ORDER", "Ward 13 is to be removed from all floor plans.\n\nLift button 13: disabled.\nStaff will say the ward never existed.\n\nSigned: Administration\n\n<color=#8A1C14><b>APPROVED</b></color>");
        }

        static void PlaceHidingLockers()
        {
            foreach (var (side, z) in Lockers)
            {
                var hide = new GameObject($"HideLocker_z{z:0}").AddComponent<HideLocker>();
                hide.transform.SetParent(root, false);
                var bank = Prop("PF_HV2_StaffLockers", new Vector3(side * 1.7f, 0, z), Quaternion.Euler(0, -side * 90, 0), StyleAt(z), hide.transform);
                var b = BoundsOf(bank.transform);
                bank.transform.position += Vector3.right * (side * 1.98f - (side > 0 ? b.max.x : b.min.x));     // back against the wall
                b = BoundsOf(bank.transform);
                if (!bank.GetComponentInChildren<Collider>())
                {
                    var c = hide.gameObject.AddComponent<BoxCollider>(); c.center = b.center; c.size = b.size;
                }
                float front = side > 0 ? b.min.x : b.max.x;
                hide.view = Child(hide.transform, "View", new Vector3(front - side * .1f, 1.5f, z), -side * 90);
            }
        }

        static void PlaceFootprints()
        {
            var m = Unlit("W13_Footprint", Color.white, AssetDatabase.LoadAssetAtPath<Texture2D>(Data + "/W13_Footprint.png"));
            m.SetFloat("_Surface", 1); m.SetFloat("_Cull", 0); m.SetFloat("_ZWrite", 0);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", 1); m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent + 10;
            Child(root, "Footprints", Vector3.zero, 0).gameObject.AddComponent<WardGuide>().footprint = m;
        }

        // ------------------------------------------------------------------ helpers
        /// <summary>An object the player can press E on.</summary>
        static T Thing<T>(string name, Vector3 at, Vector3 touchSize) where T : MonoBehaviour
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = at;
            go.AddComponent<BoxCollider>().size = touchSize;
            return go.AddComponent<T>();
        }

        static GameObject FuseModel(Transform parent, Vector3 at, Vector3 euler, float scale)
        {
            var g = Child(parent, "Fuse_Model", at, 0);
            g.localEulerAngles = euler; g.localScale = Vector3.one * scale;
            Tube(g, "Body", Vector3.zero, .032f, .13f, Vector3.zero, "GlowEmber");
            foreach (int s in new[] { -1, 1 }) Tube(g, "Cap", new Vector3(0, s * .08f, 0), .04f, .05f, Vector3.zero, "Steel");
            foreach (var c in g.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            return g.gameObject;
        }

        static Transform Child(Transform parent, string name, Vector3 at, float angle)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = at; t.localEulerAngles = new Vector3(0, angle, 0);
            return t;
        }

        static Light Glow(Transform parent, Vector3 at, Color colour, float power, float range)
        {
            var l = Child(parent, "Light", at, 0).gameObject.AddComponent<Light>();
            l.type = LightType.Point; l.color = colour; l.intensity = power; l.range = range; l.shadows = LightShadows.None;
            return l;
        }

        static Bounds BoundsOf(Transform t)
        {
            var all = t.GetComponentsInChildren<Renderer>();
            var b = all[0].bounds;
            foreach (var r in all) b.Encapsulate(r.bounds);
            return b;
        }

        static Material Unlit(string name, Color colour, Texture2D texture)
        {
            string path = $"{Data}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, path); }
            m.SetColor("_BaseColor", colour); m.SetTexture("_BaseMap", texture);
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
#endif
