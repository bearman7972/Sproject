// Version: v89 - Improved Card UI System
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    public class ImprovedCardUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
    {
        [Header("Card Display")]
        public Image cardBackground;
        public Text cardNameText;
        public Text cardDescText;
        public Text cardCostText;
        public Image cardIcon;
        
        [Header("Animation Settings")]
        public float hoverScale = 1.1f;
        public float hoverDuration = 0.2f;
        public float dragAlpha = 0.7f;
        
        private RectTransform rectTransform;
        private Canvas canvas;
        private CanvasGroup canvasGroup;
        private Vector3 originalScale;
        private Vector2 originalPosition;
        private Transform originalParent;
        private int originalSiblingIndex;
        
        private bool isDragging = false;
        private bool isHovering = false;
        
        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvas = GetComponentInParent<Canvas>();
            
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            
            originalScale = transform.localScale;
        }
        
        // Hover effects
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!isDragging)
            {
                isHovering = true;
                StopAllCoroutines();
                StartCoroutine(AnimateScale(hoverScale));
                
                // Bring to front
                transform.SetAsLastSibling();
                
                // Show tooltip
                ShowCardTooltip();
            }
        }
        
        public void OnPointerExit(PointerEventData eventData)
        {
            if (!isDragging)
            {
                isHovering = false;
                StopAllCoroutines();
                StartCoroutine(AnimateScale(1f));
                
                // Hide tooltip
                HideCardTooltip();
            }
        }
        
        // Drag and drop
        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
            
            originalPosition = rectTransform.anchoredPosition;
            originalParent = transform.parent;
            originalSiblingIndex = transform.GetSiblingIndex();
            
            // Make card semi-transparent
            canvasGroup.alpha = dragAlpha;
            canvasGroup.blocksRaycasts = false;
            
            // Move to top layer
            transform.SetParent(canvas.transform);
            transform.SetAsLastSibling();
        }
        
        public void OnDrag(PointerEventData eventData)
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
            
            // Visual feedback for valid drop zones
            CheckValidDropZone(eventData.position);
        }
        
        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
            
            // Check if dropped on valid slot
            GameObject dropTarget = GetDropTarget(eventData);
            
            if (dropTarget != null && IsValidSlot(dropTarget))
            {
                // Place card in slot
                PlaceInSlot(dropTarget);
            }
            else
            {
                // Return to original position
                ReturnToHand();
            }
            
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }
        
        void PlaceInSlot(GameObject slot)
        {
            transform.SetParent(slot.transform);
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.localScale = Vector3.one;
            
            // Notify combat system
            var combatUI = FindFirstObjectByType<DeckCombatUI>();
            if (combatUI != null)
            {
                // Get slot index from name
                string slotName = slot.name;
                if (slotName.Contains("0")) PlaceCardInSlotIndex(0);
                else if (slotName.Contains("1")) PlaceCardInSlotIndex(1);
                else if (slotName.Contains("2")) PlaceCardInSlotIndex(2);
            }
            
            // Disable further dragging
            enabled = false;
        }
        
        void ReturnToHand()
        {
            transform.SetParent(originalParent);
            transform.SetSiblingIndex(originalSiblingIndex);
            
            StartCoroutine(AnimateReturn());
        }
        
        IEnumerator AnimateReturn()
        {
            float duration = 0.3f;
            float elapsed = 0;
            Vector2 startPos = rectTransform.anchoredPosition;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = t * t * (3f - 2f * t); // Smooth step
                
                rectTransform.anchoredPosition = Vector2.Lerp(startPos, originalPosition, t);
                yield return null;
            }
            
            rectTransform.anchoredPosition = originalPosition;
        }
        
        IEnumerator AnimateScale(float targetScale)
        {
            Vector3 startScale = transform.localScale;
            Vector3 endScale = originalScale * targetScale;
            
            float elapsed = 0;
            while (elapsed < hoverDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / hoverDuration;
                t = t * t * (3f - 2f * t); // Smooth step
                
                transform.localScale = Vector3.Lerp(startScale, endScale, t);
                yield return null;
            }
            
            transform.localScale = endScale;
        }
        
        GameObject GetDropTarget(PointerEventData eventData)
        {
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            
            foreach (var result in results)
            {
                if (result.gameObject != gameObject && 
                    result.gameObject.name.Contains("Slot"))
                {
                    return result.gameObject;
                }
            }
            
            return null;
        }
        
        bool IsValidSlot(GameObject slot)
        {
            // Check if slot is empty
            return slot.transform.childCount == 0 || 
                   (slot.transform.childCount == 1 && slot.transform.GetChild(0).name == "SlotLabel");
        }
        
        void CheckValidDropZone(Vector2 position)
        {
            // Visual feedback for valid drop zones
            var eventData = new PointerEventData(EventSystem.current) { position = position };
            var dropTarget = GetDropTarget(eventData);
            
            if (dropTarget != null && IsValidSlot(dropTarget))
            {
                // Highlight valid slot
                var slotImage = dropTarget.GetComponent<Image>();
                if (slotImage != null)
                {
                    slotImage.color = new Color(0.3f, 0.8f, 0.3f, 0.5f);
                }
            }
        }
        
        void PlaceCardInSlotIndex(int index)
        {
            // Implementation would connect to combat system
            Debug.Log($"Card placed in slot {index}");
        }
        
        void ShowCardTooltip()
        {
            // Show detailed card info
            if (TooltipSystem.Instance != null)
            {
                string tooltip = $"<b>{cardNameText.text}</b>\n{cardDescText.text}";
                TooltipSystem.Instance.ShowTooltip(tooltip, transform.position);
            }
        }
        
        void HideCardTooltip()
        {
            if (TooltipSystem.Instance != null)
            {
                TooltipSystem.Instance.HideTooltip();
            }
        }
        
        // Card fan layout
        public static void ArrangeCardsInFan(List<GameObject> cards, Transform container)
        {
            int count = cards.Count;
            if (count == 0) return;
            
            float fanAngle = 15f; // Degrees per card
            float maxAngle = Mathf.Min(fanAngle * count, 30f); // Max 30 degrees total
            float angleStep = count > 1 ? maxAngle / (count - 1) : 0;
            float startAngle = -maxAngle / 2;
            
            float cardSpacing = 80f;
            float xOffset = -(count - 1) * cardSpacing / 2;
            
            for (int i = 0; i < count; i++)
            {
                var card = cards[i];
                var rect = card.GetComponent<RectTransform>();
                
                // Position
                float x = xOffset + i * cardSpacing;
                float y = Mathf.Abs(x) * 0.05f; // Slight curve
                rect.anchoredPosition = new Vector2(x, y);
                
                // Rotation
                float angle = startAngle + i * angleStep;
                rect.localRotation = Quaternion.Euler(0, 0, angle);
                
                // Depth ordering
                card.transform.SetSiblingIndex(i);
            }
        }
    }
    
    // Card creation helper
    public static class CardUIFactory
    {
        public static GameObject CreateCard(Transform parent, CombatCard cardData)
        {
            GameObject cardObj = new GameObject($"Card_{cardData.id}");
            cardObj.transform.SetParent(parent, false);
            
            var rect = cardObj.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100, 140);
            
            // Background
            var bg = cardObj.AddComponent<Image>();
            bg.color = GetCardColor(cardData.type);
            
            // Add improved behavior
            var improvedUI = cardObj.AddComponent<ImprovedCardUI>();
            improvedUI.cardBackground = bg;
            
            // Card frame
            var frame = new GameObject("Frame");
            frame.transform.SetParent(cardObj.transform, false);
            var frameRect = frame.AddComponent<RectTransform>();
            frameRect.anchorMin = Vector2.zero;
            frameRect.anchorMax = Vector2.one;
            frameRect.offsetMin = new Vector2(2, 2);
            frameRect.offsetMax = new Vector2(-2, -2);
            
            var frameImg = frame.AddComponent<Image>();
            frameImg.color = new Color(0, 0, 0, 0);
            frameImg.raycastTarget = false;
            
            var outline = frame.AddComponent<Outline>();
            outline.effectColor = new Color(0.8f, 0.7f, 0.5f, 1f);
            outline.effectDistance = new Vector2(2, 2);
            
            // Icon area
            var iconArea = new GameObject("IconArea");
            iconArea.transform.SetParent(cardObj.transform, false);
            var iconRect = iconArea.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.2f, 0.5f);
            iconRect.anchorMax = new Vector2(0.8f, 0.85f);
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;
            
            var iconText = iconArea.AddComponent<Text>();
            iconText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            iconText.text = cardData.icon;
            iconText.fontSize = 36;
            iconText.alignment = TextAnchor.MiddleCenter;
            iconText.color = Color.white;
            
            // Name
            var nameObj = new GameObject("Name");
            nameObj.transform.SetParent(cardObj.transform, false);
            var nameRect = nameObj.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0.1f, 0.35f);
            nameRect.anchorMax = new Vector2(0.9f, 0.5f);
            nameRect.offsetMin = Vector2.zero;
            nameRect.offsetMax = Vector2.zero;
            
            var nameText = nameObj.AddComponent<Text>();
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameText.text = cardData.name;
            nameText.fontSize = 12;
            nameText.alignment = TextAnchor.MiddleCenter;
            nameText.fontStyle = FontStyle.Bold;
            nameText.color = Color.white;
            improvedUI.cardNameText = nameText;
            
            // Stats
            var statsObj = new GameObject("Stats");
            statsObj.transform.SetParent(cardObj.transform, false);
            var statsRect = statsObj.AddComponent<RectTransform>();
            statsRect.anchorMin = new Vector2(0.1f, 0.05f);
            statsRect.anchorMax = new Vector2(0.9f, 0.35f);
            statsRect.offsetMin = Vector2.zero;
            statsRect.offsetMax = Vector2.zero;
            
            var statsText = statsObj.AddComponent<Text>();
            statsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            
            string stats = "";
            if (cardData.damage > 0)
                stats += $"<color=#FF6B6B>ATK: {cardData.damage}</color>\n";
            if (cardData.defense > 0)
                stats += $"<color=#4ECDC4>DEF: {cardData.defense}</color>\n";
            stats += $"<color=#FFE66D>{(cardData.successRate * 100):F0}%</color>";
            
            statsText.text = stats;
            statsText.fontSize = 10;
            statsText.alignment = TextAnchor.MiddleCenter;
            statsText.supportRichText = true;
            improvedUI.cardDescText = statsText;
            
            return cardObj;
        }
        
        static Color GetCardColor(KoreanCardType type)
        {
            switch (type)
            {
                case KoreanCardType.Attack:
                    return new Color(0.8f, 0.2f, 0.2f, 1f);
                case KoreanCardType.Defense:
                    return new Color(0.2f, 0.4f, 0.8f, 1f);
                case KoreanCardType.Evade:
                    return new Color(0.2f, 0.8f, 0.4f, 1f);
                case KoreanCardType.Magic:
                    return new Color(0.6f, 0.2f, 0.8f, 1f);
                case KoreanCardType.Heal:
                    return new Color(0.4f, 0.8f, 0.4f, 1f);
                default:
                    return new Color(0.3f, 0.3f, 0.4f, 1f);
            }
        }
    }
}
