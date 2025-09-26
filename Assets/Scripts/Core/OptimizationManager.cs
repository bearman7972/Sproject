// Version: v93 - Game Optimization Settings
using UnityEngine;
using UnityEngine.UI;

namespace Sproject
{
    public class OptimizationManager : MonoBehaviour
    {
        [Header("Performance Settings")]
        [SerializeField] int targetFPS = 60;
        [SerializeField] bool useMobileOptimization = false;
        
        [Header("Memory Management")]
        [SerializeField] float garbageCollectionInterval = 30f;
        [SerializeField] bool autoCleanupUnusedAssets = true;
        
        [Header("UI Optimization")]
        [SerializeField] bool pixelPerfectUI = true;
        [SerializeField] bool disableRaycastForStaticUI = true;
        
        [Header("Pooling Settings")]
        [SerializeField] int maxCardPoolSize = 20;
        [SerializeField] int maxEffectPoolSize = 10;
        
        private float lastGCTime;
        
        void Awake()
        {
            ApplyOptimizations();
        }
        
        void ApplyOptimizations()
        {
            // Frame rate
            Application.targetFrameRate = targetFPS;
            
            // Quality settings
            if (useMobileOptimization)
            {
                QualitySettings.vSyncCount = 0;
                QualitySettings.antiAliasing = 0;
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.shadowDistance = 0;
                QualitySettings.shadowCascades = 0;
                QualitySettings.realtimeReflectionProbes = false;
                QualitySettings.billboardsFaceCameraPosition = false;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
                QualitySettings.globalTextureMipmapLimit = 1; // Half resolution textures
            }
            
            // Screen settings
            if (useMobileOptimization)
            {
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
            }
            
            // UI optimization
            if (disableRaycastForStaticUI)
            {
                OptimizeUI();
            }
        }
        
        void OptimizeUI()
        {
            // Find all UI elements and disable raycast for non-interactive ones
            var allUI = FindObjectsByType<Graphic>(FindObjectsSortMode.None);
            foreach (var ui in allUI)
            {
                // If it doesn't have a button or other interaction, disable raycast
                if (ui.GetComponent<Button>() == null &&
                    ui.GetComponent<Toggle>() == null &&
                    ui.GetComponent<Slider>() == null &&
                    ui.GetComponent<InputField>() == null &&
                    ui.GetComponent<Dropdown>() == null)
                {
                    ui.raycastTarget = false;
                }
            }
            
            Debug.Log($"[OptimizationManager] Optimized {allUI.Length} UI elements");
        }
        
        void Update()
        {
            // Periodic garbage collection
            if (autoCleanupUnusedAssets && Time.time - lastGCTime > garbageCollectionInterval)
            {
                CleanupMemory();
                lastGCTime = Time.time;
            }
        }
        
        void CleanupMemory()
        {
            System.GC.Collect();
            Resources.UnloadUnusedAssets();
            Debug.Log("[OptimizationManager] Memory cleanup performed");
        }
        
        void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                // Game paused - reduce quality
                Application.targetFrameRate = 10;
            }
            else
            {
                // Game resumed
                Application.targetFrameRate = targetFPS;
            }
        }
        
        void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && useMobileOptimization)
            {
                // Lost focus - reduce performance
                Application.targetFrameRate = 30;
            }
            else
            {
                Application.targetFrameRate = targetFPS;
            }
        }
    }
}