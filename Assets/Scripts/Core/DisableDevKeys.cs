// Version: v263 - Developer Keys Disabled
using UnityEngine;

namespace Sproject
{
    /// <summary>
    /// Disables all developer keys (F3, F5, etc)
    /// Combat should only start from story
    /// </summary>
    public class DisableDevKeys : MonoBehaviour
    {
        void Awake()
        {
            Debug.Log("[DevKeys] Developer keys DISABLED - combat only from story");
        }
        
        void Update()
        {
            // Block all F keys
            if (Input.GetKeyDown(KeyCode.F3))
            {
                Debug.LogWarning("[DevKeys] F3 blocked - use story combat");
                return;
            }
            
            if (Input.GetKeyDown(KeyCode.F5))
            {
                Debug.LogWarning("[DevKeys] F5 blocked - combat ends automatically");
                return;
            }
            
            // Block other test keys
            if (Input.GetKeyDown(KeyCode.F1) || 
                Input.GetKeyDown(KeyCode.F2) ||
                Input.GetKeyDown(KeyCode.F4) ||
                Input.GetKeyDown(KeyCode.F6) ||
                Input.GetKeyDown(KeyCode.F7) ||
                Input.GetKeyDown(KeyCode.F8))
            {
                Debug.LogWarning("[DevKeys] Test key blocked");
                return;
            }
        }
    }
}