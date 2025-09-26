// Version: v5 - Boot Flow Fixer
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Linq;

namespace Sproject.Tools.Editor
{
    public static class BootFlowFixer
    {
        private static int addedCount = 0;
        private static int removedCount = 0;
        private static int activatedCount = 0;
        private static int deactivatedCount = 0;
        private static int createdCount = 0;

        [MenuItem("Tools/Project/Boot Flow - Validate & Fix")]
        public static void ValidateAndFix()
        {
            Debug.Log("[BootFlowFixer] Starting boot flow validation and fix...");
            ResetCounters();

            // 1. Fix Build Settings
            FixBuildSettings();

            // 2. Fix Main Scene
            FixMainScene();

            // 3. Create Runtime Guard
            CreateRuntimeGuard();

            // Report Summary
            PrintSummary();

            Debug.Log("[BootFlowFixer] Boot flow fix completed!");
        }

        private static void ResetCounters()
        {
            addedCount = 0;
            removedCount = 0;
            activatedCount = 0;
            deactivatedCount = 0;
            createdCount = 0;
        }

        private static void FixBuildSettings()
        {
            Debug.Log("[BootFlowFixer] Fixing Build Settings...");
            
            var scenes = new List<EditorBuildSettingsScene>();
            string mainScenePath = "Assets/Scenes/Main.unity";
            
            // Add Main.unity as first scene
            if (System.IO.File.Exists(mainScenePath))
            {
                scenes.Add(new EditorBuildSettingsScene(mainScenePath, true));
                addedCount++;
            }
            else
            {
                Debug.LogWarning($"[BootFlowFixer] Main scene not found at: {mainScenePath}");
            }

            // Add other non-sandbox scenes
            var currentScenes = EditorBuildSettings.scenes;
            foreach (var scene in currentScenes)
            {
                if (!scene.path.Contains("/_sandbox/") && scene.path != mainScenePath)
                {
                    scenes.Add(scene);
                }
                else if (scene.path.Contains("/_sandbox/"))
                {
                    Debug.Log($"[BootFlowFixer] Removing sandbox scene from build: {scene.path}");
                    removedCount++;
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log($"[BootFlowFixer] Build settings updated. Main scene at index 0.");
        }

        private static void FixMainScene()
        {
            Debug.Log("[BootFlowFixer] Fixing Main scene...");
            
            string mainScenePath = "Assets/Scenes/Main.unity";
            if (!System.IO.File.Exists(mainScenePath))
            {
                Debug.LogWarning($"[BootFlowFixer] Main scene not found, skipping scene fixes.");
                return;
            }

            // Open Main scene
            var currentScene = SceneManager.GetActiveScene();
            if (currentScene.path != mainScenePath)
            {
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
                EditorSceneManager.OpenScene(mainScenePath);
            }

            // Ensure EventSystem exists
            EventSystem eventSystem = Object.FindObjectOfType<EventSystem>();
            if (eventSystem == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                esObj.AddComponent<EventSystem>();
                esObj.AddComponent<StandaloneInputModule>();
                createdCount++;
                Debug.Log("[BootFlowFixer] Created EventSystem");
            }

            // Ensure UIRoot exists
            GameObject uiRoot = GameObject.Find("UIRoot");
            if (uiRoot == null)
            {
                uiRoot = new GameObject("UIRoot");
                createdCount++;
                Debug.Log("[BootFlowFixer] Created UIRoot");
            }

            // Ensure Canvas under UIRoot
            Canvas canvas = uiRoot.GetComponentInChildren<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = GameObject.Find("Canvas");
                if (canvasObj != null && canvasObj.GetComponent<Canvas>() != null)
                {
                    // Move existing canvas under UIRoot
                    canvasObj.transform.SetParent(uiRoot.transform);
                    canvas = canvasObj.GetComponent<Canvas>();
                }
                else
                {
                    // Create new Canvas
                    GameObject newCanvas = new GameObject("Canvas");
                    newCanvas.transform.SetParent(uiRoot.transform);
                    canvas = newCanvas.AddComponent<Canvas>();
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    newCanvas.AddComponent<CanvasScaler>();
                    newCanvas.AddComponent<GraphicRaycaster>();
                    createdCount++;
                    Debug.Log("[BootFlowFixer] Created Canvas under UIRoot");
                }
            }

            // Ensure Canvas has required components
            if (canvas != null)
            {
                if (canvas.GetComponent<CanvasScaler>() == null)
                {
                    canvas.gameObject.AddComponent<CanvasScaler>();
                    Debug.Log("[BootFlowFixer] Added CanvasScaler to Canvas");
                }
                if (canvas.GetComponent<GraphicRaycaster>() == null)
                {
                    canvas.gameObject.AddComponent<GraphicRaycaster>();
                    Debug.Log("[BootFlowFixer] Added GraphicRaycaster to Canvas");
                }
            }

            // Activate MainMenu and MenuStarter if they exist
            string[] menuObjects = { "MainMenu", "MenuStarter" };
            foreach (string menuName in menuObjects)
            {
                GameObject menuObj = GameObject.Find(menuName);
                if (menuObj != null && !menuObj.activeSelf)
                {
                    menuObj.SetActive(true);
                    activatedCount++;
                    Debug.Log($"[BootFlowFixer] Activated: {menuName}");
                }
            }

            // Deactivate test mode components and objects
            DeactivateTestComponents();

            // Save scene
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        }

        private static void DeactivateTestComponents()
        {
            // Find and disable CombatTestMode components
            var combatTestModes = Object.FindObjectsOfType<MonoBehaviour>()
                .Where(mb => mb.GetType().Name == "CombatTestMode");
            foreach (var component in combatTestModes)
            {
                component.enabled = false;
                deactivatedCount++;
                Debug.Log($"[BootFlowFixer] Disabled CombatTestMode on: {component.gameObject.name}");
            }

            // Find and deactivate test objects by name
            string[] testKeywords = { "F3", "CombatTest", "DirectCombatStarter", "TestRunner", "CombatSystemTester" };
            var allObjects = Object.FindObjectsOfType<GameObject>();
            
            foreach (var obj in allObjects)
            {
                foreach (string keyword in testKeywords)
                {
                    if (obj.name.Contains(keyword))
                    {
                        if (obj.activeSelf)
                        {
                            obj.SetActive(false);
                            deactivatedCount++;
                            Debug.Log($"[BootFlowFixer] Deactivated test object: {obj.name}");
                        }
                        break;
                    }
                }
            }
        }

        private static void CreateRuntimeGuard()
        {
            string guardPath = "Assets/Scripts/Core/DisableTestObjectsInPlayer.cs";
            
            if (System.IO.File.Exists(guardPath))
            {
                Debug.Log("[BootFlowFixer] Runtime guard already exists.");
                return;
            }

            string guardCode = @"// Version: v5 - Runtime Test Object Disabler
using UnityEngine;
using System.Linq;

namespace Sproject
{
    /// <summary>
    /// Disables test objects and components in player builds
    /// </summary>
    public static class DisableTestObjectsInPlayer
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void DisableTestObjects()
        {
            // Only run in non-development builds
            if (Debug.isDebugBuild)
                return;

            DisableOnSceneLoad();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void DisableOnSceneLoad()
        {
            // Skip in development builds
            if (Debug.isDebugBuild)
                return;

            // Keywords to identify test objects
            string[] testKeywords = { ""F3"", ""CombatTest"", ""DirectCombatStarter"", ""TestRunner"", ""CombatSystemTester"" };
            
            // Find and disable test objects
            var allObjects = Object.FindObjectsOfType<GameObject>();
            int disabledCount = 0;
            
            foreach (var obj in allObjects)
            {
                foreach (string keyword in testKeywords)
                {
                    if (obj.name.Contains(keyword))
                    {
                        if (obj.activeSelf)
                        {
                            obj.SetActive(false);
                            disabledCount++;
                            Debug.Log($""[DisableTestObjects] Disabled in player: {obj.name}"");
                        }
                        break;
                    }
                }
            }
            
            // Disable CombatTestMode components
            var combatTestModes = Object.FindObjectsOfType<MonoBehaviour>()
                .Where(mb => mb.GetType().Name == ""CombatTestMode"");
            
            foreach (var component in combatTestModes)
            {
                component.enabled = false;
                disabledCount++;
                Debug.Log($""[DisableTestObjects] Disabled CombatTestMode on: {component.gameObject.name}"");
            }
            
            if (disabledCount > 0)
            {
                Debug.Log($""[DisableTestObjects] Total disabled: {disabledCount} test objects/components"");
            }
        }
    }
}";

            System.IO.File.WriteAllText(guardPath, guardCode);
            createdCount++;
            AssetDatabase.Refresh();
            Debug.Log("[BootFlowFixer] Created runtime guard script: DisableTestObjectsInPlayer.cs");
        }

        private static void PrintSummary()
        {
            Debug.Log("========================================");
            Debug.Log("[BootFlowFixer] SUMMARY:");
            Debug.Log($"  Added to build: {addedCount}");
            Debug.Log($"  Removed from build: {removedCount}");
            Debug.Log($"  Activated: {activatedCount}");
            Debug.Log($"  Deactivated: {deactivatedCount}");
            Debug.Log($"  Created: {createdCount}");
            Debug.Log("========================================");
        }

        [MenuItem("Tools/Project/Boot Flow - Quick Status")]
        public static void CheckStatus()
        {
            Debug.Log("[BootFlowFixer] Checking boot flow status...");
            
            // Check build settings
            var scenes = EditorBuildSettings.scenes;
            if (scenes.Length > 0 && scenes[0].path == "Assets/Scenes/Main.unity")
            {
                Debug.Log("✓ Main.unity is first in build settings");
            }
            else
            {
                Debug.LogWarning("✗ Main.unity is NOT first in build settings");
            }
            
            // Check for sandbox scenes in build
            bool hasSandbox = scenes.Any(s => s.path.Contains("/_sandbox/"));
            if (!hasSandbox)
            {
                Debug.Log("✓ No sandbox scenes in build settings");
            }
            else
            {
                Debug.LogWarning("✗ Sandbox scenes found in build settings");
            }
            
            // Check for runtime guard
            if (System.IO.File.Exists("Assets/Scripts/Core/DisableTestObjectsInPlayer.cs"))
            {
                Debug.Log("✓ Runtime guard script exists");
            }
            else
            {
                Debug.LogWarning("✗ Runtime guard script missing");
            }
        }
    }
}