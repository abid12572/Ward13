#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using Ward13.Story;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Builds the hospital level (GDD Level 1) inside Abid's Hospital_V2 scene:
    ///  • dialogue assets (Assets/_Ward13/Data/Dialogue) – created only if missing, so edits are kept
    ///  • the NPC animator controller (Idle / Talk / Sit) and NPC prefabs (Assets/_Ward13/Prefabs/NPC)
    ///  • under one root object "Ward13_HospitalLevel": story anchors, the five NPCs, the Story object
    ///    (HospitalStory + NightTransition + ElevatorPanel), the bed, the security desk, door hints, easter eggs
    ///    and the Patient 27 night glimpse
    ///  • moves PlayerSpawnPoint next to the bed in Patient Room 01
    /// Safe to run again: the root is rebuilt, but anchors / props you moved by hand keep their new positions.
    /// </summary>
    public static class Ward13HospitalLevel
    {
        const string ScenePath = "Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity";
        const string SelectionScene = "Assets/_Ward13/Scenes/VerticalSlice/CharacterSelection.unity";
        const string DialogueDir = "Assets/_Ward13/Data/Dialogue";
        const string NpcPrefabDir = "Assets/_Ward13/Prefabs/NPC";
        const string NpcAnimDir = "Assets/_Ward13/Animations/NPC";
        const string MatDir = "Assets/_Ward13/Materials/Story";
        const string Chars = "Assets/_Ward13/Models/Characters";
        const string Mixamo = "Assets/_Ward13/Animations/Mixamo";
        const string RootName = "Ward13_HospitalLevel";
        static readonly string[] KeepPoseGroups = { "Anchors", "Props", "EasterEggs", "DoorHints" };

        static readonly List<string> log = new List<string>();

        // =====================================================================================================
        [MenuItem("Ward 13/5. Build Hospital Level (NPCs, Story, Easter Eggs)")]
        static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            log.Clear();
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var talks = EnsureDialogues();
            var sounds = EnsureSounds();
            var nightProfile = EnsureNightProfile();
            var npcController = EnsureNpcController();
            var p27Controller = EnsureSingleClipController("NPC_Patient27", Mixamo + "/Patient27/Adam_CreepyIdle.fbx");
            // GDD + your notes: Sara and Dr. Malik stand; Rahim, Ayesha and Kareem sit.
            var prefabs = new Dictionary<string, GameObject>
            {
                ["Sara"] = BuildNpcPrefab("Sara", "NurseSara", "Nurse Sara", false, npcController),
                ["Malik"] = BuildNpcPrefab("Malik", "DrFarhanMalik", "Dr. Farhan Malik", false, npcController),
                ["Rahim"] = BuildNpcPrefab("Rahim", "MrRahim", "Mr. Rahim", true, npcController),
                ["Ayesha"] = BuildNpcPrefab("Ayesha", "Ayesha_Visitor", "Ayesha", true, npcController),
                ["Kareem"] = BuildNpcPrefab("Kareem", "Kareem_Guard", "Mr. Kareem", true, npcController),
            };
            var p27Prefab = BuildPatient27Prefab(p27Controller, sounds["Whisper"]);

            // Rebuild the level root. Objects you moved by hand last time keep their position.
            var saved = new Dictionary<string, (Vector3 p, Quaternion r, Vector3 s)>();
            var old = GameObject.Find(RootName);
            if (old != null)
            {
                foreach (string g in KeepPoseGroups)
                {
                    var group = old.transform.Find(g);
                    if (group == null) continue;
                    foreach (Transform c in group)
                    {
                        var auto = c.GetComponent<AutoPlacedPose>();
                        if (auto != null && auto.MovedByHand) saved[g + "/" + c.name] = (c.localPosition, c.localRotation, c.localScale);
                    }
                }
                Object.DestroyImmediate(old);
            }
            var root = new GameObject(RootName).transform;
            Transform anchors = Group(root, "Anchors"), npcs = Group(root, "NPCs"), props = Group(root, "Props"),
                eggs = Group(root, "EasterEggs"), hints = Group(root, "DoorHints");

            // ---------------- standing NPC anchors (drag to move; re-run keeps them) ----------------
            Vector3 spawn = new Vector3(-16.7f, 1.0f, 20.5f);
            var aSara = Anchor(anchors, "Sara_PatientRoom01", new Vector3(-15.0f, 0f, 19.5f), YawTo(new Vector3(-15f, 0, 19.5f), spawn));
            var aSaraNs = Anchor(anchors, "Sara_NurseStation", new Vector3(-4.9f, 0f, -0.5f), 90f);
            var aMalik = Anchor(anchors, "Malik_Consultation", new Vector3(14.6f, 0f, 7.9f), YawTo(new Vector3(14.6f, 0, 7.9f), new Vector3(15.65f, 0, 5.5f)));
            var aP27 = Anchor(anchors, "Patient27_NightGlimpse", new Vector3(16.2f, 0f, 11.0f), -90f);
            foreach (Transform a in anchors) MarkAuto(a);
            ApplySaved(saved, anchors, "Anchors");

            NPCInteractable Spawn(string id, Vector3 pos, Quaternion rot)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[id], npcs);
                go.transform.SetPositionAndRotation(pos, rot);
                return go.GetComponent<NPCInteractable>();
            }
            var sara = Spawn("Sara", aSara.position, aSara.rotation);
            var malik = Spawn("Malik", aMalik.position, aMalik.rotation);

            // ---------------- Kareem's security post: desk + chair in the elevator lobby ----------------
            Transform kareemChair = BuildSecurityPost(props);

            // ---------------- seated NPCs: measured onto the real seat ----------------
            var rahim = SeatNpc(Spawn("Rahim", Vector3.zero, Quaternion.identity), FindByName("P24_Visitor_Chair"));
            var ayesha = SeatNpc(Spawn("Ayesha", Vector3.zero, Quaternion.identity), FindByName("W2_Waiting_Bench"));
            var kareem = SeatNpc(Spawn("Kareem", Vector3.zero, Quaternion.identity), kareemChair);

            var p27 = (GameObject)PrefabUtility.InstantiatePrefab(p27Prefab, npcs);
            p27.transform.SetPositionAndRotation(aP27.position, aP27.rotation);
            p27.SetActive(false);

            // ---------------- the player's bed ----------------
            var bed = FindByName("P11_Hospital_Bed");
            var bedGo = new GameObject("PlayerBed_Rest");
            bedGo.transform.SetParent(props, false);
            bedGo.transform.SetPositionAndRotation(bed ? bed.position : new Vector3(-18.35f, 0f, 20.15f),
                bed ? bed.rotation : Quaternion.Euler(0, 90, 0));
            var bedBox = bedGo.AddComponent<BoxCollider>();      // solid, inside the bed, so the E check finds it
            bedBox.center = new Vector3(0f, 0.45f, 0f);
            bedBox.size = new Vector3(0.9f, 0.5f, 1.9f);
            bedGo.AddComponent<StoryBed>();
            MarkAuto(bedGo.transform);

            // ---------------- reception: "Back in 5 min" ----------------
            BuildReceptionSign(props);
            ApplySaved(saved, props, "Props");

            // ---------------- story object ----------------
            var storyGo = new GameObject("Story");
            storyGo.transform.SetParent(root, false);
            var story = storyGo.AddComponent<HospitalStory>();
            var night = storyGo.AddComponent<NightTransition>();
            var elevatorPanel = storyGo.AddComponent<ElevatorPanel>();

            // ---------------- interface, saved in the scene (edit it in the Inspector) ----------------
            var ui = Group(root, "UI");
            DialogueUI.Build(ui);
            ObjectiveHUD.Build(ui);
            TitleCard.Build(ui).gameObject.SetActive(false);

            // ---------------- night look + sounds ----------------
            night.nightVolume = NightTransition.BuildNightVolume(storyGo.transform, nightProfile);
            night.lightScale = NightLightScale;
            var hum = new GameObject("Night Hum").AddComponent<AudioSource>();
            hum.transform.SetParent(storyGo.transform, false);
            hum.clip = sounds["Hum"];
            hum.loop = true;
            hum.playOnAwake = false;
            hum.volume = 0.22f;
            hum.spatialBlend = 0f;
            night.humSource = hum;
            story.sara = sara; story.malik = malik; story.rahim = rahim; story.ayesha = ayesha; story.kareem = kareem;
            story.saraNurseStation = aSaraNs;
            story.night = night;
            story.bed = Anchor(anchors, "Bed_Side", new Vector3(spawn.x, 0f, spawn.z), 0f);   // guide line target
            story.opening = talks["00_Opening"];
            story.saraWake = talks["01_Sara_Wake"]; story.saraWard13 = talks["05_Sara_NoWard13"]; story.saraIdle = talks["Idle_Sara"];
            story.malikCheckup = talks["02_Malik_Checkup"]; story.malikWard13 = talks["02b_Malik_Ward13"]; story.malikIdle = talks["Idle_Malik"];
            story.rahimStory = talks["03_Rahim_Elevator"]; story.rahimIdle = talks["Idle_Rahim"];
            story.ayeshaFire = talks["04_Ayesha_Fire"]; story.ayeshaIdle = talks["Idle_Ayesha"];
            story.kareemEarly = talks["Idle_Kareem_Early"]; story.kareemWarning = talks["06_Kareem_Warning"]; story.kareemIdle = talks["Idle_Kareem"];
            story.bedNotYet = talks["Bed_NotYet"];
            night.wakeThought = talks["07_Night_Wake"];
            night.hideAtNight = new[] { sara.gameObject, malik.gameObject, ayesha.gameObject, kareem.gameObject };
            night.showAtNight = new[] { p27 };
            var lift = Object.FindFirstObjectByType<ElevatorControl>();
            Transform liftPoint = lift != null ? lift.transform : Anchor(anchors, "ElevatorPoint", new Vector3(10.75f, 1.5f, 19.9f), 0f);
            night.elevatorPoint = liftPoint;
            story.elevatorPoint = liftPoint;
            var ding = new GameObject("Elevator Ding").AddComponent<AudioSource>();
            ding.transform.SetParent(storyGo.transform, false);
            ding.transform.position = liftPoint.position;
            ding.clip = sounds["Ding"];
            ding.playOnAwake = false;
            ding.spatialBlend = 1f;
            ding.minDistance = 4f;
            ding.maxDistance = 45f;
            ding.rolloffMode = AudioRolloffMode.Linear;
            ding.volume = 0.9f;
            elevatorPanel.dingSource = ding;

            // ---------------- glowing guide line + navmesh ----------------
            var guideGo = new GameObject("GuideLine", typeof(LineRenderer));
            guideGo.transform.SetParent(storyGo.transform, false);
            var guide = guideGo.AddComponent<StoryGuide>();
            guide.lineMaterial = UnlitMat("GuideLine", new Color(0.35f, 0.95f, 1f));
            guideGo.GetComponent<LineRenderer>().sharedMaterial = guide.lineMaterial;
            guideGo.GetComponent<LineRenderer>().positionCount = 0;      // nothing drawn until the game runs

            // ---------------- door hints ("Staff only") ----------------
            DoorHint(hints, "MainEntrance", new Vector3(0f, 1.2f, -21.9f), new Vector3(3.4f, 2.4f, 0.15f),
                "Dr. Malik ne kaha tha aaj raat yahin rehna hai. Bahar nahi ja sakte.");
            DoorHint(hints, "Stairwell", new Vector3(16.75f, 1.2f, 12.85f), new Vector3(2.2f, 2.4f, 0.15f),
                "\"STAIRS – Staff only after 9 PM.\"  …Lift hi theek hai.");
            DoorHint(hints, "Emergency", new Vector3(-13.5f, 1.2f, -6.85f), new Vector3(2.4f, 2.4f, 0.15f),
                "\"EMERGENCY – Authorised staff only.\"  Main patient hoon, staff nahi.");
            ApplySaved(saved, hints, "DoorHints");

            // ---------------- easter eggs (placed on measured surfaces) ----------------
            BuildEgg(eggs);
            BuildTeamPhoto(eggs);
            BuildHalePlate(eggs);
            BuildDuck(eggs);
            BuildMenuBoard(eggs);
            BuildPatient27Chart(eggs);
            ApplySaved(saved, eggs, "EasterEggs");

            // ---------------- navmesh for the guide line, then check every story route ----------------
            BakeNavMesh(root, npcs);
            CheckRoutes(new (string, Vector3)[]
            {
                ("Spawn (bed)", spawn), ("Sara (Room 01)", sara.transform.position), ("Dr. Malik", malik.transform.position),
                ("Rahim", rahim.transform.position), ("Ayesha", ayesha.transform.position),
                ("Sara (Nurse Station)", aSaraNs.position), ("Kareem", kareem.transform.position),
                ("Bed", story.bed.position), ("Elevator", liftPoint.position),
            }, npcs);

            // ---------------- spawner: card order Player 1 / 2 / 3 ----------------
            var spawner = Object.FindFirstObjectByType<PlayerSpawner>();
            if (spawner != null)
            {
                const string pc = "Assets/_Ward13/Prefabs/Player/PlayableCharacters/";
                var p1 = AssetDatabase.LoadAssetAtPath<GameObject>(pc + "Player1.prefab");
                var p2 = AssetDatabase.LoadAssetAtPath<GameObject>(pc + "Player2.prefab");
                var p3 = AssetDatabase.LoadAssetAtPath<GameObject>(pc + "Player3.prefab");
                if (p1 && p2 && p3)
                {
                    spawner.haiderPrefab = p1; spawner.areebaPrefab = p2; spawner.abidPrefab = p3;
                    EditorUtility.SetDirty(spawner);
                    log.Add("PlayerSpawner: Haider card = Player1, Areeba card = Player2, Abid card = Player3");
                }
            }

            // ---------------- player spawn next to the bed ----------------
            var sp = GameObject.Find("PlayerSpawnPoint");
            if (sp != null)
            {
                sp.transform.SetPositionAndRotation(spawn, Quaternion.Euler(0f, YawTo(spawn, aSara.position), 0f));
                log.Add($"PlayerSpawnPoint at {spawn}");
            }
            else log.Add("WARNING: PlayerSpawnPoint not found");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Report("hospital_level.txt", "Hospital level built");
        }

        // =====================================================================================================
        // Seats, desks and surfaces – measured from the furniture meshes, not guessed
        /// <summary>
        /// Highest surface of a piece of furniture under a point, below maxY. Temporary mesh colliders are added
        /// to the furniture's meshes, a ray is cast straight down, and the colliders are removed again.
        /// </summary>
        static bool TopAt(Transform furniture, Vector3 at, float maxY, out Vector3 point)
        {
            point = at;
            if (furniture == null) return false;
            var temps = new List<MeshCollider>();
            foreach (var mf in furniture.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.sharedMesh == null) continue;
                var mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                temps.Add(mc);
            }
            Physics.SyncTransforms();
            var ray = new Ray(new Vector3(at.x, maxY, at.z), Vector3.down);
            bool found = false;
            float best = float.NegativeInfinity;
            foreach (var mc in temps)
                if (mc.Raycast(ray, out RaycastHit hit, maxY + 1f) && hit.point.y > best) { best = hit.point.y; point = hit.point; found = true; }
            foreach (var mc in temps) Object.DestroyImmediate(mc);
            return found;
        }

        /// <summary>Wall surface found by casting a ray from inside the room towards the wall.</summary>
        static bool WallAt(Vector3 from, Vector3 dir, out RaycastHit hit)
        {
            Physics.SyncTransforms();
            return Physics.Raycast(from, dir, out hit, 3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }

        static Bounds RendererBounds(Transform t)
        {
            var rs = t.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        /// <summary>Finds the seat surface of a chair / bench (tries along the bench if the centre is a gap).</summary>
        static bool SeatOf(Transform chair, out Vector3 seat)
        {
            seat = chair ? chair.position : Vector3.zero;
            if (chair == null) return false;
            var b = RendererBounds(chair);
            Vector3 centre = new Vector3(b.center.x, 0f, b.center.z) + chair.forward * 0.04f;
            foreach (float off in new[] { 0f, 0.3f, -0.3f, 0.55f, -0.55f })
            {
                if (TopAt(chair, centre + chair.right * off, 0.62f, out var p) && p.y > 0.3f && p.y < 0.62f) { seat = p; return true; }
            }
            seat = centre + Vector3.up * 0.46f;
            return false;
        }

        static NPCInteractable SeatNpc(NPCInteractable npc, Transform chair)
        {
            if (npc == null) return null;
            if (chair == null) { log.Add("WARNING: no seat for " + npc.npcId); return npc; }
            bool ok = SeatOf(chair, out var seat);
            npc.transform.SetPositionAndRotation(new Vector3(seat.x, chair.position.y, seat.z), Quaternion.Euler(0f, chair.eulerAngles.y, 0f));
            var al = npc.GetComponent<SeatAligner>();
            if (al == null) al = npc.gameObject.AddComponent<SeatAligner>();
            al.seatPoint = seat;
            log.Add($"{npc.npcId} seated on {chair.name}: seat height {seat.y:0.00} m" + (ok ? "" : " (estimated)"));
            return npc;
        }

        /// <summary>Kareem's desk against the west wall of the elevator lobby, his chair behind it facing the room.</summary>
        static Transform BuildSecurityPost(Transform props)
        {
            float z = 15.4f;
            float wallX = WallAt(new Vector3(10.75f, 1.0f, z), Vector3.left, out var wall) ? wall.point.x : 8.1f;
            var desk = CloneScenePrefab("C1_HV2_ClinicalDesk", props, "SecurityDesk", new Vector3(wallX + 1.2f, 0f, z), Quaternion.Euler(0, 90, 0));
            var chair = CloneScenePrefab("C2_Visitor_Chair", props, "SecurityChair", new Vector3(wallX + 0.4f, 0f, z), Quaternion.Euler(0, 90, 0));
            if (desk != null)
            {
                // Desk rear edge 0.75 m from the wall so the chair fits behind it.
                var b = RendererBounds(desk.transform);
                desk.transform.position += Vector3.right * ((wallX + 0.75f) - b.min.x);
                var c = desk.AddComponent<CaptionInteractable>();
                c.lines = new[] { new DialogueLine("Thought", "Kareem ka register. Aakhri page par bas ek line: \"Floor 13 – sealed. 1994.\"") };
                c.nightLines = new[] { new DialogueLine("Thought", "Desk par ek parchi: \"Chai break – 5 min. – K.\"  …Paanch minute kab ke ho gaye.") };
                b = RendererBounds(desk.transform);
                if (TopAt(desk.transform, new Vector3(b.max.x - 0.12f, 0f, z), 1.0f, out var top))
                {
                    var sign = new GameObject("SecuritySign").transform;
                    sign.SetParent(desk.transform, true);
                    sign.SetPositionAndRotation(top + Vector3.up * 0.06f, FacingViewer(Vector3.right));
                    Prim(sign, PrimitiveType.Cube, "Plate", Vector3.zero, new Vector3(0.42f, 0.11f, 0.03f), Mat("SignNavy", new Color(0.1f, 0.15f, 0.3f)));
                    Text3D(sign, "Text", "<b>SECURITY</b>", new Vector2(0.4f, 0.09f), new Vector3(0, 0, -0.017f), Color.white, 0.4f);
                }
                MarkAuto(desk.transform);
            }
            if (chair != null) MarkAuto(chair.transform);
            log.Add($"security post: lobby west wall at x={wallX:0.00}");
            return chair != null ? chair.transform : null;
        }

        static void BuildReceptionSign(Transform props)
        {
            var counter = FindByName("R1_HV2_ReceptionCounter");
            if (counter == null) return;
            var b = RendererBounds(counter);
            // A small standing sign on the visitor side of the counter top.
            Vector3 at = new Vector3(b.max.x - 0.15f, 0f, b.center.z);
            if (!TopAt(counter, at, 1.5f, out var top)) top = new Vector3(at.x, 1.05f, at.z);
            var root = Prop(props, "Reception_BackIn5Min", top + Vector3.up * 0.1f, FacingViewer(Vector3.right));
            Prim(root, PrimitiveType.Cube, "Card", Vector3.zero, new Vector3(0.34f, 0.2f, 0.015f), Mat("Paper", new Color(0.95f, 0.95f, 0.92f)));
            Text3D(root, "Text", "<b>BACK IN 5 MIN</b>\n<size=60%>– Reception</size>", new Vector2(0.32f, 0.18f),
                new Vector3(0f, 0f, -0.009f), new Color(0.15f, 0.15f, 0.2f), 0.4f);
            Interactable(root, Vector3.zero, new Vector3(0.4f, 0.25f, 0.1f),
                ("Thought", "\"Back in 5 min.\" Dhool dekh ke lagta hai yeh kaafi saal pehle likha tha."));
        }

        /// <summary>
        /// Navmesh from the physics colliders (exactly what the player bumps into), with every door leaf and the NPCs
        /// switched off while baking, so the path goes through doorways and is not blocked by people.
        /// </summary>
        static void BakeNavMesh(Transform root, Transform npcs)
        {
            var off = ObjectsToIgnoreForNav(npcs);
            foreach (var go in off) go.SetActive(false);
            try
            {
                var navGo = new GameObject("NavMesh (guide line)");
                navGo.transform.SetParent(root, false);
                var surface = navGo.AddComponent<Unity.AI.Navigation.NavMeshSurface>();
                surface.collectObjects = Unity.AI.Navigation.CollectObjects.All;
                surface.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
                surface.layerMask = ~LayerMask.GetMask("Player", "UI", "Ignore Raycast");

                // Unity's default agent is 0.5 m wide each side - too wide for a hospital door, so rooms came out
                // cut off. Bake for a slim agent the size of our players (radius 0.22 m) instead.
                var settings = UnityEngine.AI.NavMesh.GetSettingsByID(0);
                settings.agentRadius = 0.22f;
                settings.agentHeight = 1.7f;
                settings.agentClimb = 0.3f;
                settings.agentSlope = 45f;
                settings.overrideVoxelSize = true;
                settings.voxelSize = 0.07f;
                var sources = new List<UnityEngine.AI.NavMeshBuildSource>();
                var bounds = new Bounds(Vector3.zero, new Vector3(400f, 40f, 400f));
                UnityEngine.AI.NavMeshBuilder.CollectSources(bounds, surface.layerMask, UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders,
                    0, new List<UnityEngine.AI.NavMeshBuildMarkup>(), sources);
                var data = UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
                const string path = "Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2_NavMesh.asset";
                if (data != null)
                {
                    data.name = "Hospital_V2_NavMesh";
                    AssetDatabase.DeleteAsset(path);
                    AssetDatabase.CreateAsset(data, path);
                    surface.RemoveData();
                    surface.navMeshData = data;
                    surface.AddData();
                    log.Add($"navmesh baked from {sources.Count} colliders (agent radius 0.22 m, doors open, NPCs ignored) -> {path}");
                }
                else log.Add("WARNING: navmesh bake produced nothing");
            }
            finally { foreach (var go in off) go.SetActive(true); }
        }

        static List<GameObject> ObjectsToIgnoreForNav(Transform npcs)
        {
            var list = new List<GameObject>();
            foreach (var d in Object.FindObjectsByType<DoorInteractable>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                if (d.doorPivot) list.Add(d.doorPivot.gameObject);
            foreach (var d in Object.FindObjectsByType<DoubleDoorInteractable>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (d.leftDoorPivot) list.Add(d.leftDoorPivot.gameObject);
                if (d.rightDoorPivot) list.Add(d.rightDoorPivot.gameObject);
            }
            if (npcs) list.Add(npcs.gameObject);
            return list.Where(g => g.activeSelf).Distinct().ToList();
        }

        /// <summary>
        /// Walks the story in order and checks the guide-line path for each leg: complete or not, and whether any
        /// straight piece of it passes through a wall (a ray along it at knee and chest height hits something).
        /// </summary>
        static void CheckRoutes((string name, Vector3 pos)[] stops, Transform npcs)
        {
            var off = ObjectsToIgnoreForNav(npcs);
            foreach (var go in off) go.SetActive(false);
            Physics.SyncTransforms();
            try
            {
                var path = new UnityEngine.AI.NavMeshPath();
                for (int i = 0; i + 1 < stops.Length; i++)
                {
                    string leg = $"route {stops[i].name} -> {stops[i + 1].name}: ";
                    if (!StoryGuide.SampleFloor(stops[i].pos, out var ha) || !StoryGuide.SampleFloor(stops[i + 1].pos, out var hb))
                    { log.Add(leg + "NO NAVMESH near a stop"); continue; }
                    UnityEngine.AI.NavMesh.CalculatePath(ha, hb, UnityEngine.AI.NavMesh.AllAreas, path);
                    var c = path.corners;
                    float len = 0f;
                    string wall = null;
                    for (int k = 0; k + 1 < c.Length; k++)
                    {
                        len += Vector3.Distance(c[k], c[k + 1]);
                        foreach (float h in new[] { 0.5f, 1.2f })
                            if (wall == null && Physics.Linecast(c[k] + Vector3.up * h, c[k + 1] + Vector3.up * h, out var hit,
                                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                                wall = $"{hit.collider.name} at {hit.point}";
                    }
                    string stop = path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete || c.Length == 0 ? "" : $" (stops at {c[c.Length - 1]})";
                    log.Add(leg + $"{path.status}{stop}, {c.Length} corners, {len:0.0} m" + (wall != null ? $"  !! passes through {wall}" : "  ok"));
                }
            }
            finally { foreach (var go in off) go.SetActive(true); }
        }

        // =====================================================================================================
        // Easter eggs (each: a few shapes placed on a measured surface + a caption on E + a soft glow)
        static void BuildEgg(Transform parent)
        {
            // The empty bed next to the player's bed in Patient Room 01, on the pillow.
            var bed = FindByName("P12_Hospital_Bed");
            Vector3 head = bed ? bed.position - bed.forward * 0.72f : new Vector3(-19.07f, 0f, 16.4f);
            if (!TopAt(bed, head, 1.2f, out var top)) top = head + Vector3.up * 0.7f;
            var root = Prop(parent, "CrackedEgg_InBed", top, bed ? bed.rotation : Quaternion.Euler(0, 90, 0));
            var egg = Prim(root, PrimitiveType.Sphere, "Egg", new Vector3(0f, 0.08f, 0f), new Vector3(0.17f, 0.22f, 0.17f), Mat("Egg", new Color(0.96f, 0.93f, 0.86f)));
            egg.localRotation = Quaternion.Euler(80f, 0f, 0f);   // lying on the pillow
            var dark = Mat("EggCrack", new Color(0.15f, 0.12f, 0.1f));
            Prim(root, PrimitiveType.Cube, "Crack1", new Vector3(0.03f, 0.165f, -0.03f), new Vector3(0.01f, 0.006f, 0.08f), dark).localRotation = Quaternion.Euler(0, 35, 0);
            Prim(root, PrimitiveType.Cube, "Crack2", new Vector3(-0.025f, 0.165f, 0.015f), new Vector3(0.01f, 0.006f, 0.07f), dark).localRotation = Quaternion.Euler(0, -40, 0);
            Prim(root, PrimitiveType.Cube, "TinyBlanket", new Vector3(0f, 0.05f, 0.11f), new Vector3(0.32f, 0.05f, 0.2f), Mat("TinyBlanket", new Color(0.35f, 0.55f, 0.85f)));
            EasterEgg(root, new Vector3(0f, 0.1f, 0f), new Vector3(0.4f, 0.25f, 0.4f),
                ("Thought", "Patient: Egg. Condition: cracked. Prognosis: scrambled."));
        }

        static void WallProp(Transform parent, string name, Vector3 inside, Vector3 towardWall, float height, out Transform root)
        {
            Vector3 from = new Vector3(inside.x, height, inside.z);
            Vector3 pos; Quaternion rot;
            if (WallAt(from, towardWall, out var hit)) { pos = hit.point + hit.normal * 0.02f; rot = FacingViewer(hit.normal); }
            else { pos = from + towardWall * 0.8f; rot = FacingViewer(-towardWall); log.Add("WARNING: wall not found for " + name); }
            root = Prop(parent, name, pos, rot);
        }

        static void BuildTeamPhoto(Transform parent)
        {
            // Elevator lobby, the wall opposite Kareem's desk.
            WallProp(parent, "TeamPhoto_ElevatorLobby", new Vector3(11.8f, 0f, 15.4f), Vector3.right, 1.65f, out var root);
            Prim(root, PrimitiveType.Cube, "Frame", Vector3.zero, new Vector3(0.72f, 0.52f, 0.03f), Mat("Frame", new Color(0.25f, 0.16f, 0.1f)));
            Prim(root, PrimitiveType.Cube, "Photo", new Vector3(0f, 0f, -0.016f), new Vector3(0.64f, 0.44f, 0.005f), Mat("Photo", new Color(0.85f, 0.8f, 0.68f)));
            Text3D(root, "Caption", "<b>EMPLOYEE OF THE MONTH</b>\n<size=70%>Abid  ·  Areeba  ·  Haider</size>", new Vector2(0.6f, 0.38f),
                new Vector3(0f, 0f, -0.021f), new Color(0.2f, 0.15f, 0.1f), 0.6f);
            EasterEgg(root, new Vector3(0f, 0f, -0.05f), new Vector3(0.8f, 0.6f, 0.12f),
                ("Thought", "Employee of the month… all three of them?"),
                ("Thought", "Shakal se to lagta hai yeh game bhi inhi ne banaya hai."));
        }

        static void BuildHalePlate(Transform parent)
        {
            // On Dr. Malik's consultation desk, visitor side.
            var desk = FindByName("C1_HV2_ClinicalDesk");
            Vector3 at = desk ? desk.position + desk.forward * 0.25f + desk.right * 0.45f : new Vector3(16.3f, 0f, 6.82f);
            if (!TopAt(desk, at, 1.0f, out var top)) top = at + Vector3.up * 0.76f;
            var root = Prop(parent, "HaleNamePlate_Consultation", top + Vector3.up * 0.04f, desk ? FacingViewer(desk.forward) : FacingViewer(Vector3.back));
            Prim(root, PrimitiveType.Cube, "Plate", Vector3.zero, new Vector3(0.32f, 0.08f, 0.04f), Mat("Brass", new Color(0.55f, 0.43f, 0.2f)));
            Text3D(root, "Name", "Dr. <s>V. Hale</s>", new Vector2(0.3f, 0.07f), new Vector3(0f, 0f, -0.021f), new Color(0.1f, 0.08f, 0.05f), 0.3f);
            EasterEgg(root, Vector3.zero, new Vector3(0.4f, 0.12f, 0.12f),
                ("Thought", "An old name plate. \"Dr. V. Hale\" – scratched out."),
                ("Thought", "Someone tried very hard to remove this name."));
        }

        static void BuildDuck(Transform parent)
        {
            // Reception counter, next to the "Back in 5 min" sign.
            var counter = FindByName("R1_HV2_ReceptionCounter");
            var cb = counter ? RendererBounds(counter) : new Bounds(new Vector3(-3.65f, 0f, -15.5f), Vector3.one);
            Vector3 at = new Vector3(cb.max.x - 0.2f, 0f, cb.min.z + 0.35f);
            if (!TopAt(counter, at, 1.5f, out var top)) top = at + Vector3.up * 1.05f;
            var root = Prop(parent, "MaskedDuck_Reception", top, Quaternion.Euler(0, 90, 0));
            var yellow = Mat("Duck", new Color(1f, 0.85f, 0.1f));
            Prim(root, PrimitiveType.Sphere, "Body", new Vector3(0f, 0.05f, 0f), new Vector3(0.14f, 0.1f, 0.17f), yellow);
            Prim(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 0.13f, 0.05f), new Vector3(0.09f, 0.09f, 0.09f), yellow);
            Prim(root, PrimitiveType.Cube, "Beak", new Vector3(0f, 0.12f, 0.1f), new Vector3(0.05f, 0.015f, 0.04f), Mat("Beak", new Color(1f, 0.5f, 0.1f)));
            Prim(root, PrimitiveType.Cube, "SurgicalMask", new Vector3(0f, 0.12f, 0.093f), new Vector3(0.075f, 0.045f, 0.02f), Mat("Mask", new Color(0.6f, 0.82f, 0.95f)));
            var black = Mat("Eye", Color.black);
            Prim(root, PrimitiveType.Sphere, "EyeL", new Vector3(-0.025f, 0.15f, 0.088f), Vector3.one * 0.014f, black);
            Prim(root, PrimitiveType.Sphere, "EyeR", new Vector3(0.025f, 0.15f, 0.088f), Vector3.one * 0.014f, black);
            EasterEgg(root, new Vector3(0f, 0.08f, 0f), new Vector3(0.22f, 0.2f, 0.25f),
                ("Duck", "Quack. Stay safe."),
                ("Thought", "…Infection control ka level hi alag hai."));
        }

        static void BuildMenuBoard(Transform parent)
        {
            // Waiting area, on the wall above the benches (where Ayesha sits).
            WallProp(parent, "CanteenMenu_WaitingArea", new Vector3(5.5f, 0f, -16.4f), Vector3.right, 1.75f, out var root);
            Prim(root, PrimitiveType.Cube, "Board", Vector3.zero, new Vector3(0.9f, 0.62f, 0.03f), Mat("Chalkboard", new Color(0.08f, 0.12f, 0.1f)));
            Text3D(root, "Menu", "<b>STAFF CANTEEN</b>\nToday's special: Daal Chawal\nChai: Rs 40\nWard 13 delivery: <color=#E05545>unavailable</color>",
                new Vector2(0.82f, 0.54f), new Vector3(0f, 0f, -0.017f), new Color(0.92f, 0.92f, 0.88f), 0.6f);
            EasterEgg(root, new Vector3(0f, 0f, -0.05f), new Vector3(1f, 0.7f, 0.12f),
                ("Thought", "Today's special: Daal Chawal. Ward 13 delivery: unavailable."),
                ("Thought", "Unavailable… ya band?"));
        }

        static void BuildPatient27Chart(Transform parent)
        {
            // Nurse Station desk, next to the computers.
            var desk = FindByName("N1_HV2_NurseObservationDesk");
            Vector3 at = desk ? desk.position - desk.right * 0.75f : new Vector3(-3.6f, 0f, -0.95f);
            if (!TopAt(desk, at, 0.95f, out var top)) top = at + Vector3.up * 0.76f;
            var root = Prop(parent, "Patient27Chart_NurseStation", top, desk ? desk.rotation : Quaternion.Euler(0, 90, 0));
            Prim(root, PrimitiveType.Cube, "Clipboard", new Vector3(0f, 0.004f, 0f), new Vector3(0.24f, 0.008f, 0.33f), Mat("Clipboard", new Color(0.45f, 0.3f, 0.15f)));
            Prim(root, PrimitiveType.Cube, "Paper", new Vector3(0f, 0.01f, -0.01f), new Vector3(0.21f, 0.004f, 0.28f), Mat("Paper", new Color(0.95f, 0.95f, 0.92f)));
            var t = Text3D(root, "Text", "<b>PATIENT 27</b>\nRoom: <b>13</b>\nStatus: —\n<size=60%>(torn)</size>", new Vector2(0.18f, 0.24f),
                new Vector3(0f, 0.0125f, -0.01f), new Color(0.15f, 0.15f, 0.2f), 0.4f);
            t.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            EasterEgg(root, new Vector3(0f, 0.04f, 0f), new Vector3(0.3f, 0.08f, 0.38f),
                ("Thought", "A patient chart. \"PATIENT 27 – Room: 13. Status: —\""),
                ("Thought", "Baaki page phata hua hai. Room 13? Lekin yahan to sirf bara wards hain…"));
        }

        static Material UnlitMat(string name, Color color)
        {
            EnsureFolder(MatDir);
            string path = $"{MatDir}/W13_{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            m = new Material(shader);
            m.SetColor("_BaseColor", color);
            m.color = color;
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        // =====================================================================================================
        [MenuItem("Ward 13/6. Selection Cards - Player 1, 2, 3")]
        static void RenameCards()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            log.Clear();
            var scene = EditorSceneManager.OpenScene(SelectionScene, OpenSceneMode.Single);
            // Card order on screen is Haider, Areeba, Abid -> Player 1, 2, 3 (PlayerSpawner uses the same order).
            var map = new Dictionary<string, string> { ["HAIDER"] = "PLAYER 1", ["AREEBA"] = "PLAYER 2", ["ABID"] = "PLAYER 3" };
            foreach (var t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                string key = t.text.Trim().ToUpperInvariant();
                foreach (var k in map.Keys) if (t.name.ToUpperInvariant().StartsWith(k)) key = k;   // works on re-runs too
                if (!map.TryGetValue(key, out string to)) continue;
                Undo.RecordObject(t, "Rename card");
                t.text = to;
                EditorUtility.SetDirty(t);
                log.Add($"{t.name}: {key} -> {to}");
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Report("selection_cards.txt", "Selection cards renamed");
        }

        // =====================================================================================================
        // Dialogue assets
        static Dictionary<string, DialogueData> EnsureDialogues()
        {
            EnsureFolder(DialogueDir);
            const string P = "{player}", T = "Thought", H = "Hint";
            var all = new Dictionary<string, (string, string)[]>
            {
                ["00_Opening"] = new[] { (T, "…Sar bohat bhaari hai. Main kahan hoon?") },
                ["01_Sara_Wake"] = new[]
                {
                    ("Sara", "Arey, aaram se – itni jaldi mat utho. You're at City General. Do you remember the accident?"),
                    (P, "Thora thora. Sar phat raha hai."),
                    ("Sara", "Halki si concussion hai. Dr. Malik chahte hain aap aaj raat yahin rahein, bas ehtiyatan."),
                    ("Sara", "You can walk around if you like. Just stay on this floor."),
                    ("Sara", "Dr. Malik will see you in the Consultation Room. Down the corridor, in the Clinical Wing."),
                    (H, "WASD to walk  ·  Shift to sprint  ·  C to crouch  ·  E to talk or open doors"),
                },
                ["02_Malik_Checkup"] = new[]
                {
                    ("Dr. Malik", "Ah, our accident patient. Follow my finger… good. Any nausea?"),
                    (P, "No. Just tired."),
                    ("Dr. Malik", "Aaram, paani, aur mobile bilkul nahi. Subah tak ghar."),
                },
                ["02b_Malik_Ward13"] = new[]
                {
                    (P, "Doctor… what is Ward 13?"),
                    ("Dr. Malik", "(pause) This hospital has twelve wards. It has always had twelve."),
                    ("Dr. Malik", "Hospitals are full of stories, {player}. Please don't spend your night listening to them."),
                },
                ["03_Rahim_Elevator"] = new[]
                {
                    ("Mr. Rahim", "Naya padosi! Aao, aao beta. Aath baje ke baad koi buddhe se milne nahi aata."),
                    ("Mr. Rahim", "You're on this floor tonight? Then listen. Around midnight the lift moves by itself. Ding… ding…"),
                    ("Mr. Rahim", "And the doors open on a floor that isn't there. Thirteen, they call it. Ward 13."),
                    (P, "A floor that isn't there?"),
                    ("Mr. Rahim", "My wife's cousin cleaned this building forty years ago. He said they closed that ward after… well."),
                    ("Mr. Rahim", "Aise mat dekho mujhe. Ask the guard. Kareem has been here longer than these walls."),
                },
                ["04_Ayesha_Fire"] = new[]
                {
                    ("Ayesha", "Sorry – I'm waiting for my brother's results. They said twenty minutes. That was two hours ago."),
                    (P, "Lambi raat hai?"),
                    ("Ayesha", "My nani was a nurse here, years ago. She never talked about it, except once."),
                    ("Ayesha", "She said there was a fire upstairs. A whole ward. And the next week everyone acted like it never happened."),
                    ("Ayesha", "Ajeeb baat hai na, itni bari cheez bhool jana?"),
                },
                ["05_Sara_NoWard13"] = new[]
                {
                    (P, "Sister Sara, what is Ward 13?"),
                    ("Sara", "(laughs) Rahim sahab ne phir se kahaniyan suna di? There is no Ward 13. Look at the lift – it goes to twelve."),
                    (P, "And the fire?"),
                    ("Sara", "I've worked here six years, {player}. I've never heard of any fire."),
                    ("Sara", "Ask Kareem at the security desk if you don't believe me. Phir seedha bed – gyarah baje lights off."),
                },
                ["06_Kareem_Warning"] = new[]
                {
                    ("Mr. Kareem", "Visiting hours are over, beta. Oh – you're the patient from Room 1."),
                    (P, "Mr. Rahim said you'd know about Ward 13."),
                    ("Mr. Kareem", "(long pause) Rahim bohat bolta hai."),
                    ("Mr. Kareem", "Thirty-one years I've sat at this desk. Some things I saw here, I don't talk about."),
                    ("Mr. Kareem", "So listen carefully. If you ever see thirteen appear on that elevator – don't press it."),
                    ("Mr. Kareem", "Ab jao, so jao. Aur darwaza band rakhna."),
                },
                ["07_Night_Wake"] = new[] { (T, "…Yeh lift thi? Is waqt?") },
                ["Idle_Sara"] = new[] { ("Sara", "Kuch chahiye ho to Nurse Station par hoon. Aur please – zyada door mat jaana.") },
                ["Idle_Malik"] = new[] { ("Dr. Malik", "Paani piyo, aaram karo. Doctor's orders, {player}.") },
                ["Idle_Rahim"] = new[] { ("Mr. Rahim", "Ding… ding… Aaj raat sunna zaroor. Phir mujhe batana.") },
                ["Idle_Ayesha"] = new[] { ("Ayesha", "Abhi bhi wait kar rahi hoon. Inke \"twenty minutes\" bhi Ward 13 jaise hain – sab kehte hain, kisi ne dekhe nahi.") },
                ["Idle_Kareem_Early"] = new[] { ("Mr. Kareem", "Haan beta? Visiting hours khatam ho gaye. Apne kamre ke aas paas hi raho.") },
                ["Idle_Kareem"] = new[] { ("Mr. Kareem", "Jao beta, so jao.") },
                ["Bed_NotYet"] = new[] { (T, "Abhi neend nahi aa rahi… (finish your objective first)") },
            };
            var result = new Dictionary<string, DialogueData>();
            foreach (var kv in all)
            {
                string path = $"{DialogueDir}/{kv.Key}.asset";
                var data = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
                if (data == null)
                {
                    data = ScriptableObject.CreateInstance<DialogueData>();
                    data.lines = kv.Value.Select(l => new DialogueLine(l.Item1, l.Item2)).ToList();
                    AssetDatabase.CreateAsset(data, path);
                    log.Add("dialogue created " + path);
                }
                result[kv.Key] = data;
            }
            return result;
        }

        // =====================================================================================================
        // Sounds (WAV files) and the night look (Volume profile asset)
        const string AudioDir = "Assets/_Ward13/Audio/Story";
        const string NightProfilePath = "Assets/_Ward13/Settings/Story/W13_NightProfile.asset";
        const float NightExposure = -0.8f;     // colour-grade darkening at night
        const float NightLightScale = 0.32f;   // lights away from the elevator keep 32% of their brightness

        /// <summary>Saves the ding, hum and whisper as WAV files (once) and returns the imported clips.</summary>
        static Dictionary<string, AudioClip> EnsureSounds()
        {
            EnsureFolder(AudioDir);
            var result = new Dictionary<string, AudioClip>();
            foreach (var (name, samples) in new (string, System.Func<float[]>)[]
                     { ("Ding", Ward13Audio.DingSamples), ("Hum", Ward13Audio.HumSamples), ("Whisper", Ward13Audio.WhisperSamples) })
            {
                string path = $"{AudioDir}/W13_{name}.wav";
                if (AssetDatabase.LoadAssetAtPath<AudioClip>(path) == null)
                {
                    WriteWav(Path.GetFullPath(path), samples(), Ward13Audio.Rate);
                    AssetDatabase.ImportAsset(path);
                    log.Add("sound saved " + path);
                }
                result[name] = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            }
            return result;
        }

        static void WriteWav(string file, float[] samples, int rate)
        {
            using (var w = new BinaryWriter(File.Create(file)))
            {
                int bytes = samples.Length * 2;
                w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + bytes);
                w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16); w.Write((short)1); w.Write((short)1);
                w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
                w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(bytes);
                foreach (float f in samples) w.Write((short)(Mathf.Clamp(f, -1f, 1f) * 32767f));
            }
        }

        /// <summary>Night colour grade + vignette as a Volume Profile asset (open it to tweak the night look).</summary>
        static UnityEngine.Rendering.VolumeProfile EnsureNightProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.VolumeProfile>(NightProfilePath);
            if (profile != null)
            {
                // Night darkness (tested 9 Dec: -1.4 was too dark to see the player). Edit here or in the asset.
                if (profile.TryGet(out UnityEngine.Rendering.Universal.ColorAdjustments grade)) grade.postExposure.Override(NightExposure);
                EditorUtility.SetDirty(profile);
                return profile;
            }
            EnsureFolder(Path.GetDirectoryName(NightProfilePath).Replace('\\', '/'));
            profile = NightTransition.MakeNightProfile();
            if (profile.TryGet(out UnityEngine.Rendering.Universal.ColorAdjustments g)) g.postExposure.Override(NightExposure);
            AssetDatabase.CreateAsset(profile, NightProfilePath);
            foreach (var comp in profile.components) { comp.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy; AssetDatabase.AddObjectToAsset(comp, profile); }
            AssetDatabase.SaveAssets();
            log.Add("night profile saved " + NightProfilePath);
            return profile;
        }

        // =====================================================================================================
        // Animator controllers + prefabs
        const string StandingTalkClip = Mixamo + "/NPC/NPC_TalkingStanding.fbx";

        static AnimatorController EnsureNpcController()
        {
            EnsureFolder(NpcAnimDir);
            string path = NpcAnimDir + "/NPC_Hospital.controller";
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (c == null)
            {
                c = AnimatorController.CreateAnimatorControllerAtPath(path);
                c.AddParameter("Talk", AnimatorControllerParameterType.Bool);
                c.AddParameter("Sit", AnimatorControllerParameterType.Bool);
                var layers = c.layers;
                layers[0].iKPass = true;          // needed for NPCLookAt (head turns to the player)
                c.layers = layers;
                var sm0 = c.layers[0].stateMachine;
                var idle0 = sm0.AddState("Idle", new Vector3(300, 0));
                var talk0 = sm0.AddState("Talk", new Vector3(550, -80));
                var sit0 = sm0.AddState("Sit", new Vector3(550, 80));
                sm0.defaultState = idle0;
                Link(idle0, talk0, "Talk", true); Link(talk0, idle0, "Talk", false);
                Link(idle0, sit0, "Sit", true); Link(sit0, idle0, "Sit", false);
                log.Add("controller created " + path);
            }
            // (Re)assign the clips every run. NPC_Talking is a SEATED talk, so standing NPCs use the standing
            // Mixamo "Talking" clip when it is in the project, otherwise their idle while they talk.
            bool hasStandingTalk = AssetDatabase.LoadAssetAtPath<GameObject>(StandingTalkClip) != null;
            if (hasStandingTalk && AssetImporter.GetAtPath(StandingTalkClip) is ModelImporter mi)
            {
                // Mixamo clip: humanoid, looping, keep the feet where they are.
                bool changed = mi.animationType != ModelImporterAnimationType.Human;
                mi.animationType = ModelImporterAnimationType.Human;
                mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                var clips = mi.defaultClipAnimations;
                foreach (var cl in clips)
                {
                    changed |= !cl.loopTime;
                    cl.loopTime = true;
                    cl.lockRootRotation = cl.lockRootHeightY = cl.lockRootPositionXZ = true;
                    cl.keepOriginalPositionY = true;
                }
                mi.clipAnimations = clips;
                if (changed) { mi.SaveAndReimport(); log.Add("imported standing talk clip (humanoid, loop)"); }
            }
            foreach (var st in c.layers[0].stateMachine.states)
            {
                var state = st.state;
                if (state.name == "Idle") state.motion = Clip(Mixamo + "/NPC/NPC_Idle.fbx");
                if (state.name == "Sit") state.motion = Clip(Mixamo + "/NPC/NPC_SittingIdle.fbx");
                if (state.name == "Talk") state.motion = Clip(hasStandingTalk ? StandingTalkClip : Mixamo + "/NPC/NPC_Idle.fbx");
            }
            EditorUtility.SetDirty(c);
            log.Add(hasStandingTalk ? "Talk state uses NPC_TalkingStanding" : "Talk state uses NPC_Idle (standing talk clip not imported yet)");
            return c;
        }

        static AnimatorController EnsureSingleClipController(string name, string fbx)
        {
            EnsureFolder(NpcAnimDir);
            string path = $"{NpcAnimDir}/{name}.controller";
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (c != null) return c;
            c = AnimatorController.CreateAnimatorControllerAtPath(path);
            var s = c.layers[0].stateMachine.AddState("Idle");
            s.motion = Clip(fbx);
            log.Add("controller created " + path);
            return c;
        }

        static void Link(AnimatorState from, AnimatorState to, string param, bool on)
        {
            var t = from.AddTransition(to);
            t.hasExitTime = false;
            t.duration = 0.25f;
            t.AddCondition(on ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, param);
        }

        static AnimationClip Clip(string fbx)
        {
            var clip = AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().FirstOrDefault(x => !x.name.StartsWith("__preview__"));
            if (clip == null) log.Add("MISSING clip " + fbx);
            return clip;
        }

        static GameObject BuildNpcPrefab(string id, string folder, string display, bool sitting, AnimatorController controller)
        {
            EnsureFolder(NpcPrefabDir);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{Chars}/{folder}/{folder}_rigged.fbx");
            if (model == null) { log.Add("MISSING model " + folder); return null; }
            var root = new GameObject("NPC_" + id);
            var col = root.AddComponent<CapsuleCollider>();
            col.radius = 0.32f;
            col.height = sitting ? 1.35f : 1.8f;
            col.center = sitting ? new Vector3(0f, 0.68f, 0.12f) : new Vector3(0f, 0.9f, 0f);
            var npc = root.AddComponent<NPCInteractable>();
            npc.npcId = id;
            npc.displayName = display;
            npc.sitting = sitting;
            npc.markerOffset = new Vector3(0f, sitting ? 1.7f : 2.15f, 0f);
            npc.marker = NPCInteractable.BuildMarker(root.transform);
            npc.marker.localPosition = npc.markerOffset;

            var visual = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
            visual.name = folder + "_Model";
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            var anim = visual.GetComponent<Animator>();
            if (anim == null) anim = visual.AddComponent<Animator>();
            anim.runtimeAnimatorController = controller;
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            visual.AddComponent<NPCLookAt>();

            string path = $"{NpcPrefabDir}/NPC_{id}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            log.Add("prefab " + path);
            return prefab;
        }

        static GameObject BuildPatient27Prefab(AnimatorController controller, AudioClip whisper)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{Chars}/Patient27_Adam/Patient27_Adam_rigged.fbx");
            if (model == null) { log.Add("MISSING model Patient27_Adam"); return null; }
            var root = new GameObject("Patient27_Glimpse");
            var visual = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
            visual.name = "Patient27_Adam_Model";
            var anim = visual.GetComponent<Animator>();
            if (anim == null) anim = visual.AddComponent<Animator>();
            anim.runtimeAnimatorController = controller;
            anim.applyRootMotion = false;
            var glimpse = root.AddComponent<Patient27Glimpse>();
            var src = new GameObject("Whisper").AddComponent<AudioSource>();
            src.transform.SetParent(root.transform, false);
            src.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            src.clip = whisper;
            src.playOnAwake = false;
            src.spatialBlend = 1f;
            src.volume = 0.9f;
            glimpse.whisperSource = src;
            string path = $"{NpcPrefabDir}/Patient27_Glimpse.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            log.Add("prefab " + path);
            return prefab;
        }

        static void DoorHint(Transform parent, string name, Vector3 pos, Vector3 size, string line)
        {
            var go = new GameObject("Hint_" + name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var box = go.AddComponent<BoxCollider>();      // solid (not a trigger) so the E check can find it
            box.size = size;
            go.AddComponent<CaptionInteractable>().lines = new[] { new DialogueLine("Thought", line) };
            MarkAuto(go.transform);
        }

        // =====================================================================================================
        // helpers
        static Transform Group(Transform root, string name)
        {
            var g = new GameObject(name).transform;
            g.SetParent(root, false);
            return g;
        }

        static Transform Anchor(Transform parent, string name, Vector3 pos, float yaw)
        {
            var a = new GameObject(name).transform;
            a.SetParent(parent, false);
            a.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            return a;
        }

        /// <summary>Restore objects the user moved by hand in the previous build (AutoPlacedPose differs).</summary>
        static void ApplySaved(Dictionary<string, (Vector3 p, Quaternion r, Vector3 s)> saved, Transform group, string groupName)
        {
            foreach (Transform c in group)
                if (saved.TryGetValue(groupName + "/" + c.name, out var pose))
                {
                    c.localPosition = pose.p; c.localRotation = pose.r; c.localScale = pose.s;
                    MarkAuto(c);
                    log.Add("kept hand-placed " + groupName + "/" + c.name);
                }
        }

        static void MarkAuto(Transform t)
        {
            var a = t.GetComponent<AutoPlacedPose>();
            if (a == null) a = t.gameObject.AddComponent<AutoPlacedPose>();
            a.position = t.localPosition;
            a.rotation = t.localRotation;
        }

        static float YawTo(Vector3 from, Vector3 to)
        {
            var d = to - from; d.y = 0f;
            return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        }

        /// <summary>Rotation for a wall sign whose readable side faces the viewer direction (TMP reads along +Z).</summary>
        static Quaternion FacingViewer(Vector3 towardViewer) => Quaternion.LookRotation(-towardViewer, Vector3.up);

        static Transform FindByName(string name)
        {
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == name) return t;
            log.Add("not found in scene: " + name + " (used default position)");
            return null;
        }

        static GameObject CloneScenePrefab(string sourceName, Transform parent, string name, Vector3 pos, Quaternion rot)
        {
            var src = FindByName(sourceName);
            if (src == null) return null;
            var asset = PrefabUtility.GetCorrespondingObjectFromSource(src.gameObject);
            var go = asset != null ? (GameObject)PrefabUtility.InstantiatePrefab(asset, parent) : Object.Instantiate(src.gameObject, parent);
            go.name = name;
            go.transform.SetPositionAndRotation(pos, rot);
            return go;
        }

        static Transform Prop(Transform parent, string name, Vector3 pos, Quaternion rot)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.SetPositionAndRotation(pos, rot);
            return t;
        }

        static Transform Prim(Transform parent, PrimitiveType type, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go.transform;
        }

        static CaptionInteractable Interactable(Transform root, Vector3 center, Vector3 size, params (string speaker, string text)[] lines)
        {
            var box = root.gameObject.AddComponent<BoxCollider>();   // solid so PlayerInteraction's proximity check sees it
            box.center = center;
            box.size = size;
            var c = root.gameObject.AddComponent<CaptionInteractable>();
            c.lines = lines.Select(l => new DialogueLine(l.speaker, l.text)).ToArray();
            MarkAuto(root);
            return c;
        }

        static void EasterEgg(Transform root, Vector3 center, Vector3 size, params (string speaker, string text)[] lines)
        {
            var c = Interactable(root, center, size, lines);
            c.isEasterEgg = true;
            var lg = new GameObject("Glow").AddComponent<Light>();
            lg.transform.SetParent(root, false);
            lg.transform.localPosition = center + Vector3.up * 0.3f;
            lg.type = LightType.Point;
            lg.range = 1.5f;
            lg.intensity = 1.5f;
            lg.color = new Color(1f, 0.82f, 0.45f);
            lg.shadows = LightShadows.None;
            c.glow = lg;
            // Twinkling star above the egg (faces the camera while playing), hidden once found.
            var star = Text3D(root, "Sparkle", "<b>*</b>", new Vector2(0.4f, 0.4f), center + Vector3.up * 0.35f, new Color32(255, 214, 90, 255), 3f);
            star.enableAutoSizing = false;
            star.fontSize = 3f;
            c.sparkle = star.transform;
        }

        static TextMeshPro Text3D(Transform parent, string name, string text, Vector2 size, Vector3 localPos, Color color, float maxFont)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var t = go.AddComponent<TextMeshPro>();
            t.text = text;
            t.rectTransform.sizeDelta = size;
            t.enableAutoSizing = true;
            t.fontSizeMin = 0.05f;
            t.fontSizeMax = maxFont;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.color = color;
            return t;
        }

        static Material Mat(string name, Color color)
        {
            EnsureFolder(MatDir);
            string path = $"{MatDir}/W13_{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            m = new Material(shader);
            m.SetColor("_BaseColor", color);
            m.color = color;
            m.SetFloat("_Smoothness", 0.35f);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        static void Report(string file, string title)
        {
            string text = title + "\n" + string.Join("\n", log);
            Debug.Log("[Ward 13] " + text);
            try { File.WriteAllText(Path.GetFullPath("../CharacterWork/" + file), text); } catch { }
            EditorUtility.DisplayDialog("Ward 13", title + $" ({log.Count} steps). Details in the Console.", "OK");
        }
    }
}
#endif
