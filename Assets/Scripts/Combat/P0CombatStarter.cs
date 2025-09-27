// Version: v270 - P0 Combat System Starter
using UnityEngine;

namespace Sproject
{
    /// <summary>
    /// P0FixedCombatSystem을 자동으로 시작하는 스타터
    /// Main 씬에 추가하면 F3 키로 전투 시작 가능
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class P0CombatStarter : MonoBehaviour
    {
        private static P0CombatStarter instance;
        private P0FixedCombatSystem combatSystem;
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoStart()
        {
            Debug.Log("[P0Starter] Auto-initializing P0 Combat System");
            
            // 이미 있으면 스킵
            if (FindFirstObjectByType<P0FixedCombatSystem>() != null)
            {
                Debug.Log("[P0Starter] P0FixedCombatSystem already exists");
                return;
            }
            
            // 생성
            var go = new GameObject("P0CombatSystem");
            go.AddComponent<P0FixedCombatSystem>();
            DontDestroyOnLoad(go);
            
            Debug.Log("[P0Starter] P0 Combat System ready - Press F3 to start combat");
        }
        
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            
            // P0FixedCombatSystem 확인
            combatSystem = GetComponent<P0FixedCombatSystem>();
            if (combatSystem == null)
            {
                combatSystem = gameObject.AddComponent<P0FixedCombatSystem>();
            }
            
            DontDestroyOnLoad(gameObject);
        }
        
        void Start()
        {
            Debug.Log(@"
╔════════════════════════════════════╗
║  P0 FIXED COMBAT SYSTEM v270      ║
╠════════════════════════════════════╣
║  P0-01: ✓ 카드 회수/손패 복귀     ║
║  P0-02: ✓ 유령 슬롯 방지          ║
║  P0-03: ✓ 단계별 입력 잠금        ║
║  P0-04: ✓ 전투 후 자동 복귀       ║
╠════════════════════════════════════╣
║  [F3] 전투 시작                   ║
║  [F5] 강제 종료                   ║
║  [ESC] 디버그 정보                ║
╚════════════════════════════════════╝
");
        }
    }
}