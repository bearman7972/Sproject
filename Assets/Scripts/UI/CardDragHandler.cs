// Version: v147 - Card Drag & Drop System
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace Sproject
{
    public class CardDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
    {
        // Card info
        public CombatCard cardData;
        public int handIndex;
        
        // UI References
        private Canvas canvas;
        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private DeckCombatUI combatUI;
        
        // Drag state
        private Vector3 originalPosition;
        private Transform originalParent;
        private int originalSiblingIndex;
        private bool isDragging = false;
        
        // Visual feedback
        private Image cardImage;
        private Outline cardOutline;
        private Vector3 originalScale;
        
        // Slot detection
        private Transform currentHoveredSlot;
        private List<Transform> playerSlots = new List<Transform>();
        
        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
                
            cardImage = GetComponent<Image>();
            cardOutline = GetComponent<Outline>();
            if (cardOutline == null)
                cardOutline = gameObject.AddComponent<Outline>();
                
            originalScale = transform.localScale;
            
            // Find canvas
            canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                var canvasObj = GameObject.Find("Canvas");
                if (canvasObj != null)
                    canvas = canvasObj.GetComponent<Canvas>();
            }
            
            // Find combat UI
            var gameRoot = GameObject.Find("GameRoot");
            if (gameRoot != null)
                combatUI = gameRoot.GetComponent<DeckCombatUI>();
                
            // Find player slots
            FindPlayerSlots();
        }
        
        void FindPlayerSlots()
        {
            playerSlots.Clear();
            
            // Look for PlayerSlot0, PlayerSlot1, PlayerSlot2
            for (int i = 0; i < 3; i++)
            {
                var slotName = $"PlayerSlot{i}";
                var slotObj = GameObject.Find(slotName);
                if (slotObj != null)
                {
                    playerSlots.Add(slotObj.transform);
                    Debug.Log($"[CardDragHandler] Found slot: {slotName}");
                }
            }
            
            // Also check for CardSlot0, CardSlot1, CardSlot2 (alternative naming)
            if (playerSlots.Count == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    var slotName = $"CardSlot{i}";
                    var slotObj = GameObject.Find(slotName);
                    if (slotObj != null)
                    {
                        playerSlots.Add(slotObj.transform);
                        Debug.Log($"[CardDragHandler] Found card slot: {slotName}");
                    }
                }
            }
            
            Debug.Log($"[CardDragHandler] Total slots found: {playerSlots.Count}");
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!isDragging)
            {
                // Hover effect - slightly enlarge
                transform.localScale = originalScale * 1.1f;
                
                // Highlight outline
                if (cardOutline != null)
                {
                    cardOutline.effectColor = Color.yellow;
                    cardOutline.effectDistance = new Vector2(2, 2);
                }
            }
        }
        
        public void OnPointerExit(PointerEventData eventData)
        {
            if (!isDragging)
            {
                // Reset scale
                transform.localScale = originalScale;
                
                // Reset outline
                if (cardOutline != null)
                {
                    cardOutline.effectColor = Color.black;
                    cardOutline.effectDistance = new Vector2(1, 1);
                }
            }
        }
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            Debug.Log($"[CardDragHandler] Begin drag - Card: {cardData?.name ?? "Unknown"}");
            
            isDragging = true;
            
            // Store original state
            originalPosition = transform.position;
            originalParent = transform.parent;
            originalSiblingIndex = transform.GetSiblingIndex();
            
            // Make card transparent during drag
            canvasGroup.alpha = 0.7f;
            canvasGroup.blocksRaycasts = false;
            
            // v165: Move to DragLayer instead of Canvas
            var dragLayer = DragLayerManager.Instance;
            if (dragLayer != null)
            {
                dragLayer.MoveCardToDragLayer(transform);
            }
            else
            {
                // Fallback to canvas if DragLayer not available
                transform.SetParent(canvas.transform);
                transform.SetAsLastSibling();
            }
            
            // Enlarge slightly
            transform.localScale = originalScale * 1.15f;
            
            // Glow effect
            if (cardOutline != null)
            {
                cardOutline.effectColor = Color.cyan;
                cardOutline.effectDistance = new Vector2(3, 3);
            }
            
            // Re-find slots in case they were created dynamically
            if (playerSlots.Count == 0)
                FindPlayerSlots();
        }
        
        public void OnDrag(PointerEventData eventData)
        {
            // Follow mouse/touch
            rectTransform.position = eventData.position;
            
            // Check which slot we're hovering over
            Transform nearestSlot = GetNearestSlot(eventData.position);
            
            if (nearestSlot != currentHoveredSlot)
            {
                // Unhighlight previous slot
                if (currentHoveredSlot != null)
                {
                    HighlightSlot(currentHoveredSlot, false);
                }
                
                // Highlight new slot
                currentHoveredSlot = nearestSlot;
                if (currentHoveredSlot != null)
                {
                    HighlightSlot(currentHoveredSlot, true);
                }
            }
        }
        
        public void OnEndDrag(PointerEventData eventData)
        {
            Debug.Log($"[CardDragHandler] End drag - Card: {cardData?.name ?? "Unknown"}");
            
            isDragging = false;
            
            // Reset visual state
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            transform.localScale = originalScale;
            
            if (cardOutline != null)
            {
                cardOutline.effectColor = Color.black;
                cardOutline.effectDistance = new Vector2(1, 1);
            }
            
            // v165: Use GraphicRaycaster to find drop target
            var results = new List<RaycastResult>();
            var eventSystemData = new PointerEventData(EventSystem.current)
            {
                position = eventData.position
            };
            EventSystem.current.RaycastAll(eventSystemData, results);
            
            // Find valid slot from raycast results
            Transform targetSlot = null;
            foreach (var result in results)
            {
                if (result.gameObject.name.Contains("Slot") || 
                    result.gameObject.GetComponent<CardSlot>() != null)
                {
                    targetSlot = result.gameObject.transform;
                    break;
                }
            }
            
            // Alternative: use nearest slot if no raycast hit
            if (targetSlot == null)
            {
                targetSlot = GetNearestSlot(eventData.position);
            }
            
            if (targetSlot != null && IsValidSlot(targetSlot))
            {
                // Place card in slot
                PlaceCardInSlot(targetSlot);
                
                // Notify combat system
                if (combatUI != null)
                {
                    int slotIndex = GetSlotIndex(targetSlot);
                    Debug.Log($"[CardDragHandler] Card placed in slot {slotIndex}");
                    
                    // TODO: Call combatSystem.PlaceCard(cardData, slotIndex)
                }
            }
            else
            {
                // Return to original position
                ReturnToHand();
            }
            
            // Unhighlight any slot
            if (currentHoveredSlot != null)
            {
                HighlightSlot(currentHoveredSlot, false);
                currentHoveredSlot = null;
            }
            
            // v165: Ensure DragLayer is empty
            var dragLayer = DragLayerManager.Instance;
            if (dragLayer != null && !dragLayer.IsEmpty())
            {
                Debug.LogWarning($"[v165] DragLayer not empty after drop! Cleaning up...");
                dragLayer.ClearDragLayer();
            }
        }
        
        Transform GetNearestSlot(Vector2 position)
        {
            Transform nearestSlot = null;
            float minDistance = 150f; // Maximum distance to consider "near"
            
            foreach (var slot in playerSlots)
            {
                if (slot == null) continue;
                
                float distance = Vector2.Distance(position, slot.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestSlot = slot;
                }
            }
            
            return nearestSlot;
        }
        
        bool IsValidSlot(Transform slot)
        {
            // Check if slot is empty (no other card)
            foreach (Transform child in slot)
            {
                if (child.GetComponent<CardDragHandler>() != null)
                {
                    // Slot already has a card
                    return false;
                }
            }
            
            return true;
        }
        
        void PlaceCardInSlot(Transform slot)
        {
            // Parent to slot
            transform.SetParent(slot);
            
            // Center in slot
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
            
            // Slightly smaller to fit in slot
            transform.localScale = originalScale * 0.9f;
            
            // Success feedback
            if (cardImage != null)
            {
                StartCoroutine(FlashColor(Color.green));
            }
            
            // Play sound effect (if available)
            var soundSystem = GameObject.FindFirstObjectByType<SoundSystem>();
            if (soundSystem != null)
            {
                // soundSystem.PlaySound("card_place");
            }
        }
        
        void ReturnToHand()
        {
            // Return to original parent
            transform.SetParent(originalParent);
            transform.SetSiblingIndex(originalSiblingIndex);
            
            // Reset position
            transform.position = originalPosition;
            transform.localScale = originalScale;
            
            // Failure feedback
            if (cardImage != null)
            {
                StartCoroutine(FlashColor(Color.red));
            }
        }
        
        // v165: Force return to hand (used by DragLayer cleanup)
        public void ForceReturnToHand()
        {
            if (originalParent != null)
            {
                transform.SetParent(originalParent);
                transform.SetSiblingIndex(originalSiblingIndex);
                transform.position = originalPosition;
                transform.localScale = originalScale;
                
                // Reset drag state
                isDragging = false;
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = true;
                
                Debug.Log($"[v165] Card force returned to hand: {name}");
            }
            else
            {
                Debug.LogWarning($"[v165] Cannot return card to hand - no original parent: {name}");
                Destroy(gameObject);
            }
        }
        
        void HighlightSlot(Transform slot, bool highlight)
        {
            var slotImage = slot.GetComponent<Image>();
            if (slotImage != null)
            {
                if (highlight)
                {
                    // Check if this is a critical slot
                    bool isCritical = IsCriticalSlot(slot);
                    
                    if (isCritical)
                    {
                        // Yellow glow for critical slot
                        slotImage.color = new Color(1f, 1f, 0.3f, 0.8f);
                    }
                    else
                    {
                        // Green glow for valid drop
                        slotImage.color = new Color(0.3f, 1f, 0.3f, 0.6f);
                    }
                }
                else
                {
                    // Reset to original color
                    slotImage.color = new Color(0.4f, 0.4f, 0.5f, 0.6f);
                }
            }
        }
        
        bool IsCriticalSlot(Transform slot)
        {
            // Check if this slot has critical zone marker
            // For now, check by name or component
            return slot.name.Contains("Critical") || slot.GetComponent<CriticalSlotMarker>() != null;
        }
        
        int GetSlotIndex(Transform slot)
        {
            for (int i = 0; i < playerSlots.Count; i++)
            {
                if (playerSlots[i] == slot)
                    return i;
            }
            return -1;
        }
        
        System.Collections.IEnumerator FlashColor(Color flashColor)
        {
            if (cardImage == null) yield break;
            
            Color originalColor = cardImage.color;
            cardImage.color = flashColor;
            
            yield return new WaitForSeconds(0.2f);
            
            // Fade back to original
            float duration = 0.3f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                cardImage.color = Color.Lerp(flashColor, originalColor, elapsed / duration);
                yield return null;
            }
            
            cardImage.color = originalColor;
        }
        
        // Called when card is removed from hand
        public void OnRemoveFromHand()
        {
            // Disable dragging
            enabled = false;
            
            // Fade out animation
            if (canvasGroup != null)
            {
                StartCoroutine(FadeOut());
            }
        }
        
        System.Collections.IEnumerator FadeOut()
        {
            float duration = 0.5f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = 1f - (elapsed / duration);
                transform.localScale = originalScale * (1f - (elapsed / duration) * 0.5f);
                yield return null;
            }
            
            Destroy(gameObject);
        }
    }
    
    // Marker component for critical slots
    public class CriticalSlotMarker : MonoBehaviour
    {
        public int criticalTurn;
        public float criticalMultiplier = 1.5f;
        
        void Start()
        {
            // Add visual indicator
            var image = GetComponent<Image>();
            if (image != null)
            {
                // Add yellow tint
                image.color = new Color(1f, 0.9f, 0.3f, 0.4f);
            }
            
            // Add lightning icon or particle effect
            // TODO: Add visual effects
        }
    }
}
