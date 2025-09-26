// Version: v199 - CombatTestScene setup (fixed)
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
// using Tools.UI.Card; // Removed - namespace doesn't exist

namespace Sproject
{
    public class CombatTestController : MonoBehaviour
    {
        [Header("UI References")]
        // public UiPlayerHand playerHand; // Commented - type doesn't exist
        public GameObject playerHand;
        public Transform enemyArea;
        public Transform playerArea;
        public GameObject cardPrefab; // Direct reference to card prefab
        
        [Header("Test Settings")]
        public int initialCardCount = 5;
        public float cardSpacing = 1.5f;
        
        private List<GameObject> testCards = new List<GameObject>();
        
        void Start()
        {
            Debug.Log("[CombatTestController] Starting test scene...");
            
            // Find UI components
            if (playerHand == null)
            {
                playerHand = GameObject.Find("Hand");
            }
            
            // Find card prefab if not assigned
            if (cardPrefab == null)
            {
                // Try to load from resources
                cardPrefab = Resources.Load<GameObject>("CardPrefabPure");
                
                // Or load from assets
                if (cardPrefab == null)
                {
                    var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/UiCardPrefabs/CardPrefabPure.prefab");
                    if (prefab != null)
                        cardPrefab = prefab;
                }
            }
            
            // Create test cards
            StartCoroutine(InitializeTestCards());
        }
        
        IEnumerator InitializeTestCards()
        {
            yield return new WaitForSeconds(0.5f);
            
            Debug.Log("[CombatTestController] Creating test cards...");
            
            if (cardPrefab == null)
            {
                Debug.LogError("[CombatTestController] CardPrefab not found!");
                yield break;
            }
            
            // Create test cards
            for (int i = 0; i < initialCardCount; i++)
            {
                var cardObj = Instantiate(cardPrefab);
                cardObj.name = $"TestCard_{i}";
                
                // Setup card appearance
                var images = cardObj.GetComponentsInChildren<Image>();
                if (images.Length > 0)
                {
                    images[0].color = GetCardColor(i);
                }
                
                var texts = cardObj.GetComponentsInChildren<Text>();
                if (texts.Length > 0)
                {
                    texts[0].text = $"Card {i+1}";
                }
                
                // Add to hand
                // Add to hand parent if exists
                if (playerHand != null)
                {
                    cardObj.transform.SetParent(playerHand.transform);
                }
                
                testCards.Add(cardObj);
                yield return new WaitForSeconds(0.1f);
            }
            
            Debug.Log($"[CombatTestController] Created {testCards.Count} test cards");
        }
        
        Color GetCardColor(int index)
        {
            switch (index % 4)
            {
                case 0: return new Color(0.8f, 0.2f, 0.2f); // Red - Attack
                case 1: return new Color(0.2f, 0.4f, 0.8f); // Blue - Defense
                case 2: return new Color(0.8f, 0.8f, 0.2f); // Yellow - Heal
                default: return new Color(0.5f, 0.2f, 0.8f); // Purple - Special
            }
        }
        
        void Update()
        {
            // Test controls
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetCards();
            }
            
            if (Input.GetKeyDown(KeyCode.Space))
            {
                DrawNewCard();
            }
        }
        
        void ResetCards()
        {
            Debug.Log("[CombatTestController] Resetting cards...");
            
            foreach (var card in testCards)
            {
                if (card != null)
                    Destroy(card);
            }
            testCards.Clear();
            
            StartCoroutine(InitializeTestCards());
        }
        
        void DrawNewCard()
        {
            Debug.Log("[CombatTestController] Drawing new card...");
            
            if (cardPrefab == null)
                return;
            
            var cardObj = Instantiate(cardPrefab);
            cardObj.name = $"TestCard_{testCards.Count}";
            
            // Random color
            var images = cardObj.GetComponentsInChildren<Image>();
            if (images.Length > 0)
            {
                images[0].color = GetCardColor(Random.Range(0, 4));
            }
            
            var texts = cardObj.GetComponentsInChildren<Text>();
            if (texts.Length > 0)
            {
                texts[0].text = $"New {testCards.Count}";
            }
            
            // Add to hand
            // Add to hand parent if exists
            if (playerHand != null)
            {
                cardObj.transform.SetParent(playerHand.transform);
            }
            
            testCards.Add(cardObj);
        }
    }
}