// Version: v238 - Combat Scene Auto Fixer
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sproject
{
    /// <summary>
    /// CombatScene??Î°úÎìú?????êÎèô?ºÎ°ú ?ÑÏöî???§Î∏å?ùÌä∏?§ÏùÑ ?ùÏÑ±
    /// </summary>
    public class CombatSceneFixer : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OnSceneLoaded()
        {
            if (SceneManager.GetActiveScene().name == "CombatScene")
            {
                Debug.Log("[CombatFixer] Fixing CombatScene...");
                
                // Í∏∞Î≥∏ ?§Î∏å?ùÌä∏???ïÏù∏/?ùÏÑ±
                EnsureCamera();
                EnsureLight();
                EnsureCombatManager();
            }
        }
        
        static void EnsureCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                Debug.Log("[CombatFixer] Creating Main Camera");
                var cameraObj = new GameObject("Main Camera");
                cameraObj.tag = "MainCamera";
                camera = cameraObj.AddComponent<Camera>();
                cameraObj.AddComponent<AudioListener>();
                cameraObj.transform.position = new Vector3(0, 1, -10);
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.1f, 0.1f, 0.2f);
            }
        }
        
        static void EnsureLight()
        {
            var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            if (lights.Length == 0)
            {
                Debug.Log("[CombatFixer] Creating Directional Light");
                var lightObj = new GameObject("Directional Light");
                var light = lightObj.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1f;
                lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }
        }
        
        static void EnsureCombatManager()
        {
            var manager = Object.FindFirstObjectByType<CombatSceneManager>();
            if (manager == null)
            {
                Debug.Log("[CombatFixer] Creating CombatSceneManager");
                
                var managerObj = GameObject.Find("CombatSceneManager");
                if (managerObj == null)
                {
                    managerObj = new GameObject("CombatSceneManager");
                }
                
                // ?§ÌÅ¨Î¶ΩÌä∏Í∞Ä ?ÜÏúºÎ©?Ï∂îÍ?
                manager = managerObj.GetComponent<CombatSceneManager>();
                if (manager == null)
                {
                    manager = managerObj.AddComponent<CombatSceneManager>();
                }
                
                Debug.Log("[CombatFixer] CombatSceneManager created and ready");
            }
            else
            {
                Debug.Log("[CombatFixer] CombatSceneManager already exists");
            }
        }
    }
}