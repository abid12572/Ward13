#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Read-only project audit. Starts from what the game really runs (MainMenu -> CharacterSelection -> Hospital_V2,
    /// plus Resources and the asset paths the Ward 13 build tools load) and follows every reference: scenes, prefabs,
    /// materials, controllers, and scripts named in used code. Lists everything else as "not used".
    /// Writes CharacterWork/audit.txt. Changes nothing.
    /// </summary>
    public static class Ward13ProjectAudit
    {
        static readonly string[] GameScenes =
        {
            "Assets/_Ward13/Scenes/MainMenu.unity",
            "Assets/_Ward13/Scenes/CharacterSelection.unity",
            "Assets/_Ward13/Scenes/Hospital_V2.unity",
        };
        const string ToolsDir = "Assets/_Ward13/Scripts/Editor/";
        static readonly string[] LocalOnlyTools = { "Ward13Cleanup.cs", "Ward13GitInfo.cs", "Ward13GitRun.cs", "Ward13CommandRunner.cs" };

        [MenuItem("Ward 13/Tools/Project Audit (read-only)")]
        static void Run()
        {
            var all = AssetDatabase.GetAllAssetPaths()
                .Where(p => p.StartsWith("Assets/") && !AssetDatabase.IsValidFolder(p)).ToList();
            var scripts = all.Where(p => p.EndsWith(".cs")).ToList();

            // 1. Roots: the game scenes, Resources, and assets the build tools load by path.
            var roots = new HashSet<string>(GameScenes);
            roots.UnionWith(all.Where(p => p.Contains("/Resources/")));
            var toolScripts = scripts.Where(p => p.StartsWith(ToolsDir) && !LocalOnlyTools.Any(t => p.EndsWith("/" + t))).ToList();
            var pathRx = new Regex("\"(Assets/[^\"]+)\"");
            foreach (var t in toolScripts)
                foreach (Match m in pathRx.Matches(File.ReadAllText(t)))
                {
                    string p = m.Groups[1].Value.TrimEnd('/');
                    roots.UnionWith(all.Where(a => a == p || a.StartsWith(p)));   // full paths and path prefixes
                }
            roots.UnionWith(toolScripts);

            // 2. Follow asset references.
            var used = new HashSet<string>(AssetDatabase.GetDependencies(roots.ToArray(), true));
            used.UnionWith(roots);

            // 3. Scripts: used if a used script mentions one of its type names (repeat until nothing changes).
            var typesOf = scripts.ToDictionary(s => s, s => Regex.Matches(File.ReadAllText(s),
                @"\b(?:class|struct|interface|enum)\s+(\w+)").Cast<Match>().Select(m => m.Groups[1].Value).ToList());
            bool grew = true;
            while (grew)
            {
                grew = false;
                string usedText = string.Join("\n", used.Where(p => p.EndsWith(".cs")).Select(File.ReadAllText));
                foreach (var s in scripts)
                {
                    if (used.Contains(s)) continue;
                    if (typesOf[s].Any(n => Regex.IsMatch(usedText, @"\b" + n + @"\b"))) { used.Add(s); grew = true; }
                }
            }
            bool Keep(string p) => used.Contains(p) || p.StartsWith("Assets/TextMesh Pro/") || p.StartsWith("Assets/Settings/")
                                   || LocalOnlyTools.Any(t => p.EndsWith("/" + t));

            var unused = all.Where(p => !Keep(p)).OrderBy(p => p).ToList();
            long Size(string p) { var f = new FileInfo(p); return f.Exists ? f.Length : 0; }

            var sb = new StringBuilder();
            sb.AppendLine("== Game scenes (roots)");
            foreach (var s in GameScenes) sb.AppendLine("  " + s);
            sb.AppendLine("\n== Build Settings now");
            foreach (var s in EditorBuildSettings.scenes) sb.AppendLine((s.enabled ? "  [x] " : "  [ ] ") + s.path);
            sb.AppendLine($"\n== Totals: {all.Count} files, {unused.Count} not used ({unused.Sum(Size) / 1048576f:0.0} MB)");
            sb.AppendLine("\n== Not used, by folder (files / MB)");
            foreach (var g in unused.GroupBy(p => Folder(p, 4)).OrderBy(g => g.Key))
                sb.AppendLine($"  {g.Key,-78} {g.Count(),4}  {g.Sum(Size) / 1048576f,7:0.0}");
            sb.AppendLine("\n== Not used, full list");
            foreach (var p in unused) sb.AppendLine("  " + p);

            string outPath = Path.GetFullPath("../CharacterWork/audit.txt");
            File.WriteAllText(outPath, sb.ToString());
            Debug.Log("[Ward 13] Project audit -> " + outPath);
        }

        static string Folder(string p, int depth)
        {
            var parts = p.Split('/');
            return string.Join("/", parts.Take(Mathf.Min(depth, parts.Length - 1)));
        }
    }
}
#endif
