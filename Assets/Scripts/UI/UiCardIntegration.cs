// Version: v103 - UiCard Integration Adapter
using UnityEngine;
using UnityEngine.UI;
// using Tools.UI.Card; // Removed - namespace doesn't exist
using System.Collections.Generic;

namespace Sproject
{
    /// <summary>
    /// Adapter to integrate UiCard system with existing DeckCombatUI
    /// </summary>
    public class UiCardIntegration : MonoBehaviour
    {
        [Header("UiCard Prefabs")]
        [SerializeField] GameObject cardPrefab;
        [SerializeField] GameObject handZonePrefab;
        [SerializeField] GameObject battlefieldZonePrefab;
        
        [Header("Card Settings")]
        // [SerializeField] UiCardParameters cardParameters; // Type doesn't exist
        
        // Hand management
        private GameObject playerHand; // Changed from IUiPlayerHand
        private List<GameObject> activeCards = new List<GameObject>();
        
        // References
        private DeckCombatUI combatUI;
        private DeckCombatSystem combatSystem;
        
        void Awake()
        {
            combatUI = GetComponent<DeckCombatUI>();
            
            // Load prefabs if not assigned
            if (cardPrefab == null)
            {
                cardPrefab = Resources.Load<GameObject>("CardPrefabPure");
                if (cardPrefab == null)
                {
                    // Try loading from UiCardPrefabs folder
                    cardPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(
                        "Assets/UiCardPrefabs/CardPrefabPure.prefab");
                }
            }
            
            if (handZonePrefab == null)
            {
                handZonePrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(
                    "Assets/UiCardPrefabs/DropZoneHand.prefab");
            }
            
            if (battlefieldZonePrefab == null)
            {
                battlefieldZonePrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(
                    "Assets/UiCardPrefabs/DropZoneBattlefield.prefab");
            }
        }
        
        public void Initialize(DeckCombatSystem system)
        {
            combatSystem = system;
            SetupHandZone();
            SetupBattlefieldZone();
        }
        
        void SetupHandZone()
        {
            if (handZonePrefab == null) return;
            
            var canvas = GameObject.Find("Canvas");
            if (canvas == null) canvas = UIHelper.GetCanvas();
            
            // Create hand zone
            var handZone = Instantiate(handZonePrefab, canvas.transform);
            handZone.name = "PlayerHandZone";
            
            // Position at bottom of screen
            var rect = handZone.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0.1f, 0);
                rect.anchorMax = new Vector2(0.9f, 0.2f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }
            
            playerHand = handZone; // Store GameObject instead
            
            // Callbacks removed - interface doesn't exist
        }
        
        void SetupBattlefieldZone()
        {
            if (battlefieldZonePrefab == null) return;
            
            var canvas = GameObject.Find("Canvas");
            if (canvas == null) canvas = UIHelper.GetCanvas();
            
            // Create battlefield zone
            var battleZone = Instantiate(battlefieldZonePrefab, canvas.transform);
            battleZone.name = "BattlefieldZone";
            
            // Position in middle of screen
            var rect = battleZone.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0.2f, 0.35f);
                rect.anchorMax = new Vector2(0.8f, 0.65f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }
        }
        
        public GameObject CreateUiCard(CombatCard combatCard)
        {
            if (cardPrefab == null)
            {
                Debug.LogError("[UiCardIntegration] Card prefab not found!");
                return null;
            }
            
            var cardObj = Instantiate(cardPrefab);
            cardObj.name = combatCard.name;
            
            // Setup visual
            SetupCardVisual(cardObj, combatCard);
            
            // Add to hand
            if (playerHand != null && cardObj.transform.parent == null)
            {
                cardObj.transform.SetParent(playerHand.transform, false);
            }
            
            activeCards.Add(cardObj);
            
            return cardObj;
        }
        
        void SetupCardVisual(GameObject cardObj, CombatCard combatCard)
        {
            // Find text components
            var texts = cardObj.GetComponentsInChildren<Text>();
            foreach (var text in texts)
            {
                if (text.name.Contains("Name") || text.name.Contains("Title"))
                {
                    text.text = combatCard.name;
                }
                else if (text.name.Contains("Cost"))
                {
                    text.text = combatCard.energyCost.ToString();
                }
                else if (text.name.Contains("Attack") || text.name.Contains("Power"))
                {
                    text.text = combatCard.damage.ToString();
                }
                else if (text.name.Contains("Defense") || text.name.Contains("Health"))
                {
                    text.text = combatCard.defense.ToString();
                }
                else if (text.name.Contains("Description") || text.name.Contains("Text"))
                {
                    text.text = combatCard.description ?? "";
                }
            }
            
            // Set card color based on type
            var image = cardObj.GetComponent<Image>();
            if (image != null)
            {
                switch (combatCard.type)
                {
                case KoreanCardType.Attack:
                    image.color = new Color(0.8f, 0.2f, 0.2f, 1f);
                    break;
                case KoreanCardType.Defense:
                    image.color = new Color(0.2f, 0.4f, 0.8f, 1f);
                    break;
                case KoreanCardType.Heal:
                    image.color = new Color(0.2f, 0.8f, 0.2f, 1f);
                    break;
                case KoreanCardType.Crush:
                    image.color = new Color(0.8f, 0.8f, 0.2f, 1f);
                    break;
                default:
                image.color = new Color(0.3f, 0.3f, 0.3f, 1f);
                break;
                }
            }
        }
        
        // Card callbacks removed - interface doesn't exist
        
        public void DrawCards(List<CombatCard> cards)
        {
            foreach (var card in cards)
            {
                CreateUiCard(card);
            }
        }
        
        public void ClearHand()
        {
            foreach (var card in activeCards)
            {
                if (card != null)
                    Destroy(card);
            }
            activeCards.Clear();
        }
        
        void OnDestroy()
        {
            // Cleanup
            ClearHand();
        }
    }
}