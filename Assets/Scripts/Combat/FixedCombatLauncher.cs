            // ESC: ?”ë²„ê·??•ë³´            // F5: ?ŒìŠ¤???„íˆ¬ ì¢…ë£Œ            // F3: ?ŒìŠ¤???„íˆ¬            // ?ŒìŠ¤?¸ìš© UI ?ì„±// Version: v231 - Fixed Combat Launcher with Animation
using UnityEngine;

namespace Sproject
{
    /// <summary>
    /// ?¤ë¥¸ ?˜ëª»???„íˆ¬ ?œìŠ¤?œë“¤??ë¹„í™œ?±í™”?˜ê³ ,
    /// F3 ?¤ë¡œ ?ŒìŠ¤???„íˆ¬ë¥??œì‘?????ˆê²Œ ?˜ëŠ” ?¤í¬ë¦½íŠ¸
    /// </summary>
    public class FixedCombatLauncher : MonoBehaviour
    {
        private static FixedCombatLauncher instance;
        private CardCombatUI combatUI;
        private CardCombatSystem combatSystem;
        private PlayerState testPlayer;
        private bool isTestMode = false; // ?ŒìŠ¤??ëª¨ë“œ ?Œë˜ê·?        
        // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        // static void AutoInit()
        // {
        //     Debug.Log("[FixedCombat] Initializing correct combat system");
        //     
        //     // ?¤ë¥¸ ?˜ëª»???„íˆ¬ ?œìŠ¤?œë“¤ ë¹„í™œ?±í™”
        //     DisableWrongCombatSystems();
        //     
        //     // ?¤ì§ ?ŒìŠ¤?¸ìš© ?°ì²˜ ?ì„±
        //     var go = new GameObject("FixedCombatLauncher");
        //     instance = go.AddComponent<FixedCombatLauncher>();
        //     DontDestroyOnLoad(go);
        // }
        
        static void DisableWrongCombatSystems()
        {
            // CombatSystemBoot ?œê±°
            var boot = GameObject.Find("CombatSystemBoot");
            if (boot != null)
            {
                Debug.Log("[FixedCombat] Removing CombatSystemBoot");
                Destroy(boot);
            }
            
            // CompleteCombatSystem ?œê±° (?„ì¬ ë¹„í™œ?±í™”??
            // var complete = FindFirstObjectByType<CompleteCombatSystem>();
            // if (complete != null)
            // {
            //     Debug.Log("[FixedCombat] Disabling CompleteCombatSystem");
            //     complete.enabled = false;
            // }
            
            // SimpleCombatUI??ê·¸ë?ë¡??ê¸° (?¤í† ë¦¬ì—???¬ìš©?˜ëŠ” ê²½ìš° ?€ë¹?
        }
        
        void Start()
        {
            Debug.Log("[FixedCombat] Test Ready - Press F3 for test combat");
            Debug.Log("[FixedCombat] Normal combat will start automatically from story");
        }
        
        void SetupTestCombat()
        {
            // CardCombatUIê°€ ?´ë? ?ˆëŠ”ì§€ ?•ì¸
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
            
            // SlotManager ì´ˆê¸°??            var slotManager = SlotManager.Instance;
            Debug.Log("[FixedCombat] SlotManager initialized");
            
            // ?ŒìŠ¤???Œë ˆ?´ì–´ ?ì„±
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
            
            // ?¸ë²¤? ë¦¬ ì´ˆê¸°??(null ë°©ì?)
            testPlayer.inventory = new System.Collections.Generic.List<string>();
            
            Debug.Log("[FixedCombat] Test player created for F3 testing");
        }
        
        void Update()
        {
            // F3 ?¤ëŠ” SimpleCombatStarterê°€ ì²˜ë¦¬ (??ë¡œë“œ)
            // if (Input.GetKeyDown(KeyCode.F3))
            // {
            //     Debug.Log("[FixedCombat] F3 pressed - Starting TEST combat");
            //     if (!isTestMode)
            //     {
            //         SetupTestCombat();
            //         isTestMode = true;
            //     }
            //     StartTestCombat();
            // }
            
            if (Input.GetKeyDown(KeyCode.F5))
            {
                Debug.Log("[FixedCombat] F5 pressed - Ending TEST combat");
                if (combatUI != null)
                    combatUI.ShowCombatPanel(false);
            }
            
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                DebugCombatState();
            }
        }
        
        void StartTestCombat()
        {
            // ?¤ë¥¸ ?˜ëª»???œìŠ¤?œë“¤ ?¤ì‹œ ë¹„í™œ?±í™”
            DisableWrongCombatSystems();
            
            // CardCombatSystem ?ì„±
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
            
            // ?œìŠ¤??ì´ˆê¸°??            combatSystem.Initialize(testPlayer, null);
            
            // ?ŒìŠ¤??ëª¬ìŠ¤??            var testMonster = new Monster
            {
                name = "?ŒìŠ¤??ê³ ë¸”ë¦?,
                hp = 30,
                currentHP = 30,
                attack = 8,
                defense = 5,
                exp = 100,
                gold = 50
            };
            
            // ?„íˆ¬ ?œì‘
            combatSystem.StartCombat(testMonster);
            
            // UI ì´ˆê¸°??            combatUI.Initialize(combatSystem);
            
            // ì¹´ë“œ ?…ë°?´íŠ¸ ê°•ì œ ?¤í–‰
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
                
                // ?¬ë¡¯ ?íƒœ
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
            
            // ?¤ì œ ?„íˆ¬ ?íƒœ ?•ì¸ (Game.cs?ì„œ)
            var game = Game.Instance;
            if (game != null && game.cardCombatSystem != null)
            {
                Debug.Log("[FixedCombat] Game's combat system is also active");
            }
        }
    }
}
