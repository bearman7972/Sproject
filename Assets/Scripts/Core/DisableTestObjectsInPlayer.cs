// Version: v5 - Runtime Test Object Disabler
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
            string[] testKeywords = { "F3", "CombatTest", "DirectCombatStarter", "TestRunner", "CombatSystemTester" };
            
            // Find and disable test objects
            var allObjects = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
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
                            Debug.Log($"[DisableTestObjects] Disabled in player: {obj.name}");
                        }
                        break;
                    }
                }
            }
            
            // Disable CombatTestMode components
            var combatTestModes = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
                .Where(mb => mb.GetType().Name == "CombatTestMode");
            
            foreach (var component in combatTestModes)
            {
                component.enabled = false;
                disabledCount++;
                Debug.Log($"[DisableTestObjects] Disabled CombatTestMode on: {component.gameObject.name}");
            }
            
            if (disabledCount > 0)
            {
                Debug.Log($"[DisableTestObjects] Total disabled: {disabledCount} test objects/components");
            }
        }
    }
}