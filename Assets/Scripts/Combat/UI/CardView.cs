// Version: v232 - CardView with Animations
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
        
        // 상태 플래그
        public bool IsDragging { get; private set; }
        private bool isInSlot = false;
        public bool IsInSlot => isInSlot;  // public getter 추가
        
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
            
            // A) 카드 루트만 raycastTarget=ON
            var img = GetComponent<Image>();
            if (img != null)
                img.raycastTarget = true;
            
            // A) 모든 자식 Text/Image는 raycastTarget=OFF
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
            if (isInSlot || IsDragging) return;
            
            IsDragging = true;
            
            // 원본 위치 저장
            originalParent = transform.parent;
            originalPosition = GetComponent<RectTransform>().anchoredPosition;
            originalSiblingIndex = transform.GetSiblingIndex();
            
            // B) DragLayer로 이동
            if (dragCanvas != null)
            {
                transform.SetParent(dragCanvas, true);
                transform.SetAsLastSibling();
            }
            
            // A) 드래그 시작 시 blocksRaycasts=false
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = 0.8f;
            
            Debug.Log($"[DRAG-BEGIN] blocks=false, parent={transform.parent.name}");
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
            
            // D) 단일 Raycast 판정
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
            
            // 슬롯 찾았으면 배치 시도
            if (targetSlot != null && targetSlot.placedCard == null)
            {
                if (SlotManager.Instance != null)
                {
                    placed = SlotManager.Instance.TryPlaceCard(cardInstance, targetSlot);
                }
                else
                {
                    // SlotManager 없으면 직접 배치
                    targetSlot.placedCard = cardInstance;
                    cardInstance.currentSlotIndex = targetSlot.slotIndex;
                    placed = true;
                }
                
                if (placed)
                {
                    // 슬롯에 배치
                    transform.SetParent(targetSlot.transform, false);
                    GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    isInSlot = true;
                    
                    // 슬롯 위치로 애니메이션
                    StartCoroutine(SnapToSlot());
                }
            }
            
            // 배치 실패 시 원위치
            if (!placed)
            {
                ReturnToHand();
            }
            
            // A) 드래그 종료 시 blocksRaycasts=true 복구
            canvasGroup.blocksRaycasts = true;
            
            // C) DragLayer 비우기 확인
            if (dragCanvas != null)
            {
                Debug.Log($"[DRAG-END] blocks=true, placed={placed}, dragChildren={dragCanvas.childCount}");
            }
        }
        
        public void ReturnToHand()
        {
            isInSlot = false;
            transform.SetParent(originalParent, false);
            transform.SetSiblingIndex(originalSiblingIndex);
            GetComponent<RectTransform>().anchoredPosition = originalPosition;
        }
        
        public void MoveToHand(Transform handParent, Vector2 targetPos)
        {
            isInSlot = false;
            transform.SetParent(handParent, false);
            GetComponent<RectTransform>().anchoredPosition = targetPos;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }
        
        IEnumerator SnapToSlot()
        {
            // 카드 플레이 애니메이션 사용
            yield return CardAnimator.PlayCardAnimation(transform, transform.parent, 0.4f);
        }
        
        public void OnPointerClick(PointerEventData eventData)
        {
            if (IsDragging) return;
            
            // 슬롯에 있는 카드 클릭 시 손패로 복귀
            if (isInSlot && combatUI != null)
            {
                Debug.Log($"[CardView] Removing card from slot");
                combatUI.RequestReturnCard(cardInstance);
                return;
            }
            
            // 손패의 카드 클릭 시 빈 슬롯에 빠른 배치
            if (!isInSlot && combatUI != null)
            {
                // 빈 슬롯 찾기
                for (int i = 0; i < 3; i++)
                {
                    var slot = combatSystem?.playerSlots[i];
                    if (slot != null && slot.placedCard == null)
                    {
                        Debug.Log($"[CardView] Quick place to slot {i}");
                        combatUI.RequestPlaceCard(cardInstance, i);
                        
                        // 슬롯으로 이동 애니메이션
                        transform.SetParent(slot.transform, false);
                        isInSlot = true;
                        StartCoroutine(SnapToSlot());
                        break;
                    }
                }
            }
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (IsDragging || isInSlot) return;
            
            // 애니메이션 호버 효과
            StopAllCoroutines();
            StartCoroutine(CardAnimator.HoverAnimation(transform, true));
            
            // 카드를 최상단으로
            transform.SetAsLastSibling();
        }
        
        public void OnPointerExit(PointerEventData eventData)
        {
            if (IsDragging) return;
            
            // 애니메이션 호버 해제
            StopAllCoroutines();
            StartCoroutine(CardAnimator.HoverAnimation(transform, false));
        }
    }
}