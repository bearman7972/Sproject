// Version: v231 - Fixed Combat Launcher with Animation
using UnityEngine;

namespace Sproject
{
    /// <summary>
    /// 전투 테스트를 위한 런처
    /// F3 키로 테스트 전투를 시작할 수 있게 하는 스크립트
    /// </summary>
    public class FixedCombatLauncher : MonoBehaviour
    {
        private static FixedCombatLauncher instance;
        private CardCombatUI combatUI;
        private CardCombatSystem combatSystem;
        private PlayerState testPlayer;
        private bool isTestMode = false; // 테스트 모드 플래그
        
        static void DisableWrongCombatSystems()
        {
            // CombatSystemBoot 제거
            var boot = GameObject.Find("CombatSystemBoot");
            if (boot != null)
            {
                Debug.Log("[FixedCombat] Removing CombatSystemBoot");
                Destroy(boot);
            }
        }
        
        void Start()
        {
            Debug.Log("[FixedCombat] Test Ready - Press F3 for test combat");
            Debug.Log("[FixedCombat] Normal combat will start automatically from story");
        }
        
        void SetupTestCombat()
        {
            // CardCombatUI가 없는 경우 생성
            combatUI = FindFirstObjectByType<CardCombatUI>();
            if (combatUI == null)
            {
                var uiGO = new GameObject("CardCombatUI");
                combatUI = uiGO.AddComponent<CardCombatUI>();
                DontDestroyOnLoad(uiGO);
                Debug.Log("[FixedCombat] Test CardCombatUI created");
            }
            else
            {
                Debug.Log("[FixedCombat] Using existing CardCombatUI");
            }
            
            // SlotManager 초기화
            var slotManager = SlotManager.Instance;
            Debug.Log("[FixedCombat] SlotManager initialized");
            
            // 테스트 플레이어 생성
            SetupTestPlayer();
        }
        
        void SetupTestPlayer()
        {
            testPlayer = new PlayerState();
            testPlayer.HP = 20;
            testPlayer.STR = 15;
            testPlayer.DEX = 12;
            testPlayer.INT = 10;
            testPlayer.CON = 10;
            testPlayer.name = "TestPlayer";
            
            // 인벤토리 초기화(null 방지)
            testPlayer.inventory = new System.Collections.Generic.List<string>();
            
            Debug.Log("[FixedCombat] Test player created for F3 testing");
        }
        
        void Update()
        {
            // F3: 테스트 전투
            if (Input.GetKeyDown(KeyCode.F3))
            {
                Debug.Log("[FixedCombat] F3 pressed - Starting TEST combat");
                if (!isTestMode)
                {
                    SetupTestCombat();
                    isTestMode = true;
                }
                StartTestCombat();
            }
            
            // F5: 테스트 전투 종료
            if (Input.GetKeyDown(KeyCode.F5))
            {
                Debug.Log("[FixedCombat] F5 pressed - Ending TEST combat");
                if (combatUI != null)
                    combatUI.ShowCombatPanel(false);
            }
            
            // ESC: 디버그 정보
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                DebugCombatState();
            }
        }
        
        void StartTestCombat()
        {
            // 잘못된 시스템들 다시 비활성화
            DisableWrongCombatSystems();
            
            // CardCombatSystem 생성
            var systemGO = GameObject.Find("CardCombatSystem");
            if (systemGO == null)
            {
                systemGO = new GameObject("CardCombatSystem");
                combatSystem = systemGO.AddComponent<CardCombatSystem>();
                DontDestroyOnLoad(systemGO);
            }
            else
            {
                combatSystem = systemGO.GetComponent<CardCombatSystem>();
            }
            
            // 시스템 초기화
            combatSystem.Initialize(testPlayer, null);
            
            // 테스트 몬스터
            var testMonster = new Monster
            {
                name = "Test Goblin",
                hp = 30,
                currentHP = 30,
                attack = 8,
                defense = 5,
                exp = 100,
                gold = 50
            };
            
            // 전투 시작
            combatSystem.StartCombat(testMonster);
            
            // UI 초기화
            combatUI.Initialize(combatSystem);
            
            // 카드 업데이트 강제 실행
            combatUI.UpdateCards();
            
            Debug.Log($"[FixedCombat] TEST Combat started!");
            Debug.Log($"[FixedCombat] Player cards: {combatSystem.playerHand.Count}");
            Debug.Log($"[FixedCombat] Critical slot: {combatSystem.criticalSlotIndex}");
            Debug.Log($"[FixedCombat] UI Ready - Cards should be clickable/draggable now");
        }
        
        void DebugCombatState()
        {
            Debug.Log("[FixedCombat] === TEST Debug Info ===");
            Debug.Log("[FixedCombat] Test mode active - use F3 for test combat");
            
            if (combatSystem != null)
            {
                Debug.Log($"Combat Active: {combatSystem.isInCombat}");
                Debug.Log($"Player Cards in Hand: {combatSystem.playerHand.Count}");
                Debug.Log($"Turn: {combatSystem.currentTurn}");
                Debug.Log($"Critical Slot: {combatSystem.criticalSlotIndex}");
                
                // 슬롯 상태
                for (int i = 0; i < 3; i++)
                {
                    var slot = combatSystem.playerSlots[i];
                    if (slot != null && slot.placedCard != null)
                    {
                        Debug.Log($"Slot {i}: {slot.placedCard.cardData.cardName}");
                    }
                    else
                    {
                        Debug.Log($"Slot {i}: Empty");
                    }
                }
            }
            
            if (testPlayer != null)
            {
                Debug.Log($"Player HP: {testPlayer.HP}");
                Debug.Log($"Player STR: {testPlayer.STR}");
            }
            
            // 실제 전투 상태 확인 (Game.cs에서)
            var game = Game.Instance;
            if (game != null && game.cardCombatSystem != null)
            {
                Debug.Log("[FixedCombat] Game's combat system is also active");
            }
        }
    }
}
