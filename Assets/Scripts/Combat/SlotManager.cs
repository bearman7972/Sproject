// Version: v259 - P0 치명 버그 수정 완료
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

namespace Sproject
{
    public class SlotManager : MonoBehaviour
    {
        private static SlotManager instance;
        public static SlotManager Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("SlotManager");
                    instance = go.AddComponent<SlotManager>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }
        
        // Slot tracking
        private Dictionary<int, CardSlot> playerSlots = new Dictionary<int, CardSlot>();
        private Dictionary<int, CardSlot> monsterSlots = new Dictionary<int, CardSlot>();
        
        // P0-01 수정: 카드 회수 콜백 추가
        public System.Action<CardInstance> onCardReturnedToHand;
        
        // P0-03 수정: 전투 해결 중 잠금 상태
        private bool isLocked = false;
        
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }
        
        public void RegisterSlot(CardSlot slot)
        {
            if (slot.slotType == SlotType.Player)
            {
                playerSlots[slot.slotIndex] = slot;
            }
            else
            {
                monsterSlots[slot.slotIndex] = slot;
            }
        }
        
        // P0-03 수정: 잠금 상태 관리
        public void SetLocked(bool locked)
        {
            isLocked = locked;
            Debug.Log($"[SlotManager] Combat locked: {locked}");
        }
        
        public bool IsLocked()
        {
            return isLocked;
        }
        
        public bool TryPlaceCard(CardInstance card, CardSlot targetSlot)
        {
            if (card == null || targetSlot == null) return false;
            
            // P0-03 수정: 잠금 상태에서는 배치 불가
            if (isLocked)
            {
                Debug.LogWarning("[SlotManager] Cannot place card - combat is resolving!");
                return false;
            }
            
            // P0-01 수정: 타겟 슬롯에 이미 카드가 있으면 교체 처리
            if (targetSlot.placedCard != null)
            {
                var existingCard = targetSlot.placedCard;
                Debug.Log($"[SlotManager] Swapping {existingCard.cardData.cardName} with {card.cardData.cardName}");
                
                // 기존 카드를 손패로 반환
                targetSlot.placedCard = null;
                existingCard.currentSlotIndex = -1;
                onCardReturnedToHand?.Invoke(existingCard);
            }
            
            // P0-02 수정: 이전 슬롯 완전 정리
            if (card.currentSlotIndex >= 0)
            {
                var previousSlot = GetPlayerSlot(card.currentSlotIndex);
                if (previousSlot != null)
                {
                    previousSlot.placedCard = null;
                    previousSlot.UpdateVisual();
                    Debug.Log($"[SlotManager] Cleared previous slot {card.currentSlotIndex}");
                }
            }
            
            // 새 슬롯에 배치
            targetSlot.placedCard = card;
            card.currentSlotIndex = targetSlot.slotIndex;
            targetSlot.UpdateVisual();
            
            Debug.Log($"[SlotManager] Placed {card.cardData.cardName} in slot {targetSlot.slotIndex}");
            
            // P0-05 수정: 배치 후 유효성 재검증
            ValidateSlotStates();
            
            return true;
        }
        
        public bool TryRemoveCard(CardInstance card, CardSlot fromSlot)
        {
            if (card == null || fromSlot == null) return false;
            
            // P0-03 수정: 잠금 상태에서는 제거 불가
            if (isLocked)
            {
                Debug.LogWarning("[SlotManager] Cannot remove card - combat is resolving!");
                return false;
            }
            
            // P0-02 수정: 슬롯 상태 일치 검증
            if (fromSlot.placedCard != card)
            {
                Debug.LogError($"[SlotManager] Slot state mismatch! Slot has {fromSlot.placedCard?.cardData.cardName}, trying to remove {card.cardData.cardName}");
                return false;
            }
            
            fromSlot.placedCard = null;
            card.currentSlotIndex = -1;
            fromSlot.UpdateVisual();
            
            Debug.Log($"[SlotManager] Removed {card.cardData.cardName} from slot {fromSlot.slotIndex}");
            
            // P0-01 수정: 제거된 카드를 손패로 반환
            onCardReturnedToHand?.Invoke(card);
            
            // P0-05 수정: 제거 후 유효성 재검증
            ValidateSlotStates();
            
            return true;
        }
        
        // P0-02, P0-05 수정: 슬롯 상태 유효성 검증
        public void ValidateSlotStates()
        {
            int validCount = 0;
            bool hasGhostSlot = false;
            
            foreach (var kvp in playerSlots)
            {
                var slot = kvp.Value;
                if (slot == null) continue;
                
                if (slot.placedCard != null)
                {
                    // 카드의 슬롯 인덱스와 실제 슬롯 인덱스 일치 확인
                    if (slot.placedCard.currentSlotIndex != slot.slotIndex)
                    {
                        Debug.LogError($"[SlotManager] Ghost slot detected! Slot {slot.slotIndex} has card with index {slot.placedCard.currentSlotIndex}");
                        hasGhostSlot = true;
                        
                        // 자동 수정
                        slot.placedCard.currentSlotIndex = slot.slotIndex;
                    }
                    validCount++;
                }
            }
            
            if (hasGhostSlot)
            {
                Debug.LogWarning("[SlotManager] Fixed ghost slot states");
            }
            
            Debug.Log($"[SlotManager] Validation: {validCount}/3 slots filled, Ghost slots: {hasGhostSlot}");
        }
        
        // P0-01 수정: 카드 교체 전용 메서드
        public bool TrySwapCard(CardInstance newCard, CardSlot targetSlot, out CardInstance oldCard)
        {
            oldCard = null;
            
            if (newCard == null || targetSlot == null) return false;
            if (isLocked) return false;
            
            // 기존 카드 보관
            oldCard = targetSlot.placedCard;
            
            // 새 카드의 이전 슬롯 정리
            if (newCard.currentSlotIndex >= 0)
            {
                var previousSlot = GetPlayerSlot(newCard.currentSlotIndex);
                if (previousSlot != null)
                {
                    previousSlot.placedCard = null;
                    previousSlot.UpdateVisual();
                }
            }
            
            // 교체 실행
            targetSlot.placedCard = newCard;
            newCard.currentSlotIndex = targetSlot.slotIndex;
            targetSlot.UpdateVisual();
            
            // 기존 카드 인덱스 초기화
            if (oldCard != null)
            {
                oldCard.currentSlotIndex = -1;
            }
            
            ValidateSlotStates();
            
            return true;
        }
        
        public CardSlot GetPlayerSlot(int index)
        {
            return playerSlots.TryGetValue(index, out var slot) ? slot : null;
        }
        
        public CardSlot GetMonsterSlot(int index)
        {
            return monsterSlots.TryGetValue(index, out var slot) ? slot : null;
        }
        
        public void ResetAllSlots()
        {
            // P0-03 수정: 리셋 시에도 잠금 확인
            if (isLocked)
            {
                Debug.LogWarning("[SlotManager] Cannot reset - combat is resolving!");
                return;
            }
            
            foreach (var slot in playerSlots.Values)
            {
                if (slot != null)
                {
                    if (slot.placedCard != null)
                    {
                        slot.placedCard.currentSlotIndex = -1;
                    }
                    slot.placedCard = null;
                    slot.UpdateVisual();
                }
            }
            
            foreach (var slot in monsterSlots.Values)
            {
                if (slot != null)
                {
                    if (slot.placedCard != null)
                    {
                        slot.placedCard.currentSlotIndex = -1;
                    }
                    slot.placedCard = null;
                    slot.UpdateVisual();
                }
            }
            
            Debug.Log("[SlotManager] All slots reset");
        }
        
        public int GetPlacedCardCount(SlotType type)
        {
            int count = 0;
            var slots = type == SlotType.Player ? playerSlots : monsterSlots;
            
            foreach (var slot in slots.Values)
            {
                if (slot != null && slot.placedCard != null)
                {
                    // P0-02 수정: 유령 슬롯 체크
                    if (slot.placedCard.currentSlotIndex == slot.slotIndex)
                    {
                        count++;
                    }
                    else
                    {
                        Debug.LogWarning($"[SlotManager] Ghost card detected in slot {slot.slotIndex}");
                    }
                }
            }
            
            return count;
        }
        
        // P0-05 수정: 강화된 유효성 검증
        public bool AreAllPlayerSlotsFilled()
        {
            if (playerSlots.Count != 3) return false;
            
            int filledCount = 0;
            foreach (var slot in playerSlots.Values)
            {
                if (slot != null && slot.placedCard != null)
                {
                    // 유령 슬롯이 아닌지 확인
                    if (slot.placedCard.currentSlotIndex == slot.slotIndex)
                    {
                        filledCount++;
                    }
                }
            }
            
            bool isValid = filledCount == 3;
            Debug.Log($"[SlotManager] Slot validation: {filledCount}/3 filled, Valid: {isValid}");
            
            return isValid;
        }
        
        // P0-02 수정: 슬롯 상태 디버그 출력
        public void DebugSlotStates()
        {
            Debug.Log("[SlotManager] === Slot States ===");
            foreach (var kvp in playerSlots)
            {
                var slot = kvp.Value;
                if (slot == null)
                {
                    Debug.Log($"  Slot {kvp.Key}: NULL");
                }
                else if (slot.placedCard == null)
                {
                    Debug.Log($"  Slot {kvp.Key}: EMPTY");
                }
                else
                {
                    Debug.Log($"  Slot {kvp.Key}: {slot.placedCard.cardData.cardName} (idx:{slot.placedCard.currentSlotIndex})");
                }
            }
        }
    }
}