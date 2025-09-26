// Version: v83 - Performance Optimizer
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Sproject
{
    public static class PerformanceOptimizer
    {
        private static Dictionary<string, object> cache = new Dictionary<string, object>();
        private static int cacheHits = 0;
        private static int cacheMisses = 0;
        
        // Object pooling for UI elements
        private static Dictionary<string, Queue<GameObject>> objectPools = new Dictionary<string, Queue<GameObject>>();
        
        public static T GetCached<T>(string key, System.Func<T> getter) where T : class
        {
            if (cache.ContainsKey(key))
            {
                cacheHits++;
                return cache[key] as T;
            }
            
            cacheMisses++;
            var value = getter();
            cache[key] = value;
            return value;
        }
        
        public static void ClearCache()
        {
            cache.Clear();
            Debug.Log($"[Optimizer] Cache cleared. Hits: {cacheHits}, Misses: {cacheMisses}");
            cacheHits = 0;
            cacheMisses = 0;
        }
        
        public static GameObject GetPooledObject(string poolName, GameObject prefab, Transform parent = null)
        {
            if (!objectPools.ContainsKey(poolName))
            {
                objectPools[poolName] = new Queue<GameObject>();
            }
            
            GameObject obj;
            if (objectPools[poolName].Count > 0)
            {
                obj = objectPools[poolName].Dequeue();
                obj.SetActive(true);
            }
            else
            {
                obj = GameObject.Instantiate(prefab, parent);
            }
            
            return obj;
        }
        
        public static void ReturnToPool(string poolName, GameObject obj)
        {
            if (!objectPools.ContainsKey(poolName))
            {
                objectPools[poolName] = new Queue<GameObject>();
            }
            
            obj.SetActive(false);
            objectPools[poolName].Enqueue(obj);
        }
        
        // Batch UI updates
        private static List<System.Action> pendingUIUpdates = new List<System.Action>();
        private static float lastBatchUpdate = 0;
        private const float BATCH_INTERVAL = 0.1f; // 100ms
        
        public static void QueueUIUpdate(System.Action update)
        {
            pendingUIUpdates.Add(update);
            
            if (Time.time - lastBatchUpdate > BATCH_INTERVAL)
            {
                ProcessUIBatch();
            }
        }
        
        public static void ProcessUIBatch()
        {
            if (pendingUIUpdates.Count == 0) return;
            
            foreach (var update in pendingUIUpdates)
            {
                update?.Invoke();
            }
            
            pendingUIUpdates.Clear();
            lastBatchUpdate = Time.time;
        }
        
        // String optimization
        private static Dictionary<string, string> stringPool = new Dictionary<string, string>();
        
        public static string InternString(string str)
        {
            if (string.IsNullOrEmpty(str)) return str;
            
            if (!stringPool.ContainsKey(str))
            {
                stringPool[str] = str;
            }
            
            return stringPool[str];
        }
        
        // Memory monitoring
        public static void LogMemoryUsage(string context = "")
        {
            long memory = System.GC.GetTotalMemory(false) / 1024 / 1024; // MB
            Debug.Log($"[Memory] {context}: {memory}MB used");
        }
        
        // Texture atlas recommendation
        public static void RecommendAtlasing()
        {
            var renderers = GameObject.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
            var materials = renderers.Select(r => r.sharedMaterial).Distinct().Count();
            
            if (materials > 5)
            {
                Debug.LogWarning($"[Optimizer] Found {materials} different materials. Consider using texture atlases.");
            }
        }
    }
    
    // Performance monitor component
    public class PerformanceMonitor : MonoBehaviour
    {
        private float fps;
        private float ms;
        private float updateInterval = 0.5f;
        private float lastUpdate;
        private int frames;
        
        void Update()
        {
            frames++;
            
            if (Time.time - lastUpdate > updateInterval)
            {
                fps = frames / (Time.time - lastUpdate);
                ms = 1000.0f / fps;
                frames = 0;
                lastUpdate = Time.time;
                
                if (fps < 30)
                {
                    Debug.LogWarning($"[Performance] Low FPS: {fps:F1} ({ms:F1}ms)");
                }
            }
            
            // Process batched UI updates
            PerformanceOptimizer.ProcessUIBatch();
        }
        
        void OnGUI()
        {
            if (!Debug.isDebugBuild) return;
            
            GUI.color = fps > 30 ? Color.green : Color.red;
            GUI.Label(new Rect(10, 10, 200, 25), $"FPS: {fps:F1} ({ms:F1}ms)");
        }
    }
}