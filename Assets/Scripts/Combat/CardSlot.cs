// Version: v204 - CardSlot with proper raycast handling
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Sproject
{
    public enum SlotType
    {
        Player,
        Monster
    }
    
    public class CardSlot : MonoBehaviour, IDropHandler, IPointerClickHandler
    {
        // Slot properties
        public int slotIndex { get; set; } // v208: public setter for initialization
        public SlotType slotType { get; private set; }
        public CardInstance placedCard { get; set; }
        
        // References
        private CardCombatSystem combatSystem;
        private CardCombatUI combatUI;
        private Image slotImage;
        
        // Visual
        private Color emptyColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        private Color occupiedColor = new Color(0.4f, 0.4f, 0.5f, 0.7f);
        private Color highlightColor = new Color(0.5f, 0.5f, 0.6f, 0.8f);
        
        public void Initialize(CardCombatSystem system, CardCombatUI ui, int index, SlotType type)
        {
            combatSystem = system;
            combatUI = ui;
            slotIndex = index;
            slotType = type;
            
            slotImage = GetComponent<Image>();
            if (slotImage == null)
                slotImage = gameObject.AddComponent<Image>();
            
            // v204 - CRITICAL: Slot must be able to receive raycasts
            slotImage.raycastTarget = true;
            slotImage.color = emptyColor;
        }
        
        public void OnDrop(PointerEventData eventData)
        {
            if (slotType != SlotType.Player) return;
            if (placedCard != null) return;
            
            // Get the dragged card
            var draggedCard = eventData.pointerDrag?.GetComponent<CardView>();
            if (draggedCard == null || draggedCard.cardInstance == null) return;
            
            Debug.Log($"[CardSlot] OnDrop slot {slotIndex}: {draggedCard.cardInstance.cardData.cardName}");
            
            // Request placement through UI
            combatUI.RequestPlaceCard(draggedCard.cardInstance, slotIndex);
        }
        
        public void OnPointerClick(PointerEventData eventData)
        {
            // Click on slot to remove card
            if (placedCard != null && slotType == SlotType.Player)
            {
                Debug.Log($"[CardSlot] Click to remove card from slot {slotIndex}");
                combatUI.OnSlotClicked(this);
            }
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (placedCard == null && slotType == SlotType.Player)
            {
                slotImage.color = highlightColor;
            }
        }
        
        public void OnPointerExit(PointerEventData eventData)
        {
            UpdateVisual();
        }
        
        public void UpdateVisual()
        {
            if (slotImage != null)
            {
                slotImage.color = placedCard != null ? occupiedColor : emptyColor;
            }
        }
        
        public void PlaceCard(CardInstance card)
        {
            if (card == null) return;
            placedCard = card;
            card.currentSlotIndex = slotIndex;
            UpdateVisual();
        }
        
        public void RemoveCard()
        {
            if (placedCard != null)
            {
                placedCard.currentSlotIndex = -1;
                placedCard = null;
            }
            UpdateVisual();
            
            // Remove any child cards
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i);
                if (child.GetComponent<CardView>() != null)
                {
                    Destroy(child.gameObject);
                }
            }
        }
        
        public void Clear()
        {
            RemoveCard();
        }
    }
}