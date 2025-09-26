// Version: v140 - GDD 기반 3슬롯 카드 전투 시스템
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Sproject
{
    /// <summary>
    /// GDD 기반 3슬롯 카드 전투 시스템
    /// - 3슬롯 카드 배치
    /// - 크리티컬 존
    /// - CP 격차 보정
    /// </summary>
    public class ThreeSlotCombatSystem : MonoBehaviour
    {
        private static ThreeSlotCombatSystem instance;
        public static ThreeSlotCombatSystem Instance => instance;
        
        // 카드 타입
        public enum CardType
        {
            Attack,  // 공격 (빨강)
            Defense, // 방어 (파랑)
            Evade,   // 회피 (초록)
            Special  // 특수 (노랑)
        }
        
        // 전투 상태
        private bool isInCombat = false;
        private int playerHP = 20;
        private int playerMaxHP = 20;
        private int monsterHP = 30;
        private int monsterMaxHP = 30;
        private int playerCP = 10;
        private int monsterCP = 15;
        private int currentTurn = 0;
        
        // 플레이어 스탯
        private int STR = 5;
        private int DEX = 5;
        private int INT = 5;
        
        // UI 요소들
        private GameObject combatCanvas;
        private GameObject combatPanel;
        private List<GameObject> playerSlots = new List<GameObject>();
        private List<GameObject> monsterSlots = new List<GameObject>();
        private List<GameObject> playerHand = new List<GameObject>();
        private List<CardType> playerDeck = new List<CardType>();
        private List<CardType> monsterDeck = new List<CardType>();
        
        // 슬롯에 배치된 카드
        private CardType?[] playerSlotCards = new CardType?[3];
        private CardType?[] monsterSlotCards = new CardType?[3];
        
        // 크리티컬 존
        private int criticalSlotIndex = -1;
        
        // UI 텍스트
        private TextMeshProUGUI playerHPText;
        private TextMeshProUGUI monsterHPText;
        private TextMeshProUGUI turnText;
        private TextMeshProUGUI criticalZoneText;
        
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            Debug.Log("[3SlotCombat] System initialized");
        }
        
        void Update()
        {
            // F3: 전투 시작
            if (Input.GetKeyDown(KeyCode.F3))
            {
                if (!isInCombat)
                {
                    StartCombat();
                }
                else
                {
                    Debug.Log("[3SlotCombat] Already in combat");
                }
            }
            
            // F5: 전투 종료
            if (Input.GetKeyDown(KeyCode.F5) && isInCombat)
            {
                EndCombat();
            }
        }
        
        public void StartCombat()
        {
            if (isInCombat) return;
            
            Debug.Log("[3SlotCombat] === STARTING 3-SLOT COMBAT ===");
            isInCombat = true;
            
            // 덱 생성 (CP 기반)
            CreateDecks();
            
            // UI 생성
            CreateCombatUI();
            
            // 첫 턴 시작
            StartNewTurn();
            
            Debug.Log("[3SlotCombat] Combat started - Click cards to place in slots");
        }
        
        void CreateDecks()
        {
            // 플레이어 덱 (CP 기반 3~7장)
            int playerDeckSize = GetDeckSize(playerCP);
            playerDeck.Clear();
            
            for (int i = 0; i < playerDeckSize; i++)
            {
                playerDeck.Add((CardType)Random.Range(0, 4));
            }
            
            // 몬스터 덱
            int monsterDeckSize = GetDeckSize(monsterCP);
            monsterDeck.Clear();
            
            for (int i = 0; i < monsterDeckSize; i++)
            {
                monsterDeck.Add((CardType)Random.Range(0, 3)); // 몬스터는 특수 제외
            }
            
            Debug.Log($"[3SlotCombat] Player deck: {playerDeckSize} cards, Monster deck: {monsterDeckSize} cards");
        }
        
        int GetDeckSize(int cp)
        {
            if (cp <= 20) return 3;
            if (cp <= 40) return 4;
            if (cp <= 60) return 5;
            if (cp <= 80) return 6;
            return 7;
        }
        
        void CreateCombatUI()
        {
            // Canvas 생성
            combatCanvas = new GameObject("3SlotCombatCanvas");
            var canvas = combatCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            
            var scaler = combatCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            combatCanvas.AddComponent<GraphicRaycaster>();
            
            // 배경 패널
            combatPanel = CreateUIElement("CombatPanel", combatCanvas.transform);
            var bgImage = combatPanel.AddComponent<Image>();
            bgImage.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);
            SetFullScreen(combatPanel);
            
            // 상태 표시 영역
            CreateStatusArea();
            
            // 몬스터 슬롯 (상단)
            CreateMonsterSlots();
            
            // VS 텍스트
            var vsText = CreateText("VS", combatPanel.transform, 32);
            SetRectTransform(vsText.gameObject, new Vector2(0.45f, 0.48f), new Vector2(0.55f, 0.52f));
            
            // 플레이어 슬롯 (중단)
            CreatePlayerSlots();
            
            // 플레이어 손패 (하단)
            CreateHandArea();
            
            // 버튼 영역
            CreateButtons();
            
            // 크리티컬 존 표시
            criticalZoneText = CreateText("Critical Zone: -", combatPanel.transform, 18);
            SetRectTransform(criticalZoneText.gameObject, new Vector2(0.4f, 0.85f), new Vector2(0.6f, 0.9f));
            criticalZoneText.color = Color.yellow;
        }
        
        void CreateStatusArea()
        {
            // 플레이어 상태
            var playerStatus = CreateUIElement("PlayerStatus", combatPanel.transform);
            SetRectTransform(playerStatus, new Vector2(0.05f, 0.8f), new Vector2(0.25f, 0.95f));
            
            playerHPText = CreateText($"Player HP: {playerHP}/{playerMaxHP}", playerStatus.transform, 16);
            SetRectTransform(playerHPText.gameObject, new Vector2(0, 0.5f), new Vector2(1, 1));
            
            var playerCPText = CreateText($"CP: {playerCP}", playerStatus.transform, 14);
            SetRectTransform(playerCPText.gameObject, new Vector2(0, 0), new Vector2(1, 0.5f));
            
            // 몬스터 상태
            var monsterStatus = CreateUIElement("MonsterStatus", combatPanel.transform);
            SetRectTransform(monsterStatus, new Vector2(0.75f, 0.8f), new Vector2(0.95f, 0.95f));
            
            monsterHPText = CreateText($"Monster HP: {monsterHP}/{monsterMaxHP}", monsterStatus.transform, 16);
            SetRectTransform(monsterHPText.gameObject, new Vector2(0, 0.5f), new Vector2(1, 1));
            
            var monsterCPText = CreateText($"CP: {monsterCP}", monsterStatus.transform, 14);
            SetRectTransform(monsterCPText.gameObject, new Vector2(0, 0), new Vector2(1, 0.5f));
            
            // 턴 표시
            turnText = CreateText($"Turn {currentTurn}", combatPanel.transform, 20);
            SetRectTransform(turnText.gameObject, new Vector2(0.45f, 0.9f), new Vector2(0.55f, 0.95f));
        }
        
        void CreateMonsterSlots()
        {
            var slotArea = CreateUIElement("MonsterSlots", combatPanel.transform);
            SetRectTransform(slotArea, new Vector2(0.35f, 0.55f), new Vector2(0.65f, 0.75f));
            
            monsterSlots.Clear();
            for (int i = 0; i < 3; i++)
            {
                var slot = CreateSlot($"MonsterSlot_{i}", slotArea.transform, i, false);
                monsterSlots.Add(slot);
            }
        }
        
        void CreatePlayerSlots()
        {
            var slotArea = CreateUIElement("PlayerSlots", combatPanel.transform);
            SetRectTransform(slotArea, new Vector2(0.35f, 0.25f), new Vector2(0.65f, 0.45f));
            
            playerSlots.Clear();
            for (int i = 0; i < 3; i++)
            {
                var slot = CreateSlot($"PlayerSlot_{i}", slotArea.transform, i, true);
                playerSlots.Add(slot);
            }
        }
        
        GameObject CreateSlot(string name, Transform parent, int index, bool isPlayerSlot)
        {
            var slot = CreateUIElement(name, parent);
            
            float width = 0.3f;
            float x = 0.5f + (index - 1) * 0.33f;
            SetRectTransform(slot, 
                new Vector2(x - width/2, 0), 
                new Vector2(x + width/2, 1));
            
            var slotBg = slot.AddComponent<Image>();
            slotBg.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);
            
            // 슬롯 번호
            var slotNumber = CreateText($"{index + 1}", slot.transform, 24);
            SetRectTransform(slotNumber.gameObject, new Vector2(0, 0.7f), new Vector2(1, 1));
            slotNumber.color = new Color(1, 1, 1, 0.3f);
            
            if (isPlayerSlot)
            {
                // 플레이어 슬롯은 클릭 가능
                var button = slot.AddComponent<Button>();
                int slotIdx = index;
                button.onClick.AddListener(() => OnPlayerSlotClick(slotIdx));
            }
            
            return slot;
        }
        
        void CreateHandArea()
        {
            var handArea = CreateUIElement("HandArea", combatPanel.transform);
            SetRectTransform(handArea, new Vector2(0.2f, 0.05f), new Vector2(0.8f, 0.2f));
            
            // 손패 카드들은 StartNewTurn에서 생성
        }
        
        void CreateButtons()
        {
            // 전투 시작 버튼
            var battleButton = CreateButton("Start Battle", combatPanel.transform);
            SetRectTransform(battleButton, new Vector2(0.4f, 0.01f), new Vector2(0.6f, 0.04f));
            
            var button = battleButton.GetComponent<Button>();
            button.onClick.AddListener(ResolveCombat);
        }
        
        GameObject CreateButton(string text, Transform parent)
        {
            var buttonObj = CreateUIElement($"Button_{text}", parent);
            
            var buttonImg = buttonObj.AddComponent<Image>();
            buttonImg.color = new Color(0.2f, 0.5f, 0.8f, 1f);
            
            var button = buttonObj.AddComponent<Button>();
            
            var buttonText = CreateText(text, buttonObj.transform, 16);
            
            return buttonObj;
        }
        
        void StartNewTurn()
        {
            currentTurn++;
            turnText.text = $"Turn {currentTurn}";
            
            // 슬롯 초기화
            for (int i = 0; i < 3; i++)
            {
                playerSlotCards[i] = null;
                monsterSlotCards[i] = null;
                
                // 슬롯 비주얼 초기화
                ClearSlotVisual(playerSlots[i]);
                ClearSlotVisual(monsterSlots[i]);
            }
            
            // 크리티컬 존 설정
            criticalSlotIndex = Random.Range(0, 3);
            UpdateCriticalZoneDisplay();
            
            // 플레이어 손패 생성
            CreatePlayerHand();
            
            // 몬스터 카드 배치 (숨김)
            PlaceMonsterCards();
            
            Debug.Log($"[3SlotCombat] Turn {currentTurn} started - Critical Zone: Slot {criticalSlotIndex + 1}");
        }
        
        void CreatePlayerHand()
        {
            // 기존 손패 제거
            foreach (var card in playerHand)
            {
                Destroy(card);
            }
            playerHand.Clear();
            
            var handArea = GameObject.Find("HandArea");
            if (handArea == null) return;
            
            // 덱을 섞어서 손패 생성
            var shuffled = playerDeck.OrderBy(x => Random.value).ToList();
            
            for (int i = 0; i < shuffled.Count && i < 7; i++)
            {
                var cardType = shuffled[i];
                var card = CreateHandCard(cardType, i, handArea.transform);
                playerHand.Add(card);
            }
            
            ArrangeHand();
        }
        
        GameObject CreateHandCard(CardType type, int index, Transform parent)
        {
            var card = CreateUIElement($"Card_{index}", parent);
            
            var cardBg = card.AddComponent<Image>();
            cardBg.color = GetCardColor(type);
            
            // 카드 타입 텍스트
            var typeText = CreateText(type.ToString(), card.transform, 14);
            SetRectTransform(typeText.gameObject, new Vector2(0, 0.5f), new Vector2(1, 1));
            
            // 카드 파워 (랜덤)
            int power = Random.Range(3, 8);
            var powerText = CreateText($"Power: {power}", card.transform, 12);
            SetRectTransform(powerText.gameObject, new Vector2(0, 0), new Vector2(1, 0.5f));
            
            // 카드 클릭 처리
            var button = card.AddComponent<Button>();
            button.onClick.AddListener(() => OnCardClick(card, type));
            
            // 카드 데이터 저장
            card.name = $"Card_{type}_{power}";
            
            return card;
        }
        
        void ArrangeHand()
        {
            int count = playerHand.Count;
            if (count == 0) return;
            
            float cardWidth = 0.12f;
            float spacing = 0.02f;
            float totalWidth = count * cardWidth + (count - 1) * spacing;
            float startX = 0.5f - totalWidth / 2;
            
            for (int i = 0; i < count; i++)
            {
                float x = startX + i * (cardWidth + spacing);
                SetRectTransform(playerHand[i], 
                    new Vector2(x, 0), 
                    new Vector2(x + cardWidth, 1));
            }
        }
        
        void PlaceMonsterCards()
        {
            // 몬스터는 자동으로 카드 배치
            var shuffled = monsterDeck.OrderBy(x => Random.value).ToList();
            
            for (int i = 0; i < 3 && i < shuffled.Count; i++)
            {
                monsterSlotCards[i] = shuffled[i];
                // 숨김 카드로 표시
                ShowHiddenCard(monsterSlots[i]);
            }
        }
        
        void OnCardClick(GameObject card, CardType type)
        {
            // 빈 슬롯 찾기
            for (int i = 0; i < 3; i++)
            {
                if (playerSlotCards[i] == null)
                {
                    // 카드 배치
                    playerSlotCards[i] = type;
                    
                    // 비주얼 업데이트
                    ShowCardInSlot(playerSlots[i], type, card.name);
                    
                    // 손패에서 제거
                    playerHand.Remove(card);
                    Destroy(card);
                    
                    // 손패 재정렬
                    ArrangeHand();
                    
                    Debug.Log($"[3SlotCombat] Placed {type} in slot {i + 1}");
                    break;
                }
            }
        }
        
        void OnPlayerSlotClick(int slotIndex)
        {
            // 슬롯에서 카드 제거
            if (playerSlotCards[slotIndex] != null)
            {
                Debug.Log($"[3SlotCombat] Removed card from slot {slotIndex + 1}");
                playerSlotCards[slotIndex] = null;
                ClearSlotVisual(playerSlots[slotIndex]);
                
                // TODO: 카드를 다시 손패로 돌려놓기
            }
        }
        
        void ShowCardInSlot(GameObject slot, CardType type, string cardName)
        {
            // 기존 카드 비주얼 제거
            var oldCard = slot.transform.Find("CardVisual");
            if (oldCard != null) Destroy(oldCard.gameObject);
            
            // 새 카드 비주얼 생성
            var cardVisual = CreateUIElement("CardVisual", slot.transform);
            SetFullScreen(cardVisual);
            
            var cardBg = cardVisual.AddComponent<Image>();
            cardBg.color = GetCardColor(type);
            
            var typeText = CreateText(type.ToString(), cardVisual.transform, 16);
            
            // 크리티컬 존 표시
            int slotIndex = playerSlots.IndexOf(slot);
            if (slotIndex == criticalSlotIndex)
            {
                var critText = CreateText("⚡CRIT⚡", cardVisual.transform, 12);
                SetRectTransform(critText.gameObject, new Vector2(0, 0), new Vector2(1, 0.3f));
                critText.color = Color.yellow;
            }
        }
        
        void ShowHiddenCard(GameObject slot)
        {
            var oldCard = slot.transform.Find("CardVisual");
            if (oldCard != null) Destroy(oldCard.gameObject);
            
            var cardVisual = CreateUIElement("CardVisual", slot.transform);
            SetFullScreen(cardVisual);
            
            var cardBg = cardVisual.AddComponent<Image>();
            cardBg.color = new Color(0.3f, 0.3f, 0.3f, 1f);
            
            var text = CreateText("?", cardVisual.transform, 32);
        }
        
        void ClearSlotVisual(GameObject slot)
        {
            var cardVisual = slot.transform.Find("CardVisual");
            if (cardVisual != null) Destroy(cardVisual.gameObject);
        }
        
        void ResolveCombat()
        {
            // 모든 슬롯이 채워졌는지 확인
            int playerCards = playerSlotCards.Count(c => c != null);
            if (playerCards < 3)
            {
                Debug.Log($"[3SlotCombat] Place all 3 cards first! ({playerCards}/3)");
                return;
            }
            
            Debug.Log("[3SlotCombat] === RESOLVING COMBAT ===");
            
            // 몬스터 카드 공개
            for (int i = 0; i < 3; i++)
            {
                if (monsterSlotCards[i] != null)
                {
                    ShowCardInSlot(monsterSlots[i], monsterSlotCards[i].Value, "Monster");
                }
            }
            
            // 각 슬롯별로 전투 해결
            int totalPlayerDamage = 0;
            int totalMonsterDamage = 0;
            
            for (int i = 0; i < 3; i++)
            {
                if (playerSlotCards[i] == null || monsterSlotCards[i] == null) continue;
                
                var result = ResolveSlotCombat(i, playerSlotCards[i].Value, monsterSlotCards[i].Value);
                totalPlayerDamage += result.playerDamage;
                totalMonsterDamage += result.monsterDamage;
                
                Debug.Log($"[3SlotCombat] Slot {i + 1}: {playerSlotCards[i]} vs {monsterSlotCards[i]} " +
                         $"= P:{result.playerDamage} M:{result.monsterDamage}");
            }
            
            // CP 격차 보정
            float cpRatio = (float)playerCP / monsterCP;
            if (cpRatio < 0.7f)
            {
                totalMonsterDamage = Mathf.RoundToInt(totalMonsterDamage * 2.5f);
                totalPlayerDamage = Mathf.RoundToInt(totalPlayerDamage * 0.7f);
                Debug.Log("[3SlotCombat] Underdog bonus applied!");
            }
            else if (cpRatio > 1.5f)
            {
                totalMonsterDamage = Mathf.RoundToInt(totalMonsterDamage * 1.5f);
                Debug.Log("[3SlotCombat] Overpowered penalty applied!");
            }
            
            // 데미지 적용
            monsterHP = Mathf.Max(0, monsterHP - totalMonsterDamage);
            playerHP = Mathf.Max(0, playerHP - totalPlayerDamage);
            
            // UI 업데이트
            UpdateUI();
            
            Debug.Log($"[3SlotCombat] Player deals {totalMonsterDamage} damage");
            Debug.Log($"[3SlotCombat] Monster deals {totalPlayerDamage} damage");
            
            // 승패 확인
            StartCoroutine(CheckBattleEnd());
        }
        
        (int playerDamage, int monsterDamage) ResolveSlotCombat(int slotIndex, CardType playerCard, CardType monsterCard)
        {
            int baseDamage = 5; // 기본 데미지
            float playerMult = 1f;
            float monsterMult = 1f;
            
            // 크리티컬 존 체크
            bool isCritical = (slotIndex == criticalSlotIndex);
            if (isCritical)
            {
                playerMult *= 2f;
                
                // DEX 보너스
                if (DEX >= 20) playerMult += 0.15f;
                
                Debug.Log($"[3SlotCombat] CRITICAL HIT on slot {slotIndex + 1}!");
            }
            
            // 카드 상성 계산
            switch (playerCard)
            {
                case CardType.Attack:
                    switch (monsterCard)
                    {
                        case CardType.Attack:
                            // 공격 vs 공격 = 상쇄
                            playerMult *= 0.5f;
                            monsterMult *= 0.5f;
                            break;
                        case CardType.Defense:
                            // 공격 vs 방어 = 방어 성공
                            playerMult = 0f;
                            break;
                        case CardType.Evade:
                            // 공격 vs 회피 = 60% 회피
                            if (Random.value > 0.4f) playerMult = 0f;
                            break;
                    }
                    break;
                    
                case CardType.Defense:
                    switch (monsterCard)
                    {
                        case CardType.Attack:
                            // 방어 vs 공격 = 방어 성공
                            monsterMult = 0f;
                            break;
                        case CardType.Defense:
                            // 방어 vs 방어 = 무승부
                            playerMult = 0f;
                            monsterMult = 0f;
                            break;
                    }
                    break;
                    
                case CardType.Evade:
                    switch (monsterCard)
                    {
                        case CardType.Attack:
                            // 회피 vs 공격 = 60% 회피
                            if (Random.value < 0.6f) monsterMult = 0f;
                            break;
                        case CardType.Evade:
                            // 회피 vs 회피 = 더블 회피 보너스
                            playerMult *= 1.5f;
                            break;
                    }
                    break;
                    
                case CardType.Special:
                    // 특수는 항상 효과 발동
                    playerMult *= 1.5f;
                    break;
            }
            
            // STR 보너스
            float strBonus = 1f + STR / 100f;
            
            int playerDmg = Mathf.RoundToInt(baseDamage * strBonus * playerMult);
            int monsterDmg = Mathf.RoundToInt(baseDamage * monsterMult);
            
            return (playerDmg, monsterDmg);
        }
        
        IEnumerator CheckBattleEnd()
        {
            yield return new WaitForSeconds(2f);
            
            if (monsterHP <= 0)
            {
                Debug.Log("[3SlotCombat] === VICTORY! ===");
                ShowResult("VICTORY!", Color.green);
                yield return new WaitForSeconds(2f);
                EndCombat();
            }
            else if (playerHP <= 0)
            {
                Debug.Log("[3SlotCombat] === DEFEAT! ===");
                ShowResult("DEFEAT!", Color.red);
                yield return new WaitForSeconds(2f);
                EndCombat();
            }
            else
            {
                // 다음 턴
                StartNewTurn();
            }
        }
        
        void ShowResult(string message, Color color)
        {
            var resultPanel = CreateUIElement("ResultPanel", combatPanel.transform);
            SetRectTransform(resultPanel, new Vector2(0.3f, 0.4f), new Vector2(0.7f, 0.6f));
            
            var bg = resultPanel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.9f);
            
            var text = CreateText(message, resultPanel.transform, 48);
            text.color = color;
        }
        
        void UpdateUI()
        {
            playerHPText.text = $"Player HP: {playerHP}/{playerMaxHP}";
            monsterHPText.text = $"Monster HP: {monsterHP}/{monsterMaxHP}";
        }
        
        void UpdateCriticalZoneDisplay()
        {
            criticalZoneText.text = $"⚡ Critical Zone: Slot {criticalSlotIndex + 1} ⚡";
            
            // 슬롯 하이라이트
            for (int i = 0; i < 3; i++)
            {
                var slotBg = playerSlots[i].GetComponent<Image>();
                if (i == criticalSlotIndex)
                {
                    slotBg.color = new Color(0.4f, 0.3f, 0.1f, 0.9f); // 노란빛
                }
                else
                {
                    slotBg.color = new Color(0.2f, 0.2f, 0.3f, 0.8f); // 기본색
                }
            }
        }
        
        Color GetCardColor(CardType type)
        {
            switch (type)
            {
                case CardType.Attack: return new Color(0.8f, 0.2f, 0.2f, 1f); // 빨강
                case CardType.Defense: return new Color(0.2f, 0.4f, 0.8f, 1f); // 파랑
                case CardType.Evade: return new Color(0.2f, 0.8f, 0.3f, 1f); // 초록
                case CardType.Special: return new Color(0.8f, 0.8f, 0.2f, 1f); // 노랑
                default: return Color.gray;
            }
        }
        
        public void EndCombat()
        {
            Debug.Log("[3SlotCombat] Ending combat");
            
            if (combatCanvas != null)
            {
                Destroy(combatCanvas);
                combatCanvas = null;
            }
            
            playerSlots.Clear();
            monsterSlots.Clear();
            playerHand.Clear();
            
            isInCombat = false;
            
            // 상태 초기화
            playerHP = playerMaxHP;
            monsterHP = monsterMaxHP;
        }
        
        // === 유틸리티 함수들 ===
        
        GameObject CreateUIElement(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            return go;
        }
        
        void SetRectTransform(GameObject go, Vector2 anchorMin, Vector2 anchorMax)
        {
            var rect = go.GetComponent<RectTransform>();
            if (rect == null) rect = go.AddComponent<RectTransform>();
            
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        
        void SetFullScreen(GameObject go)
        {
            SetRectTransform(go, Vector2.zero, Vector2.one);
        }
        
        TextMeshProUGUI CreateText(string text, Transform parent, int fontSize)
        {
            var textObj = CreateUIElement("Text", parent);
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return tmp;
        }
    }
}