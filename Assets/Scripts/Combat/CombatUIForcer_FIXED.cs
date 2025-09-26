// Version: v246 - RESTORED
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

namespace Sproject
{
    public class CombatUIForcer : MonoBehaviour
    {
        private static CombatUIForcer instance;
        
        // Slot and card tracking
        private GameObject[] playerSlots = new GameObject[3];
        private GameObject[] placedCards = new GameObject[3];
        private System.Collections.Generic.List<GameObject> handCards = new System.Collections.Generic.List<GameObject>();
        private Button battleButton;
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OnSceneLoaded()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
            
            if (SceneManager.GetActiveScene().name == "CombatScene")
            {
                Debug.Log("[CombatUIV246] Using new GDD-based combat system");
                InitializeGDDCombatSystem();
            }
        }
        
        static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "CombatScene")
            {
                Debug.Log("[CombatUIV246] CombatScene loaded");
                InitializeGDDCombatSystem();
            }
        }
        
        static void InitializeGDDCombatSystem()
        {
            Debug.Log("[CombatUIV246] Initializing GDD Combat System");
            
            var combatManager = FindFirstObjectByType<CombatSceneManager>();
            
            if (combatManager == null)
            {
                var go = GameObject.Find("CombatSceneManager");
                if (go == null)
                {
                    go = new GameObject("CombatSceneManager");
                }
                combatManager = go.AddComponent<CombatSceneManager>();
            }
        }
        
        void TryPlaceCardInSlot(GameObject card, int cardIndex)
        {
            for (int i = 0; i < 3; i++)
            {
                if (placedCards[i] == card)
                {
                    Debug.Log("[Combat] Card already placed");
                    return;
                }
            }
            
            for (int i = 0; i < 3; i++)
            {
                if (placedCards[i] == null)
                {
                    PlaceCardInSlot(card, i);
                    break;
                }
            }
        }
        
        void PlaceCardInSlot(GameObject card, int slotIndex)
        {
            Debug.Log($"[Combat] Placing card in slot {slotIndex}");
            
            placedCards[slotIndex] = card;
            
            card.transform.SetParent(playerSlots[slotIndex].transform);
            var rect = card.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.1f, 0.1f);
            rect.anchorMax = new Vector2(0.9f, 0.75f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
            
            CheckReadyForBattle();
        }
        
        void CheckReadyForBattle()
        {
            int placedCount = 0;
            for (int i = 0; i < 3; i++)
            {
                if (placedCards[i] != null) placedCount++;
            }
            
            Debug.Log($"[Combat] Cards placed: {placedCount}/3");
            
            if (battleButton != null)
            {
                battleButton.interactable = (placedCount == 3);
            }
        }
    }
}