#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Read-only project audit: which assets are used by the scenes in Build Settings (directly or through
    /// prefabs, materials, controllers...) and which are not. Writes CharacterWork/audit.txt. Changes nothing.
    /// </summary>
    public static class Ward13ProjectAudit
    {
        [MenuItem("Ward 13/Tools/Project Audit (read-only)")]
        static void Run()
        {
            var sb = new StringBuilder();
            var buildScenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToList();
            sb.AppendLine("== Scenes in Build Settings");
            foreach (var s in EditorBuildSettings.scenes) sb.AppendLine((s.enabled ? "  [x] " : "  [ ] ") + s.path);

            var used = new HashSet<string>(AssetDatabase.GetDependencies(buildScenes.ToArray(), true));
            var all = AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/") && !AssetDatabase.IsValidFolder(p)).ToList();

            // Folder summary (3 levels deep).
            sb.AppendLine("\n== Folders: files used by the build / total files / size MB");
            foreach (var g in all.GroupBy(p => Folder(p, 3)).OrderBy(g => g.Key))
            {
                int u = g.Count(p => used.Contains(p) || IsEditorOrTooling(p));
                long bytes = g.Sum(p => new FileInfo(p).Exists ? new FileInfo(p).Length : 0);
                sb.AppendLine($"  {g.Key,-70} {u,4} / {g.Count(),4}   {bytes / 1048576f,7:0.0} MB");
            }

            sb.AppendLine("\n== Not used by any build scene (runtime assets only; editor scripts listed separately)");
            foreach (var p in all.Where(p => !used.Contains(p) && !IsEditorOrTooling(p)).OrderBy(p => p))
                sb.AppendLine("  " + p);

            sb.AppendLine("\n== Editor-only scripts (never in a build)");
            foreach (var p in all.Where(p => p.EndsWith(".cs") && p.Contains("/Editor/")).OrderBy(p => p))
                sb.AppendLine("  " + p);

            string outPath = Path.GetFullPath("../CharacterWork/audit.txt");
            File.WriteAllText(outPath, sb.ToString());
            Debug.Log("[Ward 13] Project audit -> " + outPath);
        }

        static string Folder(string p, int depth)
        {
            var parts = p.Split('/');
            return string.Join("/", parts.Take(Mathf.Min(depth, parts.Length - 1)));
        }

        static bool IsEditorOrTooling(string p) => p.Contains("/Editor/") || p.StartsWith("Assets/TextMesh Pro/") || p.StartsWith("Assets/Settings/");
    }
}
#endif
