// Version: v151 - Updated to use DeckCombatSystem
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

#pragma warning disable CS0618 // Suppress obsolete warnings

namespace Sproject
{
    [ExecuteInEditMode]
    public class CombatSceneSetup : MonoBehaviour
    {
        [Header("Quick Test Setup")]
        [SerializeField] bool autoStartCombat = true;
        [SerializeField] bool skipToDeckCombat = true;
        
        void Start()
        {
            if (Application.isPlaying)
            {
                SetupExistingCombatSystem();
            }
        }
        
        [ContextMenu("Load Existing Combat UI")]
        public void SetupExistingCombatSystem()
        {
            // Find or create GameRoot
            var gameRoot = GameObject.Find("GameRoot");
            if (gameRoot == null)
            {
                gameRoot = new GameObject("GameRoot");
            }
            
            // Add Game component if missing
            var game = gameRoot.GetComponent<Game>();
            if (game == null)
            {
                game = gameRoot.AddComponent<Game>();
            }
            
            // Add UiRouter if missing
            var uiRouter = gameRoot.GetComponent<UiRouter>();
            if (uiRouter == null)
            {
                uiRouter = gameRoot.AddComponent<UiRouter>();
            }
            
            // Initialize systems
            if (Application.isPlaying)
            {
                // Create test player
                var player = new PlayerState
                {
                    name = "TestPlayer",
                    HP = 100,
                    MP = 50,
                    STR = 10,
                    DEX = 10,
                    INT = 10,
                    gold = 1000
                };
                
                // Create test monster
                var monster = new Monster
                {
                    id = "test_monster",
                    name = "?ŒìŠ¤??ê³ ë¸”ë¦?,
                    hp = 50,
                    currentHP = 50,
                    attack = 8,
                    defense = 5
                };
                
                // Force start combat
                if (skipToDeckCombat)
                {
                    var inventorySystem = new InventorySystem();
                    var battleSystem = new DeckCombatSystem(player, inventorySystem);
                    
                    // Get monster template if available
                    MonsterTemplate template = null;
                    if (KoreanMonsters.Templates != null && KoreanMonsters.Templates.ContainsKey("goblin"))
                    {
                        template = KoreanMonsters.Templates["goblin"];
                    }
                    
                    battleSystem.StartCombat(monster, template);
                    
                    // Show DeckCombatUI
                    var deckCombatUI = FindFirstObjectByType<DeckCombatUI>();
                    if (deckCombatUI == null)
                    {
                        var uiObj = new GameObject("DeckCombatUI");
                        deckCombatUI = uiObj.AddComponent<DeckCombatUI>();
                    }
                    deckCombatUI.InitializeCombat(battleSystem);
                    
                    Debug.Log("[CombatSceneSetup] Deck Combat UI loaded - You can now edit it!");
                }
            }
        }
        
#if UNITY_EDITOR
        [ContextMenu("Create UI Prefab from Current")]
        public void SaveCurrentUIAsPrefab()
        {
            var deckCombatUI = FindFirstObjectByType<DeckCombatUI>();
            if (deckCombatUI == null)
            {
                Debug.LogError("No DeckCombatUI found in scene!");
                return;
            }
            
            // Ensure folders exist
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/UI"))
                AssetDatabase.CreateFolder("Assets/Prefabs", "UI");
                
            string path = "Assets/Prefabs/UI/DeckCombatUI.prefab";
            
            // Save as prefab
            PrefabUtility.SaveAsPrefabAssetAndConnect(deckCombatUI.gameObject, path, InteractionMode.UserAction);
            
            Debug.Log($"DeckCombatUI saved as prefab at: {path}");
        }
#endif
    }
}