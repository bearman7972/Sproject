// Version: v134 - Fixed ShowUI to actually display combatPanel
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

namespace Sproject
{
    public partial class DeckCombatUI : MonoBehaviour
    {
        // Partial class fields for CreateUI
        private GameObject combatPanel;
        private Transform[] playerSlots;
        private Transform[] monsterSlots;
        private Transform cardHandContainer;
        private Text logText;
        private ScrollRect logScrollRect;
        private Text placementTimerText;
        private Text placedCardsInfoText;
        private Text handInfoText;
        private Text carryOverText;
        private Text turnText;
        private Text phaseText;
        private Button resetButton;
        private Button confirmButton;
        private Text resultDetailsText;
        
        [Header("=== 플레이어 정보 ===")]
        public Image playerPortrait;
        public TextMeshProUGUI playerNameText;
        public TextMeshProUGUI playerCPText;
        public Slider playerHPBar;
        public TextMeshProUGUI playerHPText;
        
        [Header("=== 몬스터 정보 ===")]
        public Image monsterPortrait;
        public TextMeshProUGUI monsterNameText;
        public TextMeshProUGUI monsterCPText;
        public Slider monsterHPBar;
        public TextMeshProUGUI monsterHPText;
        
        [Header("=== 전투 정보 ===")]
        public TextMeshProUGUI turnCountText;
        public TextMeshProUGUI battleLogText;
        
        [Header("=== 카드 손패 ===")]
        public Transform handContainer;
        public GameObject cardPrefab;
        private List<GameObject> cardObjects = new List<GameObject>();
        
        [Header("=== 버튼 ===")]
        public Button quickBattleButton;
        public Button escapeButton;
        
        [Header("=== 결과 패널 ===")]
        public GameObject resultPanel;
        public TextMeshProUGUI resultTitleText;
        public TextMeshProUGUI resultRewardsText;
        public Button continueButton;
        
        // 시스템 참조
        private DeckCombatSystem combatSystem;
        private List<string> battleLog = new List<string>();
        private const int MAX_LOG_LINES = 10;
        
        void Start()
        {
            SetupButtons();
            HideUI();
            
            // 카드 프리팹이 없으면 동적 생성
            if (cardPrefab == null)
            {
                CreateCardPrefab();
            }
        }
        
        void CreateCardPrefab()
        {
            // 카드 프리팹 동적 생성
            cardPrefab = new GameObject("CardTemplate");
            cardPrefab.SetActive(false);
            
            // 카드 배경
            var cardBg = cardPrefab.AddComponent<Image>();
            cardBg.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
            
            // 카드 버튼
            var cardButton = cardPrefab.AddComponent<Button>();
            
            // 카드 레이아웃
            var layout = cardPrefab.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.spacing = 5;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            
            // 카드 타입 텍스트
            var typeObj = new GameObject("CardType");
            typeObj.transform.SetParent(cardPrefab.transform);
            var typeText = typeObj.AddComponent<TextMeshProUGUI>();
            typeText.text = "TYPE";
            typeText.fontSize = 14;
            typeText.alignment = TextAlignmentOptions.Center;
            
            // 카드 이름 텍스트
            var nameObj = new GameObject("CardName");
            nameObj.transform.SetParent(cardPrefab.transform);
            var nameText = nameObj.AddComponent<TextMeshProUGUI>();
            nameText.text = "NAME";
            nameText.fontSize = 18;
            nameText.fontStyle = FontStyles.Bold;
            nameText.alignment = TextAlignmentOptions.Center;
            
            // 카드 설명 텍스트
            var descObj = new GameObject("CardDesc");
            descObj.transform.SetParent(cardPrefab.transform);
            var descText = descObj.AddComponent<TextMeshProUGUI>();
            descText.text = "DESCRIPTION";
            descText.fontSize = 12;
            descText.alignment = TextAlignmentOptions.Center;
            
            // RectTransform 설정
            var rect = cardPrefab.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(120, 160);
        }
        
        void SetupButtons()
        {
            if (quickBattleButton != null)
                quickBattleButton.onClick.AddListener(() => QuickBattle());
            
            if (escapeButton != null)
                escapeButton.onClick.AddListener(() => TryEscape());
            
            if (continueButton != null)
                continueButton.onClick.AddListener(() => ContinueBattle());
        }
        
        public void InitializeCombat(DeckCombatSystem system)
        {
            Debug.Log("[v150] DeckCombatUI.InitializeCombat called with battle intro");
            
            combatSystem = system;
            
            // v150 - Ensure GameObject is active first
            if (!gameObject.activeSelf)
            {
                Debug.Log("[v150] Activating DeckCombatUI GameObject");
                gameObject.SetActive(true);
            }
            
            // UI 생성 확인
            if (combatPanel == null)
            {
                Debug.Log("[v150] Combat panel is null, creating UI...");
                CreateCombatUIElements();
            }
            
            // 이벤트 구독
            combatSystem.LogUpdate += AddBattleLog;
            combatSystem.CombatEnded += ShowResult;
            
            // v150 - Show battle intro animation BEFORE showing UI
            StartCoroutine(ShowBattleIntroAndStart());
        }
        
        System.Collections.IEnumerator ShowBattleIntroAndStart()
        {
            Debug.Log("[v150] Starting battle intro animation");
            
            // Get canvas for intro
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                var canvasObj = new GameObject("Canvas");
                canvas = canvasObj;
                canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.AddComponent<CanvasScaler>();
                canvas.AddComponent<GraphicRaycaster>();
            }
            
            // v150 - Show battle intro with FIGHT! animation
            if (combatSystem != null && combatSystem.CurrentMonster != null)
            {
                yield return CombatAnimations.ShowBattleIntro(
                    combatSystem.CurrentMonster.name,
                    combatSystem.PlayerCP,
                    combatSystem.MonsterCP,
                    canvas
                );
            }
            
            Debug.Log("[v150] Battle intro completed, showing combat UI");
            
            // Now show combat UI
            ShowUI();
            UpdateUI();
            battleLog.Clear();
            
            Debug.Log($"[v150] UI initialized - combatPanel active: {combatPanel?.activeSelf}");
            
            // 플레이어 정보 표시
            var player = Game.Instance?.player;
            if (player != null)
            {
                if (playerNameText != null)
                    playerNameText.text = player.name;
                    
                Debug.Log($"[v150] Player info set - Name: {player.name}, HP: {player.HP}");
            }
            
            // v150 - Log initial combat state
            AddBattleLog("전투 시작!", Color.yellow);
            AddBattleLog($"{combatSystem.CurrentMonster?.name}이(가) 나타났다!", Color.red);
        }
        
        void UpdateUI()
        {
            if (combatSystem == null) return;
            
            // 플레이어 정보
            if (playerCPText != null)
                playerCPText.text = $"CP: {combatSystem.PlayerCP}";
            
            if (playerHPBar != null)
            {
                playerHPBar.maxValue = combatSystem.PlayerMaxHP;
                playerHPBar.value = combatSystem.PlayerHP;
            }
            
            if (playerHPText != null)
                playerHPText.text = $"{combatSystem.PlayerHP}/{combatSystem.PlayerMaxHP}";
            
            // 몬스터 정보
            if (monsterNameText != null && combatSystem.CurrentMonster != null)
                monsterNameText.text = combatSystem.CurrentMonster.name;
            
            if (monsterCPText != null)
                monsterCPText.text = $"CP: {combatSystem.MonsterCP}";
            
            if (monsterHPBar != null)
            {
                monsterHPBar.maxValue = combatSystem.MonsterMaxHP;
                monsterHPBar.value = combatSystem.MonsterHP;
            }
            
            if (monsterHPText != null)
                monsterHPText.text = $"{combatSystem.MonsterHP}/{combatSystem.MonsterMaxHP}";
            
            // 턴 카운트
            if (turnCountText != null)
            turnCountText.text = $"턴 {combatSystem.CurrentTurn}";
            
            // HP 바 색상 변경
            if (playerHPBar != null)
            {
                var fillImage = playerHPBar.fillRect?.GetComponent<Image>();
                if (fillImage != null)
                {
                    float hpRatio = (float)combatSystem.PlayerHP / combatSystem.PlayerMaxHP;
                    if (hpRatio > 0.5f)
                        fillImage.color = Color.green;
                    else if (hpRatio > 0.25f)
                        fillImage.color = Color.yellow;
                    else
                        fillImage.color = Color.red;
                }
            }
            
            if (monsterHPBar != null)
            {
                var fillImage = monsterHPBar.fillRect?.GetComponent<Image>();
                if (fillImage != null)
                {
                    float hpRatio = (float)combatSystem.MonsterHP / combatSystem.MonsterMaxHP;
                    if (hpRatio > 0.5f)
                        fillImage.color = Color.green;
                    else if (hpRatio > 0.25f)
                        fillImage.color = Color.yellow;
                    else
                        fillImage.color = Color.red;
                }
            }
        }
        
        void UpdateHand(List<CombatCard> hand)
        {
            // 기존 카드 제거
            foreach (var card in cardObjects)
            {
                if (card != null)
                    Destroy(card);
            }
            cardObjects.Clear();
            
            if (handContainer == null || cardPrefab == null) return;
            
            // 새 카드 생성
            for (int i = 0; i < hand.Count; i++)
            {
                var cardData = hand[i];
                var cardObj = Instantiate(cardPrefab, handContainer);
                cardObj.SetActive(true);
                
                // 카드 정보 설정
                var texts = cardObj.GetComponentsInChildren<TextMeshProUGUI>();
                if (texts.Length >= 3)
                {
                    // 타입에 따른 색상과 아이콘
                    string typeIcon = "";
                    Color cardColor = Color.white;
                    
                    switch (cardData.type)
                    {
                        case KoreanCardType.Attack:
                            typeIcon = "⚔️ 공격";
                            cardColor = new Color(1f, 0.3f, 0.3f);
                            break;
                        case KoreanCardType.Defense:
                            typeIcon = "🛡️ 방어";
                            cardColor = new Color(0.3f, 0.5f, 1f);
                            break;
                        case KoreanCardType.Evade:
                            typeIcon = "💨 회피";
                            cardColor = new Color(0.3f, 1f, 0.5f);
                            break;
                        case KoreanCardType.Magic:
                            typeIcon = "✨ 특수";
                            cardColor = new Color(1f, 0.8f, 0.3f);
                            break;
                        case KoreanCardType.Trick:
                            typeIcon = "🎭 트릭";
                            cardColor = new Color(0.8f, 0.3f, 1f);
                            break;
                        default:
                            typeIcon = "❓ 기타";
                            cardColor = Color.gray;
                            break;
                    }
                    
                    texts[0].text = typeIcon;
                    texts[0].color = cardColor;
                    texts[1].text = cardData.name;
                    texts[2].text = cardData.description;
                }
                
                // 카드 배경 색상
                var cardBg = cardObj.GetComponent<Image>();
                if (cardBg != null)
                {
                    switch (cardData.type)
                    {
                        case KoreanCardType.Attack:
                            cardBg.color = new Color(0.3f, 0.1f, 0.1f, 0.9f);
                            break;
                        case KoreanCardType.Defense:
                            cardBg.color = new Color(0.1f, 0.15f, 0.3f, 0.9f);
                            break;
                        case KoreanCardType.Evade:
                            cardBg.color = new Color(0.1f, 0.3f, 0.15f, 0.9f);
                            break;
                        case KoreanCardType.Magic:
                            cardBg.color = new Color(0.3f, 0.25f, 0.1f, 0.9f);
                            break;
                        case KoreanCardType.Trick:
                            cardBg.color = new Color(0.25f, 0.1f, 0.3f, 0.9f);
                            break;
                        default:
                            cardBg.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
                            break;
                    }
                }
                
                // 버튼 이벤트
                var button = cardObj.GetComponent<Button>();
                if (button != null)
                {
                    int index = i; // 클로저 문제 방지
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(() => SelectCard(index));
                }
                
                cardObjects.Add(cardObj);
            }
        }
        
        void SelectCard(int index)
        {
            if (combatSystem != null && combatSystem.IsInCombat)
            {
                // TODO: Implement card selection
                // combatSystem.SelectCard(index);
            }
        }
        
        void AddBattleLog(string message, Color color)
        {
            // 색상 태그 추가
            string colorHex = ColorUtility.ToHtmlStringRGB(color);
            string formattedMessage = $"<color=#{colorHex}>{message}</color>";
            
            battleLog.Add(formattedMessage);
            
            // 최대 라인 수 제한
            if (battleLog.Count > MAX_LOG_LINES)
            {
                battleLog.RemoveAt(0);
            }
            
            // 로그 표시
            if (battleLogText != null)
            {
                battleLogText.text = string.Join("\n", battleLog);
            }
        }
        

        
        public void QuickBattle()
        {
            if (combatSystem != null && combatSystem.IsInCombat)
            {
                combatSystem.QuickBattle();
            }
        }
        
        void TryEscape()
        {
            if (combatSystem != null && combatSystem.IsInCombat)
            {
                // 도주 로직 (CP 차이 기반)
                float escapeChance = 0.3f + (combatSystem.PlayerCP - combatSystem.MonsterCP) / 200f;
                escapeChance = Mathf.Clamp(escapeChance, 0.1f, 0.9f);
                
                if (Random.value < escapeChance)
                {
                    AddBattleLog("도주 성공!", Color.green);
                    ShowResult(false, 0, 0, new List<string>());
                }
                else
                {
                    AddBattleLog("도주 실패!", Color.red);
                }
            }
        }
        
        void ShowResult(bool victory, int expGain, int goldGain, List<string> drops)
        {
            if (resultPanel != null)
            {
                resultPanel.SetActive(true);
                
                if (resultTitleText != null)
                {
                    resultTitleText.text = victory ? "🎉 전투 승리!" : "💀 전투 종료";
                    resultTitleText.color = victory ? Color.green : Color.red;
                }
                
                if (resultRewardsText != null)
                {
                    string rewards = "";
                    
                    if (victory)
                    {
                        rewards += $"경험치: +{expGain}\n";
                        rewards += $"골드: +{goldGain}\n";
                        
                        if (drops.Count > 0)
                        {
                            rewards += "\n획득 아이템:\n";
                            foreach (var item in drops)
                            {
                                rewards += $"  • {item}\n";
                            }
                        }
                    }
                    else
                    {
                        rewards = "다음에 다시 도전하세요!";
                    }
                    
                    resultRewardsText.text = rewards;
                }
            }
            
            // 버튼 비활성화
            if (quickBattleButton != null) quickBattleButton.interactable = false;
            if (escapeButton != null) escapeButton.interactable = false;
        }
        
        public void ContinueBattle()
        {
            Debug.Log("[v147] ContinueBattle called");
            HideUI();
            
            // v147 - Call Game.OnCombatComplete directly
            var game = Game.Instance;
            if (game != null)
            {
                Debug.Log("[v147] Calling Game.OnCombatComplete");
                game.OnCombatComplete();
            }
            else
            {
                Debug.LogError("[v147] Game.Instance is null!");
            }
        }
        
        void ShowUI()
        {
            Debug.Log("[v147] DeckCombatUI.ShowUI called");
            
            // v147 - Ensure GameObject is active
            if (!gameObject.activeSelf)
            {
                Debug.Log("[v147] Activating DeckCombatUI GameObject");
                gameObject.SetActive(true);
            }
            
            // v147 - Ensure combatPanel exists and is visible
            if (combatPanel == null)
            {
                Debug.LogError("[v147] Combat panel is null! Creating it now...");
                CreateCombatUIElements();
            }
            
            if (combatPanel != null)
            {
                combatPanel.SetActive(true);
                Debug.Log($"[v147] Combat panel activated - active: {combatPanel.activeSelf}");
                
                // v147 - Force panel to front
                combatPanel.transform.SetAsLastSibling();
                
                // v147 - Make sure it's visible
                var canvasGroup = combatPanel.GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                    canvasGroup = combatPanel.AddComponent<CanvasGroup>();
                canvasGroup.alpha = 1f;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            }
            else
            {
                Debug.LogError("[v147] Failed to create combat panel!");
            }
            
            if (resultPanel != null)
                resultPanel.SetActive(false);
            
            // 버튼 활성화
            if (quickBattleButton != null) quickBattleButton.interactable = true;
            if (escapeButton != null) escapeButton.interactable = true;
        }
        
        void HideUI()
        {
            Debug.Log("[DeckCombatUI] HideUI called");
            
            // v134 - combatPanel도 숨김
            if (combatPanel != null)
                combatPanel.SetActive(false);
                
            gameObject.SetActive(false);
        }
        
        // Public method for Game.cs
        public void EndCombat()
        {
            HideUI();
            
            // Clean up combat
            if (combatSystem != null && combatSystem.IsInCombat)
            {
                combatSystem.EndCombat(false);
            }
        }
        
        // Methods for CreateUI partial
        public void ResetPlacement()
        {
            // TODO: Implement reset placement
        }
        
        public void ConfirmPlacement()
        {
            if (combatSystem != null)
            {
                combatSystem.ConfirmPlacement();
            }
        }
        
        void OnDestroy()
        {
            // 이벤트 구독 해제
            if (combatSystem != null)
            {
                combatSystem.LogUpdate -= AddBattleLog;
                // combatSystem.OnUIUpdate -= UpdateUI;
                // combatSystem.OnHandUpdate -= UpdateHand;
                combatSystem.CombatEnded -= ShowResult;
            }
        }
    }
}