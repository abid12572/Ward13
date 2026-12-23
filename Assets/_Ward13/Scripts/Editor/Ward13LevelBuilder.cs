#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Ward13.Level2;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Builds Level 2 (Ward 13) in Assets/_Ward13/Scenes/Ward13.unity from the architecture plan.
    /// The plan is the tables below (zones, doors, props, lights). Change a number, run the menu item again and the
    /// level is rebuilt: only the object "Ward13_Generated" is replaced. Patient Room 01 was built by hand and is kept.
    /// Units are metres. X = left/right of the main corridor, Z = along the ward (elevator at 0, exit at 144).
    /// </summary>
    public static class Ward13LevelBuilder
    {
        // ------------------------------------------------------------------ sizes (same as the main hospital)
        const float WallHeight = 3.2f;
        const float CorridorHalf = 2.1f;      // centre line of the corridor walls (4 m clear)
        const string ScenePath = "Assets/_Ward13/Scenes/Ward13.unity";
        const string HospitalPath = "Assets/_Ward13/Scenes/Hospital_V2.unity";
        const string Art = "Assets/_Ward13/Environment/Ward13_Level2";
        public const string ProtectedName = "Ward13_Level";   // the finished level: a rebuild refuses to run while it exists
        const string RootName = "Ward13_Generated", HandRoom = "W02_R01_PatientRoom01";

        // ------------------------------------------------------------------ the plan
        class Zone
        {
            public string id, style; public float z0, z1, half;    // half = inner half width
            public float[] westSplits, eastSplits;                 // walls between rooms (Z)
            public Zone(string id, string style, float z0, float z1, float half, float[] w, float[] e)
            { this.id = id; this.style = style; this.z0 = z0; this.z1 = z1; this.half = half; westSplits = w; eastSplits = e; }
        }

        static readonly Zone[] Zones =
        {
            new Zone("W02", "Abandoned", 12, 28, 11.7f, new[] { 18f, 24f }, new[] { 18f, 24f }),
            new Zone("W03", "Abandoned", 34, 46, 9.7f,  new[] { 41f },      new[] { 41f }),
            new Zone("W04", "Abandoned", 52, 68, 11.7f, new[] { 59f },      new[] { 61f }),
            new Zone("W05", "Burned",    74, 88, 9.7f,  new[] { 82f },      new[] { 82f }),
            new Zone("W06", "Abandoned", 94, 108, 10.7f, new[] { 101f },    new[] { 103f }),
            new Zone("W07", "Concrete", 114, 128, 9.7f, new[] { 121f },     new[] { 123f }),
        };

        /// <summary>Openings in the corridor walls: side (W/E), kind (S = single door, D = double door, G = glass), Z, width, room name.</summary>
        static readonly (char side, char kind, float z, float width, string room)[] Openings =
        {
            ('W','S', 21f, 2f, "PATIENT ROOM 02"), ('W','G', 24.8f, 1.4f, null), ('W','S', 26.5f, 2f, "OBSERVATION STATION"),
            ('E','S', 15f, 2f, "PATIENT ROOM 03"), ('E','S', 21f, 2f, "ISOLATION"), ('E','G', 22.95f, 1.9f, null), ('E','S', 26f, 2f, "PATIENT FACILITIES"),
            ('W','S', 37.5f, 2f, "STAFF ROOM"), ('W','S', 43.5f, 2f, "STAFF LOCKERS"), ('E','D', 37.5f, 3f, "MEDICAL STORAGE"), ('E','S', 43.5f, 2f, "UTILITY"),
            ('W','S', 55.5f, 2f, "EXAMINATION"), ('W','G', 60.8f, 2f, null), ('W','D', 63.5f, 3f, "SURGERY"),
            ('E','D', 56.5f, 3f, "EXPERIMENT ROOM"), ('E','S', 64.5f, 2f, "CONTROL ROOM"),
            ('W','S', 78f, 2f, "PATIENT ROOM"), ('W','S', 85f, 2f, "UTILITY"), ('E','D', 78f, 3f, "WARD"), ('E','D', 85f, 3f, "SERVICE"),
            ('W','D', 97.5f, 3f, "ADMINISTRATION"), ('W','S', 104.5f, 2f, "DR. V. HALE"), ('E','D', 98.5f, 3f, "RECORDS ARCHIVE"), ('E','S', 105.5f, 2f, "CONFIDENTIAL"),
            ('W','S', 117.5f, 2f, "ELECTRICAL CONTROL"), ('W','D', 124.5f, 3f, "WORKSHOP"), ('E','D', 118.5f, 3f, "GENERATOR"), ('E','S', 125.5f, 2f, "SERVICE ROOM"),
        };

        /// <summary>
        /// Furniture, one line per room: side, inner half width, Z from, Z to, then "prefab u v facing [y] [tiltX] [tiltZ]".
        /// u: 0 = corridor wall, 1 = outer wall.  v: 0 = south wall, 1 = north wall.
        /// facing: degrees, or I = faces the corridor, O = faces the outer wall (I10 = plus 10 degrees).
        /// </summary>
        static readonly string[] Rooms =
        {
            // W02 patient wing
            "W 11.7 18.1 23.9 | PF_Hospital_Bed .86 .24 O8 | PF_Hospital_Bed .80 .76 I-24 | PF_IV_Pole_With_Bag .94 .50 40 | PF_Cabinet_03_Warm .95 .06 0 | PF_Visitor_Chair .42 .86 200 .3 90 | PF_HV2_Curtain_P18_Gathered .74 .50 90 2.42 | PF_HV2_PatientMonitor_Off .955 .06 0 .64 | PF_HV2_WasteBin .30 .10 30 .16 0 90",
            "W 11.7 24.1 27.7 | PF_HV2_NurseObservationDesk .30 .14 180 | PF_HV2_Workstation_On .27 .14 0 .755 | PF_HV2_Workstation_Off .36 .14 0 .755 | PF_Visitor_Chair .30 .42 175 | PF_HV2_SupplyShelving .72 .92 180 | PF_Cabinet_02_Warm .96 .5 I | PF_HV2_PatientFile .60 .40 33 | PF_HV2_WallClock .55 .985 180 2.2",
            "E 11.7 12.3 17.9 | PF_Hospital_Bed .86 .25 O-6 | PF_Hospital_Bed .84 .74 O12 | PF_Wheelchair .40 .20 60 .36 0 90 | PF_IV_Pole .66 .48 0 .3 0 88 | PF_Cabinet_03_Warm .96 .5 I | PF_HV2_Washbasin .30 .004 0 .85 | PF_HV2_Curtain_P18_Deployed .80 .50 90 2.42",
            "E 11.7 18.1 23.9 | PF_Hospital_Bed .62 .50 90 | PF_IV_Pole_With_Bag .74 .74 10 | PF_HV2_PatientMonitor_Trolley .76 .30 I .74 | PF_HV2_MedicalCart .76 .30 I | PF_Visitor_Chair .20 .90 200",
            "E 11.7 24.1 27.7 | PF_HV2_Washbasin .35 .996 180 .85 | PF_HV2_Washbasin .48 .996 180 .85 | PF_HV2_Washbasin .61 .996 180 .85 | PF_HV2_WallDispenser .42 .998 180 1.3 | PF_Wheelchair .85 .40 I30 | PF_HV2_WasteBin .72 .92 0 | PF_HV2_FoldedLinen .90 .84 20",
            // W03 staff and storage
            "W 9.7 34.3 40.9 | PF_Table .55 .55 4 | PF_Visitor_Chair .38 .52 90 | PF_Visitor_Chair .72 .60 I160 .3 90 | PF_Visitor_Chair .56 .74 185 | PF_HV2_StaffMug .52 .54 40 .735 | PF_HV2_StaffMug .60 .58 200 .735 | PF_Cabinet_01_Warm .60 .06 0 | PF_HV2_WaterDispenser .30 .05 0 | PF_Waiting_Bench .93 .5 I | PF_HV2_StaffNoticeboard .45 .997 180 1.6 | PF_HV2_WallClock .75 .997 180 2.2",
            "W 9.7 41.1 45.7 | PF_HV2_StaffLockers .45 .07 0 | PF_HV2_StaffLockers .78 .07 0 | PF_HV2_StaffLockers .55 .93 180 | PF_Waiting_Bench .60 .48 0 | PF_HV2_StaffLockers .72 .62 12 .27 -90",
            "E 9.7 34.3 40.9 | PF_HV2_SupplyShelving .55 .05 0 | PF_HV2_SupplyShelving .86 .05 0 | PF_HV2_SupplyShelving .55 .95 180 | PF_HV2_SupplyShelving .86 .95 180 | PF_HV2_SupplyShelving .72 .50 88 | PF_HV2_OxygenCylinderCarrier .95 .5 I | PF_HV2_OxygenCylinderCarrier .95 .58 I | PF_HV2_SupplyCarton .30 .20 25 | PF_HV2_SupplyCarton .32 .24 70 .195 | PF_HV2_SupplyCarton .50 .35 10 | PF_HV2_CrashCart .40 .80 200",
            "E 9.7 41.1 45.7 | PF_HV2_WasteBin .30 .10 0 | PF_HV2_WasteBin .38 .10 15 | PF_HV2_Washbasin .60 .006 0 .85 | PF_HV2_SupplyShelving .60 .93 180 | PF_Cabinet_01_Clinical .94 .5 I | PF_HV2_FireExtinguisher .25 .994 180 1.1",
            // W04 treatment and experiment
            "W 11.7 52.3 58.9 | PF_HV2_ExaminationCouch .72 .40 90 | PF_HV2_ClinicalDesk .55 .93 180 | PF_HV2_Workstation_Off .55 .94 180 .755 | PF_Visitor_Chair .55 .78 10 | PF_Cabinet_01_Clinical .94 .75 I | PF_HV2_MedicalCart .52 .24 I | PF_HV2_BloodPressureMonitor .50 .92 170 .755 | PF_HV2_Curtain_E16_Gathered .60 .62 0 2.42 | PF_HV2_Washbasin .80 .004 0 .85",
            "W 11.7 59.1 67.7 | PF_HV2_Stretcher .55 .52 90 | PF_HV2_PatientMonitor_Alert .42 .36 I .73 | PF_HV2_MedicalCart .42 .36 I | PF_HV2_CrashCart .72 .28 I20 | PF_IV_Pole_With_Bag .44 .66 0 | PF_IV_Pole_With_Bag .66 .68 90 | PF_HV2_MedicalCart .60 .76 200 | PF_Cabinet_01_Clinical .95 .30 I | PF_Cabinet_01_Clinical .95 .55 I | PF_HV2_OxygenCylinderCarrier .38 .60 0 | PF_HV2_Washbasin .60 .997 180 .85 | PF_HV2_Washbasin .72 .997 180 .85",
            "E 11.7 52.3 60.9 | PF_HV2_ExaminationCouch .62 .30 90 | PF_HV2_ExaminationCouch .62 .62 90 | PF_IV_Pole_With_Bag .74 .20 0 | PF_IV_Pole_With_Bag .74 .72 0 | PF_HV2_PatientMonitor_Alert .80 .30 I .73 | PF_HV2_MedicalCart .80 .30 I | PF_HV2_PatientMonitor_Off .80 .62 I .73 | PF_HV2_MedicalCart .80 .62 I | PF_Cabinet_01_Clinical .94 .82 I | PF_Cabinet_02_Clinical .95 .12 I | PF_Wheelchair .30 .14 40",
            "E 11.7 61.1 67.7 | PF_HV2_NurseObservationDesk .22 .06 0 | PF_HV2_Workstation_On .18 .05 180 .755 | PF_HV2_Workstation_On .26 .05 180 .755 | PF_Visitor_Chair .20 .22 185 | PF_HV2_ClinicalDesk .93 .60 I | PF_HV2_Workstation_Off .94 .60 I .755 | PF_Visitor_Chair .80 .60 O20 .3 90 | PF_HV2_SupplyShelving .28 .95 180",
            // W05 burned section
            "W 9.7 74.3 81.9 | PF_Hospital_Bed .82 .24 O5 | PF_Hospital_Bed .60 .62 40 .5 0 90 | PF_Wheelchair .30 .82 20 | PF_IV_Pole .50 .28 0 .3 88 | PF_Cabinet_03_Warm .95 .45 I",
            "W 9.7 82.1 87.7 | PF_HV2_SupplyShelving .50 .20 70 .25 0 78 | PF_HV2_WasteBin .25 .85 0 .16 90 | PF_HV2_SupplyCarton .30 .75 30",
            "E 9.7 74.3 81.9 | PF_Hospital_Bed .84 .20 O-4 | PF_Hospital_Bed .84 .52 O9 | PF_IV_Pole .70 .36 0 | PF_Visitor_Chair .12 .92 30 .3 90 | PF_HV2_Stretcher .22 .10 80 .4 0 90",
            "E 9.7 82.1 87.7 | PF_HV2_SupplyShelving .55 .94 176 | PF_HV2_MedicalCart .45 .30 30 .2 90 | PF_HV2_OxygenCylinderCarrier .93 .80 I .1 0 90",
            // W06 administration and records
            "W 10.7 94.3 100.9 | PF_HV2_ReceptionCounter .40 .50 I | PF_HV2_ClinicalDesk .66 .10 0 | PF_HV2_Workstation_Off .66 .09 0 .755 | PF_Visitor_Chair .66 .26 180 | PF_Cabinet_01_Warm .60 .94 180 | PF_Cabinet_01_Warm .40 .94 180 | PF_HV2_PatientFile .64 .13 30 .755 | PF_HV2_LobbyPlant .22 .93 0 | PF_HV2_OverflowNoticeboard .50 .997 180 1.6",
            "W 10.7 101.1 107.7 | PF_HV2_ClinicalDesk .62 .55 I | PF_HV2_Workstation_On .635 .50 O .755 | PF_Visitor_Chair .75 .56 I | PF_Visitor_Chair .44 .42 O10 | PF_HV2_SupplyShelving .55 .95 180 | PF_HV2_SupplyShelving .30 .95 180 | PF_Cabinet_01_Warm .94 .30 I | PF_HV2_PatientFile .60 .60 70 .755 | PF_HV2_PatientFile .61 .62 95 .771 | PF_HV2_WallClock .75 .997 180 2.2 | PF_HV2_ExaminationCouch .60 .12 90",
            "E 10.7 94.3 102.9 | PF_HV2_SupplyShelving .45 .12 0 | PF_HV2_SupplyShelving .75 .12 0 | PF_HV2_SupplyShelving .45 .76 0 | PF_HV2_SupplyShelving .75 .76 0 | PF_HV2_SupplyShelving .75 .32 0 | PF_HV2_SupplyShelving .60 .95 180 | PF_HV2_SupplyShelving .72 .56 20 .25 78 | PF_HV2_SupplyCarton .30 .15 20 | PF_HV2_SupplyCarton .33 .12 50 | PF_HV2_SupplyCarton .31 .14 35 .195 | PF_HV2_PatientFile .50 .50 10 | PF_HV2_PatientFile .55 .54 70 | PF_HV2_PatientFile .46 .58 130",
            "E 10.7 103.1 107.7 | PF_HV2_ClinicalDesk .80 .50 I | PF_HV2_PatientFile .79 .46 90 .755 | PF_HV2_PatientFile .80 .56 60 .755 | PF_Visitor_Chair .90 .5 I | PF_Cabinet_01_Warm .45 .07 0 | PF_Cabinet_01_Warm .66 .07 0 | PF_HV2_SupplyShelving .45 .95 180",
            // W07 maintenance and generator
            "W 9.7 114.3 120.9 | PF_HV2_ClinicalDesk .55 .06 0 | PF_HV2_Workstation_On .55 .05 0 .755 | PF_Visitor_Chair .55 .22 170 | PF_HV2_FireExtinguisher .30 .996 180 1.1",
            "W 9.7 121.1 127.7 | PF_Table .60 .20 0 | PF_Table .60 .80 0 | PF_HV2_SupplyShelving .95 .5 I | PF_HV2_SupplyCarton .56 .20 15 .735 | PF_HV2_SupplyCarton .30 .92 30 | PF_HV2_WasteBin .26 .08 0",
            "E 9.7 114.3 122.9 | PF_HV2_OxygenCylinderCarrier .35 .07 0 | PF_HV2_OxygenCylinderCarrier .40 .07 0 | PF_HV2_FireExtinguisher .25 .996 180 1.1",
            "E 9.7 123.1 127.7 | PF_HV2_SupplyShelving .55 .94 180 | PF_HV2_WasteBin .85 .12 0 | PF_HV2_WasteBin .92 .14 20 | PF_HV2_StaffLockers .55 .07 0",
        };

        /// <summary>Things standing in the corridor: prefab, x, z, angle, y, tiltX, tiltZ. Kept near the walls so chases stay clear.</summary>
        static readonly (string prefab, float x, float z, float angle, float y, float tx, float tz)[] CorridorProps =
        {
            ("PF_Waiting_Bench", -4.2f, 3.4f, 90, 0, 0, 0), ("PF_HV2_LobbyPlant", 4.2f, 5.1f, 0, 0, 0, 0), ("PF_Wheelchair", 3.4f, 2.2f, 215, 0, 0, 0),
            ("PF_Hospital_Bed", 1.35f, 9.2f, 4, 0, 0, 0), ("PF_IV_Pole", -1.6f, 17.6f, 0, 0, 0, 0), ("PF_Wheelchair", -1.3f, 30.6f, 160, 0, 0, 0),
            ("PF_HV2_Stretcher", 1.45f, 48.6f, -5, 0, 0, 0), ("PF_Visitor_Chair", -1.5f, 40.4f, 70, .3f, 90, 0), ("PF_HV2_MedicalCart", 1.6f, 60.6f, 200, 0, 0, 0),
            ("PF_Hospital_Bed", -1.35f, 70.6f, 8, 0, 0, 0), ("PF_Wheelchair", 1.2f, 81.6f, 190, 0, 0, 0), ("PF_Waiting_Bench", 1.65f, 91f, -90, 0, 0, 0),
            ("PF_HV2_SupplyCarton", -1.6f, 111f, 20, 0, 0, 0), ("PF_HV2_SupplyCarton", -1.55f, 111.4f, 50, 0, 0, 0), ("PF_Exit_Sign", 0, 139.8f, 180, 2.68f, 0, 0),
        };

        /// <summary>Lamps: x, z, brightness (0 = dead lamp), colour, flicker (0-1).</summary>
        static readonly (float x, float z, float power, char colour, float flicker)[] Lamps =
        {
            (0,3,9,'g',.25f), (0,9,0,'g',0), (0,15,8,'g',.1f), (0,21,0,'g',0), (0,27,8,'g',.9f), (0,31,0,'g',0), (0,37.5f,8,'g',.1f), (0,43.5f,0,'g',0), (0,49,7,'g',1f),
            (0,55.5f,8,'c',.1f), (0,60,0,'c',0), (0,65,8,'c',.6f), (0,71,0,'g',0), (0,91,7,'g',.8f), (0,97.5f,8,'w',.1f), (0,104.5f,0,'w',0), (0,111,7,'g',.5f),
            (0,117.5f,9,'a',.1f), (0,124.5f,0,'a',0), (0,131,7,'a',.7f), (0,137,9,'r',0),
            (-7,21,7,'g',.6f), (-7,25.9f,6,'c',.1f), (7,15.1f,0,'g',0), (7,21,7,'c',1f), (7,25.9f,6,'g',.3f),
            (-6,37.6f,7,'w',.2f), (-6,43.4f,6,'g',1f), (6,37.6f,6,'g',.2f), (6,43.4f,0,'g',0),
            (-7,55.6f,6,'c',.3f), (-6.9f,63.4f,13,'c',.05f), (7,56.6f,9,'c',.5f), (7,64.4f,4,'c',.1f),
            (-6.4f,97.6f,6,'w',.3f), (-6.4f,104.5f,8,'w',.05f), (6.4f,98.6f,6,'g',.8f), (6.4f,105.5f,6,'w',.2f),
            (-6,117.6f,7,'a',.1f), (-6,124.5f,6,'a',.4f), (6,118.6f,9,'a',.1f), (6,125.5f,0,'a',0),
        };

        internal static Color LampColour(char c) => c switch
        {
            'c' => new Color(.70f, .90f, 1f),     // cold: treatment rooms
            'w' => new Color(1f, .80f, .52f),     // warm: offices
            'a' => new Color(1f, .66f, .32f),     // amber: maintenance
            'r' => new Color(1f, .16f, .10f),     // red: exit
            _ => new Color(.78f, .95f, .66f),     // sick green
        };

        // ------------------------------------------------------------------ build
        static Transform root;
        static readonly Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
        static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

        [MenuItem("Ward 13/7. Build Ward 13 (Level 2)")]
        public static void Build()
        {
            if (Application.isPlaying) return;
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            if (GameObject.Find(ProtectedName))
            {
                Debug.LogWarning($"[Ward 13] Not rebuilt: '{ProtectedName}' is the finished level with your own edits. Rename it to '{RootName}' if you really want to replace it.");
                return;
            }
            prefabs.Clear(); materials.Clear();
            var old = GameObject.Find(RootName);
            if (old) Object.DestroyImmediate(old);
            root = new GameObject(RootName).transform;

            SetupTextures();
            BuildElevatorLobby();
            foreach (var zone in Zones) BuildZone(zone);
            BuildConnectors();
            BuildExit();
            foreach (var line in Rooms) PlaceRoom(line);
            foreach (var p in CorridorProps) Prop(p.prefab, new Vector3(p.x, p.y, p.z), Quaternion.Euler(0, p.angle, 0) * Quaternion.Euler(p.tx, 0, p.tz), StyleAt(p.z), Group("Props/Corridor"));
            BuildSpecialObjects();
            PlaceDecals();
            PlaceLights();
            DressHandBuiltRoom();
            MarkStatic();
            SetupAtmosphere();
            SetupPlayer();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Ward 13] Level 2 built: {root.GetComponentsInChildren<Renderer>().Length} renderers, {root.GetComponentsInChildren<Light>().Length} lights.");
        }

        internal static string StyleAt(float z) => z > 72 && z < 90 ? "Burned" : z > 112 ? "Concrete" : "Abandoned";

        static void BuildZone(Zone z)
        {
            var walls = Group($"{z.id}/Walls");
            float a = z.z0 + .2f, b = z.z1 - .2f, outer = z.half + .1f;
            bool handRoom = z.id == "W02";                       // Patient Room 01 already has its own walls and floor
            foreach (int s in new[] { -1, 1 })
            {
                float from = handRoom && s < 0 ? 18f : a;
                bool south = (z.id == "W05" && s > 0) || (z.id == "W06" && s < 0);   // chase bypass comes in
                bool north = (z.id == "W04" && s > 0) || (z.id == "W05" && s < 0);   // chase bypass goes out
                if (!(handRoom && s < 0)) WallX(walls, a, s, CorridorHalf, outer, z.style, south);
                WallX(walls, b, s, CorridorHalf, outer, z.style, north);
                WallZ(walls, s * outer, from, b, z.style, null, s);
                WallZ(walls, s * CorridorHalf, from + (handRoom && s < 0 ? .1f : 0), b, z.style, Openings.Where(o => o.side == (s < 0 ? 'W' : 'E') && o.z > z.z0 && o.z < z.z1).ToArray(), s);
                foreach (float split in s < 0 ? z.westSplits : z.eastSplits)
                {
                    if (handRoom && s < 0 && split == 18f) continue;
                    bool passage = z.id == "W05" || (z.id == "W04" && s > 0);
                    WallX(walls, split, s, CorridorHalf, outer, z.style, passage, z.id == "W04" && s > 0);
                }
                float f = handRoom && s < 0 ? 18.1f : z.z0;
                FloorAndCeiling(z.id, s * 2f, s * (z.half + .25f), f, z.z1, z.style);
            }
            FloorAndCeiling(z.id, -2f, 2f, z.z0, z.z1, z.style);
        }

        static void BuildConnectors()
        {
            float[] ends = { 6, 12, 28, 34, 46, 52, 68, 74, 88, 94, 108, 114, 128, 134 };
            for (int i = 0; i < ends.Length; i += 2)
            {
                string id = "C0" + (i / 2 + 1), style = StyleAt((ends[i] + ends[i + 1]) / 2);
                foreach (int s in new[] { -1, 1 }) WallZ(Group(id + "/Walls"), s * CorridorHalf, ends[i] - .2f, ends[i + 1] + .2f, style, null, s);
                FloorAndCeiling(id, -2f, 2f, ends[i], ends[i + 1], style);
            }
            foreach (var (id, x, z0, z1) in new[] { ("B01_ChaseBypass", 7f, 68f, 74f), ("B02_ChaseBypass", -7f, 88f, 94f) })
            {
                foreach (int s in new[] { -1, 1 }) WallZ(Group(id + "/Walls"), x + s * 1.6f, z0 - .2f, z1 + .2f, "Burned", null, s);
                FloorAndCeiling(id, x - 1.6f, x + 1.6f, z0, z1, "Burned");
            }
        }

        static void BuildElevatorLobby()
        {
            var g = Group("W01/Walls");
            foreach (int s in new[] { -1, 1 })
            {
                WallZ(g, s * 4.8f, -.1f, 5.8f, "Abandoned", null, s);
                WallX(g, 5.8f, s, CorridorHalf, 4.8f, "Abandoned", false);
                WallX(g, -.1f, s, 1.65f, 4.8f, "Abandoned", false);
            }
            FloorAndCeiling("W01", -5f, 5f, 0f, 6f, "Abandoned");
            var lift = Group("W01/Elevator");
            Box(lift, "Header", new Vector3(0, 2.86f, -.1f), new Vector3(3.3f, .7f, .24f), "Steel");
            Box(lift, "Door_Left", new Vector3(-.86f, 1.25f, -.12f), new Vector3(1.6f, 2.5f, .07f), "Steel");
            Box(lift, "Door_Right", new Vector3(.86f, 1.25f, -.12f), new Vector3(1.6f, 2.5f, .07f), "Steel");
            Box(lift, "Cabin_Back", new Vector3(0, 1.6f, -2.6f), new Vector3(3.6f, 3.2f, .1f), "Steel");
            Box(lift, "Cabin_West", new Vector3(-1.75f, 1.6f, -1.3f), new Vector3(.1f, 3.2f, 2.6f), "Steel");
            Box(lift, "Cabin_East", new Vector3(1.75f, 1.6f, -1.3f), new Vector3(.1f, 3.2f, 2.6f), "Steel");
            Box(lift, "Cabin_Floor", new Vector3(0, -.1f, -1.3f), new Vector3(3.6f, .2f, 2.6f), "Steel");
            Box(lift, "Cabin_Ceiling", new Vector3(0, 3.25f, -1.3f), new Vector3(3.6f, .1f, 2.6f), "Steel");
            Box(lift, "Call_Panel", new Vector3(2.0f, 1.25f, .0f), new Vector3(.16f, .3f, .05f), "DarkSteel");
            Label(lift, "Floor_Number", "13", new Vector3(0, 2.86f, .03f), 180, new Vector2(.7f, .5f), new Color(1f, .12f, .08f), true);
            Lamp(lift, new Vector3(0, 2.6f, -1.4f), 5, 'r', .3f, 4f);
        }

        static void BuildExit()
        {
            var g = Group("W08/Walls");
            foreach (int s in new[] { -1, 1 })
            {
                WallZ(g, s * CorridorHalf, 134.2f, 140f, "Concrete", null, s);
                WallX(g, 140f, s, 1.5f, 4.8f, "Concrete", false);
                WallZ(g, s * 4.8f, 140f, 143.8f, "Concrete", null, s);
                WallX(g, 142.2f, s, 1.12f, 4.8f, "Concrete", false);
            }
            Piece(g, "PF_Doorway_Double_3m", new Vector3(0, 0, 140f), 0, 1, "Concrete");
            WallX(g, 143.8f, 1, -4.8f, 4.8f, "Concrete", false);
            FloorAndCeiling("W08", -5f, 5f, 134f, 144f, "Concrete");
            var exit = Group("W08/ExitDoor");
            Box(exit, "Header", new Vector3(0, 2.86f, 142.2f), new Vector3(2.4f, .7f, .24f), "DarkSteel");
            foreach (int s in new[] { -1, 1 })
            {
                string side = s < 0 ? "Left" : "Right";
                Box(exit, "Leaf_" + side, new Vector3(s * .56f, 1.25f, 142.2f), new Vector3(1.11f, 2.5f, .1f), "Steel");
                Box(exit, "Bar_" + side, new Vector3(s * .56f, 1.05f, 142.12f), new Vector3(.8f, .07f, .06f), "DarkSteel");
            }
            Box(exit, "Lock_Panel", new Vector3(1.5f, 1.3f, 142.07f), new Vector3(.26f, .4f, .08f), "DarkSteel");
            Box(exit, "Lock_Light", new Vector3(1.5f, 1.42f, 142.02f), new Vector3(.08f, .04f, .02f), "GlowRed");
            Lamp(exit, new Vector3(0, 2.7f, 141.2f), 6, 'r', .1f, 6f);
        }

        /// <summary>Objects that have no hospital prefab: generator, power panels, X-ray board, pipes, fallen beams.</summary>
        static void BuildSpecialObjects()
        {
            var g = Group("W07/Generator");
            Box(g, "Foundation", new Vector3(6.4f, .1f, 119.6f), new Vector3(2.4f, .2f, 4f), "Concrete");
            Box(g, "Engine", new Vector3(6.4f, .85f, 119f), new Vector3(1.3f, 1.3f, 2f), "Rust");
            Tube(g, "Alternator", new Vector3(6.4f, .85f, 120.6f), .55f, 1.2f, new Vector3(90, 0, 0), "DarkSteel");
            Tube(g, "Exhaust", new Vector3(6.4f, 2.4f, 118.6f), .11f, 1.8f, Vector3.zero, "Rust");
            Tube(g, "Fuel_Tank", new Vector3(8.8f, .75f, 119.4f), .5f, 2.2f, new Vector3(90, 0, 0), "Rust");
            Box(g, "Control_Box", new Vector3(5.6f, 1.3f, 119.4f), new Vector3(.16f, .55f, .7f), "DarkSteel");
            Box(g, "Control_Light", new Vector3(5.5f, 1.45f, 119.25f), new Vector3(.03f, .05f, .05f), "GlowRed");

            var e = Group("W07/Electrical");
            for (int i = 0; i < 4; i++) Box(e, "Power_Cabinet_" + (i + 1), new Vector3(-9.45f, 1f, 115.6f + i * .95f), new Vector3(.45f, 2f, .9f), i % 2 == 0 ? "Steel" : "DarkSteel");
            Box(e, "Fuse_Box", new Vector3(-6f, 1.45f, 120.8f), new Vector3(.7f, .9f, .16f), "DarkSteel");
            for (int i = 0; i < 4; i++) Box(e, "Fuse_Slot_" + (i + 1), new Vector3(-6.2f + i * .135f, 1.5f, 120.71f), new Vector3(.08f, .22f, .03f), i == 1 ? "Rust" : "Black");

            foreach (var (x, y, r) in new[] { (-1.6f, 2.95f, .09f), (-1.35f, 3.0f, .05f), (1.65f, 2.93f, .11f) })
                Tube(Group("W07/Pipes"), "Pipe", new Vector3(x, y, 121f), r, 26f, new Vector3(90, 0, 0), r > .08f ? "Rust" : "DarkSteel");

            var x4 = Group("W04/XRay_Board");
            Box(x4, "Frame", new Vector3(-6.4f, 1.65f, 58.82f), new Vector3(2.3f, .85f, .08f), "DarkSteel");
            for (int i = 0; i < 4; i++) Box(x4, "XRay_Panel_" + (i + 1), new Vector3(-7.2f + i * .54f, 1.65f, 58.77f), new Vector3(.46f, .68f, .02f), i == 2 ? "Black" : "GlowXRay");
            var lamp = Group("W04/Surgery_Lamp");
            Tube(lamp, "Arm", new Vector3(-7.4f, 2.85f, 63.6f), .03f, .7f, Vector3.zero, "Steel");
            Tube(lamp, "Head", new Vector3(-7.4f, 2.45f, 63.6f), .42f, .12f, new Vector3(8, 0, 6), "Steel");
            Tube(lamp, "Glow", new Vector3(-7.4f, 2.37f, 63.6f), .34f, .03f, new Vector3(8, 0, 6), "GlowXRay");

            // W05: burned and partly collapsed. The rubble stays on the outer side so the loops can still be used.
            var rng = new System.Random(13);
            float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
            var rubble = Group("W05/Rubble");
            foreach (var (cx, cz, n, spread) in new[] { (-8.8f, 84.6f, 34, 1.3f), (-3.6f, 86.6f, 10, .7f), (8.6f, 79.8f, 16, .9f), (3.4f, 83f, 8, .5f), (-1.6f, 83.6f, 7, .35f) })
                for (int i = 0; i < n; i++)
                {
                    float d = R(.12f, .5f);
                    Box(rubble, "Debris", new Vector3(cx + R(-spread, spread), d * .22f, cz + R(-spread, spread)), new Vector3(d * R(.7f, 1.6f), d * .5f, d), i % 3 == 0 ? "Concrete" : "Char", new Vector3(R(-25, 25), R(0, 360), R(-25, 25)));
                }
            Box(rubble, "Beam", new Vector3(-7.6f, 1.45f, 84.9f), new Vector3(.22f, .28f, 4.6f), "Char", new Vector3(34, 28, 0));
            Box(rubble, "Beam", new Vector3(-8.7f, 1.25f, 85.8f), new Vector3(.2f, .26f, 4f), "Char", new Vector3(-30, -14, 8));
            Box(rubble, "Beam", new Vector3(8.4f, 1.5f, 79.6f), new Vector3(.2f, .26f, 4.2f), "Char", new Vector3(38, -20, 0));
            Box(rubble, "Ceiling_Slab", new Vector3(-8.4f, .75f, 83.4f), new Vector3(2.2f, .12f, 2f), "Char", new Vector3(24, 12, -20));
            Box(rubble, "Ceiling_Slab", new Vector3(8.7f, .6f, 80.8f), new Vector3(1.6f, .1f, 1.7f), "Char", new Vector3(-18, 30, 22));
            foreach (var (x, z) in new[] { (-8.6f, 84.8f), (8.5f, 79.7f), (-3.5f, 76f) })
            {
                Box(rubble, "Embers", new Vector3(x, .07f, z), new Vector3(.5f, .1f, .4f), "GlowEmber", new Vector3(0, 40, 6));
                Lamp(rubble, new Vector3(x, .9f, z), 13, 'a', .5f, 9f);
            }
            Lamp(rubble, new Vector3(0, 2.6f, 80f), 9, 'r', .4f, 10f);
            Lamp(rubble, new Vector3(6f, 2.7f, 76.4f), 8, 'c', .9f, 8f);       // one lamp still sparks in the burned ward
            Lamp(rubble, new Vector3(6f, 2.7f, 85.4f), 7, 'a', .6f, 8f);
            Lamp(rubble, new Vector3(-6.5f, 2.7f, 79f), 7, 'a', .6f, 8f);
            Lamp(rubble, new Vector3(7f, 2.6f, 71f), 6, 'a', .5f, 7f);
            Lamp(rubble, new Vector3(-7f, 2.6f, 91f), 6, 'r', .5f, 7f);
        }

        static void PlaceDecals()
        {
            var g = Group("Decals");
            void Floor(string t, float x, float z, float w, float l, float a) => Decal(g, t, new Vector3(x, .012f + g.childCount * .0002f, z), Quaternion.Euler(90, a, 0), w, l);
            // walls: side = -1 west / +1 east corridor wall, seen from the corridor
            void Corridor(string t, int s, float y, float z, float w, float h) => Decal(g, t, new Vector3(s * 2.035f, y, z), Quaternion.Euler(0, s * 90, 0), w, h);
            void NorthWall(string t, float x, float y, float z, float w, float h) => Decal(g, t, new Vector3(x, y, z - .06f), Quaternion.identity, w, h);
            void SouthWall(string t, float x, float y, float z, float w, float h) => Decal(g, t, new Vector3(x, y, z + .06f), Quaternion.Euler(0, 180, 0), w, h);

            Floor("Decal_BloodDrag", .3f, 19.5f, 4.6f, 1.1f, 90); Floor("Decal_BloodPool", .5f, 22.6f, 1.7f, 1.7f, 30);
            Floor("Decal_BloodPool", -7.4f, 63.6f, 3f, 3f, 80); Floor("Decal_BloodDrag", -4.2f, 63.5f, 4.4f, 1.1f, 0); Floor("Decal_BloodPool", 7.6f, 57f, 2f, 2f, 140);
            Floor("Decal_BloodPool", -8.2f, 16.6f, 1.2f, 1.2f, 10); Floor("Decal_BloodDrag", -.6f, 100f, 4f, .9f, 84); Floor("Decal_BloodPool", .2f, 137.4f, 1.4f, 1.4f, 0);
            foreach (var (x, z, s, a) in new[] { (-1f, 4f, 2.4f, 0f), (.6f, 12.6f, 2.2f, 70f), (-.7f, 29f, 2.6f, 20f), (.6f, 39.5f, 2f, 130f), (7f, 26f, 2.8f, 0f), (.2f, 52.6f, 2.4f, 200f), (-.4f, 88.8f, 2.2f, 45f), (.5f, 108.6f, 2.6f, 10f), (-.5f, 121f, 2.4f, 90f), (4.6f, 116.4f, 2f, 30f), (-6f, 14f, 1.8f, 10f) })
                Floor("Decal_Puddle", x, z, s, s, a);
            foreach (var (x, z, s) in new[] { (-6f, 77f, 4f), (6f, 78f, 4.4f), (0f, 80f, 3.6f), (-7f, 85f, 4f), (6f, 85f, 3.6f), (0f, 73f, 3.4f), (0f, 89.4f, 3.2f), (7f, 71f, 2.8f), (-7f, 91f, 2.8f) }) Floor("Decal_Soot", x, z, s, s, x * 31 + z);

            Corridor("Decal_Hands", 1, 1.9f, 18.2f, 1f, 1f); Corridor("Decal_DontSleep", -1, 2.05f, 19.2f, 1.5f, .44f); Corridor("Decal_27", 1, 2.0f, 30.8f, 1f, .64f);
            Corridor("Decal_Tally", -1, 1.9f, 48.6f, 1.7f, .85f); Corridor("Decal_HeIsStillHere", 1, 2.1f, 70.8f, 2.2f, .9f); Corridor("Decal_Hands", -1, 1.8f, 110.6f, 1f, 1f); Corridor("Decal_Hands", 1, 1.7f, 132.4f, 1.1f, 1.1f);
            NorthWall("Decal_27", -8.4f, 2.05f, 18f, 1.1f, .7f); NorthWall("Decal_Tally", 8.4f, 2f, 24f, 2.2f, 1.1f); SouthWall("Decal_27", 5f, 2.1f, 18f, .9f, .58f); NorthWall("Decal_Hands", -9.6f, 1.8f, 67.8f, 1f, 1f);
            SouthWall("Decal_DontSleep", 7f, 2.15f, 12.2f, 2f, .6f); NorthWall("Decal_HeIsStillHere", 10.1f, 2.15f, 61f, 2.2f, .9f); NorthWall("Decal_27", -8f, 2f, 107.8f, 1f, .64f);

            // papers: the three that tell the story, plus scattered copies
            string[] papers = { "Paper_Patient27", "Paper_Fire", "Paper_Closure" };
            var rng = new System.Random(27);
            float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
            foreach (var (x, z, n, sp) in new[] { (-7f, 14.4f, 4, 1.4f), (0f, 10.5f, 3, 1.2f), (-7f, 26f, 5, 1.4f), (0f, 33f, 4, 1.3f), (-6f, 38f, 4, 1.6f), (7f, 64f, 5, 1.8f), (0f, 95f, 5, 1.5f), (-6f, 98f, 7, 1.9f), (6.4f, 98.6f, 14, 2.6f), (-6.2f, 104f, 6, 1.8f), (6f, 105.4f, 6, 1.6f), (0f, 106f, 5, 1.4f) })
                for (int i = 0; i < n; i++) Floor(papers[rng.Next(3)], x + R(-sp, sp), z + R(-sp, sp), .21f, .297f, R(0, 360));
            Decal(g, "Paper_Patient27", new Vector3(-7f, .775f, 104.72f), Quaternion.Euler(90, 80, 0), .21f, .297f).name = "STORY_Patient27_Record";
            Decal(g, "Paper_Fire", new Vector3(8.95f, .775f, 105.7f), Quaternion.Euler(90, -80, 0), .21f, .297f).name = "STORY_Fire_Report";
            Decal(g, "Paper_Closure", new Vector3(-7.6f, .775f, 95.1f), Quaternion.Euler(90, 170, 0), .21f, .297f).name = "STORY_Closure_Order";
        }

        static void PlaceLights()
        {
            var g = Group("Lights");
            foreach (var l in Lamps)
            {
                var fixture = Piece(g, "PF_CeilingLight_06m", new Vector3(l.x, 0, l.z), 0, 1, l.power > 0 ? null : StyleAt(l.z));
                fixture.name = l.power > 0 ? "Lamp" : "Lamp_Dead";
                if (l.power > 0) Lamp(g, new Vector3(l.x, 2.75f, l.z), l.power, l.colour, l.flicker, l.power > 10 ? 9f : 8f);
            }
        }

        /// <summary>Patient Room 01 was placed by hand: only its materials and lamp change, not its layout.</summary>
        static void DressHandBuiltRoom()
        {
            var room = GameObject.Find(HandRoom);
            if (!room) { Debug.LogWarning("[Ward 13] " + HandRoom + " not found."); return; }
            foreach (var r in room.GetComponentsInChildren<Renderer>())
                r.sharedMaterials = r.name == "Floor" ? new[] { Surface("Floor_Tiles") } : r.sharedMaterials.Select(m => Dirty(m, "Abandoned")).ToArray();
            foreach (var light in room.GetComponentsInChildren<Light>())
            {
                light.color = LampColour('g'); light.intensity = 7; light.range = 8;
                var f = light.GetComponent<FlickerLight>();
                if (!f) f = light.gameObject.AddComponent<FlickerLight>();
                f.tremble = .3f; f.cutOutChance = .8f;
            }
        }

        // ------------------------------------------------------------------ building blocks
        static Transform Group(string path)
        {
            var t = root;
            foreach (var part in path.Split('/'))
            {
                var next = t.Find(part);
                if (!next) { next = new GameObject(part).transform; next.SetParent(t, false); }
                t = next;
            }
            return t;
        }

        /// <summary>Wall along X on one side of the corridor (s = -1 west, +1 east), from |x| = a to |x| = b.</summary>
        static void WallX(Transform g, float z, int s, float a, float b, string style, bool passage, bool window = false)
        {
            if (passage)
            {
                if (window)
                {
                    Fill(g, a, 2.4f, t => new Vector3(s * t, 0, z), 0, style);
                    Piece(g, "PF_Window_2m", new Vector3(s * 3.4f, 0, z), 0, 1, style);
                    a = 4.4f;
                }
                Fill(g, a, 5.5f, t => new Vector3(s * t, 0, z), 0, style);
                Piece(g, "PF_Doorway_Double_3m", new Vector3(s * 7f, 0, z), 0, 1, style);
                a = 8.5f;
            }
            Fill(g, a, b, t => new Vector3(s * t, 0, z), 0, style);
        }

        /// <summary>Wall along Z with its doors and windows. Doors open into the room.</summary>
        static void WallZ(Transform g, float x, float a, float b, string style, (char side, char kind, float z, float width, string room)[] openings, int s)
        {
            float at = a;
            foreach (var o in (openings ?? new (char, char, float, float, string)[0]).OrderBy(o => o.z))
            {
                Fill(g, at, o.z - o.width / 2, t => new Vector3(x, 0, t), 90, style);
                string prefab = o.kind == 'S' ? "PF_Door_Single_Wood_2m" : o.kind == 'D' ? "PF_Door_Double_Clinical_3m" : "PF_Window_2m";
                var piece = Piece(g, prefab, new Vector3(x, 0, o.z), s * 90, o.kind == 'G' ? o.width / 2 : 1, style);
                if (o.room != null)
                {
                    piece.name = "Door_" + o.room;
                    var sign = Group("Signs");
                    Box(sign, "Plate", new Vector3(x - s * .09f, 2.78f, o.z), new Vector3(.03f, .26f, 1.6f), "Black");
                    Label(sign, "Sign_" + o.room, o.room, new Vector3(x - s * .11f, 2.78f, o.z), s * 90, new Vector2(1.5f, .24f), new Color(.80f, .77f, .62f), false);
                }
                at = o.z + o.width / 2;
            }
            Fill(g, at, b, t => new Vector3(x, 0, t), 90, style);
        }

        /// <summary>Fills a straight gap with 2 m wall pieces; the pieces are stretched a little so they fit exactly.</summary>
        static void Fill(Transform g, float a, float b, System.Func<float, Vector3> point, float angle, string style)
        {
            float length = b - a;
            if (length < .02f) return;
            int count = Mathf.Max(1, Mathf.RoundToInt(length / 2f));
            float step = length / count;
            for (int i = 0; i < count; i++) Piece(g, "PF_Wall_2m", point(a + step * (i + .5f)), angle, step / 2f, style);
        }

        static void FloorAndCeiling(string id, float x0, float x1, float z0, float z1, string style)
        {
            var g = Group(id + "/FloorCeiling");
            var centre = new Vector3((x0 + x1) / 2, 0, (z0 + z1) / 2);
            var size = new Vector3(Mathf.Abs(x1 - x0), .2f, z1 - z0);
            Cube(g, "Floor", centre + Vector3.down * .1f, size, Surface(style == "Burned" ? "Floor_Burned" : style == "Concrete" ? "Floor_Concrete" : "Floor_Tiles"));
            Cube(g, "Ceiling", centre + Vector3.up * (WallHeight + .1f), size, Surface(style == "Burned" ? "Ceiling_Burned" : style == "Concrete" ? "Floor_Concrete" : "Ceiling_Stained"));
        }

        static void PlaceRoom(string line)
        {
            var parts = line.Split('|');
            var h = parts[0].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            int s = h[0] == "W" ? -1 : 1;
            float half = F(h[1]), z0 = F(h[2]), z1 = F(h[3]);
            var g = Group($"Props/Room_{h[0]}_{(int)z0}");
            foreach (var item in parts.Skip(1))
            {
                var p = item.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
                float x = s * Mathf.Lerp(2.2f, half, F(p[1])), z = Mathf.Lerp(z0, z1, F(p[2]));
                float angle = p[3][0] == 'I' ? -s * 90 + Rest(p[3]) : p[3][0] == 'O' ? s * 90 + Rest(p[3]) : F(p[3]);
                float y = p.Length > 4 ? F(p[4]) : 0, tx = p.Length > 5 ? F(p[5]) : 0, tz = p.Length > 6 ? F(p[6]) : 0;
                Prop(p[0], new Vector3(x, y, z), Quaternion.Euler(0, angle, 0) * Quaternion.Euler(tx, 0, tz), StyleAt(z), g);
            }
        }

        static float Rest(string s) => s.Length > 1 ? F(s.Substring(1)) : 0;
        static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);

        internal static GameObject Prop(string prefab, Vector3 pos, Quaternion rot, string style, Transform parent)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(Find(prefab), parent);
            go.transform.SetPositionAndRotation(pos, rot);
            foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.sharedMaterials = r.sharedMaterials.Select(m => Dirty(m, style)).ToArray();
            return go;
        }

        static GameObject Piece(Transform g, string prefab, Vector3 pos, float angle, float scaleX, string style)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(Find(prefab), g);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, angle, 0));
            go.transform.localScale = new Vector3(scaleX, 1, 1);
            if (style != null)
                foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.sharedMaterials = r.sharedMaterials.Select(m => Dirty(m, style)).ToArray();
            return go;
        }

        static GameObject Find(string name)
        {
            if (prefabs.TryGetValue(name, out var p)) return p;
            foreach (var guid in AssetDatabase.FindAssets(name + " t:Prefab", new[] { "Assets/_Ward13/Environment" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == name) return prefabs[name] = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            }
            throw new System.Exception("Prefab not found: " + name);
        }

        static GameObject Cube(Transform g, string name, Vector3 pos, Vector3 size, Material m, PrimitiveType type = PrimitiveType.Cube)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(g, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        internal static void Box(Transform g, string name, Vector3 pos, Vector3 size, string mat, Vector3 euler = default) =>
            Cube(g, name, pos, size, Simple(mat)).transform.localEulerAngles = euler;

        internal static void Tube(Transform g, string name, Vector3 pos, float radius, float length, Vector3 euler, string mat) =>
            Cube(g, name, pos, new Vector3(radius * 2, length / 2, radius * 2), Simple(mat), PrimitiveType.Cylinder).transform.localEulerAngles = euler;

        static GameObject Decal(Transform g, string texture, Vector3 pos, Quaternion rot, float w, float h)
        {
            var go = Cube(g, texture, pos, new Vector3(w, h, 1), DecalMaterial(texture), PrimitiveType.Quad);
            go.transform.localRotation = rot;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        internal static void Label(Transform g, string name, string text, Vector3 pos, float angle, Vector2 size, Color colour, bool glow)
        {
            var go = new GameObject(name);
            go.transform.SetParent(g, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = new Vector3(0, angle, 0);
            var t = go.AddComponent<TextMeshPro>();
            t.rectTransform.sizeDelta = size;
            t.text = text; t.color = glow ? colour : new Color(colour.r * .75f, colour.g * .75f, colour.b * .75f, 1f);
            t.enableAutoSizing = true; t.fontSizeMin = .1f; t.fontSizeMax = 6f;
            t.alignment = TextAlignmentOptions.Center;
        }

        static void Lamp(Transform g, Vector3 pos, float power, char colour, float flicker, float range)
        {
            var go = new GameObject("Light");
            go.transform.SetParent(g, false);
            go.transform.localPosition = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point; l.color = LampColour(colour); l.intensity = power; l.range = range; l.shadows = LightShadows.None;
            var f = go.AddComponent<FlickerLight>();
            f.tremble = .08f + flicker * .4f; f.cutOutChance = flicker * 1.4f;
        }

        // ------------------------------------------------------------------ materials (all new, hospital materials are only copied)
        static Texture2D Tex(string name) => AssetDatabase.LoadAssetAtPath<Texture2D>($"{Art}/Textures/W13_{name}.png");

        static Material Asset(string name, System.Func<Material> make)
        {
            if (materials.TryGetValue(name, out var m)) return m;
            if (!AssetDatabase.IsValidFolder(Art + "/Materials/Generated")) AssetDatabase.CreateFolder(Art + "/Materials", "Generated");
            string path = $"{Art}/Materials/Generated/{name}.mat";
            var made = make();
            m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m) { m.shader = made.shader; m.CopyPropertiesFromMaterial(made); Object.DestroyImmediate(made); EditorUtility.SetDirty(m); }
            else { AssetDatabase.CreateAsset(made, path); m = made; }
            return materials[name] = m;
        }

        static void SetDirt(Material m, string texture, Vector2 metres, float strength)
        {
            m.SetTexture("_DetailAlbedoMap", Tex(texture));
            m.SetTextureScale("_DetailAlbedoMap", new Vector2(1 / metres.x, 1 / metres.y));
            m.SetFloat("_DetailAlbedoMapScale", strength);
        }

        /// <summary>A dirty copy of a hospital material: walls get peeling paint, props get rust, W05 gets soot.</summary>
        internal static Material Dirty(Material source, string style)
        {
            if (!source || source.name.StartsWith("W13_")) return source;
            string n = source.name;
            if (source.GetFloat0("_Surface") > .5f || n.Contains("Glass") || n.Contains("Screen") || n.Contains("Display") || n.Contains("Monitor")) return source;
            return Asset($"W13_{style}_{n}", () =>
            {
                var m = new Material(source) { shader = Shader.Find("Ward13/World Dirt Lit") };
                bool wall = n.Contains("MAT_Wall") || n.Contains("Doorway") || n.Contains("Joint");
                if (wall) SetDirt(m, "Wall_" + style, new Vector2(8, WallHeight), 1);
                else if (n.Contains("MAT_Ceiling_")) SetDirt(m, "Ceiling_Stained", new Vector2(8, 8), 1);
                else SetDirt(m, style == "Burned" ? "Dirt_Burned" : "Dirt_Props", new Vector2(2.6f, 2.6f), .92f);
                m.DisableKeyword("_EMISSION");
                if (!wall) m.SetColor("_BaseColor", m.GetColor("_BaseColor") * new Color(.82f, .80f, .74f, 1));
                return m;
            });
        }

        static float GetFloat0(this Material m, string name) => m.HasProperty(name) ? m.GetFloat(name) : 0;

        static Material Surface(string texture) => Asset("W13_" + texture, () =>
        {
            var m = new Material(Shader.Find("Ward13/World Dirt Lit"));
            SetDirt(m, texture, new Vector2(8, 8), 1);
            m.SetFloat("_Smoothness", texture == "Floor_Tiles" ? .42f : .15f);
            return m;
        });

        internal static Material Simple(string name) => Asset("W13_" + name, () =>
        {
            if (name.StartsWith("Glow"))
            {
                var g = new Material(Shader.Find("Universal Render Pipeline/Unlit"));     // unlit = always bright, looks switched on
                var c = name == "GlowRed" ? new Color(1f, .08f, .04f) : name == "GlowEmber" ? new Color(1f, .25f, .04f) : new Color(.62f, .85f, 1f);
                g.SetColor("_BaseColor", c * (name == "GlowXRay" ? 1.1f : 2f));
                return g;
            }
            var m = new Material(Shader.Find("Ward13/World Dirt Lit"));
            var (colour, metal, smooth, dirt, strength) = name switch
            {
                "Steel" => (new Color(.50f, .52f, .52f), .5f, .45f, "Dirt_Props", .9f),
                "DarkSteel" => (new Color(.16f, .17f, .17f), .4f, .35f, "Dirt_Props", .5f),
                "Rust" => (new Color(.38f, .22f, .13f), .2f, .2f, "Dirt_Props", .8f),
                "Char" => (new Color(.10f, .09f, .08f), 0f, .1f, "Dirt_Burned", .3f),
                "Concrete" => (new Color(.42f, .41f, .38f), 0f, .1f, "Dirt_Burned", .6f),
                _ => (new Color(.02f, .02f, .02f), 0f, .3f, "Dirt_Props", 0f),
            };
            m.SetColor("_BaseColor", colour); m.SetFloat("_Metallic", metal); m.SetFloat("_Smoothness", smooth);
            SetDirt(m, dirt, new Vector2(2, 2), strength);
            return m;
        });

        static Material DecalMaterial(string texture) => Asset("W13_" + texture, () =>
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.SetTexture("_BaseMap", Tex(texture));
            m.SetFloat("_Surface", 1); m.SetFloat("_BlendModePreserveSpecular", 0);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0); m.SetFloat("_Smoothness", texture.Contains("Puddle") ? .92f : texture.Contains("Blood") ? .6f : .08f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            return m;
        });

        static void SetupTextures()
        {
            foreach (var guid in AssetDatabase.FindAssets("W13_ t:Texture2D", new[] { Art + "/Textures" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                bool decal = path.Contains("Decal") || path.Contains("Paper");
                var wrap = decal ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                if (imp.wrapMode == wrap && imp.alphaIsTransparency == decal && imp.anisoLevel == 6) continue;
                imp.wrapMode = wrap; imp.alphaIsTransparency = decal; imp.anisoLevel = 6; imp.maxTextureSize = 2048;
                imp.SaveAndReimport();
            }
        }

        // ------------------------------------------------------------------ scene setup
        static void MarkStatic()
        {
            const StaticEditorFlags flags = StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                if (!r.GetComponentInParent<IInteractable>(true).AsObject() && !r.GetComponent<TMP_Text>() && !r.transform.parent.name.Contains("ExitDoor"))
                    GameObjectUtility.SetStaticEditorFlags(r.gameObject, flags);
        }

        static Object AsObject(this IInteractable i) => i as Object;

        static void SetupAtmosphere()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.095f, .112f, .102f);
            RenderSettings.reflectionIntensity = .15f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .038f;
            RenderSettings.fogColor = new Color(.012f, .017f, .015f);

            var go = new GameObject("Atmosphere");
            go.transform.SetParent(root, false);
            string path = Art + "/W13_Ward_PostProcess.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (!profile)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
                T Add<T>() where T : VolumeComponent { var c = profile.Add<T>(true); AssetDatabase.AddObjectToAsset(c, profile); return c; }
                var grade = Add<ColorAdjustments>(); grade.saturation.Override(-22f); grade.contrast.Override(14f); grade.colorFilter.Override(new Color(.93f, 1f, .94f)); grade.postExposure.Override(0f);
                var vignette = Add<Vignette>(); vignette.intensity.Override(.38f); vignette.smoothness.Override(.55f);
                var grain = Add<FilmGrain>(); grain.intensity.Override(.35f);
                var bloom = Add<Bloom>(); bloom.intensity.Override(.55f); bloom.threshold.Override(1f);
                var tone = Add<Tonemapping>(); tone.mode.Override(TonemappingMode.Neutral);
            }
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true; volume.priority = 10; volume.sharedProfile = profile;
            go.AddComponent<GameplayBrightness>();       // the Brightness slider from the settings menu works here too

            var sound = go.AddComponent<AudioSource>();
            sound.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Art + "/Audio/W13_Ward_Ambience.wav");
            sound.loop = true; sound.volume = .45f; sound.playOnAwake = true;
        }

        /// <summary>Copies the player, camera and "Press E" prompt from the hospital scene. The hospital scene is only read, never saved.</summary>
        static void SetupPlayer()
        {
            var target = root.gameObject.scene;
            if (!target.GetRootGameObjects().Any(o => o.name == "Player"))
            {
                var hospital = EditorSceneManager.OpenScene(HospitalPath, OpenSceneMode.Additive);
                var copy = Object.Instantiate(hospital.GetRootGameObjects().First(o => o.name == "Player"));
                copy.name = "Player";
                EditorSceneManager.MoveGameObjectToScene(copy, target);
                EditorSceneManager.SetActiveScene(target);
                EditorSceneManager.CloseScene(hospital, true);
                foreach (var o in target.GetRootGameObjects().Where(o => o.name == "Main Camera")) Object.DestroyImmediate(o);
            }
            var player = target.GetRootGameObjects().First(o => o.name == "Player").transform;
            var spawn = player.Find("PlayerSpawnPoint");
            spawn.SetPositionAndRotation(new Vector3(0, spawn.position.y, 1.6f), Quaternion.identity);
            var cam = player.GetComponentInChildren<Camera>(true);
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.farClipPlane = 90;
            cam.transform.SetPositionAndRotation(new Vector3(0, 1.8f, .6f), Quaternion.identity);
        }
    }
}
#endif
