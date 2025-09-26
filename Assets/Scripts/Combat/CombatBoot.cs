// Version: v204 - Combat Boot Script (Start disabled to prevent auto-launch)
using UnityEngine;
using Sproject;

namespace Sproject
{
    public class CombatBoot : MonoBehaviour
    {
        // DISABLED: Use F3CombatTest instead to avoid auto-start
        /*
        void Start()
        {
            Debug.Log("[CombatBoot] Starting combat initialization...");
            
            // Find or create Game
            var game = GameObject.Find("GameRoot")?.GetComponent<Game>();
            if (game == null)
            {
                Debug.LogError("[CombatBoot] Game not found! Creating temporary system...");
                
                // Create temporary player for testing
                var player = new PlayerState
                {
                    name = "TestPlayer",
                    HP = 20,
                    MP = 10,
                    CON = 10,
                    MNT = 10,
                    STR = 10,
                    DEX = 10,
                    INT = 10,
                    DIV = 10
                };
                
                var inventory = new InventorySystem();
                var system = new CardCombatSystem(player, inventory);
                
                // Find UI
                var ui = FindFirstObjectByType<CardCombatUI>();
                if (ui == null)
                {
                    Debug.LogError("[CombatBoot] CardCombatUI not found! Add it to GameRoot.");
                    return;
                }
                
                ui.Initialize(system);
                ui.UpdateUI();
                Debug.Log("[CombatBoot] Combat UI initialized with temp system");
                return;
            }
            
            // Use existing Game
            if (game.cardCombatSystem == null)
            {
                game.cardCombatSystem = new CardCombatSystem(game.player, game.inventorySystem);
                Debug.Log("[CombatBoot] Created CardCombatSystem");
            }
            
            var combatUI = game.GetComponent<CardCombatUI>();
            if (combatUI == null)
            {
                combatUI = game.gameObject.AddComponent<CardCombatUI>();
                Debug.Log("[CombatBoot] Added CardCombatUI component");
            }
            
            // Initialize and show
            combatUI.Initialize(game.cardCombatSystem);
            combatUI.UpdateUI();
            combatUI.ShowCombatPanel(true);
            
            // Fix raycast blockers
            FixRaycastBlockers();
            
            Debug.Log("[CombatBoot] Combat UI initialized successfully!");
        }
        */
        
        void FixRaycastBlockers()
        {
            // Find all Image components
            var images = FindObjectsOfType<UnityEngine.UI.Image>(true);
            int fixedCount = 0;
            
            foreach (var img in images)
            {
                // Check if this should receive raycasts
                bool hasSlot = img.GetComponent<CardSlot>() != null;
                bool hasButton = img.GetComponent<UnityEngine.UI.Button>() != null;
                bool hasCard = img.GetComponent<CardView>() != null;
                
                bool shouldReceive = hasSlot || hasButton || hasCard;
                
                // Special cases - always block
                if (img.name.Contains("Background") || img.name.Contains("Illustration") || 
                    img.name.Contains("BG") || img.name.Contains("Panel"))
                {
                    if (!hasButton && !hasSlot && !hasCard)
                    {
                        if (img.raycastTarget)
                        {
                            img.raycastTarget = false;
                            Debug.Log($"[CombatBoot] Disabled raycast on: {img.name}");
                            fixedCount++;
                        }
                    }
                }
                
                // Card children should not block
                var parent = img.transform.parent;
                if (parent != null && parent.GetComponent<CardView>() != null && img.gameObject != parent.gameObject)
                {
                    if (img.raycastTarget)
                    {
                        img.raycastTarget = false;
                        fixedCount++;
                    }
                }
            }
            
            Debug.Log($"[CombatBoot] Fixed {fixedCount} raycast blockers");
        }
        
        void Update()
        {
            // F4 to re-fix raycast issues
            if (Input.GetKeyDown(KeyCode.F4))
            {
                FixRaycastBlockers();
                Debug.Log("[CombatBoot] Re-fixed raycast blockers");
            }
        }
    }
}
