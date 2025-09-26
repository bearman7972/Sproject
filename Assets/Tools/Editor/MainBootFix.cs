// Version: v5 - Main Boot Fix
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
    public static class MainBootFix
    {
        private static int createdCount = 0;
        private static int activatedCount = 0;
        private static int deactivatedCount = 0;
        private static int removedCount = 0;

        [MenuItem("Tools/Project/Main Boot - Fix")]
        public static void FixMainBoot()
        {
            Debug.Log("[MainBootFix] Starting main boot fix...");
            ResetCounters();

            // 1. Fix Build Settings
            FixBuildSettings();

            // 2. Fix Main Scene
            FixMainScene();

            // 3. Create Runtime Guard
            CreateRuntimeGuard();

            // Report Summary
            PrintSummary();

            Debug.Log("[MainBootFix] Main boot fix completed!");
        }

        private static void ResetCounters()
        {
            createdCount = 0;
            activatedCount = 0;
            deactivatedCount = 0;
            removedCount = 0;
        }

        private static void FixBuildSettings()
        {
            Debug.Log("[MainBootFix] Fixing Build Settings...");
            
            var scenes = new List<EditorBuildSettingsScene>();
            string mainScenePath = "Assets/Scenes/Main.unity";
            
            // Add Main.unity as first scene
            if (System.IO.File.Exists(mainScenePath))
            {
                scenes.Add(new EditorBuildSettingsScene(mainScenePath, true));
                Debug.Log($"[MainBootFix] Added {mainScenePath} at index 0");
            }
            else
            {
                Debug.LogWarning($"[MainBootFix] Main scene not found at: {mainScenePath}");
                return;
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
                    Debug.Log($"[MainBootFix] Removing sandbox scene from build: {scene.path}");
                    removedCount++;
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log($"[MainBootFix] Build settings updated. Total scenes: {scenes.Count}");
        }

        private static void FixMainScene()
        {
            Debug.Log("[MainBootFix] Fixing Main scene...");
            
            string mainScenePath = "Assets/Scenes/Main.unity";
            if (!System.IO.File.Exists(mainScenePath))
            {
                Debug.LogError($"[MainBootFix] Main scene not found!");
                return;
            }

            // Save current scene if needed
            if (EditorSceneManager.GetActiveScene().isDirty)
            {
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            }

            // Open Main scene
            EditorSceneManager.OpenScene(mainScenePath);
            
            // Ensure EventSystem exists
            EventSystem eventSystem = Object.FindObjectOfType<EventSystem>();
            if (eventSystem == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                esObj.AddComponent<EventSystem>();
                esObj.AddComponent<StandaloneInputModule>();
                createdCount++;
                Debug.Log("[MainBootFix] Created EventSystem");
            }

            // Ensure UIRoot exists
            GameObject uiRoot = GameObject.Find("UIRoot");
            if (uiRoot == null)
            {
                uiRoot = new GameObject("UIRoot");
                createdCount++;
                Debug.Log("[MainBootFix] Created UIRoot");
            }

            // Ensure Canvas under UIRoot
            Canvas canvas = uiRoot.GetComponentInChildren<Canvas>();
            if (canvas == null)
            {
                // Try to find existing Canvas
                canvas = Object.FindObjectOfType<Canvas>();
                if (canvas != null && canvas.transform.parent != uiRoot.transform)
                {
                    // Move existing canvas under UIRoot
                    canvas.transform.SetParent(uiRoot.transform);
                    Debug.Log("[MainBootFix] Moved existing Canvas under UIRoot");
                }
                else if (canvas == null)
                {
                    // Create new Canvas
                    GameObject newCanvas = new GameObject("Canvas");
                    newCanvas.transform.SetParent(uiRoot.transform);
                    canvas = newCanvas.AddComponent<Canvas>();
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    newCanvas.AddComponent<CanvasScaler>();
                    newCanvas.AddComponent<GraphicRaycaster>();
                    createdCount++;
                    Debug.Log("[MainBootFix] Created Canvas under UIRoot");
                }
            }

            // Ensure Canvas has required components
            if (canvas != null)
            {
                if (canvas.GetComponent<CanvasScaler>() == null)
                {
                    canvas.gameObject.AddComponent<CanvasScaler>();
                    createdCount++;
                    Debug.Log("[MainBootFix] Added CanvasScaler to Canvas");
                }
                if (canvas.GetComponent<GraphicRaycaster>() == null)
                {
                    canvas.gameObject.AddComponent<GraphicRaycaster>();
                    createdCount++;
                    Debug.Log("[MainBootFix] Added GraphicRaycaster to Canvas");
                }
            }

            // Activate MainMenu and MenuStarter objects
            string[] menuObjects = { "MainMenu", "MenuStarter" };
            foreach (string menuName in menuObjects)
            {
                GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
                foreach (var obj in allObjects)
                {
                    if (obj.name == menuName && !obj.activeSelf)
                    {
                        obj.SetActive(true);
                        activatedCount++;
                        Debug.Log($"[MainBootFix] Activated: {menuName}");
                    }
                }
            }

            // Ensure MenuStarter component exists
            var menuStarter = Object.FindObjectOfType<MenuStarter>(true);
            if (menuStarter == null)
            {
                // Check for the type in assemblies
                System.Type menuStarterType = System.Type.GetType("Sproject.MenuStarter") 
                    ?? System.Type.GetType("MenuStarter");
                
                if (menuStarterType != null)
                {
                    uiRoot.AddComponent(menuStarterType);
                    createdCount++;
                    Debug.Log("[MainBootFix] Added MenuStarter component to UIRoot");
                }
                else
                {
                    Debug.LogWarning("[MainBootFix] MenuStarter type not found in assembly");
                }
            }

            // Deactivate all test/combat components
            DeactivateTestComponents();

            // Save scene
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            Debug.Log("[MainBootFix] Scene saved");
        }

        private static void DeactivateTestComponents()
        {
            // List of component types to disable
            string[] testComponentTypes = {
                "CombatTestMode",
                "DirectCombatStarter",
                "DirectCombatLauncher", 
                "F3CombatTest",
                "CombatSystemBoot",
                "CombatBoot",
                "FinalCombat",
                "CompleteCombatSystem",
                "Game_CardCombat"
            };

            // Find and disable components by type
            foreach (string typeName in testComponentTypes)
            {
                var allComponents = Resources.FindObjectsOfTypeAll<MonoBehaviour>();
                foreach (var component in allComponents)
                {
                    if (component != null && component.GetType().Name == typeName)
                    {
                        if (component.gameObject.activeInHierarchy)
                        {
                            component.gameObject.SetActive(false);
                            deactivatedCount++;
                            Debug.Log($"[MainBootFix] Deactivated {typeName} on: {component.gameObject.name}");
                        }
                    }
                }
            }

            // Find and deactivate test objects by name
            string[] testKeywords = { "F3", "CombatTest" };
            GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
            
            foreach (var obj in allObjects)
            {
                // Skip prefabs and non-scene objects
                if (obj.scene.name == null || string.IsNullOrEmpty(obj.scene.name))
                    continue;
                    
                foreach (string keyword in testKeywords)
                {
                    if (obj.name.Contains(keyword))
                    {
                        if (obj.activeSelf)
                        {
                            obj.SetActive(false);
                            deactivatedCount++;
                            Debug.Log($"[MainBootFix] Deactivated test object: {obj.name}");
                        }
                        break;
                    }
                }
            }
        }

        private static void CreateRuntimeGuard()
        {
            string guardPath = "Assets/Scripts/Core/DisableTestAtRuntime.cs";
            
            if (System.IO.File.Exists(guardPath))
            {
                Debug.Log("[MainBootFix] Runtime guard already exists.");
                return;
            }

            string guardCode = @"// Version: v5 - Runtime Test Disabler
using UnityEngine;
using System.Linq;

namespace Sproject
{
    /// <summary>
    /// Disables test objects and components in player builds
    /// Ensures main menu is shown instead of test screens
    /// </summary>
    public static class DisableTestAtRuntime
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void DisableTestObjectsBeforeScene()
        {
            // Always disable test objects, even in development builds
            // to ensure proper main menu flow
            DisableTestObjects();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void DisableTestObjectsAfterScene()
        {
            DisableTestObjects();
            EnsureMainMenuActive();
        }

        static void DisableTestObjects()
        {
            // Component types to disable
            string[] testComponentTypes = {
                ""CombatTestMode"",
                ""DirectCombatStarter"",
                ""DirectCombatLauncher"",
                ""F3CombatTest"",
                ""CombatSystemBoot"",
                ""CombatBoot"",
                ""FinalCombat"",
                ""CompleteCombatSystem"",
                ""Game_CardCombat""
            };

            int disabledCount = 0;

            // Disable by component type
            foreach (string typeName in testComponentTypes)
            {
                var components = Object.FindObjectsOfType<MonoBehaviour>()
                    .Where(mb => mb.GetType().Name == typeName);
                
                foreach (var component in components)
                {
                    if (component.gameObject.activeSelf)
                    {
                        component.gameObject.SetActive(false);
                        disabledCount++;
                        Debug.Log($""[DisableTestAtRuntime] Disabled {typeName} on: {component.gameObject.name}"");
                    }
                }
            }

            // Keywords to identify test objects
            string[] testKeywords = { ""F3"", ""CombatTest"" };
            
            // Find and disable test objects by name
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
                            disabledCount++;
                            Debug.Log($""[DisableTestAtRuntime] Disabled test object: {obj.name}"");
                        }
                        break;
                    }
                }
            }
            
            if (disabledCount > 0)
            {
                Debug.Log($""[DisableTestAtRuntime] Total disabled: {disabledCount} test objects/components"");
            }
        }

        static void EnsureMainMenuActive()
        {
            // Try to activate main menu objects
            string[] menuObjectNames = { ""MainMenu"", ""MenuStarter"" };
            
            foreach (string menuName in menuObjectNames)
            {
                GameObject menuObj = GameObject.Find(menuName);
                if (menuObj != null && !menuObj.activeSelf)
                {
                    menuObj.SetActive(true);
                    Debug.Log($""[DisableTestAtRuntime] Activated: {menuName}"");
                }
            }

            // Try to find and enable MenuStarter component
            var menuStarter = Object.FindObjectOfType<MenuStarter>(true);
            if (menuStarter != null && !menuStarter.enabled)
            {
                menuStarter.enabled = true;
                Debug.Log(""[DisableTestAtRuntime] Enabled MenuStarter component"");
            }
        }
    }
}";

            System.IO.File.WriteAllText(guardPath, guardCode);
            createdCount++;
            AssetDatabase.Refresh();
            Debug.Log("[MainBootFix] Created runtime guard script: DisableTestAtRuntime.cs");
        }

        private static void PrintSummary()
        {
            Debug.Log("========================================");
            Debug.Log("[MainBootFix] SUMMARY:");
            Debug.Log($"  Created: {createdCount}");
            Debug.Log($"  Activated: {activatedCount}");
            Debug.Log($"  Deactivated: {deactivatedCount}");
            Debug.Log($"  Removed from build: {removedCount}");
            Debug.Log("========================================");
        }

        [MenuItem("Tools/Project/Main Boot - Status")]
        public static void CheckStatus()
        {
            Debug.Log("[MainBootFix] Checking main boot status...");
            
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
            if (System.IO.File.Exists("Assets/Scripts/Core/DisableTestAtRuntime.cs"))
            {
                Debug.Log("✓ Runtime guard script exists");
            }
            else
            {
                Debug.LogWarning("✗ Runtime guard script missing");
            }
            
            // Check current scene
            if (SceneManager.GetActiveScene().name == "Main")
            {
                // Check for test components
                string[] testComponentTypes = {
                    "CombatTestMode",
                    "F3CombatTest",
                    "DirectCombatStarter"
                };
                
                int activeTestComponents = 0;
                foreach (string typeName in testComponentTypes)
                {
                    var components = Object.FindObjectsOfType<MonoBehaviour>()
                        .Where(mb => mb.GetType().Name == typeName && mb.gameObject.activeSelf);
                    activeTestComponents += components.Count();
                }
                
                if (activeTestComponents == 0)
                {
                    Debug.Log("✓ No active test components in Main scene");
                }
                else
                {
                    Debug.LogWarning($"✗ Found {activeTestComponents} active test components");
                }
            }
        }
    }
}