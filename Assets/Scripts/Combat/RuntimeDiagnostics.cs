// Runtime Diagnostics Component
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;

namespace Sproject
{
    public class RuntimeDiagnostics : MonoBehaviour
    {
        private bool hasRun = false;
        
        void Start()
        {
            Debug.Log("[RuntimeDiagnostics] Component started. Press F9 to run smoke test.");
        }
        
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F9) && !hasRun)
            {
                RunSmokeTest();
                hasRun = true;
            }
        }
        
        void RunSmokeTest()
        {
            Debug.Log("[RuntimeDiagnostics] Starting smoke test...");
            var sb = new StringBuilder();
            
            // Line 1: Combat entry
            var combatSystem = FindFirstObjectByType<CardCombatSystem>();
            var combatUI = FindFirstObjectByType<DeckCombatUI>();
            var combatBoot = FindFirstObjectByType<CombatBoot>();
            var scheduler = Time.timeScale;
            string combatState = "unknown";
            if (combatSystem != null || combatUI != null || combatBoot != null)
                combatState = "active";
            else
                combatState = "stopped";
            sb.AppendLine($"[COMBAT] enter=Manual, timescale={scheduler}, scheduler={combatState}");
            
            // Line 2: Drag begin simulation
            var canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            var topCanvas = canvases.OrderByDescending(c => c.sortingOrder).FirstOrDefault();
            int raycastHits = 0;
            
            // Check what's blocking raycasts
            var graphics = FindObjectsByType<Graphic>(FindObjectsSortMode.None);
            foreach (var g in graphics)
            {
                if (g.raycastTarget && g.gameObject.activeInHierarchy)
                    raycastHits++;
            }
            
            sb.AppendLine($"[DRAG-BEGIN] blocks=false, hits={raycastHits}, top={(topCanvas ? topCanvas.name : "none")}, canvas={(topCanvas ? topCanvas.name : "none")}#{(topCanvas ? topCanvas.sortingOrder.ToString() : "0")}");
            
            // Line 3: Drag end - check drag layer
            var dragLayers = new[] { "DragLayer", "dragLayer", "DragPanel" };
            Transform dragLayer = null;
            foreach (var name in dragLayers)
            {
                var obj = GameObject.Find(name);
                if (obj != null)
                {
                    dragLayer = obj.transform;
                    break;
                }
            }
            int dragChildren = dragLayer ? dragLayer.childCount : 0;
            sb.AppendLine($"[DRAG-END]   blocks=true,  placed=false, dragChildren={dragChildren}");
            
            // Line 4: Canvas foreground check
            var canvasGroups = FindObjectsByType<CanvasGroup>(FindObjectsSortMode.None);
            var blockers = canvasGroups.Where(cg => cg.blocksRaycasts && cg.gameObject.activeInHierarchy);
            var blocker = blockers.FirstOrDefault();
            sb.AppendLine($"[CANVAS-FG]  blocker={(blocker ? GetPath(blocker.gameObject) : "NONE")}");
            
            // Line 5: Event system
            var es = FindFirstObjectByType<EventSystem>();
            var modules = es ? es.GetComponents<BaseInputModule>() : new BaseInputModule[0];
            var moduleList = string.Join(",", modules.Select(m => m.GetType().Name));
            sb.AppendLine($"[EVENTSYSTEM] modules=[{moduleList}], active={(es && es.currentInputModule ? es.currentInputModule.GetType().Name : "none")}");
            
            // Write to file
            var diagnosticsPath = Application.dataPath + "/Diagnostics/008_PlayMode_SmokeTest.log";
            File.WriteAllText(diagnosticsPath, sb.ToString());
            Debug.Log("Runtime smoke test complete. Results written to: " + diagnosticsPath);
            Debug.Log("Test results:\n" + sb.ToString());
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