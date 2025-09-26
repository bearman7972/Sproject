// Version: v5 - Runtime Test Disabler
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

            int disabledCount = 0;

            // Disable by component type
            foreach (string typeName in testComponentTypes)
            {
                var components = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
                    .Where(mb => mb.GetType().Name == typeName);
                
                foreach (var component in components)
                {
                    if (component.gameObject.activeSelf)
                    {
                        component.gameObject.SetActive(false);
                        disabledCount++;
                        Debug.Log($"[DisableTestAtRuntime] Disabled {typeName} on: {component.gameObject.name}");
                    }
                }
            }

            // Keywords to identify test objects
            string[] testKeywords = { "F3", "CombatTest" };
            
            // Find and disable test objects by name
            var allObjects = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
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
                            Debug.Log($"[DisableTestAtRuntime] Disabled test object: {obj.name}");
                        }
                        break;
                    }
                }
            }
            
            if (disabledCount > 0)
            {
                Debug.Log($"[DisableTestAtRuntime] Total disabled: {disabledCount} test objects/components");
            }
        }

        static void EnsureMainMenuActive()
        {
            // Try to activate main menu objects
            string[] menuObjectNames = { "MainMenu", "MenuStarter" };
            
            foreach (string menuName in menuObjectNames)
            {
                GameObject menuObj = GameObject.Find(menuName);
                if (menuObj != null && !menuObj.activeSelf)
                {
                    menuObj.SetActive(true);
                    Debug.Log($"[DisableTestAtRuntime] Activated: {menuName}");
                }
            }

            // Try to find and enable MenuStarter component
            var menuStarter = Object.FindObjectOfType<MenuStarter>(true);
            if (menuStarter != null && !menuStarter.enabled)
            {
                menuStarter.enabled = true;
                Debug.Log("[DisableTestAtRuntime] Enabled MenuStarter component");
            }
        }
    }
}