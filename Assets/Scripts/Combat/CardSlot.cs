// Version: v260 - P0 Complete Fix - CardSlot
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
    
    public class CardSlot : MonoBehaviour, IDropHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        // Slot properties
        public int slotIndex { get; set; }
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
        private Color lockedColor = new Color(0.2f, 0.2f, 0.2f, 0.7f);
        
        public void Initialize(CardCombatSystem system, CardCombatUI ui, int index, SlotType type)
        {
            combatSystem = system;
            combatUI = ui;
            slotIndex = index;
            slotType = type;
            
            slotImage = GetComponent<Image>();
            if (slotImage == null)
                slotImage = gameObject.AddComponent<Image>();
            
            // CRITICAL: Slot must be able to receive raycasts
            slotImage.raycastTarget = true;
            slotImage.color = emptyColor;
            
            // P0 Fix: Register with SlotManager
            if (SlotManager.Instance != null)
            {
                SlotManager.Instance.RegisterSlot(this);
            }
        }
        
        public void OnDrop(PointerEventData eventData)
        {
            // P0-02 Fix: Check if locked
            if (SlotManager.Instance != null && SlotManager.Instance.IsLocked())
            {
                Debug.LogWarning($"[CardSlot] Slot {slotIndex} is locked!");
                return;
            }
            
            if (slotType != SlotType.Player) return;
            
            // Get the dragged card
            var draggedCard = eventData.pointerDrag?.GetComponent<CardView>();
            if (draggedCard == null || draggedCard.cardInstance == null) return;
            
            Debug.Log($"[CardSlot] OnDrop slot {slotIndex}: {draggedCard.cardInstance.cardData.cardName}");
            
            // P0-01 Fix: Handle swap if slot is occupied
            if (placedCard != null)
            {
                Debug.Log($"[CardSlot] Slot {slotIndex} occupied, swapping cards");
                CardInstance oldCard = placedCard;
                
                // Use SlotManager for proper swap
                if (SlotManager.Instance != null)
                {
                    CardInstance swappedCard;
                    if (SlotManager.Instance.TrySwapCard(draggedCard.cardInstance, this, out swappedCard))
                    {
                        // Return old card to hand
                        if (swappedCard != null)
                        {
                            combatUI.OnCardReturnedToHand(swappedCard);
                        }
                    }
                }
            }
            else
            {
                // Empty slot - normal placement
                combatUI.RequestPlaceCard(draggedCard.cardInstance, slotIndex);
            }
        }
        
        public void OnPointerClick(PointerEventData eventData)
        {
            // P0-02 Fix: Check if locked
            if (SlotManager.Instance != null && SlotManager.Instance.IsLocked())
            {
                Debug.LogWarning($"[CardSlot] Cannot click - combat is resolving!");
                return;
            }
            
            // Right click or left click to remove card
            if (placedCard != null && slotType == SlotType.Player)
            {
                Debug.Log($"[CardSlot] Click to remove card from slot {slotIndex}");
                combatUI.OnSlotClicked(this);
            }
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            // P0-02 Fix: Don't highlight if locked
            if (SlotManager.Instance != null && SlotManager.Instance.IsLocked())
                return;
                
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
                // P0-02 Fix: Show locked state
                if (SlotManager.Instance != null && SlotManager.Instance.IsLocked())
                {
                    slotImage.color = lockedColor;
                }
                else
                {
                    slotImage.color = placedCard != null ? occupiedColor : emptyColor;
                }
            }
        }
        
        public void PlaceCard(CardInstance card)
        {
            if (card == null) return;
            
            // P0-01 Fix: Clear previous card completely
            if (placedCard != null && placedCard != card)
            {
                placedCard.currentSlotIndex = -1;
            }
            
            placedCard = card;
            card.currentSlotIndex = slotIndex;
            UpdateVisual();
            
            Debug.Log($"[CardSlot] Placed {card.cardData.cardName} in slot {slotIndex}");
        }
        
        public void RemoveCard()
        {
            if (placedCard != null)
            {
                var cardName = placedCard.cardData.cardName;
                placedCard.currentSlotIndex = -1;
                placedCard = null;
                Debug.Log($"[CardSlot] Removed {cardName} from slot {slotIndex}");
            }
            UpdateVisual();
            
            // P0-01 Fix: Properly remove child cards
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i);
                var view = child.GetComponent<CardView>();
                if (view != null)
                {
                    // Return to hand instead of destroying
                    if (combatUI != null && view.cardInstance != null)
                    {
                        combatUI.OnCardReturnedToHand(view.cardInstance);
                    }
                }
            }
        }
        
        public void Clear()
        {
            RemoveCard();
        }
    }
}