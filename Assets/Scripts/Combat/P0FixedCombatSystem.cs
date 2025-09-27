// Version: v270 - P0 Bug Fixed Combat System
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
    /// P0 버그를 완전히 해결한 전투 시스템
    /// P0-01: 카드 회수/교체 시 손패 복귀
    /// P0-02: 유령 슬롯 방지
    /// P0-03: 단계별 입력 잠금
    /// P0-04: 전투 종료 후 자동 복귀
    /// </summary>
    public class P0FixedCombatSystem : MonoBehaviour
    {
        private static P0FixedCombatSystem instance;
        public static P0FixedCombatSystem Instance => instance;
        
        // 전투 단계
        public enum CombatPhase
        {
            None,
            PlaceCards,    // 카드 배치 (조작 가능)
            Revealing,     // 공개 중 (잠금)
            Resolving,     // 해결 중 (잠금)
            ShowResult,    // 결과 표시 (잠금)
            EndCombat      // 종료 처리
        }
        
        // 카드 타입
        public enum CardType
        {
            Attack,
            Defense,
            Evade,
            Special
        }
        
        // 카드 데이터
        public class CardData
        {
            public CardType type;
            public int power;
            public GameObject gameObject;
            public int originalHandIndex;
            
            public CardData(CardType t, int p, GameObject go, int idx)
            {
                type = t;
                power = p;
                gameObject = go;
                originalHandIndex = idx;
            }
        }
        
        // 전투 상태
        private CombatPhase currentPhase = CombatPhase.None;
        private bool isInCombat = false;
        private bool inputLocked = false;  // 입력 잠금 상태
        
        // 전투 데이터
        private int playerHP = 20;
        private int playerMaxHP = 20;
        private int monsterHP = 30;
        private int monsterMaxHP = 30;
        private int currentTurn = 0;
        private int criticalSlotIndex = -1;
        
        // UI 루트
        private GameObject combatCanvas;
        private GameObject combatPanel;
        
        // 슬롯
        private GameObject[] playerSlots = new GameObject[3];
        private GameObject[] monsterSlots = new GameObject[3];
        
        // 카드 데이터
        private List<CardData> handCards = new List<CardData>();
        private CardData[] playerSlotCards = new CardData[3];
        private CardType?[] monsterSlotCards = new CardType?[3];
        
        // UI 텍스트
        private TextMeshProUGUI statusText;
        private TextMeshProUGUI phaseText;
        private TextMeshProUGUI logText;
        private Button battleButton;
        
        // 전투 로그
        private List<string> combatLog = new List<string>();
        
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            
            // EventSystem 확인
            if (EventSystem.current == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }
            
            Debug.Log("[P0Fixed] Combat System Ready - Press F3 to start");
        }
        
        void Update()
        {
            // F3: 전투 시작
            if (Input.GetKeyDown(KeyCode.F3) && !isInCombat)
            {
                StartCombat();
            }
            
            // F5: 강제 종료
            if (Input.GetKeyDown(KeyCode.F5) && isInCombat)
            {
                ForceEndCombat();
            }
            
            // ESC: 상태 확인
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                DebugState();
            }
        }
        
        public void StartCombat()
        {
            if (isInCombat) return;
            
            Debug.Log("[P0Fixed] === STARTING COMBAT ===");
            isInCombat = true;
            currentPhase = CombatPhase.None;
            inputLocked = false;
            combatLog.Clear();
            
            // UI 생성
            CreateCombatUI();
            
            // 첫 턴 시작
            StartNewTurn();
            
            AddLog("전투 시작! 카드를 슬롯에 배치하세요.");
            Debug.Log("[P0Fixed] Combat started - Place cards then click BATTLE");
        }
        
        void CreateCombatUI()
        {
            // Canvas
            combatCanvas = new GameObject("P0FixedCombatCanvas");
            var canvas = combatCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            
            var scaler = combatCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            combatCanvas.AddComponent<GraphicRaycaster>();
            
            // 배경 패널
            combatPanel = CreateUIElement("CombatPanel", combatCanvas.transform);
            var bg = combatPanel.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.05f, 0.1f, 0.98f);
            SetFullScreen(combatPanel);
            
            // 상태 표시
            CreateStatusDisplay();
            
            // 몬스터 슬롯
            CreateMonsterSlots();
            
            // 플레이어 슬롯
            CreatePlayerSlots();
            
            // 손패 영역
            CreateHandArea();
            
            // 버튼
            CreateButtons();
            
            // 로그 영역
            CreateLogArea();
        }
        
        void CreateStatusDisplay()
        {
            // 상태 패널
            var statusPanel = CreateUIElement("StatusPanel", combatPanel.transform);
            SetRectTransform(statusPanel, new Vector2(0, 0.85f), new Vector2(1, 0.95f));
            
            statusText = CreateText("", statusPanel.transform, 18);
            SetRectTransform(statusText.gameObject, new Vector2(0.1f, 0), new Vector2(0.5f, 1));
            
            phaseText = CreateText("", statusPanel.transform, 16);
            SetRectTransform(phaseText.gameObject, new Vector2(0.5f, 0), new Vector2(0.9f, 1));
            phaseText.color = Color.yellow;
        }
        
        void CreateMonsterSlots()
        {
            var slotArea = CreateUIElement("MonsterSlots", combatPanel.transform);
            SetRectTransform(slotArea, new Vector2(0.35f, 0.55f), new Vector2(0.65f, 0.75f));
            
            for (int i = 0; i < 3; i++)
            {
                monsterSlots[i] = CreateSlot($"MonsterSlot_{i}", slotArea.transform, i, false);
            }
        }
        
        void CreatePlayerSlots()
        {
            var slotArea = CreateUIElement("PlayerSlots", combatPanel.transform);
            SetRectTransform(slotArea, new Vector2(0.35f, 0.3f), new Vector2(0.65f, 0.5f));
            
            for (int i = 0; i < 3; i++)
            {
                playerSlots[i] = CreateSlot($"PlayerSlot_{i}", slotArea.transform, i, true);
            }
        }
        
        GameObject CreateSlot(string name, Transform parent, int index, bool isPlayerSlot)
        {
            var slot = CreateUIElement(name, parent);
            
            float width = 0.28f;
            float x = 0.5f + (index - 1) * 0.33f;
            SetRectTransform(slot,
                new Vector2(x - width/2, 0),
                new Vector2(x + width/2, 1));
            
            var slotBg = slot.AddComponent<Image>();
            slotBg.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);
            
            // 슬롯 번호
            var numberText = CreateText($"{index + 1}", slot.transform, 20);
            SetRectTransform(numberText.gameObject, new Vector2(0, 0.7f), new Vector2(1, 1));
            numberText.color = new Color(1, 1, 1, 0.2f);
            
            if (isPlayerSlot)
            {
                // 플레이어 슬롯 클릭 -> 카드 회수
                var button = slot.AddComponent<Button>();
                int slotIdx = index;
                button.onClick.AddListener(() => OnSlotClick(slotIdx));
            }
            
            return slot;
        }
        
        void CreateHandArea()
        {
            var handArea = CreateUIElement("HandArea", combatPanel.transform);
            SetRectTransform(handArea, new Vector2(0.15f, 0.05f), new Vector2(0.85f, 0.25f));
        }
        
        void CreateButtons()
        {
            // BATTLE 버튼
            var buttonObj = CreateUIElement("BattleButton", combatPanel.transform);
            SetRectTransform(buttonObj, new Vector2(0.4f, 0.01f), new Vector2(0.6f, 0.04f));
            
            var buttonImg = buttonObj.AddComponent<Image>();
            buttonImg.color = new Color(0.8f, 0.2f, 0.2f, 1f);
            
            battleButton = buttonObj.AddComponent<Button>();
            battleButton.onClick.AddListener(OnBattleButtonClick);
            battleButton.interactable = false;
            
            var buttonText = CreateText("BATTLE", buttonObj.transform, 18);
            buttonText.fontStyle = FontStyles.Bold;
        }
        
        void CreateLogArea()
        {
            var logPanel = CreateUIElement("LogPanel", combatPanel.transform);
            SetRectTransform(logPanel, new Vector2(0.7f, 0.3f), new Vector2(0.98f, 0.85f));
            
            var logBg = logPanel.AddComponent<Image>();
            logBg.color = new Color(0, 0, 0, 0.5f);
            
            logText = CreateText("=== 전투 로그 ===", logPanel.transform, 12);
            logText.alignment = TextAlignmentOptions.TopLeft;
            var rt = logText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.05f, 0.05f);
            rt.anchorMax = new Vector2(0.95f, 0.95f);
        }
        
        void StartNewTurn()
        {
            currentTurn++;
            
            // 슬롯 초기화
            for (int i = 0; i < 3; i++)
            {
                playerSlotCards[i] = null;
                monsterSlotCards[i] = null;
                ClearSlot(playerSlots[i]);
                ClearSlot(monsterSlots[i]);
            }
            
            // 크리티컬 존 설정
            criticalSlotIndex = Random.Range(0, 3);
            UpdateCriticalZoneDisplay();
            
            // 손패 생성
            CreateHandCards();
            
            // 몬스터 카드 비밀 배치
            PlaceMonsterCards();
            
            // 배치 단계로 전환
            SetPhase(CombatPhase.PlaceCards);
            
            AddLog($"=== 턴 {currentTurn} 시작 ===");
            AddLog($"크리티컬 존: 슬롯 {criticalSlotIndex + 1}");
            
            UpdateUI();
        }
        
        void CreateHandCards()
        {
            // 기존 손패 제거
            foreach (var card in handCards)
            {
                if (card.gameObject != null)
                    Destroy(card.gameObject);
            }
            handCards.Clear();
            
            var handArea = GameObject.Find("HandArea");
            
            // 5장 생성
            for (int i = 0; i < 5; i++)
            {
                var type = (CardType)Random.Range(0, 4);
                var power = Random.Range(3, 8);
                
                var cardObj = CreateHandCard(type, power, i, handArea.transform);
                var cardData = new CardData(type, power, cardObj, i);
                handCards.Add(cardData);
            }
            
            ArrangeHand();
        }
        
        GameObject CreateHandCard(CardType type, int power, int index, Transform parent)
        {
            var card = CreateUIElement($"HandCard_{index}", parent);
            
            var cardBg = card.AddComponent<Image>();
            cardBg.color = GetCardColor(type);
            
            // 타입 텍스트
            var typeText = CreateText(type.ToString(), card.transform, 14);
            SetRectTransform(typeText.gameObject, new Vector2(0, 0.5f), new Vector2(1, 1));
            
            // 파워 텍스트
            var powerText = CreateText($"PWR: {power}", card.transform, 12);
            SetRectTransform(powerText.gameObject, new Vector2(0, 0), new Vector2(1, 0.5f));
            
            // 클릭 처리
            var button = card.AddComponent<Button>();
            button.onClick.AddListener(() => OnHandCardClick(card));
            
            return card;
        }
        
        void ArrangeHand()
        {
            int count = handCards.Count;
            if (count == 0) return;
            
            float cardWidth = 0.1f;
            float spacing = 0.02f;
            float totalWidth = count * cardWidth + (count - 1) * spacing;
            float startX = 0.5f - totalWidth / 2;
            
            for (int i = 0; i < count; i++)
            {
                if (handCards[i].gameObject != null)
                {
                    float x = startX + i * (cardWidth + spacing);
                    SetRectTransform(handCards[i].gameObject,
                        new Vector2(x, 0),
                        new Vector2(x + cardWidth, 1));
                }
            }
        }
        
        void PlaceMonsterCards()
        {
            // 몬스터는 자동으로 3장 배치
            for (int i = 0; i < 3; i++)
            {
                monsterSlotCards[i] = (CardType)Random.Range(0, 3);
                ShowHiddenCard(monsterSlots[i]);
            }
        }
        
        void OnHandCardClick(GameObject cardObj)
        {
            // 입력 잠금 체크
            if (inputLocked || currentPhase != CombatPhase.PlaceCards)
            {
                Debug.Log("[P0Fixed] Input locked or wrong phase");
                return;
            }
            
            // 카드 데이터 찾기
            var cardData = handCards.Find(c => c.gameObject == cardObj);
            if (cardData == null) return;
            
            // 빈 슬롯 찾기
            for (int i = 0; i < 3; i++)
            {
                if (playerSlotCards[i] == null)
                {
                    // 카드 배치
                    PlaceCardInSlot(cardData, i);
                    break;
                }
            }
        }
        
        void PlaceCardInSlot(CardData card, int slotIndex)
        {
            // 슬롯에 배치
            playerSlotCards[slotIndex] = card;
            
            // 비주얼 업데이트
            ShowCardInSlot(playerSlots[slotIndex], card);
            
            // 손패에서 숨기기 (제거하지 않음!)
            card.gameObject.SetActive(false);
            
            AddLog($"슬롯 {slotIndex + 1}에 {card.type} 배치");
            
            // 버튼 활성화 체크
            CheckBattleButton();
            
            // 손패 재정렬
            ArrangeHand();
        }
        
        void OnSlotClick(int slotIndex)
        {
            // 입력 잠금 체크
            if (inputLocked || currentPhase != CombatPhase.PlaceCards)
            {
                Debug.Log("[P0Fixed] Cannot remove card - locked or wrong phase");
                return;
            }
            
            var card = playerSlotCards[slotIndex];
            if (card == null) return;
            
            // 카드 회수 (P0-01 해결)
            ReturnCardToHand(card, slotIndex);
        }
        
        void ReturnCardToHand(CardData card, int slotIndex)
        {
            // 슬롯에서 제거
            playerSlotCards[slotIndex] = null;
            ClearSlot(playerSlots[slotIndex]);
            
            // 손패로 복귀
            card.gameObject.SetActive(true);
            
            // 손패 재정렬
            ArrangeHand();
            
            AddLog($"슬롯 {slotIndex + 1}에서 카드 회수");
            
            // 버튼 비활성화
            CheckBattleButton();
        }
        
        void CheckBattleButton()
        {
            // 3개 슬롯이 모두 채워졌는지 확인
            int filledSlots = 0;
            for (int i = 0; i < 3; i++)
            {
                if (playerSlotCards[i] != null)
                    filledSlots++;
            }
            
            battleButton.interactable = (filledSlots == 3);
            
            var text = battleButton.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                text.text = filledSlots == 3 ? "BATTLE!" : $"BATTLE ({filledSlots}/3)";
            }
        }
        
        void OnBattleButtonClick()
        {
            if (currentPhase != CombatPhase.PlaceCards) return;
            
            // 전투 해결 시작
            StartCoroutine(ResolveCombat());
        }
        
        IEnumerator ResolveCombat()
        {
            // P0-03: 해결 단계 입력 잠금
            SetPhase(CombatPhase.Revealing);
            inputLocked = true;
            DisableAllInput();
            
            AddLog("=== 카드 공개 ===");
            
            // 몬스터 카드 공개 애니메이션
            for (int i = 0; i < 3; i++)
            {
                if (monsterSlotCards[i] != null)
                {
                    RevealMonsterCard(monsterSlots[i], monsterSlotCards[i].Value);
                    yield return new WaitForSeconds(0.3f);
                }
            }
            
            yield return new WaitForSeconds(0.5f);
            
            // 해결 단계
            SetPhase(CombatPhase.Resolving);
            AddLog("=== 전투 해결 ===");
            
            int totalPlayerDamage = 0;
            int totalMonsterDamage = 0;
            
            // 각 슬롯 해결
            for (int i = 0; i < 3; i++)
            {
                if (playerSlotCards[i] != null && monsterSlotCards[i] != null)
                {
                    var result = ResolveSlotBattle(i);
                    totalPlayerDamage += result.playerDamage;
                    totalMonsterDamage += result.monsterDamage;
                    
                    // 슬롯 결과 표시
                    ShowSlotResult(playerSlots[i], result.playerDamage > 0);
                    ShowSlotResult(monsterSlots[i], result.monsterDamage > 0);
                    
                    yield return new WaitForSeconds(0.5f);
                }
            }
            
            // 데미지 적용
            playerHP = Mathf.Max(0, playerHP - totalPlayerDamage);
            monsterHP = Mathf.Max(0, monsterHP - totalMonsterDamage);
            
            AddLog($"플레이어가 {totalMonsterDamage} 데미지!");
            AddLog($"몬스터가 {totalPlayerDamage} 데미지!");
            
            UpdateUI();
            
            yield return new WaitForSeconds(1f);
            
            // 전투 종료 체크
            if (playerHP <= 0 || monsterHP <= 0)
            {
                SetPhase(CombatPhase.ShowResult);
                yield return ShowCombatResult();
            }
            else
            {
                // 다음 턴
                inputLocked = false;
                EnableAllInput();
                StartNewTurn();
            }
        }
        
        (int playerDamage, int monsterDamage) ResolveSlotBattle(int slotIndex)
        {
            var playerCard = playerSlotCards[slotIndex];
            var monsterCard = monsterSlotCards[slotIndex].Value;
            
            int baseDamage = playerCard.power;
            float playerMult = 1f;
            float monsterMult = 1f;
            
            // 크리티컬 체크
            bool isCritical = (slotIndex == criticalSlotIndex);
            if (isCritical)
            {
                playerMult *= 2f;
                AddLog($"⚡ 슬롯 {slotIndex + 1} 크리티컬!");
            }
            
            // 타입별 상성
            string battleResult = "";
            switch (playerCard.type)
            {
                case CardType.Attack:
                    if (monsterCard == CardType.Defense)
                    {
                        playerMult = 0;
                        battleResult = "방어됨";
                    }
                    else if (monsterCard == CardType.Evade)
                    {
                        if (Random.value > 0.6f)
                        {
                            playerMult = 0;
                            battleResult = "회피됨";
                        }
                        else
                        {
                            battleResult = "명중";
                        }
                    }
                    else
                    {
                        battleResult = "충돌";
                        playerMult *= 0.5f;
                        monsterMult = 5; // 몬스터도 데미지
                    }
                    break;
                    
                case CardType.Defense:
                    if (monsterCard == CardType.Attack)
                    {
                        monsterMult = 0;
                        battleResult = "방어 성공";
                    }
                    else
                    {
                        playerMult = 0;
                        battleResult = "무효";
                    }
                    break;
                    
                case CardType.Evade:
                    if (monsterCard == CardType.Attack)
                    {
                        if (Random.value < 0.6f)
                        {
                            monsterMult = 0;
                            battleResult = "회피 성공";
                        }
                        else
                        {
                            monsterMult = 5;
                            battleResult = "회피 실패";
                        }
                    }
                    break;
            }
            
            int pDamage = Mathf.RoundToInt(monsterMult);
            int mDamage = Mathf.RoundToInt(baseDamage * playerMult);
            
            AddLog($"슬롯 {slotIndex + 1}: {playerCard.type} vs {monsterCard} = {battleResult}");
            
            return (pDamage, mDamage);
        }
        
        IEnumerator ShowCombatResult()
        {
            bool victory = monsterHP <= 0;
            
            AddLog($"=== 전투 종료: {(victory ? "승리!" : "패배...")} ===");
            
            // 결과 팝업
            var resultPanel = CreateUIElement("ResultPanel", combatPanel.transform);
            SetRectTransform(resultPanel, new Vector2(0.3f, 0.35f), new Vector2(0.7f, 0.65f));
            
            var bg = resultPanel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.95f);
            
            var resultText = CreateText(victory ? "VICTORY!" : "DEFEAT!", resultPanel.transform, 48);
            resultText.color = victory ? Color.green : Color.red;
            
            if (victory)
            {
                var rewardText = CreateText("보상: 10 Gold, 5 EXP", resultPanel.transform, 20);
                SetRectTransform(rewardText.gameObject, new Vector2(0, 0), new Vector2(1, 0.3f));
            }
            
            yield return new WaitForSeconds(3f);
            
            // P0-04: 자동으로 스토리 복귀
            EndCombat();
            ReturnToStory();
        }
        
        void SetPhase(CombatPhase phase)
        {
            currentPhase = phase;
            
            string phaseStr = "";
            Color phaseColor = Color.white;
            
            switch (phase)
            {
                case CombatPhase.PlaceCards:
                    phaseStr = "카드 배치 단계";
                    phaseColor = Color.green;
                    break;
                case CombatPhase.Revealing:
                    phaseStr = "카드 공개 중...";
                    phaseColor = Color.yellow;
                    break;
                case CombatPhase.Resolving:
                    phaseStr = "전투 해결 중...";
                    phaseColor = Color.red;
                    break;
                case CombatPhase.ShowResult:
                    phaseStr = "결과";
                    phaseColor = Color.white;
                    break;
            }
            
            if (phaseText != null)
            {
                phaseText.text = $"[{phaseStr}]";
                phaseText.color = phaseColor;
            }
        }
        
        void DisableAllInput()
        {
            // 모든 버튼 비활성화
            var buttons = combatCanvas.GetComponentsInChildren<Button>();
            foreach (var btn in buttons)
            {
                btn.interactable = false;
            }
        }
        
        void EnableAllInput()
        {
            // 버튼 재활성화 (조건부)
            CheckBattleButton();
            
            // 슬롯 버튼 활성화
            foreach (var slot in playerSlots)
            {
                var btn = slot.GetComponent<Button>();
                if (btn != null) btn.interactable = true;
            }
        }
        
        void ShowCardInSlot(GameObject slot, CardData card)
        {
            ClearSlot(slot);
            
            var cardVisual = CreateUIElement("SlotCard", slot.transform);
            SetFullScreen(cardVisual);
            
            var cardBg = cardVisual.AddComponent<Image>();
            cardBg.color = GetCardColor(card.type);
            
            var typeText = CreateText(card.type.ToString(), cardVisual.transform, 16);
            SetRectTransform(typeText.gameObject, new Vector2(0, 0.5f), new Vector2(1, 1));
            
            var powerText = CreateText($"{card.power}", cardVisual.transform, 20);
            SetRectTransform(powerText.gameObject, new Vector2(0, 0), new Vector2(1, 0.5f));
            powerText.fontStyle = FontStyles.Bold;
        }
        
        void ShowHiddenCard(GameObject slot)
        {
            ClearSlot(slot);
            
            var cardVisual = CreateUIElement("HiddenCard", slot.transform);
            SetFullScreen(cardVisual);
            
            var cardBg = cardVisual.AddComponent<Image>();
            cardBg.color = new Color(0.3f, 0.3f, 0.3f, 1f);
            
            var text = CreateText("?", cardVisual.transform, 32);
        }
        
        void RevealMonsterCard(GameObject slot, CardType type)
        {
            ClearSlot(slot);
            
            var cardVisual = CreateUIElement("MonsterCard", slot.transform);
            SetFullScreen(cardVisual);
            
            var cardBg = cardVisual.AddComponent<Image>();
            cardBg.color = GetCardColor(type);
            
            var typeText = CreateText(type.ToString(), cardVisual.transform, 16);
            typeText.color = Color.white;
        }
        
        void ShowSlotResult(GameObject slot, bool success)
        {
            var resultText = CreateText(success ? "✓" : "✗", slot.transform, 32);
            resultText.color = success ? Color.green : Color.red;
            SetRectTransform(resultText.gameObject, new Vector2(0.7f, 0.7f), new Vector2(1, 1));
            
            Destroy(resultText.gameObject, 1f);
        }
        
        void ClearSlot(GameObject slot)
        {
            // P0-02: 유령 슬롯 방지
            foreach (Transform child in slot.transform)
            {
                if (child.name != "Text") // 슬롯 번호는 유지
                    Destroy(child.gameObject);
            }
        }
        
        void UpdateCriticalZoneDisplay()
        {
            // 크리티컬 슬롯 하이라이트
            for (int i = 0; i < 3; i++)
            {
                var slotBg = playerSlots[i].GetComponent<Image>();
                if (i == criticalSlotIndex)
                {
                    slotBg.color = new Color(0.3f, 0.2f, 0.05f, 0.9f); // 노란빛
                }
                else
                {
                    slotBg.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);
                }
            }
        }
        
        void AddLog(string message)
        {
            combatLog.Add($"[T{currentTurn}] {message}");
            
            // 최대 15줄 유지
            if (combatLog.Count > 15)
                combatLog.RemoveAt(0);
            
            // 로그 표시
            if (logText != null)
            {
                logText.text = "=== 전투 로그 ===\n" + string.Join("\n", combatLog);
            }
            
            Debug.Log($"[P0Fixed] {message}");
        }
        
        void UpdateUI()
        {
            if (statusText != null)
            {
                statusText.text = $"Player: {playerHP}/{playerMaxHP} HP | Monster: {monsterHP}/{monsterMaxHP} HP | Turn: {currentTurn}";
            }
        }
        
        void ReturnToStory()
        {
            Debug.Log("[P0Fixed] Returning to story...");
            
            // Game 시스템으로 복귀
            var game = FindFirstObjectByType<Game>();
            if (game != null)
            {
                game.OnCombatComplete();
            }
            
            // 또는 씬 전환
            var previousScene = PlayerPrefs.GetString("PreviousScene", "Main");
            if (!string.IsNullOrEmpty(previousScene) && previousScene != UnityEngine.SceneManagement.SceneManager.GetActiveScene().name)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(previousScene);
            }
        }
        
        void EndCombat()
        {
            Debug.Log("[P0Fixed] Cleaning up combat...");
            
            if (combatCanvas != null)
            {
                Destroy(combatCanvas);
                combatCanvas = null;
            }
            
            handCards.Clear();
            isInCombat = false;
            inputLocked = false;
            currentPhase = CombatPhase.None;
            
            // 상태 초기화
            playerHP = playerMaxHP;
            monsterHP = monsterMaxHP;
        }
        
        void ForceEndCombat()
        {
            Debug.Log("[P0Fixed] Force ending combat");
            StopAllCoroutines();
            EndCombat();
        }
        
        void DebugState()
        {
            Debug.Log($"[P0Fixed] === Debug Info ===");
            Debug.Log($"Phase: {currentPhase}");
            Debug.Log($"Input Locked: {inputLocked}");
            Debug.Log($"Player HP: {playerHP}/{playerMaxHP}");
            Debug.Log($"Monster HP: {monsterHP}/{monsterMaxHP}");
            Debug.Log($"Turn: {currentTurn}");
            Debug.Log($"Critical Slot: {criticalSlotIndex + 1}");
            
            for (int i = 0; i < 3; i++)
            {
                Debug.Log($"Slot {i + 1}: {(playerSlotCards[i] != null ? playerSlotCards[i].type.ToString() : "Empty")}");
            }
        }
        
        // === 유틸리티 함수 ===
        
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
        
        Color GetCardColor(CardType type)
        {
            switch (type)
            {
                case CardType.Attack: return new Color(0.8f, 0.2f, 0.2f, 1f);
                case CardType.Defense: return new Color(0.2f, 0.4f, 0.8f, 1f);
                case CardType.Evade: return new Color(0.2f, 0.8f, 0.3f, 1f);
                case CardType.Special: return new Color(0.8f, 0.8f, 0.2f, 1f);
                default: return Color.gray;
            }
        }
    }
}