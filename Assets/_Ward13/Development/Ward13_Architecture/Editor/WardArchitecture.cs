using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UObject = UnityEngine.Object;

namespace Ward13.EditorTools
{
    public static class WardArchitecture
    {
        private const string Folder = "Assets/_Ward13/Development/Ward13_Architecture";
        public const string ScenePath = Folder + "/Ward13_Architecture_Development.unity";
        private const string Generated = "Ward13 Architecture [Generated]";
        private const string Production = "Assets/_Ward13/Scenes/VerticalSlice/Ward13.unity";
        private static readonly string Specification = Path.GetFullPath("../Ward13_Production_Specification");
        private static readonly string[] SourceNames = {
            "Approval_and_Revision_Log.md", "Asset_Readiness_Register.csv", "Connectivity_and_Clearance_Report.md",
            "Construction_Acceptance_Checklist.md", "Free_Asset_Gap_Register.csv", "Master_Production_Specification.md",
            "Narrative_and_Horror_Reservations.csv", "Opening_Manifest.csv", "Room_Boundaries.csv", "Structural_Manifest.csv"
        };
        private static readonly string[] SourceHashes = {
            "601f7ccaa3d4a452f2f2b76a62e2a23ff8301d5a1ccdcd089b01a71534e42b7d",
            "b3a74cbf25fdeb837223f3d0933ecf9210fb351672fa019f1f3ef6364405ab90",
            "cea9daeea572f76f9018ff461bf999c463431f737c8ae7192e94520d1eed508f",
            "ab211aff8506664775dd644656d949b870d55f7149525009219586ef02eedd28",
            "9400810ac4efddf9f312b5eee8441cea7a3d01c534e9b3766c0bec754ad86d12",
            "b0430cedaddf2111eeea16c29d062105caa9b3723638de1811352aab75af958d",
            "26e6660a057c5b50477f0e72457d214b3a90e4bce174e2b85d669c097465c33b",
            "6dffdb74e6efc95e00be3a19ab115e3831362e39d5d5a9c1893c4373149a98e5",
            "77dc08c23d74516690d009b2e05024ed55f53f4fd89bc0c1fffdf77017dd29fe",
            "823c3ec26fc64e5fa440ad625a86042fa1a48621b163a0dfc72742f66a7e98d1"
        };

        private sealed class Row : Dictionary<string, string>
        {
            public float Number(string key) => float.Parse(this[key], CultureInfo.InvariantCulture);
            public Bounds Bounds
            {
                get
                {
                    var b = new Bounds();
                    b.SetMinMax(new Vector3(Number("xmin"), Number("ymin"), Number("zmin")),
                        new Vector3(Number("xmax"), Number("ymax"), Number("zmax")));
                    return b;
                }
            }
        }

        private static string[] CsvFields(string line)
        {
            var values = new List<string>();
            var text = new StringBuilder();
            bool quoted = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"' && quoted && i + 1 < line.Length && line[i + 1] == '"')
                {
                    text.Append('"');
                    i++;
                }
                else if (c == '"') quoted = !quoted;
                else if (c == ',' && !quoted)
                {
                    values.Add(text.ToString());
                    text.Clear();
                }
                else text.Append(c);
            }
            if (quoted) throw new InvalidDataException(line);
            values.Add(text.ToString());
            return values.ToArray();
        }

        private static Row[] Read(string name)
        {
            var lines = File.ReadAllLines(Path.Combine(Specification, "Ward13_" + name + ".csv"));
            var headers = CsvFields(lines[0]);
            return lines.Skip(1).Select(line =>
            {
                var values = CsvFields(line);
                Require(values.Length == headers.Length, "CSV field count: " + name);
                var row = new Row();
                for (int i = 0; i < headers.Length; i++) row.Add(headers[i], values[i]);
                return row;
            }).ToArray();
        }

        private static void VerifyInputs()
        {
            for (int i = 0; i < SourceNames.Length; i++)
            {
                var bytes = File.ReadAllBytes(Path.Combine(Specification, "Ward13_" + SourceNames[i]));
                using var sha = SHA256.Create();
                var hash = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
                Require(string.Equals(hash, SourceHashes[i], StringComparison.OrdinalIgnoreCase), SourceNames[i]);
            }
        }

        [MenuItem("Ward13/Architecture/Build verified specification")]
        private static void BuildFromMenu() => Debug.Log(Build());

        public static string Build()
        {
            VerifyInputs();
            var rooms = Read("Room_Boundaries");
            var structure = Read("Structural_Manifest");
            var openings = Read("Opening_Manifest");
            var narrative = Read("Narrative_and_Horror_Reservations");
            Require(rooms.Length == 30 && structure.Length == 423 && openings.Length == 54 && narrative.Length == 28,
                "Unexpected input record counts.");
            var previous = SceneManager.GetActiveScene();
            Require(!EditorApplication.isPlayingOrWillChangePlaymode && !previous.isDirty, "Editor must be clean in Edit Mode.");
            var scene = previous.path == ScenePath ? previous :
                (File.Exists(ScenePath) ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive) :
                    EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive));
            SceneManager.SetActiveScene(scene);
            var old = scene.GetRootGameObjects().SingleOrDefault(o => o.name == Generated);
            var root = new GameObject(Generated + " (building)");
            try
            {
                var groups = new[] { "Architecture", "Interfaces", "Deterioration", "Reservations", "Validation Utilities", "Development Lighting" }
                    .ToDictionary(n => n, n => Child(root.transform, n));
                var roomNames = rooms.ToDictionary(r => r["room_id"], r => r["name"]);
                foreach (var group in groups.Values.Take(4))
                    foreach (var zone in structure.Select(r => r["zone"]).Distinct())
                        Child(group, zone);
                var materials = Palette();
                var structuralObjects = new Dictionary<string, Transform>();
                foreach (var r in structure)
                    structuralObjects.Add(r["feature_id"], Structure(r, groups, materials, roomNames));
                var interfaceNodes = groups["Interfaces"];
                foreach (var r in openings)
                {
                    var node = Child(interfaceNodes.Find(ZoneFor(r)), r["opening_id"]);
                    node.position = r.Bounds.center;
                    Opening(node, r, materials);
                }

                CopyArrival(previous, scene, interfaceNodes.Find("W01"));
                SlidingLeaves(interfaceNodes.Find("W08"), structuralObjects, materials);
                foreach (var r in rooms)
                {
                    var node = Child(groups["Reservations"].Find(r["zone"]), "Room marker | " + r["room_id"] + " " + r["name"]);
                    node.position = new Vector3(r.Number("center_x"), 0, r.Number("center_z"));
                }
                foreach (var r in narrative)
                {
                    var node = Child(groups["Reservations"].Find(r["zone"]),
                        r["reservation_id"] + " " + r["room"] + " " + r["purpose"]);
                    node.position = new Vector3(r.Number("x"), r.Number("y"), r.Number("z"));
                }
                foreach (var r in openings.Where(o => o["kind"] == "connector cut" && o["gate"] != "Open circulation"
                    && o["opening_id"].EndsWith("-A", StringComparison.Ordinal)))
                {
                    var node = Child(groups["Reservations"], "Gate " + r["opening_id"] + " " + r["gate"]);
                    node.position = r.Bounds.center;
                }
                Dress(groups, materials);
                Lighting(groups["Development Lighting"]);
                root.name = Generated;
                if (old) UObject.DestroyImmediate(old);
                Require(EditorSceneManager.SaveScene(scene, ScenePath), "Development scene save failed.");
                AssetDatabase.SaveAssets();
            }
            catch
            {
                UObject.DestroyImmediate(root);
                if (previous != scene)
                {
                    EditorSceneManager.CloseScene(scene, true);
                    SceneManager.SetActiveScene(previous);
                }
                throw;
            }
            if (previous != scene) EditorSceneManager.CloseScene(previous, true);
            return Validate();
        }

        private static string ZoneFor(Row opening)
        {
            var parent = opening["parent"];
            return parent.Substring(0, 3);
        }

        private static Transform Child(Transform parent, string name)
        {
            var existing = parent.Find(name);
            if (existing) return existing;
            var item = new GameObject(name).transform;
            item.SetParent(parent, false);
            return item;
        }

        private static void Require(bool success, string message)
        {
            if (!success) throw new InvalidOperationException(message);
        }

        private static Bounds At(float x, float y, float z, float w, float h, float d) =>
            new Bounds(new Vector3(x, y, z), new Vector3(w, h, d));

        private static GameObject Primitive(Transform parent, string name, Bounds b, Material material, bool solid,
            PrimitiveType type = PrimitiveType.Cube, bool staticGeometry = true)
        {
            var o = GameObject.CreatePrimitive(type);
            o.name = name;
            o.transform.SetParent(parent, true);
            o.transform.position = b.center;
            o.transform.localScale = b.size;
            o.GetComponent<Renderer>().sharedMaterial = material;
            var collider = o.GetComponent<Collider>();
            if (!solid) UObject.DestroyImmediate(collider);
            if (staticGeometry)
                GameObjectUtility.SetStaticEditorFlags(o, StaticEditorFlags.BatchingStatic |
                    (solid ? StaticEditorFlags.OccluderStatic : 0) | StaticEditorFlags.OccludeeStatic);
            return o;
        }

        private static Dictionary<string, Material> Palette()
        {
            var colors = new Dictionary<string, string>
            {
                { "Plaster", "#869083" }, { "Tile", "#5B6561" }, { "Ceiling", "#898D7D" },
                { "Metal", "#444F50" }, { "Char", "#332C2B" }, { "Ash", "#776155" },
                { "Industrial", "#535E60" }, { "Paint", "#776B43" }, { "Glass", "#73999C" },
                { "Clinical", "#66897F" }, { "Red", "#913C33" }, { "White", "#D4CDB2" }
            };
            return colors.ToDictionary(kv => kv.Key, kv =>
            {
                string path = Folder + "/Materials/" + kv.Key + ".mat";
                var asset = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (asset) return asset;
                Require(ColorUtility.TryParseHtmlString(kv.Value, out var color), kv.Key);
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                Require(shader && shader.isSupported, "URP Lit unavailable.");
                asset = new Material(shader) { name = kv.Key };
                asset.SetColor("_BaseColor", color);
                asset.SetFloat("_Smoothness", kv.Key == "Glass" ? .75f : .21f);
                if (kv.Key == "Glass")
                {
                    asset.SetFloat("_Surface", 1);
                    asset.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    asset.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    asset.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
                    asset.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    asset.SetFloat("_ZWrite", 0);
                    asset.SetOverrideTag("RenderType", "Transparent");
                    asset.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    asset.renderQueue = 3000;
                    color.a = .28f;
                    asset.SetColor("_BaseColor", color);
                }
                AssetDatabase.CreateAsset(asset, path);
                return asset;
            });
        }
        private static Transform Structure(Row r, Dictionary<string, Transform> groups, Dictionary<string, Material> m,
            Dictionary<string, string> rooms)
        {
            string id = r["feature_id"], kind = r["type"], zone = r["zone"];
            string room = r["room"];
            bool damage = kind == "broken partition" || kind == "protected partial collapse" || kind == "rubble pocket";
            bool reservation = r["collision"].StartsWith("No collider on parent", StringComparison.Ordinal) ||
                kind.Contains("reserve") || kind.Contains("reservation") || kind.Contains("envelope") ||
                kind.Contains("turn") || kind.Contains("aisle") || kind.Contains("access") ||
                kind.Contains("void") || kind.Contains("shoulder") || kind.Contains("sweep") || kind.Contains("pocket") &&
                (kind == "ceiling pocket" || kind == "left pocket" || kind == "right pocket") ||
                kind == "ceiling cavity" || kind == "escape trigger" || kind == "landing" ||
                kind == "locker alcove" || kind == "archive bays" || kind == "confidential storage" ||
                kind == "office millwork" || kind == "maintenance bench" || kind == "lobby ceiling tray" ||
                kind == "isolation service recess" || kind == "ceiling service tray";
            bool fit = zone == "W01" && (id.StartsWith("W01-SEAM", StringComparison.Ordinal) || kind.StartsWith("retained", StringComparison.Ordinal)) ||
                zone == "W08" && (id.Contains("PKT") || id.Contains("SHIELD") || id.Contains("P142") || kind == "overhead rail/motor");
            bool isCeiling = kind.Contains("ceiling") || id.Contains("-CL") || kind.Contains("cavity");
            string family = isCeiling ? "Ceilings" : kind.Contains("slab") ? "Slabs" :
                kind.Contains("wall") || kind.Contains("partition") || kind.Contains("segment") ? "Walls" : "Features";
            string category = reservation ? "Reservations" : damage ? "Deterioration" : fit ? "Interfaces" : "Architecture";
            var section = Child(groups[category].Find(zone), family);
            if (rooms.TryGetValue(room, out var roomName)) section = Child(section, room + " " + roomName);
            var node = Child(section, id + " " + kind);
            node.position = r.Bounds.center;
            if (reservation)
            {
                if (kind == "sealed south shoulder" || kind == "sealed rear void")
                    Primitive(node, "Sealed shoulder infill", r.Bounds, m["Plaster"], true);
                return node;
            }
            string material = damage ? "Char" : isCeiling ? "Ceiling" :
                kind.Contains("slab") ? "Tile" : zone == "W05" ? "Ash" : zone == "W07" ? "Industrial" :
                fit && zone == "W08" ? "Metal" : "Plaster";
            if (id.Contains("duct") || kind.Contains("duct") || kind.Contains("beam") || kind.Contains("conduit") ||
                kind.Contains("hanging") || kind.Contains("rail") || kind.Contains("tray")) material = "Metal";
            if (kind.Contains("hanging") || kind.Contains("conduit") || kind.Contains("service tray"))
            {
                var b = r.Bounds;
                for (int i = 0; i < 3; i++)
                    Primitive(node, "Service run " + i, At(b.center.x + (i-1)*b.size.x*.28f,
                        b.center.y + (i-1)*b.size.y*.14f, b.center.z, b.size.x*.17f,
                        b.size.z*.5f, b.size.x*.17f), m["Metal"], false, PrimitiveType.Cylinder)
                        .transform.rotation = Quaternion.Euler(90,0,0);
            }
            else if (damage)
                Damage(node, r.Bounds, m, kind);
            else if (kind == "arrival narrative wall" || kind == "credential reader backing")
                Primitive(node, "Flush mounting backing", r.Bounds, m["Clinical"], false);
            else if (kind == "overhead rail/motor")
            {
                Primitive(node, "Rail beam", At(0,2.79f,142.2f,4.8f,.22f,.18f), m["Metal"], true);
                Primitive(node, "Drive housing", At(0,2.99f,142.08f,.61f,.31f,.32f), m["Metal"], false);
            }
            else
                Primitive(node, "Fitted shell", r.Bounds, m[material],
                    !r["collision"].StartsWith("Decorative", StringComparison.Ordinal) &&
                    !r["collision"].StartsWith("Reserve", StringComparison.Ordinal));
            return node;
        }

        private static void Damage(Transform parent, Bounds b, Dictionary<string, Material> m, string type)
        {
            var block = Child(parent, "Aggregate collision");
            block.position = b.center;
            block.gameObject.AddComponent<BoxCollider>().size = b.size;
            var fragment = FragmentMesh();
            int count = type == "protected partial collapse" ? 12 : type == "broken partition" ? 7 : 8;
            for (int i = 0; i < count; i++)
            {
                float fraction = (i + .5f) / count;
                float height = type == "broken partition" ? Mathf.Lerp(.88f, .30f, fraction) :
                    type == "protected partial collapse" ? Mathf.Lerp(.84f,.27f,fraction) : .42f + .25f * Mathf.Sin(i * 1.73f);
                var piece = Child(parent, "Fractured concrete " + i);
                piece.position = new Vector3(b.center.x + b.extents.x * .12f * Mathf.Sin(i * 2.17f),
                    b.min.y + b.size.y * height*.5f, Mathf.Lerp(b.min.z,b.max.z,Mathf.Clamp(fraction,.13f,.87f)));
                piece.localScale = new Vector3(b.size.x * (.62f + .16f * Mathf.Cos(i*2f)), b.size.y * height, b.size.z*.27f);
                piece.rotation = Quaternion.Euler(i % 3 * 8 - 8, i % 3 * 8 - 8, i % 4 * 7 - 10);
                piece.gameObject.AddComponent<MeshFilter>().sharedMesh = fragment;
                piece.gameObject.AddComponent<MeshRenderer>().sharedMaterial = i % 3 == 0 ? m["Ash"] : m["Char"];
                GameObjectUtility.SetStaticEditorFlags(piece.gameObject, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
            }
        }

        private static Mesh FragmentMesh()
        {
            var path = Folder + "/Meshes/FracturedConcrete.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing) return existing;
            var mesh = new Mesh { name = "Fractured concrete" };
            var corners = new[] {
                new Vector3(-.5f,-.5f,-.46f),new Vector3(.42f,-.5f,-.5f),new Vector3(.5f,-.5f,.37f),new Vector3(-.39f,-.5f,.5f),
                new Vector3(-.41f,.50f,-.32f),new Vector3(.26f,.22f,-.48f),new Vector3(.44f,.38f,.32f),new Vector3(-.25f,.12f,.45f)
            };
            var faces = new[] {0,1,2,0,2,3,0,4,5,0,5,1,1,5,6,1,6,2,2,6,7,2,7,3,3,7,4,3,4,0,4,7,6,4,6,5};
            mesh.vertices = faces.Select(i => corners[i]).ToArray();
            mesh.triangles = Enumerable.Range(0,faces.Length).ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh,path);
            return mesh;
        }

        private static void Opening(Transform node, Row r, Dictionary<string, Material> m)
        {
            string kind = r["kind"];
            if (kind == "connector cut" || kind == "bypass cut" || kind == "cabin aperture") return;
            var b = r.Bounds;
            bool alongX = r["span_axis"] == "X";
            float w = r.Number("clear_width"), h = r.Number("clear_height");
            float d = alongX ? b.size.z : b.size.x;
            var span = alongX ? Vector3.right : Vector3.forward;
            var cross = alongX ? Vector3.forward : Vector3.right;
            Bounds Member(Vector3 p, float width, float height, float depth) =>
                new Bounds(p, alongX ? new Vector3(width,height,depth) : new Vector3(depth,height,width));
            float jamb = r["opening_id"] == "OBS-EXP" ? .05f : .04f;
            float allowance = r["opening_id"] == "W05-R04-D" || r["opening_id"] == "W06-R01-D" ? .10f : jamb;
            if (kind == "powered exit")
            {
                jamb = .10f;
                allowance = .10f;
            }
            string finish = kind == "window" ? "Metal" : kind == "powered exit" ? "Metal" : "Clinical";
            bool exposedTrim = r["rough_bounds"].StartsWith("Prefab-dependent", StringComparison.Ordinal) || kind == "powered exit";
            var face = exposedTrim ? cross * (d*.5f + .017f) : Vector3.zero;
            float depth = exposedTrim ? .034f : d;
            float head = r["opening_id"] == "OBS-PAT" || r["opening_id"] == "OBS-EXP" || r["opening_id"] == "W02-R05-D" ?
                .08f : allowance > jamb ? .10f : .06f;
            foreach (int side in new[] {-1,1})
                Primitive(node, side < 0 ? "Left fitted jamb" : "Right fitted jamb",
                    Member(b.center + face + span * (side * (w+jamb)*.5f),jamb,h,depth),m[finish],!exposedTrim);
            Primitive(node, "Recessed lintel", Member(b.center + face + Vector3.up*(h+head)*.5f,
                w+2*allowance,head,depth),m[finish],!exposedTrim);
            if (!exposedTrim && allowance > jamb)
            {
                foreach (int side in new[] {-1,1})
                    Primitive(node,"Jamb backing " + side,
                        Member(b.center + span * (side * (w + allowance + jamb)*.5f),allowance-jamb,h,d),
                        m[finish],true);
            }
            if (kind == "window")
            {
                if (!exposedTrim)
                    Primitive(node,"Rebated sill",Member(b.center-Vector3.up*(h+.04f)*.5f,w+2*jamb,.04f,d),m["Metal"],true);
                Primitive(node, "Observation glazing", Member(b.center,w,h,.012f),m["Glass"],true);
                if (w > 2) Primitive(node,"Center mullion",Member(b.center,.04f,h,.035f),m["Metal"],false);
            }
            if (kind != "primary door") return;
            int count = w > 2 ? 2 : 1;
            float sideOfRoom = r["parent"].EndsWith("-W",StringComparison.Ordinal) ? -1 : 1;
            for (int j=0;j<count;j++)
            {
                int side = j==0 ? -1 : 1;
                float leafWidth = w/count;
                var pivot = Child(node,"Leaf pivot " + j + " [parked open]");
                pivot.position = b.center + Vector3.right*(sideOfRoom*(d*.5f+.12f)) +
                    span*(side*(w*.5f+.04f)) + Vector3.down*(h*.5f);
                var ob = Primitive(pivot,"Solid door leaf",Member(pivot.position-span*(side*leafWidth*.5f)+Vector3.up*(h-.04f)*.5f,
                    leafWidth-.02f,h-.04f,.055f),m["Clinical"],true,staticGeometry:false);
                pivot.rotation = Quaternion.Euler(0,sideOfRoom * -side * 90,0);
            }
        }

        private static void CopyArrival(Scene previous, Scene destination, Transform parent)
        {
            var names = new[] { "Elevator rear liner", "Elevator left liner", "Elevator right liner",
                "Elevator header", "Elevator frame left", "Elevator frame right" };
            Require(previous.path != Production, "Open an independent scene before constructing.");
            var source = EditorSceneManager.OpenPreviewScene(Production);
            try
            {
                foreach (var name in names)
                {
                    var item = source.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<Transform>(true))
                        .Single(x => x.name == name);
                    var clone = UObject.Instantiate(item.gameObject, parent, true);
                    clone.name = "Retained " + name;
                    Require(clone.scene == destination, "Cabin clone escaped development scene.");
                }
            }
            finally { EditorSceneManager.ClosePreviewScene(source); }
            var spawn = Child(parent,"Ward13 Elevator Spawn [retained pose]");
            spawn.position = new Vector3(0,1.10f,-.65f);
            spawn.rotation = Quaternion.identity;
        }

        private static void SlidingLeaves(Transform parent, Dictionary<string, Transform> records,
            Dictionary<string, Material> m)
        {
            var pair = Child(parent,"W08 Powered Twin Leaves [editor validation only]");
            foreach (string side in new[] {"L","R"})
            {
                var closed = records["W08-F07-"+side+"-CLOSED"].position;
                var open = records["W08-F07-"+side+"-OPEN"].position;
                var leaf = Child(pair,side+" sliding leaf");
                leaf.position = open;
                Primitive(leaf,"Reinforced leaf body",new Bounds(open,new Vector3(1.16f,2.55f,.07f)),
                    m["Metal"],true,staticGeometry:false);
                Require(Mathf.Abs(Vector3.Distance(closed,open)-1.15f)<.001f, "Sliding motion differs from schedule.");
                var panel = Child(pair, side+" reinforcement [attached]");
                panel.SetParent(leaf,false);
                panel.localPosition = Vector3.zero;
                for (int i=0;i<3;i++)
                    Primitive(panel,"Pressed steel rib "+i,
                        At(open.x, .48f+i*.69f,open.z-.031f,1.02f,.054f,.006f),m["Industrial"],false,
                        staticGeometry:false);
            }
        }

        private static void Dress(Dictionary<string, Transform> g, Dictionary<string, Material> m)
        {
            var r = g["Deterioration"];
            foreach (float x in new[] {-8.78f,-7.72f,-6.61f,-5.42f})
            {
                var steel = Primitive(r.Find("W05"),"Fire-exposed roof track",At(x,3.52f,77f,.065f,.14f,3.90f),
                    m["Metal"],false);
                steel.transform.rotation = Quaternion.Euler(0,x%2,0);
            }
            foreach (float z in new[] {76f,78.7f})
                Primitive(r.Find("W05"),"Hanging scorched lath",At(-8.85f,3.49f,z,.61f,.12f,.10f),m["Char"],false)
                    .transform.rotation = Quaternion.Euler(0,24,17);
            for (int i=0;i<8;i++)
            {
                var shard = Child(r.Find("W05"),"Loose ash fragment "+i);
                shard.position = new Vector3(-9.16f+(i%2)*.18f,.065f,85.55f+i*.21f);
                shard.rotation=Quaternion.Euler(0,i*53f,11);
                shard.localScale=new Vector3(.18f,.14f,.20f);
                shard.gameObject.AddComponent<MeshFilter>().sharedMesh=FragmentMesh();
                shard.gameObject.AddComponent<MeshRenderer>().sharedMaterial=m["Ash"];
            }
            Primitive(g["Interfaces"].Find("W08"),"Emergency indication",At(1.82f,2.77f,142.04f,.16f,.20f,.11f),m["Red"],false);
            Primitive(g["Interfaces"].Find("W08"),"Recessed power/key panel face",At(1.996f,1.37f,141.46f,.008f,.52f,.29f),m["Metal"],false);
            Primitive(g["Interfaces"].Find("W08"),"Power status window",At(1.99f,1.48f,141.46f,.004f,.074f,.093f),m["Red"],false);
            Primitive(g["Architecture"].Find("W07"),"Generator base anchor A",At(6.91f,.195f,117.32f,.25f,.03f,.25f),m["Metal"],false);
            Primitive(g["Architecture"].Find("W07"),"Generator base anchor B",At(8.91f,.195f,119.64f,.25f,.03f,.25f),m["Metal"],false);
            for (int i=0;i<4;i++)
                Primitive(g["Architecture"].Find("W07"),"Duct section joint "+i,At(9.15f,3.625f,116.3f+i*1.65f,.63f,.42f,.045f),m["Paint"],false);
        }

        private static void Lighting(Transform parent)
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.54f,.56f,.55f);
            var lamp = Child(parent,"Development skylight").gameObject.AddComponent<Light>();
            lamp.type=LightType.Directional;
            lamp.intensity=.68f;
            lamp.transform.rotation=Quaternion.Euler(56,332,0);
            lamp.shadows=LightShadows.None;
            for(int i=0;i<8;i++)
            {
                var local = Child(parent,"Ward check light W"+(i+1).ToString("00")).gameObject.AddComponent<Light>();
                local.type=LightType.Point;
                local.transform.position=new Vector3(0,2.92f,new[]{2f,20f,40f,60f,81f,101f,121f,138f}[i]);
                local.intensity=4;
                local.range=12;
                local.color=i==4 || i==7 ? new Color(1,.64f,.40f) : new Color(.84f,.95f,.91f);
                local.shadows=LightShadows.None;
            }
        }

        public static string Validate()
        {
            var root = ActiveRoot();
            var transforms = root.GetComponentsInChildren<Transform>(true);
            var structure = Read("Structural_Manifest");
            var openings = Read("Opening_Manifest");
            var rooms = Read("Room_Boundaries");
            var narrative = Read("Narrative_and_Horror_Reservations");
            var errors = new List<string>();
            void Check(bool ok, string message) { if (!ok) errors.Add(message); }
            foreach (var r in structure)
                Check(transforms.Count(t => t.name.StartsWith(r["feature_id"]+" ",StringComparison.Ordinal))==1,r["feature_id"]);
            foreach (var r in openings)
                Check(transforms.Count(t => t.name==r["opening_id"])==1,r["opening_id"]);
            foreach (var r in narrative)
                Check(transforms.Count(t => t.name.StartsWith(r["reservation_id"]+" ",StringComparison.Ordinal))==1,r["reservation_id"]);
            foreach (var r in rooms)
                Check(transforms.Count(t => t.name=="Room marker | "+r["room_id"]+" "+r["name"])==1,r["room_id"]);
            Physics.SyncTransforms();
            string[] names = {"Abid","Areeba","Haider"};
            var controllerSpecs = names.Select(n => AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Ward13/Prefabs/VerticalSlice/"+n+"Placeholder.prefab").GetComponentInChildren<CharacterController>()).ToArray();
            var segments = new List<(string id,Vector3 a,Vector3 b)>();
            Vector3 Point(float x,float z) => new Vector3(x,0,z);
            void Route(string id, params Vector3[] points)
            {
                for (int i=1;i<points.Length;i++) segments.Add((id,points[i-1],points[i]));
            }
            Route("Spine",Point(0,-.65f),Point(0,143.10f));
            Route("B01-S",Point(0,56.5f),Point(7,56.5f),Point(7,78),Point(0,78));
            Route("B01-N",Point(0,56.5f),Point(7,56.5f),Point(7,85),Point(0,85));
            Route("B02",Point(0,78),Point(-7,78),Point(-7,97.5f),Point(0,97.5f));
            foreach(var row in openings.Where(r=>r["kind"]=="primary door"))
            {
                var b=row.Bounds;
                float direction=b.center.x < 0 ? -1 : 1;
                Route(row["opening_id"], Point(0,b.center.z),Point(direction*3.7f,b.center.z));
            }
            var sampleCount=0;
            foreach(var s in segments)
            {
                int n=Mathf.Max(1,Mathf.CeilToInt(Vector3.Distance(s.a,s.b)/.22f));
                for(int i=0;i<=n;i++)
                {
                    var p=Vector3.Lerp(s.a,s.b,(float)i/n);
                    bool level=Physics.Raycast(p+Vector3.up*.12f, Vector3.down,out var hit,.23f) &&
                        Mathf.Abs(hit.point.y)<.006f;
                    Check(level,s.id+" floor at "+p.ToString("F2"));
                    foreach(var c in controllerSpecs)
                    {
                        float r=c.radius;
                        var low=p+Vector3.up*(r+.018f);
                        var high=p+Vector3.up*(c.height-r+.018f);
                        Check(!Physics.CheckCapsule(low,high,r,~0,QueryTriggerInteraction.Ignore),
                            s.id+" "+c.name+" capsule at "+p.ToString("F2"));
                        sampleCount++;
                    }
                }
            }
            foreach (var o in openings.Where(x=>x["kind"]!="window"))
            {
                var bounds=o.Bounds;
                var overlaps=Physics.OverlapBox(bounds.center,bounds.extents-Vector3.one*.012f,Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
                Check(overlaps.Length==0,o["opening_id"]+" finished cut: "+string.Join(",",overlaps.Select(c=>c.transform.parent?.name+"/"+c.name)));
            }
            foreach (var r in structure.Where(r=>r["type"]=="protected route reservation"))
            {
                var b=r.Bounds;
                var blockers=Physics.OverlapBox(b.center,b.extents-Vector3.one*.018f,Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
                Check(blockers.Length==0,r["feature_id"]+" protected volume: "+string.Join(",",blockers.Select(c=>c.name)));
            }
            var left=transforms.Single(t=>t.name=="L sliding leaf");
            var right=transforms.Single(t=>t.name=="R sliding leaf");
            var leftOpen=left.position;var rightOpen=right.position;
            var land=structure.Single(r=>r["feature_id"]=="W08-F06").Bounds;
            var trigger=structure.Single(r=>r["feature_id"]=="W08-F01").Bounds;
            int sweep=0;
            try
            {
                for (int i=0;i<=23;i++)
                {
                    float t=i/23f;
                    left.position=Vector3.Lerp(new Vector3(-.58f,1.29f,142.2f),leftOpen,t);
                    right.position=Vector3.Lerp(new Vector3(.58f,1.29f,142.2f),rightOpen,t);
                    Physics.SyncTransforms();
                    foreach(var pane in new[]{left,right})
                    {
                        var box=pane.GetComponentInChildren<BoxCollider>().bounds;
                        Check(!box.Intersects(land)&&!box.Intersects(trigger),"Exit leaf enters landing.");
                        var ob=Physics.OverlapBox(box.center,box.extents-Vector3.one*.002f,Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
                        Check(ob.All(c=>c.transform.IsChildOf(pane)),"Exit leaf collision at pose "+i+": "+string.Join(",",ob.Where(c=>!c.transform.IsChildOf(pane)).Select(c=>c.name)));
                        sweep++;
                    }
                }
                left.position=new Vector3(-.58f,1.29f,142.2f);
                right.position=new Vector3(.58f,1.29f,142.2f);
                Physics.SyncTransforms();
                Check(Physics.CheckCapsule(new Vector3(0,.41f,142.2f),new Vector3(0,1.61f,142.2f),.4f),
                    "Closed exit does not stop a central capsule.");
            }
            finally { left.position=leftOpen;right.position=rightOpen;Physics.SyncTransforms(); }
            var renderers=root.GetComponentsInChildren<Renderer>();
            foreach(var t in transforms)
                Check(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"Missing script "+t.name);
            foreach(var renderer in renderers)
                Check(renderer.sharedMaterials.All(m=>m && m.shader && m.shader.isSupported && m.shader.name!="Hidden/InternalErrorShader"),
                    "Missing or unsupported material on "+renderer.name);
            var colliders=root.GetComponentsInChildren<Collider>();
            var boxes=colliders.OfType<BoxCollider>().ToArray();
            var duplicates=boxes.GroupBy(c=>c.bounds.center.ToString("F4")+c.bounds.size.ToString("F4")).Where(g=>g.Count()>1).ToArray();
            Check(duplicates.Length==0,"Duplicated collider bounds: "+string.Join(";",duplicates.Select(g=>g.Key)));
            var envelope=colliders[0].bounds;
            foreach(var box in colliders) envelope.Encapsulate(box.bounds);
            Check(Mathf.Abs(envelope.min.x+12)<.01f && Mathf.Abs(envelope.max.x-12)<.01f &&
                Mathf.Abs(envelope.min.z+4)<.01f && Mathf.Abs(envelope.max.z-144)<.01f,"Envelope mismatch "+envelope);
            int triangles=root.GetComponentsInChildren<MeshFilter>().Sum(f=>f.sharedMesh ?
                Enumerable.Range(0,f.sharedMesh.subMeshCount).Sum(j=>(int)f.sharedMesh.GetIndexCount(j)/3) : 0);
            string report=$"8 zones, 30 named rooms, 7 main connectors, 2 bypasses; {structure.Length} structural IDs, {openings.Length} opening IDs, {narrative.Length} narrative IDs. " +
                $"Objects {transforms.Length}; renderers {renderers.Length}; colliders {colliders.Length}; shared materials {renderers.SelectMany(r=>r.sharedMaterials).Distinct().Count()}; mesh triangles {triangles}. " +
                $"Capsule samples {sampleCount}; exit leaf poses {sweep}; {errors.Count} validation errors.";
            return report + (errors.Count==0 ? "" : "\n" + string.Join("\n",errors.Take(65)));
        }

        private static Transform ActiveRoot()
        {
            var active=SceneManager.GetActiveScene();
            Require(active.path==ScenePath && !EditorApplication.isPlayingOrWillChangePlaymode,"Activate the isolated development scene in Edit Mode.");
            return active.GetRootGameObjects().Single(o=>o.name==Generated).transform;
        }

        public static string Capture(string evidencePath)
        {
            var root=ActiveRoot();
            var view=new GameObject("Temporary architecture review camera");
            var camera=view.AddComponent<Camera>();
            camera.enabled=false;
            camera.nearClipPlane=.035f;
            camera.farClipPlane=220;
            camera.fieldOfView=69;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.07f,.09f,.10f);
            var lighting=view.AddComponent<Light>();
            lighting.type=LightType.Point;
            lighting.color=new Color(.96f,.98f,1);
            lighting.range=12;
            lighting.intensity=3.1f;
            var target=new RenderTexture(1440,900,24);
            var image=new Texture2D(1440,900,TextureFormat.RGB24,false);
            var current=RenderTexture.active;
            var ceilings=root.GetComponentsInChildren<Renderer>().Where(r=>r.transform.parent?.parent?.name=="Ceilings" ||
                r.transform.parent?.name?.Contains("-CV")==true).ToArray();
            var leaves=root.GetComponentsInChildren<Transform>().Where(t=>t.name=="L sliding leaf"||t.name=="R sliding leaf").ToArray();
            var open=leaves.Select(t=>t.position).ToArray();
            int count=0;
            void Shot(string name,Vector3 pos,Vector3 look,float ortho=0)
            {
                camera.orthographic=ortho>0;
                camera.orthographicSize=ortho;
                view.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(look-pos,ortho>0?Vector3.forward:Vector3.up));
                UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,
                    new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest {destination=target});
                RenderTexture.active=target;
                image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                image.Apply();
                File.WriteAllBytes(Path.Combine(evidencePath,name+".png"),image.EncodeToPNG());
                count++;
            }
            Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
            try
            {
                foreach(var r in ceilings)r.enabled=false;
                lighting.enabled=false;
                Shot("01_full_plan",V(0,95,70),V(0,0,70),78);
                Shot("02_south_overview",V(0,52,22),V(0,0,22),27);
                Shot("03_middle_overview",V(0,52,72),V(0,0,72),26);
                Shot("04_north_overview",V(0,52,120),V(0,0,120),27);
                foreach(var r in ceilings)r.enabled=true;
                lighting.enabled=true;
                Shot("05_arrival",V(.65f,1.75f,4.5f),V(0,1.35f,-.9f));
                Shot("06_cabin_to_ward",V(-.8f,1.64f,-1.6f),V(0,1.45f,4.7f));
                Shot("07_patient_spine",V(-.9f,1.8f,13),V(.35f,1.45f,28));
                Shot("08_patient_room",V(-9.6f,1.65f,13.1f),V(-2.25f,1.45f,15.5f));
                Shot("09_patient_observation",V(.8f,1.7f,23.6f),V(-2.1f,1.5f,25.6f));
                Shot("10_isolation_window",V(-.9f,1.65f,20.4f),V(2.1f,1.55f,22.6f));
                Shot("11_staff_storage",V(7.9f,1.65f,36.2f),V(2.2f,1.5f,37.65f));
                Shot("12_surgical_section",V(-9.9f,1.6f,61.1f),V(-6.1f,2.4f,65.4f));
                Shot("13_experiment_window_B01",V(6.75f,1.68f,56.5f),V(4.7f,1.55f,62.0f));
                Shot("14_burned_ceiling",V(-4.5f,1.45f,75.5f),V(-7.45f,2.62f,78.65f));
                Shot("15_burned_partition",V(7.65f,1.55f,77.1f),V(8.4f,1.4f,82));
                Shot("16_burned_utility_B02",V(-7.0f,1.55f,83.2f),V(-7.9f,1.05f,89.2f));
                Shot("17_B01_north_connection",V(7.75f,1.65f,71f),V(7.2f,1.35f,79f));
                Shot("18_administration_archive",V(-6.4f,1.65f,95.4f),V(-2.2f,1.45f,97.5f));
                Shot("19_archive",V(8.4f,1.68f,95.5f),V(2.2f,1.5f,99f));
                Shot("20_industrial_generator_bay",V(2.8f,1.75f,118.2f),V(9,2.09f,117.9f));
                Shot("21_industrial_electrical",V(-3.4f,1.75f,117.6f),V(-9.1f,1.8f,116.7f));
                Shot("22_exit_vestibule_open",V(-.5f,1.52f,140.65f),V(.17f,1.6f,143));
                for(int i=0;i<leaves.Length;i++) leaves[i].position=new Vector3(leaves[i].name[0]=='L'?-.58f:.58f,1.29f,142.2f);
                Shot("23_exit_vestibule_closed",V(-.5f,1.52f,140.65f),V(.17f,1.6f,143));
                Shot("24_protected_landing",V(.74f,1.68f,143.45f),V(0,1.6f,142.14f));
            }
            finally
            {
                for(int i=0;i<leaves.Length;i++) leaves[i].position=open[i];
                foreach(var r in ceilings)r.enabled=true;
                RenderTexture.active=current;
                UObject.DestroyImmediate(view);
                UObject.DestroyImmediate(image);
                UObject.DestroyImmediate(target);
            }
            return count+" screenshots";
        }
    }
}
