// Version: v260 - P0 Complete Rework
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Sproject
{
    public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public CardInstance cardInstance;
        public CardCombatUI combatUI;
        private CardCombatSystem combatSystem;
        
        // UI 요소들
        public Image cardBackground;
        public Text cardNameText;
        public Text cardTypeIcon;
        public Text cardDescText;
        public CanvasGroup canvasGroup;
        
        // 드래그 상태
        private Transform originalParent;
        private Vector2 originalPosition;
        private int originalSiblingIndex;
        private Transform dragCanvas;
        private CardSlot previousSlot; // P0-01: 이전 슬롯 추적
        
        // 상태 플래그
        public bool IsDragging { get; private set; }
        private bool isInSlot = false;
        public bool IsInSlot => isInSlot;
        
        public void Initialize(CardInstance card, CardCombatUI ui)
        {
            cardInstance = card;
            combatUI = ui;
            combatSystem = ui?.combatSystem;
            
            // CanvasGroup 확인
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            
            // 카드 루트만 raycastTarget=ON
            var img = GetComponent<Image>();
            if (img != null)
                img.raycastTarget = true;
            
            // 모든 자식 Text/Image는 raycastTarget=OFF
            var childGraphics = GetComponentsInChildren<Graphic>(true);
            foreach (var graphic in childGraphics)
            {
                if (graphic.gameObject != gameObject)
                    graphic.raycastTarget = false;
            }
            
            UpdateVisuals();
        }
        
        public void SetDragCanvas(Transform canvas)
        {
            dragCanvas = canvas;
        }
        
        void UpdateVisuals()
        {
            if (cardBackground != null && cardInstance != null)
                cardBackground.color = cardInstance.cardData.GetCardColor();
            
            if (cardNameText != null && cardInstance != null)
                cardNameText.text = cardInstance.cardData.cardName;
            
            if (cardTypeIcon != null && cardInstance != null)
                cardTypeIcon.text = cardInstance.cardData.GetCardIcon();
            
            if (cardDescText != null && cardInstance != null)
                cardDescText.text = cardInstance.cardData.description;
        }
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            // P0-02 Fix: 잠금 상태 확인
            if (SlotManager.Instance != null && SlotManager.Instance.IsLocked())
            {
                Debug.LogWarning($"[CardView] LOCKED - Cannot drag during combat resolution");
                return;
            }
            
            if (IsDragging) return;
            
            IsDragging = true;
            
            // P0-01 Fix: 슬롯에서 드래그 시작 처리
            if (isInSlot && cardInstance.currentSlotIndex >= 0)
            {
                previousSlot = combatSystem?.playerSlots[cardInstance.currentSlotIndex];
                if (previousSlot != null)
                {
                    Debug.Log($"[CardView] Dragging from slot {cardInstance.currentSlotIndex}");
                    previousSlot.placedCard = null;
                    previousSlot.UpdateVisual();
                }
            }
            
            // 원본 위치 저장
            originalParent = transform.parent;
            originalPosition = GetComponent<RectTransform>().anchoredPosition;
            originalSiblingIndex = transform.GetSiblingIndex();
            
            // DragLayer로 이동
            if (dragCanvas != null)
            {
                transform.SetParent(dragCanvas, true);
                transform.SetAsLastSibling();
            }
            
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = 0.8f;
            
            Debug.Log($"[CardView] BEGIN DRAG: {cardInstance.cardData.cardName}");
        }
        
        public void OnDrag(PointerEventData eventData)
        {
            if (!IsDragging) return;
            
            var rect = GetComponent<RectTransform>();
            rect.position = eventData.position;
        }
        
        public void OnEndDrag(PointerEventData eventData)
        {
            if (!IsDragging) return;
            
            IsDragging = false;
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            
            // P0-02 Fix: 잠금 상태 재확인
            if (SlotManager.Instance != null && SlotManager.Instance.IsLocked())
            {
                Debug.LogWarning("[CardView] LOCKED - Returning to previous position");
                ReturnToPreviousPosition();
                return;
            }
            
            // Raycast로 타겟 찾기
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            
            CardSlot targetSlot = null;
            foreach (var result in results)
            {
                var slot = result.gameObject.GetComponent<CardSlot>();
                if (slot != null && slot.slotType == SlotType.Player)
                {
                    targetSlot = slot;
                    break;
                }
            }
            
            bool placed = false;
            
            // P0-01 Fix: 교체/배치 처리
            if (targetSlot != null)
            {
                if (targetSlot == previousSlot)
                {
                    // 같은 슬롯으로 돌아감
                    targetSlot.placedCard = cardInstance;
                    cardInstance.currentSlotIndex = targetSlot.slotIndex;
                    MoveToSlot(targetSlot);
                    placed = true;
                    Debug.Log($"[CardView] Returned to same slot {targetSlot.slotIndex}");
                }
                else if (targetSlot.placedCard != null)
                {
                    // P0-01: 다른 카드와 교체
                    var existingCard = targetSlot.placedCard;
                    Debug.Log($"[CardView] SWAP: {cardInstance.cardData.cardName} <-> {existingCard.cardData.cardName}");
                    
                    // 기존 카드를 이전 슬롯이나 손패로
                    if (previousSlot != null)
                    {
                        // 서로 위치 교체
                        previousSlot.placedCard = existingCard;
                        existingCard.currentSlotIndex = previousSlot.slotIndex;
                        
                        // 기존 카드 뷰 찾아서 이동
                        if (combatUI != null)
                        {
                            combatUI.MoveCardToSlot(existingCard, previousSlot);
                        }
                    }
                    else
                    {
                        // 이전 슬롯이 없으면 손패로
                        existingCard.currentSlotIndex = -1;
                        if (combatUI != null)
                        {
                            combatUI.ReturnCardToHand(existingCard);
                        }
                    }
                    
                    // 새 카드를 타겟 슬롯에
                    targetSlot.placedCard = cardInstance;
                    cardInstance.currentSlotIndex = targetSlot.slotIndex;
                    MoveToSlot(targetSlot);
                    placed = true;
                }
                else
                {
                    // 빈 슬롯에 배치
                    targetSlot.placedCard = cardInstance;
                    cardInstance.currentSlotIndex = targetSlot.slotIndex;
                    MoveToSlot(targetSlot);
                    placed = true;
                    Debug.Log($"[CardView] Placed in empty slot {targetSlot.slotIndex}");
                }
                
                // 이전 슬롯 정리
                if (previousSlot != null && previousSlot != targetSlot)
                {
                    previousSlot.UpdateVisual();
                }
            }
            
            // 배치 실패 시 처리
            if (!placed)
            {
                if (previousSlot != null)
                {
                    // 원래 슬롯으로 복귀
                    previousSlot.placedCard = cardInstance;
                    cardInstance.currentSlotIndex = previousSlot.slotIndex;
                    MoveToSlot(previousSlot);
                    Debug.Log($"[CardView] Returned to previous slot {previousSlot.slotIndex}");
                }
                else
                {
                    // 손패로 복귀
                    ReturnToHand();
                    Debug.Log("[CardView] Returned to hand");
                }
            }
            
            // UI 업데이트
            if (combatUI != null)
            {
                combatUI.UpdateBattleButton();
                combatUI.ValidateCardStates();
            }
            
            previousSlot = null;
            Debug.Log($"[CardView] END DRAG: {cardInstance.cardData.cardName} at slot {cardInstance.currentSlotIndex}");
        }
        
        void MoveToSlot(CardSlot slot)
        {
            transform.SetParent(slot.transform, false);
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            isInSlot = true;
            StartCoroutine(SnapToSlot());
        }
        
        void ReturnToPreviousPosition()
        {
            if (previousSlot != null)
            {
                previousSlot.placedCard = cardInstance;
                cardInstance.currentSlotIndex = previousSlot.slotIndex;
                MoveToSlot(previousSlot);
            }
            else
            {
                ReturnToHand();
            }
        }
        
        public void ReturnToHand()
        {
            isInSlot = false;
            cardInstance.currentSlotIndex = -1;
            transform.SetParent(originalParent, false);
            transform.SetSiblingIndex(originalSiblingIndex);
            GetComponent<RectTransform>().anchoredPosition = originalPosition;
        }
        
        public void MoveToHand(Transform handParent, Vector2 targetPos)
        {
            isInSlot = false;
            cardInstance.currentSlotIndex = -1;
            transform.SetParent(handParent, false);
            GetComponent<RectTransform>().anchoredPosition = targetPos;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }
        
        IEnumerator SnapToSlot()
        {
            var rect = GetComponent<RectTransform>();
            float time = 0;
            Vector2 startPos = rect.anchoredPosition;
            
            while (time < 0.2f)
            {
                time += Time.deltaTime;
                rect.anchoredPosition = Vector2.Lerp(startPos, Vector2.zero, time / 0.2f);
                yield return null;
            }
            
            rect.anchoredPosition = Vector2.zero;
        }
        
        public void OnPointerClick(PointerEventData eventData)
        {
            if (IsDragging) return;
            
            // P0-02 Fix: 잠금 확인
            if (SlotManager.Instance != null && SlotManager.Instance.IsLocked())
            {
                Debug.LogWarning("[CardView] LOCKED - Cannot click during combat");
                return;
            }
            
            // 우클릭: 슬롯에서 회수
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                if (isInSlot && cardInstance.currentSlotIndex >= 0)
                {
                    Debug.Log($"[CardView] Right-click return from slot {cardInstance.currentSlotIndex}");
                    
                    var slot = combatSystem?.playerSlots[cardInstance.currentSlotIndex];
                    if (slot != null)
                    {
                        slot.placedCard = null;
                        slot.UpdateVisual();
                    }
                    
                    combatUI?.ReturnCardToHand(cardInstance);
                }
                return;
            }
            
            // 좌클릭: 빠른 배치/회수
            if (isInSlot)
            {
                // 슬롯에서 회수
                if (cardInstance.currentSlotIndex >= 0)
                {
                    var slot = combatSystem?.playerSlots[cardInstance.currentSlotIndex];
                    if (slot != null)
                    {
                        slot.placedCard = null;
                        slot.UpdateVisual();
                    }
                    
                    combatUI?.ReturnCardToHand(cardInstance);
                    Debug.Log($"[CardView] Click return from slot {cardInstance.currentSlotIndex}");
                }
            }
            else
            {
                // 빈 슬롯에 빠른 배치
                for (int i = 0; i < 3; i++)
                {
                    var slot = combatSystem?.playerSlots[i];
                    if (slot != null && slot.placedCard == null)
                    {
                        slot.placedCard = cardInstance;
                        cardInstance.currentSlotIndex = i;
                        MoveToSlot(slot);
                        
                        combatUI?.UpdateBattleButton();
                        Debug.Log($"[CardView] Quick place to slot {i}");
                        break;
                    }
                }
            }
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (IsDragging || isInSlot) return;
            
            // 호버 효과
            transform.localScale = Vector3.one * 1.1f;
            transform.SetAsLastSibling();
        }
        
        public void OnPointerExit(PointerEventData eventData)
        {
            if (IsDragging) return;
            
            // 호버 해제
            transform.localScale = Vector3.one;
        }
    }
}