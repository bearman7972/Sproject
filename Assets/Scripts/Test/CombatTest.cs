// DISABLED - Test file
/*
using UnityEngine;

namespace Sproject
{
    public class CombatTest : MonoBehaviour
    {
        void Start()
        {
            Debug.Log("[CombatTest] Starting combat test...");
            
            // 2초 후 전투 시작
            Invoke(nameof(StartCombatTest), 2f);
        }
        
        void StartCombatTest()
        {
            Debug.Log("[CombatTest] Trying to start combat...");
            
            var combatSystem = CompleteCombatSystem.Instance;
            if (combatSystem != null)
            {
                combatSystem.StartCombat();
                Debug.Log("[CombatTest] Combat started successfully!");
            }
            else
            {
                Debug.LogError("[CombatTest] CompleteCombatSystem.Instance is null!");
            }
        }
        
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F3))
            {
                Debug.Log("[CombatTest] F3 pressed - starting combat");
                StartCombatTest();
            }
        }
    }
}
*/