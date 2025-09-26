// Version: v1
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;

namespace Sproject.Tools.Editor
{
    public static class ProjectAuditMenu
    {
        [MenuItem("Tools/Audit/Export Assets Tree")]
        public static void ExportAssetsTree()
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Assets Tree Export");
            sb.AppendLine($"Generated: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            
            string assetsPath = Application.dataPath;
            TraverseDirectory(assetsPath, sb, 0);
            
            string outputPath = Path.Combine(Application.dataPath, "Docs", "analysis", "ASSETS_TREE.md");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, sb.ToString());
            
            Debug.Log($"Assets tree exported to: {outputPath}");
            AssetDatabase.Refresh();
        }
        
        private static void TraverseDirectory(string path, StringBuilder sb, int depth)
        {
            string indent = new string(' ', depth * 2);
            string dirName = Path.GetFileName(path);
            if (string.IsNullOrEmpty(dirName)) dirName = "Assets";
            
            sb.AppendLine($"{indent}📁 {dirName}/");
            
            try
            {
                var dirs = Directory.GetDirectories(path);
                foreach (var dir in dirs.OrderBy(d => d))
                {
                    TraverseDirectory(dir, sb, depth + 1);
                }
                
                var files = Directory.GetFiles(path);
                foreach (var file in files.Where(f => !f.EndsWith(".meta")).OrderBy(f => f))
                {
                    string fileName = Path.GetFileName(file);
                    sb.AppendLine($"{indent}  📄 {fileName}");
                }
            }
            catch (System.Exception e)
            {
                sb.AppendLine($"{indent}  ⚠️ Error: {e.Message}");
            }
        }
        
        [MenuItem("Tools/Audit/Export Module Boundaries")]
        public static void ExportModuleBoundaries()
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Module Boundaries Report");
            sb.AppendLine($"Generated: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            
            string[] modules = { "Story", "Combat", "Rank", "Compendium", "CharSelect" };
            var violations = new List<string>();
            
            foreach (var module in modules)
            {
                string modulePath = Path.Combine(Application.dataPath, "Features", module);
                if (!Directory.Exists(modulePath)) continue;
                
                var csFiles = Directory.GetFiles(modulePath, "*.cs", SearchOption.AllDirectories);
                foreach (var file in csFiles)
                {
                    string content = File.ReadAllText(file);
                    string relativePath = file.Replace(Application.dataPath, "Assets").Replace('\\', '/');
                    
                    foreach (var otherModule in modules)
                    {
                        if (otherModule == module) continue;
                        
                        if (content.Contains($"Sproject.{otherModule}"))
                        {
                            violations.Add($"{module} -> Sproject.{otherModule} @ {relativePath}");
                        }
                        
                        if (content.Contains($"Features/{otherModule}/"))
                        {
                            violations.Add($"{module} -> Features/{otherModule} @ {relativePath}");
                        }
                    }
                }
            }
            
            if (violations.Count == 0)
            {
                sb.AppendLine("✅ No cross-module violations detected");
            }
            else
            {
                sb.AppendLine($"⚠️ Found {violations.Count} cross-module references:");
                sb.AppendLine();
                foreach (var violation in violations.OrderBy(v => v))
                {
                    sb.AppendLine($"- {violation}");
                }
            }
            
            string outputPath = Path.Combine(Application.dataPath, "Docs", "analysis", "MODULE_BOUNDARIES.md");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, sb.ToString());
            
            Debug.Log($"Module boundaries report exported to: {outputPath}");
            AssetDatabase.Refresh();
        }
    }
}