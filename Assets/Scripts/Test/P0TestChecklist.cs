// P0 Test Checklist for Combat System
// Version: v260 - Complete P0 Fix Validation
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    /// <summary>
    /// P0 테스트 체크리스트 - Unity에서 실행하여 P0 수정사항 검증
    /// </summary>
    public class P0TestChecklist : MonoBehaviour
    {
        [Header("P0 Test Results")]
        public bool P0_01_CardReturnToHand = false;
        public bool P0_01_NoGhostSlots = false;
        public bool P0_02_ResolvePhaseLocked = false;
        public bool P0_02_NoInputDuringBattle = false;
        public bool P0_03_ResultScreenShows = false;
        public bool P0_03_RewardScreenShows = false;
        public bool P0_03_AutoReturnToStory = false;
        public bool P0_03_BattleButtonDisabled = false;
        
        [Header("Current State")]
        public string currentPhase = "None";
        public int cardsInHand = 0;
        public int cardsInSlots = 0;
        public bool slotManagerLocked = false;
        
        private CardCombatUI combatUI;
        private CombatStateController stateController;
        private CardCombatSystem combatSystem;
        
        void Start()
        {
            Debug.Log("[P0Test] === P0 TEST CHECKLIST STARTED ===");
            Debug.Log("[P0Test] This monitors P0 fixes during combat");
            Debug.Log("[P0Test] Press F3 to check current combat state");
        }
        
        void Update()
        {
            // F3: 전투 테스트 (기존 키 사용)
            if (Input.GetKeyDown(KeyCode.F3))
            {
                StartManualCombatTest();
            }
            
            // 실시간 상태 업데이트
            UpdateCurrentState();
        }
        
        void StartManualCombatTest()
        {
            Debug.Log("[P0Test] Starting manual combat test...");
            
            // Find combat components
            combatUI = FindFirstObjectByType<CardCombatUI>();
            stateController = FindFirstObjectByType<CombatStateController>();
            combatSystem = FindFirstObjectByType<CardCombatSystem>();
            
            if (combatSystem == null)
            {
                Debug.LogError("[P0Test] CardCombatSystem not found! Press F3 in game to start combat first.");
                return;
            }
            
            // Just monitor existing combat
            Debug.Log("[P0Test] Monitoring combat state...");
            Debug.Log($"[P0Test] Current Phase: {stateController?.CurrentPhase}");
            Debug.Log($"[P0Test] Cards in hand: {combatSystem.playerHand.Count}");
            Debug.Log($"[P0Test] SlotManager locked: {SlotManager.Instance?.IsLocked()}");
        }
        
        IEnumerator RunAutomatedTest()
        {
            Debug.Log("[P0Test] === AUTOMATED P0 TEST START ===");
            
            // 1. Start combat
            StartManualCombatTest();
            yield return new WaitForSeconds(1f);
            
            // 2. Test card placement and removal
            Debug.Log("[P0Test] Testing card placement and removal...");
            yield return TestCardPlacement();
            
            // 3. Test phase locking
            Debug.Log("[P0Test] Testing phase locking...");
            yield return TestPhaseLocking();
            
            // 4. Test combat end flow
            Debug.Log("[P0Test] Testing combat end flow...");
            yield return TestCombatEndFlow();
            
            // 5. Report results
            ReportTestResults();
        }
        
        IEnumerator TestCardPlacement()
        {
            if (combatUI == null) yield break;
            
            // Test placing cards in slots
            for (int i = 0; i < 3; i++)
            {
                // Simulate card placement
                if (combatSystem != null && combatSystem.playerHand.Count > i)
                {
                    var card = combatSystem.playerHand[i];
                    combatUI.RequestPlaceCard(card, i);
                    yield return new WaitForSeconds(0.5f);
                }
            }
            
            // Check if all slots filled
            int slotsFilled = 0;
            if (SlotManager.Instance != null)
            {
                slotsFilled = SlotManager.Instance.GetPlacedCardCount(SlotType.Player);
            }
            
            Debug.Log($"[P0Test] Slots filled: {slotsFilled}/3");
            
            // Test card removal
            if (combatSystem != null && combatSystem.playerSlots[0].placedCard != null)
            {
                var cardToRemove = combatSystem.playerSlots[0].placedCard;
                combatUI.RequestReturnCard(cardToRemove);
                yield return new WaitForSeconds(0.5f);
                
                // Check if card returned to hand
                P0_01_CardReturnToHand = combatSystem.playerHand.Contains(cardToRemove);
                Debug.Log($"[P0Test] P0-01 Card return to hand: {P0_01_CardReturnToHand}");
            }
            
            // Check for ghost slots
            P0_01_NoGhostSlots = CheckNoGhostSlots();
            Debug.Log($"[P0Test] P0-01 No ghost slots: {P0_01_NoGhostSlots}");
        }
        
        IEnumerator TestPhaseLocking()
        {
            if (stateController == null || combatUI == null) yield break;
            
            // Place 3 cards
            for (int i = 0; i < 3; i++)
            {
                if (combatSystem != null && combatSystem.playerHand.Count > 0)
                {
                    var card = combatSystem.playerHand[0];
                    combatUI.RequestPlaceCard(card, i);
                    yield return new WaitForSeconds(0.3f);
                }
            }
            
            // Click END TURN to start resolution
            if (combatUI.endTurnButton != null && combatUI.endTurnButton.interactable)
            {
                Debug.Log("[P0Test] Clicking END TURN button...");
                combatUI.endTurnButton.onClick.Invoke();
                yield return new WaitForSeconds(0.5f);
                
                // Check if locked during resolution
                if (SlotManager.Instance != null)
                {
                    P0_02_ResolvePhaseLocked = SlotManager.Instance.IsLocked();
                    Debug.Log($"[P0Test] P0-02 Resolve phase locked: {P0_02_ResolvePhaseLocked}");
                }
                
                // Try to interact during battle
                var cards = FindObjectsByType<CardView>(FindObjectsSortMode.None);
                P0_02_NoInputDuringBattle = true;
                foreach (var card in cards)
                {
                    if (card.canvasGroup != null && card.canvasGroup.interactable)
                    {
                        P0_02_NoInputDuringBattle = false;
                        break;
                    }
                }
                Debug.Log($"[P0Test] P0-02 No input during battle: {P0_02_NoInputDuringBattle}");
            }
        }
        
        IEnumerator TestCombatEndFlow()
        {
            if (combatSystem == null) yield break;
            
            // Force victory by reducing monster HP to 0
            Debug.Log("[P0Test] Forcing victory...");
            combatSystem.currentMonster.currentHP = 0;
            combatSystem.EndCombat();
            
            yield return new WaitForSeconds(1f);
            
            // Check if result screen shows
            var resultPanel = GameObject.Find("ResultPanel");
            P0_03_ResultScreenShows = resultPanel != null;
            Debug.Log($"[P0Test] P0-03 Result screen shows: {P0_03_ResultScreenShows}");
            
            yield return new WaitForSeconds(3f);
            
            // Check if reward screen shows
            var rewardPanel = GameObject.Find("RewardPanel");
            P0_03_RewardScreenShows = rewardPanel != null;
            Debug.Log($"[P0Test] P0-03 Reward screen shows: {P0_03_RewardScreenShows}");
            
            // Check if BATTLE button is disabled
            if (combatUI != null && combatUI.endTurnButton != null)
            {
                P0_03_BattleButtonDisabled = !combatUI.endTurnButton.interactable;
                Debug.Log($"[P0Test] P0-03 Battle button disabled: {P0_03_BattleButtonDisabled}");
            }
            
            // Wait for auto return to story
            yield return new WaitForSeconds(5f);
            
            // Check if returned to story
            P0_03_AutoReturnToStory = !combatSystem.isInCombat;
            Debug.Log($"[P0Test] P0-03 Auto return to story: {P0_03_AutoReturnToStory}");
        }
        
        bool CheckNoGhostSlots()
        {
            if (combatSystem == null) return false;
            
            for (int i = 0; i < 3; i++)
            {
                var slot = combatSystem.playerSlots[i];
                if (slot != null && slot.placedCard != null)
                {
                    if (slot.placedCard.currentSlotIndex != i)
                    {
                        Debug.LogError($"[P0Test] Ghost slot detected! Slot {i} has card with index {slot.placedCard.currentSlotIndex}");
                        return false;
                    }
                }
            }
            return true;
        }
        
        void UpdateCurrentState()
        {
            // Update phase
            if (stateController != null)
            {
                currentPhase = stateController.CurrentPhase.ToString();
            }
            
            // Update card counts
            if (combatSystem != null)
            {
                cardsInHand = combatSystem.playerHand.Count;
                cardsInSlots = 0;
                for (int i = 0; i < 3; i++)
                {
                    if (combatSystem.playerSlots[i]?.placedCard != null)
                        cardsInSlots++;
                }
            }
            
            // Update lock state
            if (SlotManager.Instance != null)
            {
                slotManagerLocked = SlotManager.Instance.IsLocked();
            }
        }
        
        void ReportTestResults()
        {
            Debug.Log("[P0Test] === P0 TEST RESULTS ===");
            Debug.Log($"P0-01 Card return to hand: {(P0_01_CardReturnToHand ? "PASS" : "FAIL")}");
            Debug.Log($"P0-01 No ghost slots: {(P0_01_NoGhostSlots ? "PASS" : "FAIL")}");
            Debug.Log($"P0-02 Resolve phase locked: {(P0_02_ResolvePhaseLocked ? "PASS" : "FAIL")}");
            Debug.Log($"P0-02 No input during battle: {(P0_02_NoInputDuringBattle ? "PASS" : "FAIL")}");
            Debug.Log($"P0-03 Result screen shows: {(P0_03_ResultScreenShows ? "PASS" : "FAIL")}");
            Debug.Log($"P0-03 Reward screen shows: {(P0_03_RewardScreenShows ? "PASS" : "FAIL")}");
            Debug.Log($"P0-03 Auto return to story: {(P0_03_AutoReturnToStory ? "PASS" : "FAIL")}");
            Debug.Log($"P0-03 Battle button disabled: {(P0_03_BattleButtonDisabled ? "PASS" : "FAIL")}");
            
            int passed = 0;
            if (P0_01_CardReturnToHand) passed++;
            if (P0_01_NoGhostSlots) passed++;
            if (P0_02_ResolvePhaseLocked) passed++;
            if (P0_02_NoInputDuringBattle) passed++;
            if (P0_03_ResultScreenShows) passed++;
            if (P0_03_RewardScreenShows) passed++;
            if (P0_03_AutoReturnToStory) passed++;
            if (P0_03_BattleButtonDisabled) passed++;
            
            Debug.Log($"[P0Test] === TOTAL: {passed}/8 PASSED ===");
            
            if (passed == 8)
            {
                Debug.Log("[P0Test] ✅ ALL P0 TESTS PASSED!");
            }
            else
            {
                Debug.LogError($"[P0Test] ❌ {8 - passed} tests failed!");
            }
        }
    }
}