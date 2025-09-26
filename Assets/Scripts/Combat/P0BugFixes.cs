// Version: v263 - P0 Bug Fixes
using UnityEngine;
using System.Collections;

namespace Sproject
{
    /// <summary>
    /// P0-01: Card return/replacement loss fix
    /// P0-02: Ghost slot fix
    /// P0-03: Resolving/Result phase lock
    /// P0-04: Result/reward screen
    /// P0-05: BATTLE button validation
    /// </summary>
    public class P0BugFixes : MonoBehaviour
    {
        private CardCombatUI combatUI;
        private CardCombatSystem combatSystem;
        private CombatStateController stateController;
        
        void Awake()
        {
            Debug.Log("[P0Fixes] Initializing P0 bug fixes");
            
            // Find systems
            combatUI = FindFirstObjectByType<CardCombatUI>();
            combatSystem = FindFirstObjectByType<CardCombatSystem>();
            stateController = FindFirstObjectByType<CombatStateController>();
            
            if (stateController == null)
            {
                stateController = gameObject.AddComponent<CombatStateController>();
            }
        }
        
        void Start()
        {
            // P0-01: Ensure card return callback
            if (SlotManager.Instance != null)
            {
                SlotManager.Instance.onCardReturnedToHand = (card) => {
                    Debug.Log($"[P0-01] Card returned: {card.cardData.cardName}");
                    combatUI?.UpdateCards();
                };
            }
            
            // P0-05: BATTLE button validation loop
            StartCoroutine(ValidateBattleButton());
        }
        
        IEnumerator ValidateBattleButton()
        {
            while (true)
            {
                yield return new WaitForSeconds(0.5f);
                
                if (combatUI != null && combatUI.endTurnButton != null)
                {
                    int placedCount = 0;
                    if (SlotManager.Instance != null)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            if (combatSystem?.playerSlots[i]?.placedCard != null)
                                placedCount++;
                        }
                    }
                    
                    bool shouldEnable = (placedCount == 3);
                    if (combatUI.endTurnButton.interactable != shouldEnable)
                    {
                        combatUI.endTurnButton.interactable = shouldEnable;
                        Debug.Log($"[P0-05] BATTLE button: {shouldEnable} ({placedCount}/3)");
                    }
                }
            }
        }
        
        // P0-02: Ghost slot fix - called after any slot change
        public void ValidateSlots()
        {
            if (combatSystem == null) return;
            
            for (int i = 0; i < 3; i++)
            {
                var slot = combatSystem.playerSlots[i];
                if (slot != null)
                {
                    // Check for ghost cards
                    var cardViews = slot.GetComponentsInChildren<CardView>();
                    if (slot.placedCard == null && cardViews.Length > 0)
                    {
                        Debug.LogWarning($"[P0-02] Ghost card in slot {i}, removing");
                        foreach (var view in cardViews)
                        {
                            Destroy(view.gameObject);
                        }
                    }
                }
            }
        }
        
        // P0-04: Auto return to story after combat
        public void OnCombatEnd(bool victory)
        {
            Debug.Log($"[P0-04] Combat ended: {(victory ? "Victory" : "Defeat")}");
            StartCoroutine(ShowResultAndReturn(victory));
        }
        
        IEnumerator ShowResultAndReturn(bool victory)
        {
            // Show result for 3 seconds
            yield return new WaitForSeconds(3f);
            
            // Return to story automatically
            var game = FindFirstObjectByType<Game>();
            if (game != null)
            {
                Debug.Log("[P0-04] Returning to story automatically");
                game.OnCombatComplete();
            }
        }
    }
}