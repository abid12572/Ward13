#if UNITY_EDITOR
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Makes Ward 13 look abandoned: rusty hand-worn name boards over the doors and broken, burnt windows.
    /// Only the object "Ward13_Details" is replaced when it runs again; the old boards and glass are switched off, not deleted.
    /// </summary>
    public static class Ward13DetailBuilder
    {
        const string Data = "Assets/_Ward13/Environment/Ward13_Level2/Details";
        static Transform root;

        [MenuItem("Ward 13/10. Name boards and broken windows (Level 2)")]
        public static void Build()
        {
            if (Application.isPlaying) return;
            var level = GameObject.Find(Ward13LevelBuilder.ProtectedName);
            if (!level) { Debug.LogWarning("[Ward 13] Open the Ward13 scene first."); return; }
            var old = GameObject.Find("Ward13_Details");
            if (old) Object.DestroyImmediate(old);
            root = new GameObject("Ward13_Details").transform;
            var rng = new System.Random(27);
            int boards = Boards(level.transform.Find("Signs"), rng), windows = Windows(level.transform, rng);
            Debug.Log($"[Ward 13] {boards} boards, {windows} windows");
            EditorSceneManager.MarkSceneDirty(level.scene);
            EditorSceneManager.SaveScene(level.scene);
            AssetDatabase.SaveAssets();
        }

        static float R(System.Random rng, float a, float b) => a + (float)rng.NextDouble() * (b - a);

        // ------------------------------------------------------------------ boards
        static int Boards(Transform signs, System.Random rng)
        {
            int n = 0;
            foreach (Transform t in signs)
                if (t.GetComponent<TMP_Text>() is TMP_Text label && label) { Board(label.text, t.position, t.eulerAngles.y, rng); n++; }
            foreach (Transform t in signs) t.gameObject.SetActive(false);
            Board("PATIENT ROOM 01", new Vector3(-1.99f, 2.78f, 15f), -90f, rng);         // the hand-built room had no board
            return n + 1;
        }

        static void Board(string text, Vector3 at, float angle, System.Random rng)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = "Board_" + text;
            go.transform.SetParent(root, false);
            bool loose = rng.NextDouble() < .22;                                          // some hang on one screw
            float tilt = loose ? (rng.NextDouble() < .5 ? -1 : 1) * R(rng, 7f, 11f) : R(rng, -2.2f, 2.2f);
            go.transform.SetPositionAndRotation(at + Vector3.down * (loose ? .07f : 0f), Quaternion.Euler(0, angle, tilt));
            go.transform.localScale = new Vector3(1.55f, .30f, .02f);
            string file = "W13_Sign_" + text.Replace(".", "").Replace(" ", "_");
            var plate = Lit("W13_SignBack", null, .25f);
            go.GetComponent<Renderer>().sharedMaterial = plate;
            var face = Quad(go.transform, "Face", Lit(file, file, .22f));
            face.localPosition = new Vector3(0, 0, -.55f); face.localRotation = Quaternion.identity; face.localScale = Vector3.one;
        }

        // ------------------------------------------------------------------ windows
        static int Windows(Transform level, System.Random rng)
        {
            int n = 0;
            var nothing = Clear("W13_NoGlass", 0f); nothing.SetColor("_BaseColor", Color.clear); nothing.SetFloat("_SpecularHighlights", 0); nothing.SetFloat("_EnvironmentReflections", 0);
            nothing.EnableKeyword("_SPECULARHIGHLIGHTS_OFF"); nothing.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            foreach (var window in level.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("PF_Window") && PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject)).ToArray())
            {
                Bounds? glass = null;
                foreach (var r in window.GetComponentsInChildren<MeshRenderer>(true))
                {
                    // frame and glass are one model with two materials: the wall keeps the look of its zone, the glass part becomes invisible
                    r.enabled = true;
                    var mesh = r.GetComponent<MeshFilter>().sharedMesh;
                    var materials = r.sharedMaterials;
                    for (int i = 0; i < materials.Length; i++)
                    {
                        if (!materials[i] || !materials[i].name.Contains("Glass")) { materials[i] = Restyle(materials[i], Ward13LevelBuilder.StyleAt(window.position.z)); continue; }
                        materials[i] = nothing;
                        var part = mesh.GetSubMesh(i).bounds;
                        var a = r.transform.TransformPoint(part.min); var pane0 = new Bounds(a, Vector3.zero); pane0.Encapsulate(r.transform.TransformPoint(part.max));
                        if (glass == null) glass = pane0; else { var b = glass.Value; b.Encapsulate(pane0); glass = b; }
                    }
                    r.sharedMaterials = materials;
                }
                if (glass == null) continue;
                var box = glass.Value; bool alongZ = box.size.z > box.size.x;
                float width = alongZ ? box.size.z : box.size.x, turn = alongZ ? 90f : 0f;

                var pane = Quad(root, "BrokenGlass", Clear("W13_BrokenGlass_" + (n % 3 + 1), .55f));
                pane.SetPositionAndRotation(box.center, Quaternion.Euler(0, turn, 0));
                pane.localScale = new Vector3(width * (rng.NextDouble() < .5 ? -1 : 1), box.size.y, 1);

                var normal = alongZ ? Vector3.right : Vector3.forward;
                foreach (int s in new[] { -1, 1 })
                {
                    // smoke marks on the wall above the frame, glass on the floor below it
                    var soot = Quad(root, "Soot", Asset("Decal_Soot"));
                    soot.SetPositionAndRotation(box.center + normal * (s * .135f) + Vector3.up * (box.size.y * .5f - .1f), Quaternion.LookRotation(-normal * s));
                    soot.localScale = new Vector3(width * 1.7f, 1.5f, 1);
                    var shards = Quad(root, "GlassShards", Clear("W13_GlassShards", .6f));
                    var p = box.center + normal * (s * R(rng, .5f, .7f)); p.y = .016f + n * .0006f;
                    shards.SetPositionAndRotation(p, Quaternion.Euler(90, turn + R(rng, -12f, 12f), 0));
                    shards.localScale = new Vector3(width * 1.05f, .85f, 1);
                }
                n++;
            }
            return n;
        }

        /// <summary>The same material in the look of a zone (Abandoned, Burned, Concrete).</summary>
        static Material Restyle(Material m, string style)
        {
            if (!m || !m.name.StartsWith("W13_")) return Ward13LevelBuilder.Dirty(m, style);
            if (m.name.StartsWith($"W13_{style}_")) return m;
            string plain = m.name.Substring(m.name.IndexOf('_', 4) + 1);
            var original = AssetDatabase.FindAssets(plain + " t:Material", new[] { "Assets/_Ward13/Environment" })
                .Select(AssetDatabase.GUIDToAssetPath).Where(p => !p.Contains("/Generated/")).Select(AssetDatabase.LoadAssetAtPath<Material>)
                .FirstOrDefault(o => o && o.name == plain);
            return original ? Ward13LevelBuilder.Dirty(original, style) : m;
        }

        // ------------------------------------------------------------------ helpers
        static Transform Quad(Transform parent, string name, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = name; go.transform.SetParent(parent, false);
            var r = go.GetComponent<Renderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
        }

        static Material Asset(string name) => AssetDatabase.LoadAssetAtPath<Material>($"Assets/_Ward13/Environment/Ward13_Level2/Materials/Generated/W13_{name}.mat");

        static Material Make(string name)
        {
            string path = $"{Data}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Lit(string name, string texture, float smooth)
        {
            var m = Make(name);
            if (texture != null)
            {
                var t = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Data}/{texture}.png");
                if (!t) Debug.LogError("[Ward 13] Board picture missing: " + texture);
                m.SetTexture("_BaseMap", t);
                m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                m.SetTexture("_EmissionMap", t); m.SetColor("_EmissionColor", Color.white * .05f);      // just readable in the dark
            }
            else m.SetColor("_BaseColor", new Color(.10f, .07f, .055f));
            m.SetFloat("_Smoothness", smooth);
            return m;
        }

        static Material Clear(string name, float smooth)
        {
            var m = Make(name);
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{Data}/{name}.png"));
            m.SetFloat("_Surface", 1); m.SetFloat("_Cull", 0); m.SetFloat("_ZWrite", 0); m.SetFloat("_BlendModePreserveSpecular", 0);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", 1); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_Smoothness", smooth); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = (int)RenderQueue.Transparent; m.doubleSidedGI = true;
            return m;
        }
    }
}
#endif
