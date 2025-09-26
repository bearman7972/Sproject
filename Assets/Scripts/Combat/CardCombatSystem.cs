// Version: v153 - CardCombat Main System
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sproject
{
    public partial class CardCombatSystem : MonoBehaviour
    {
        // 전투 참가자
        public PlayerState player;
        public Monster currentMonster;
        public InventorySystem inventory;
        
        // 카드 시스템
        public List<CardInstance> playerHand = new List<CardInstance>();
        public List<CardInstance> monsterHand = new List<CardInstance>();
        public CardSlot[] playerSlots = new CardSlot[3];
        public CardSlot[] monsterSlots = new CardSlot[3];
        public CardSlot criticalSlot; // 크리티컬 존
        public int criticalSlotIndex = -1; // 크리티컬 슬롯 위치 (0~2)
        
        // 덱 시스템
        public List<CombatCardData> playerDeck = new List<CombatCardData>();
        public int deckSize = 3; // 기본 3장, 최대 7장
        
        // 전투 상태
        public bool isInCombat = false;
        public int currentTurn = 0;
        public Action<Monster, bool> onCombatEnd;
        
        // v165: Additional fields for state management
        public CombatState currentState = CombatState.Ready;
        public int currentEnergy = 0;
        public int maxEnergy = 3;
        public MonsterTemplate monsterTemplate;
        public bool isPlayerTurn = true;
        
        // 전투 매트릭스 결과
        public enum CombatResult
        {
            PlayerWin,
            MonsterWin,
            Draw,
            Evaded,
            Blocked
        }
        
        // v165: Initialize method instead of constructor
        public void Initialize(PlayerState p, InventorySystem inv)
        {
            player = p;
            inventory = inv;
            InitializeDefaultDeck();
        }
        
        // 기본 덱 초기화
        void InitializeDefaultDeck()
        {
            // 기본 카드 3장 생성
            var attackCard = new CombatCardData
            {
                cardId = "basic_attack",
                cardName = "공격",
                cardType = CombatCardType.Attack,
                description = "적에게 10의 데미지를 입힌다",
                baseDamage = 10
            };
            
            var defenseCard = new CombatCardData
            {
                cardId = "basic_defense",
                cardName = "방어",
                cardType = CombatCardType.Defense,
                description = "적의 공격을 막아낸다",
                baseDefense = 8
            };
            
            var evadeCard = new CombatCardData
            {
                cardId = "basic_evade",
                cardName = "회피",
                cardType = CombatCardType.Evade,
                description = "60% 확률로 공격을 회피한다",
                evadeChance = 0.6f
            };
            
            playerDeck.Add(attackCard);
            playerDeck.Add(defenseCard);
            playerDeck.Add(evadeCard);
            
            // 전투력에 따라 덱 크기 증가
            int combatPower = player.STR + player.DEX;
            if (combatPower > 20) deckSize = 4;
            if (combatPower > 40) deckSize = 5;
            if (combatPower > 60) deckSize = 6;
            if (combatPower > 80) deckSize = 7;
            
            Debug.Log($"[CardCombat] Deck size: {deckSize} (Combat Power: {combatPower})");
        }
        
        // 전투 시작
        public void StartCombat(Monster monster)
        {
            if (isInCombat)
            {
                Debug.LogWarning("[CardCombat] Already in combat!");
                return;
            }
            
            currentMonster = monster;
            // currentHP 초기화
            if (currentMonster.currentHP <= 0)
                currentMonster.currentHP = currentMonster.hp;
            
            isInCombat = true;
            currentTurn = 0;
            
            Debug.Log($"[CardCombat] === Combat Start vs {monster.name} ===");
            Debug.Log($"[CardCombat] Player HP: {player.HP}/{20 + (player.CON / 3)}");
            Debug.Log($"[CardCombat] Monster HP: {monster.currentHP}/{monster.hp}");
            
            // 전투 데이터를 저장하고 CombatScene으로 전환
            PlayerPrefs.SetString("CombatMonsterName", monster.name);
            PlayerPrefs.SetInt("CombatMonsterHP", monster.currentHP);
            PlayerPrefs.SetInt("CombatMonsterMaxHP", monster.hp);
            PlayerPrefs.SetInt("CombatPlayerHP", player.HP);
            PlayerPrefs.SetString("PreviousScene", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            PlayerPrefs.Save();
            
            Debug.Log("[CardCombat] Loading CombatScene...");
            UnityEngine.SceneManagement.SceneManager.LoadScene("CombatScene");
            
            // 아래 코드는 씬 전환 후에는 실행되지 않음
            // SetupCriticalZone();
            // DrawCards();
            // GenerateMonsterCards();
        }
        
        // 크리티컬 존 설정 (스탯 기반)
        void SetupCriticalZone()
        {
            // 기본 확률
            float[] slotWeights = { 0.33f, 0.34f, 0.33f };
            
            // STR 20+ : 1번 슬롯 가중치 +20%
            if (player.STR >= 20)
            {
                slotWeights[0] += 0.2f;
                slotWeights[1] -= 0.1f;
                slotWeights[2] -= 0.1f;
            }
            
            // INT 20+ : 3번 슬롯 가중치 +20%
            if (player.INT >= 20)
            {
                slotWeights[2] += 0.2f;
                slotWeights[0] -= 0.1f;
                slotWeights[1] -= 0.1f;
            }
            
            // DEX 20+ : 중앙 슬롯 가중치 +15%
            if (player.DEX >= 20)
            {
                slotWeights[1] += 0.15f;
                slotWeights[0] -= 0.075f;
                slotWeights[2] -= 0.075f;
            }
            
            // 가중치 정규화
            float total = slotWeights[0] + slotWeights[1] + slotWeights[2];
            for (int i = 0; i < 3; i++)
                slotWeights[i] /= total;
            
            // 랜덤 선택
            float rand = UnityEngine.Random.value;
            float cumulative = 0;
            for (int i = 0; i < 3; i++)
            {
                cumulative += slotWeights[i];
                if (rand <= cumulative)
                {
                    criticalSlotIndex = i;
                    break;
                }
            }
            
            Debug.Log($"[CardCombat] Critical Zone at slot {criticalSlotIndex + 1} (Weights: {slotWeights[0]:P0}/{slotWeights[1]:P0}/{slotWeights[2]:P0})");
        }
        
        // 카드 뽑기
        public void DrawCards()
        {
            playerHand.Clear();
            
            // 덱에서 랜덤하게 카드 뽑기
            for (int i = 0; i < Mathf.Min(deckSize, playerDeck.Count); i++)
            {
                var randomCard = playerDeck[UnityEngine.Random.Range(0, playerDeck.Count)];
                var instance = new CardInstance(randomCard);
                playerHand.Add(instance);
            }
            
            Debug.Log($"[CardCombat] Drew {playerHand.Count} cards");
        }
        
        // 몬스터 카드 생성
        public void GenerateMonsterCards()
        {
            monsterHand.Clear();
            
            // 몬스터는 랜덤하게 3장 생성
            for (int i = 0; i < 3; i++)
            {
                var type = (CombatCardType)UnityEngine.Random.Range(0, 4);
                var card = new CombatCardData
                {
                    cardId = $"monster_{type}_{i}",
                    cardName = $"몬스터 {type}",
                    cardType = type,
                    baseDamage = currentMonster.attack,
                    baseDefense = currentMonster.defense
                };
                
                var instance = new CardInstance(card);
                monsterHand.Add(instance);
                
                // 몬스터 카드는 자동 배치
                if (i < monsterSlots.Length && monsterSlots[i] != null)
                {
                    monsterSlots[i].PlaceCard(instance);
                }
            }
            
            Debug.Log($"[CardCombat] Monster placed {monsterHand.Count} cards");
        }
        
        // 슬롯에서 카드 제거
        public void RemoveCardFromSlot(int slotIndex)
        {
            if (slotIndex >= 0 && slotIndex < playerSlots.Length && playerSlots[slotIndex] != null)
            {
                playerSlots[slotIndex].RemoveCard();
            }
        }
        
        // 전투 실행
        public void ExecuteBattle()
        {
            if (!isInCombat)
                return;
            
            Debug.Log($"[CardCombat] === Turn {currentTurn + 1} Battle Execute ===");
            
            // 각 슬롯별로 전투 해결
            for (int i = 0; i < 3; i++)
            {
                var playerCard = playerSlots[i]?.placedCard;
                var monsterCard = monsterSlots[i]?.placedCard;
                
                if (playerCard != null && monsterCard != null)
                {
                    ResolveCombat(playerCard, monsterCard, i == criticalSlotIndex); // 크리티컬 슬롯 체크
                }
                else if (playerCard != null && monsterCard == null)
                {
                    // 플레이어 카드만 있으면 직접 데미지
                    ApplyDirectDamage(playerCard, true, i == criticalSlotIndex);
                }
                else if (monsterCard != null && playerCard == null)
                {
                    // 몬스터 카드만 있으면 직접 데미지
                    ApplyDirectDamage(monsterCard, false, i == criticalSlotIndex);
                }
            }
            
            // 전투 종료 체크
            if (CheckCombatEnd())
            {
                EndCombat();
            }
            else
            {
                // 다음 턴 준비
                NextTurn();
            }
        }
        
        // 카드 충돌 해결
        void ResolveCombat(CardInstance playerCard, CardInstance monsterCard, bool isCritical)
        {
            var pType = playerCard.cardData.cardType;
            var mType = monsterCard.cardData.cardType;
            
            // DEX 기반 크리티컬 확률 증가
            float critChance = isCritical ? 1.0f : 0.0f;
            if (isCritical && player.DEX >= 20)
                critChance = 1.15f; // 15% 추가 보너스
            
            float critMultiplier = isCritical ? (2.0f * critChance) : 1.0f;
            
            Debug.Log($"[CardCombat] {pType} vs {mType} (Critical: {isCritical})");
            
            // 카드 타입별 상성 처리
            if (pType == CombatCardType.Attack && mType == CombatCardType.Attack)
            {
                // 공격 vs 공격 = 상쇄 (50% 데미지)
                int pDamage = Mathf.RoundToInt(playerCard.cardData.baseDamage * 0.5f * critMultiplier);
                int mDamage = Mathf.RoundToInt(monsterCard.cardData.baseDamage * 0.5f);
                currentMonster.currentHP -= pDamage;
                player.HP -= mDamage;
                Debug.Log($"[CardCombat] Clash! Player deals {pDamage}, takes {mDamage}");
            }
            else if (pType == CombatCardType.Attack && mType == CombatCardType.Defense)
            {
                // 공격 vs 방어 = 방어 성공
                Debug.Log($"[CardCombat] Monster blocked!");
            }
            else if (pType == CombatCardType.Attack && mType == CombatCardType.Evade)
            {
                // 공격 vs 회피 = 60% 회피율
                if (UnityEngine.Random.value > 0.6f)
                {
                    int damage = Mathf.RoundToInt(playerCard.cardData.baseDamage * critMultiplier);
                    currentMonster.currentHP -= damage;
                    Debug.Log($"[CardCombat] Hit through evade! {damage} damage");
                }
                else
                {
                    Debug.Log($"[CardCombat] Monster evaded!");
                }
            }
            else if (pType == CombatCardType.Defense && mType == CombatCardType.Attack)
            {
                // 방어 vs 공격 = 방어 성공
                Debug.Log($"[CardCombat] Player blocked!");
            }
            else if (pType == CombatCardType.Evade && mType == CombatCardType.Attack)
            {
                // 회피 vs 공격 = 60% 회피 성공
                if (UnityEngine.Random.value > 0.6f)
                {
                    int damage = monsterCard.cardData.baseDamage;
                    player.HP -= damage;
                    Debug.Log($"[CardCombat] Monster hit through evade! {damage} damage");
                }
                else
                {
                    Debug.Log($"[CardCombat] Player evaded!");
                }
            }
            else if (pType == CombatCardType.Special || mType == CombatCardType.Special)
            {
                // 특수 카드는 우선 효과
                Debug.Log($"[CardCombat] Special effect activated!");
                // TODO: 특수 효과 구현
            }
            else
            {
                // 나머지는 무승부
                Debug.Log($"[CardCombat] Stalemate!");
            }
        }
        
        // 직접 데미지 적용
        void ApplyDirectDamage(CardInstance card, bool isPlayerCard, bool isCritical)
        {
            float critMultiplier = isCritical ? 2.0f : 1.0f;
            
            if (card.cardData.cardType == CombatCardType.Attack)
            {
                int damage = Mathf.RoundToInt(card.cardData.baseDamage * critMultiplier);
                if (isPlayerCard)
                {
                    currentMonster.currentHP -= damage;
                    Debug.Log($"[CardCombat] Direct hit! Monster takes {damage}");
                }
                else
                {
                    player.HP -= damage;
                    Debug.Log($"[CardCombat] Direct hit! Player takes {damage}");
                }
            }
        }
        
        // 전투 종료 체크
        bool CheckCombatEnd()
        {
            return player.HP <= 0 || currentMonster.currentHP <= 0;
        }
        
        // 다음 턴
        public void NextTurn()
        {
            currentTurn++;
            
            // 슬롯 초기화
            foreach (var slot in playerSlots)
            {
                if (slot != null) slot.RemoveCard();
            }
            foreach (var slot in monsterSlots)
            {
                if (slot != null) slot.RemoveCard();
            }
            
            // 크리티컬 존 재배치
            SetupCriticalZone();
            
            // 새 카드 뽑기
            DrawCards();
            GenerateMonsterCards();
            
            Debug.Log($"[CardCombat] === Turn {currentTurn + 1} Start ===");
        }
        
        // 전투 종료
        public void EndCombat()
        {
            bool victory = player.HP > 0;
            
            Debug.Log($"[CardCombat] === Combat End - {(victory ? "Victory!" : "Defeat")} ===");
            Debug.Log($"[CardCombat] Final HP - Player: {player.HP}, Monster: {currentMonster.currentHP}");
            
            isInCombat = false;
            
            // 보상 처리
            if (victory)
            {
                player.exp += currentMonster.exp;
                player.gold += currentMonster.gold;
                Debug.Log($"[CardCombat] Rewards: {currentMonster.exp} EXP, {currentMonster.gold} Gold");
            }
            
            onCombatEnd?.Invoke(currentMonster, victory);
        }
    }
}
