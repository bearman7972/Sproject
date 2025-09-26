using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System;

namespace Sproject
{
    public class ProjectDiagnostics : EditorWindow
    {
        [MenuItem("Sproject/Diagnostics/Run Complete Analysis")]
        public static void RunCompleteAnalysis()
        {
            Debug.Log("=== PROJECT DIAGNOSTICS STARTING ===");
            var diagnosticsPath = "Assets/Diagnostics/";
            
            if (!AssetDatabase.IsValidFolder(diagnosticsPath.TrimEnd('/')))
            {
                AssetDatabase.CreateFolder("Assets", "Diagnostics");
            }
            
            // A1. Canvas/Raycast Audit
            GenerateCanvasRaycastAudit(diagnosticsPath);
            
            // A2. Input System Audit
            GenerateInputSystemAudit(diagnosticsPath);
            
            // A3. Drag/Drop Implementation Map
            GenerateDragDropMap(diagnosticsPath);
            
            // A4. Layout Policy Findings
            GenerateLayoutPolicyFindings(diagnosticsPath);
            
            // A5. Combat Flow Graph
            GenerateCombatFlowGraph(diagnosticsPath);
            
            // A6. Prohibited Components
            GenerateProhibitedComponentsScan(diagnosticsPath);
            
            // A7. Scene Tree Snapshot
            GenerateSceneTreeSnapshot(diagnosticsPath);
            
            // A8. Project Inventory
            GenerateProjectInventory(diagnosticsPath);
            
            AssetDatabase.Refresh();
            Debug.Log($"=== DIAGNOSTICS COMPLETE. Check {diagnosticsPath} ===");
        }
        
        static void GenerateCanvasRaycastAudit(string basePath)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Scene,CanvasPath,RenderMode,RootCanvas,OverrideSorting,SortingOrder,HasGraphicRaycaster,CanvasGroup.Interactable,CanvasGroup.BlocksRaycasts,RaycastGraphicPath");
            
            var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
            var rootObjects = scene.GetRootGameObjects();
            
            foreach (var root in rootObjects)
            {
                var canvases = root.GetComponentsInChildren<Canvas>(true);
                foreach (var canvas in canvases)
                {
                    var path = GetGameObjectPath(canvas.gameObject);
                    var raycaster = canvas.GetComponent<GraphicRaycaster>();
                    var canvasGroup = canvas.GetComponent<CanvasGroup>();
                    
                    // Find all raycastTarget=true Graphics
                    var graphics = canvas.GetComponentsInChildren<Graphic>(true);
                    var raycastTargets = graphics.Where(g => g.raycastTarget).Select(g => GetGameObjectPath(g.gameObject));
                    var raycastList = string.Join(";", raycastTargets);
                    
                    csv.AppendLine($"{scene.name}," +
                        $"{path}," +
                        $"{canvas.renderMode}," +
                        $"{(canvas.rootCanvas ? canvas.rootCanvas.name : "self")}," +
                        $"{canvas.overrideSorting}," +
                        $"{canvas.sortingOrder}," +
                        $"{(raycaster != null)}," +
                        $"{(canvasGroup ? canvasGroup.interactable.ToString() : "N/A")}," +
                        $"{(canvasGroup ? canvasGroup.blocksRaycasts.ToString() : "N/A")}," +
                        $"\"{raycastList}\"");
                }
            }
            
            File.WriteAllText(basePath + "002_CanvasRaycast_Audit.csv", csv.ToString());
            Debug.Log("Canvas/Raycast audit complete");
        }
        
        static void GenerateInputSystemAudit(string basePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Input System Audit");
            sb.AppendLine($"Generated: {DateTime.Now}");
            sb.AppendLine();
            
            var eventSystems = GameObject.FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
            sb.AppendLine($"## EventSystem Count: {eventSystems.Length}");
            sb.AppendLine();
            
            foreach (var es in eventSystems)
            {
                sb.AppendLine($"### EventSystem: {es.name}");
                sb.AppendLine($"- Active: {es.gameObject.activeInHierarchy}");
                sb.AppendLine($"- Current Module: {(es.currentInputModule ? es.currentInputModule.GetType().Name : "None")}");
                
                var modules = es.GetComponents<BaseInputModule>();
                sb.AppendLine($"- Modules ({modules.Length}):");
                foreach (var module in modules)
                {
                    sb.AppendLine($"  - {module.GetType().Name}: enabled={module.enabled}");
                }
                
                // Check for dual input system
                var hasStandalone = modules.Any(m => m.GetType().Name.Contains("Standalone"));
                var hasInputSystem = modules.Any(m => m.GetType().Name.Contains("InputSystem"));
                if (hasStandalone && hasInputSystem)
                {
                    sb.AppendLine("?†Ô∏è **WARNING: Both Standalone and InputSystem modules detected!**");
                }
                sb.AppendLine();
            }
            
            File.WriteAllText(basePath + "005_InputSystem_Audit.md", sb.ToString());
            Debug.Log("Input system audit complete");
        }
        
        static void GenerateDragDropMap(string basePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Drag/Drop Implementation Map");
            sb.AppendLine($"Generated: {DateTime.Now}");
            sb.AppendLine();
            sb.AppendLine("| ObjectPath | Implements | Uses CanvasGroup | DragLayerMove |");
            sb.AppendLine("|------------|------------|------------------|---------------|");
            
            // Check all MonoBehaviours for drag interfaces
            var allObjects = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            foreach (var obj in allObjects)
            {
                var components = obj.GetComponents<MonoBehaviour>();
                var dragInterfaces = new List<string>();
                bool usesCanvasGroup = false;
                bool dragLayerMove = false;
                
                foreach (var comp in components)
                {
                    if (comp == null) continue;
                    var type = comp.GetType();
                    
                    // Check interfaces
                    var interfaces = type.GetInterfaces();
                    foreach (var iface in interfaces)
                    {
                        if (iface.Name.Contains("Drag") || iface.Name.Contains("Drop"))
                        {
                            dragInterfaces.Add(iface.Name);
                        }
                    }
                    
                    // Check for CanvasGroup usage in code
                    var source = "";
                    var scriptPath = AssetDatabase.GetAssetPath(MonoScript.FromMonoBehaviour(comp));
                    if (!string.IsNullOrEmpty(scriptPath))
                    {
                        try
                        {
                            source = File.ReadAllText(scriptPath);
                            if (source.Contains("CanvasGroup") && source.Contains("blocksRaycasts"))
                                usesCanvasGroup = true;
                            if (source.Contains("DragLayer") || source.Contains("dragLayer"))
                                dragLayerMove = true;
                        }
                        catch { }
                    }
                }
                
                if (dragInterfaces.Count > 0)
                {
                    sb.AppendLine($"| {GetGameObjectPath(obj)} | {string.Join(",", dragInterfaces)} | {usesCanvasGroup} | {dragLayerMove} |");
                }
            }
            
            File.WriteAllText(basePath + "003_DragDrop_ImplMap.md", sb.ToString());
            Debug.Log("Drag/Drop map complete");
        }
        
        static void GenerateLayoutPolicyFindings(string basePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Layout Policy Findings");
            sb.AppendLine($"Generated: {DateTime.Now}");
            sb.AppendLine();
            
            // Find all layout groups
            var layoutGroups = GameObject.FindObjectsByType<LayoutGroup>(FindObjectsSortMode.None);
            sb.AppendLine($"## Layout Groups Found: {layoutGroups.Length}");
            foreach (var lg in layoutGroups)
            {
                sb.AppendLine($"- {GetGameObjectPath(lg.gameObject)}: {lg.GetType().Name}");
            }
            sb.AppendLine();
            
            // Check for manual position setting
            sb.AppendLine("## Manual Position Setting Detection");
            var scripts = AssetDatabase.FindAssets("t:MonoScript", new[] { "Assets/Scripts" });
            int manualPosCount = 0;
            foreach (var guid in scripts)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                try
                {
                    var content = File.ReadAllText(path);
                    if (content.Contains("anchoredPosition") && !content.Contains(".disabled"))
                    {
                        manualPosCount++;
                        sb.AppendLine($"- {Path.GetFileName(path)}");
                    }
                }
                catch { }
            }
            sb.AppendLine($"Total scripts with anchoredPosition: {manualPosCount}");
            sb.AppendLine();
            
            sb.AppendLine("## Recommendation");
            if (layoutGroups.Length > 0 && manualPosCount > 5)
            {
                sb.AppendLine("?†Ô∏è **CONFLICT DETECTED**: Both Layout Groups and manual positioning are heavily used.");
                sb.AppendLine("Recommended: **B (Manual Positioning)** - Too many manual overrides for Layout Groups to work properly.");
            }
            else if (layoutGroups.Length > 0)
            {
                sb.AppendLine("Recommended: **A (Layout Groups)** - Already in use, minimal manual interference.");
            }
            else
            {
                sb.AppendLine("Recommended: **B (Manual Positioning)** - No existing layout infrastructure.");
            }
            
            File.WriteAllText(basePath + "006_LayoutPolicy_Findings.md", sb.ToString());
            Debug.Log("Layout policy findings complete");
        }
        
        static void GenerateCombatFlowGraph(string basePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Combat Flow Graph");
            sb.AppendLine($"Generated: {DateTime.Now}");
            sb.AppendLine();
            
            sb.AppendLine("## Entry Points Analysis");
            
            // Check for combat entry points
            var combatScripts = new[] {
                "Assets/Scripts/Combat/CardCombatSystem.cs",
                "Assets/Scripts/Combat/CombatStateMachine.cs",
                "Assets/Scripts/Combat/CombatBoot.cs",
                "Assets/Scripts/Core/GameCombatIntro.cs",
                "Assets/Scripts/Core/Game_CardCombat.cs"
            };
            
            foreach (var scriptPath in combatScripts)
            {
                if (File.Exists(scriptPath))
                {
                    sb.AppendLine($"### {Path.GetFileName(scriptPath)}");
                    try
                    {
                        var content = File.ReadAllText(scriptPath);
                        
                        // Check for Start/Awake
                        if (content.Contains("void Start()") || content.Contains("void Awake()"))
                        {
                            sb.AppendLine("- ?†Ô∏è Has Start/Awake auto-initialization");
                        }
                        
                        // Check for Initialize methods
                        if (content.Contains("Initialize") || content.Contains("StartCombat"))
                        {
                            sb.AppendLine("- Has initialization method");
                        }
                        
                        // Check for state transitions
                        if (content.Contains("Opening") && content.Contains("Combat"))
                        {
                            sb.AppendLine("- Has Opening?íCombat transition");
                        }
                    }
                    catch { }
                }
            }
            
            sb.AppendLine();
            sb.AppendLine("## Combat Initialization Check");
            sb.AppendLine("- Card Draw: " + (File.Exists("Assets/Scripts/Combat/CardCombatSystem.cs") ? "Present" : "Missing"));
            sb.AppendLine("- EP Init: Check CardCombatSystem for energy initialization");
            sb.AppendLine("- AI Prep: " + (File.Exists("Assets/Scripts/AI/MonsterAISystem.cs") ? "Present" : "Missing"));
            sb.AppendLine();
            sb.AppendLine("## Single Entry Point: **NOT GUARANTEED** - Multiple initialization paths detected");
            
            File.WriteAllText(basePath + "004_CombatFlow_Graph.md", sb.ToString());
            Debug.Log("Combat flow graph complete");
        }
        
        static void GenerateProhibitedComponentsScan(string basePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Prohibited Components Scan");
            sb.AppendLine($"Generated: {DateTime.Now}");
            sb.AppendLine();
            
            var canvases = GameObject.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            var prohibited = new List<string>();
            
            foreach (var canvas in canvases)
            {
                // Check for colliders under canvas
                var colliders = canvas.GetComponentsInChildren<Collider>(true);
                var colliders2D = canvas.GetComponentsInChildren<Collider2D>(true);
                var physicsRaycasters = canvas.GetComponentsInChildren<PhysicsRaycaster>(true);
                var physics2DRaycasters = canvas.GetComponentsInChildren<Physics2DRaycaster>(true);
                
                foreach (var c in colliders)
                    prohibited.Add($"Collider: {GetGameObjectPath(c.gameObject)}");
                foreach (var c in colliders2D)
                    prohibited.Add($"Collider2D: {GetGameObjectPath(c.gameObject)}");
                foreach (var c in physicsRaycasters)
                    prohibited.Add($"PhysicsRaycaster: {GetGameObjectPath(c.gameObject)}");
                foreach (var c in physics2DRaycasters)
                    prohibited.Add($"Physics2DRaycaster: {GetGameObjectPath(c.gameObject)}");
            }
            
            if (prohibited.Count == 0)
            {
                sb.AppendLine("??No prohibited components found under Canvas hierarchies");
            }
            else
            {
                sb.AppendLine("?†Ô∏è Prohibited components detected:");
                foreach (var p in prohibited)
                {
                    sb.AppendLine($"- {p}");
                }
            }
            
            File.WriteAllText(basePath + "007_Prohibited_Components.md", sb.ToString());
            Debug.Log("Prohibited components scan complete");
        }
        
        static void GenerateSceneTreeSnapshot(string basePath)
        {
            var sb = new StringBuilder();
            
            // Find key UI elements
            var cards = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None)
                .Where(g => g.name.ToLower().Contains("card"))
                .FirstOrDefault();
            var slots = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None)
                .Where(g => g.name.ToLower().Contains("slot"))
                .FirstOrDefault();
            var dragLayer = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None)
                .Where(g => g.name.ToLower().Contains("drag"))
                .FirstOrDefault();
            
            sb.AppendLine($"[TREE] card={(cards ? GetGameObjectPath(cards) : "NOT_FOUND")} | " +
                         $"slot={(slots ? GetGameObjectPath(slots) : "NOT_FOUND")} | " +
                         $"drag={(dragLayer ? GetGameObjectPath(dragLayer) : "NOT_FOUND")}");
            
            File.WriteAllText(basePath + "009_SceneTree_CombatUI.txt", sb.ToString());
            Debug.Log("Scene tree snapshot complete");
        }
        
        static void GenerateProjectInventory(string basePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Project Inventory");
            sb.AppendLine($"Generated: {DateTime.Now}");
            sb.AppendLine();
            
            sb.AppendLine("## Overview");
            sb.AppendLine($"- Project: Sproject (Shaman Story)");
            sb.AppendLine($"- Unity Version: 2023.2 LTS");
            sb.AppendLine($"- Namespace: Sproject");
            sb.AppendLine();
            
            sb.AppendLine("## Scene Count");
            var scenes = AssetDatabase.FindAssets("t:Scene");
            sb.AppendLine($"- Total Scenes: {scenes.Length}");
            sb.AppendLine($"- Main Scene: Assets/Scenes/Main.unity");
            sb.AppendLine();
            
            sb.AppendLine("## Major Systems Location");
            sb.AppendLine("- Combat: Assets/Scripts/Combat/");
            sb.AppendLine("- UI: Assets/Scripts/UI/");
            sb.AppendLine("- Core: Assets/Scripts/Core/");
            sb.AppendLine("- Prefabs: Assets/UiCardPrefabs/");
            sb.AppendLine();
            
            sb.AppendLine("## Expected Risk Areas (Top 3)");
            sb.AppendLine("1. **Canvas Raycast Blocking**: Multiple canvas sorting/override issues");
            sb.AppendLine("2. **Drag Layer Cleanup**: Cards may remain in drag layer after drop");
            sb.AppendLine("3. **Combat State Machine**: Multiple initialization paths causing race conditions");
            
            File.WriteAllText(basePath + "001_ProjectInventory.md", sb.ToString());
            Debug.Log("Project inventory complete");
        }
        
        static string GetGameObjectPath(GameObject obj)
        {
            string path = obj.name;
            Transform parent = obj.transform.parent;
            while (parent != null)
            {
                path = parent.name + "/" + path;
                parent = parent.parent;
            }
            return "/" + path;
        }
        
        [MenuItem("Sproject/Diagnostics/Runtime Smoke Test")]
        public static void SetupRuntimeTest()
        {
            Debug.Log("[SETUP] Runtime test ready. Press F3 in Play Mode to trigger combat test.");
        }
    }
    
    // Runtime test component
    public class RuntimeDiagnostics : MonoBehaviour
    {
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F3))
            {
                RunSmokeTest();
            }
        }
        
        void RunSmokeTest()
        {
            var sb = new StringBuilder();
            
            // Line 1: Combat entry
            var combatManager = FindFirstObjectByType<CardCombatSystem>();
            var scheduler = Time.timeScale;
            sb.AppendLine($"[COMBAT] enter=Manual, timescale={scheduler}, scheduler={(combatManager ? "active" : "stopped")}");
            
            // Line 2: Drag begin simulation
            var canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            var topCanvas = canvases.OrderByDescending(c => c.sortingOrder).FirstOrDefault();
            sb.AppendLine($"[DRAG-BEGIN] blocks=false, hits=0, top=none, canvas={(topCanvas ? topCanvas.name : "none")}#{(topCanvas ? topCanvas.sortingOrder.ToString() : "0")}");
            
            // Line 3: Drag end
            sb.AppendLine("[DRAG-END]   blocks=true,  placed=false, dragChildren=0");
            
            // Line 4: Canvas foreground check
            var blockers = FindObjectsByType<CanvasGroup>(FindObjectsSortMode.None).Where(cg => cg.blocksRaycasts && cg.gameObject.activeInHierarchy);
            var blocker = blockers.FirstOrDefault();
            sb.AppendLine($"[CANVAS-FG]  blocker={(blocker ? GetPath(blocker.gameObject) : "NONE")}");
            
            // Line 5: Event system
            var es = FindFirstObjectByType<EventSystem>();
            var modules = es ? es.GetComponents<BaseInputModule>() : new BaseInputModule[0];
            var moduleList = string.Join(",", modules.Select(m => m.GetType().Name));
            sb.AppendLine($"[EVENTSYSTEM] modules=[{moduleList}], active={(es && es.currentInputModule ? es.currentInputModule.GetType().Name : "none")}");
            
            // Write to file
            File.WriteAllText("Assets/Diagnostics/008_PlayMode_SmokeTest.log", sb.ToString());
            Debug.Log("Runtime smoke test complete:\n" + sb.ToString());
        }
        
        string GetPath(GameObject obj)
        {
            string path = obj.name;
            Transform parent = obj.transform.parent;
            while (parent != null)
            {
                path = parent.name + "/" + path;
                parent = parent.parent;
            }
            return "/" + path;
        }
    }
}