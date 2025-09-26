// Version: v259 - P0 치명 버그 ?�정 ?�료
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Sproject
{
    public class CardCombatUI : MonoBehaviour
    {
        [Header("Root Containers")]
        public GameObject combatRoot;
        public GameObject vsArea;
        public GameObject playerField;
        public GameObject dragCanvas;
        
        [Header("VS Area Elements")]
        public Image monsterPortrait;
        public Image monsterIllustration;
        public Slider monsterHPBar;
        public Text monsterHPText;
        public Transform enemySlots;
        public Text battleLog;
        public GameObject battleLogMask;
        
        [Header("Player Field Elements")]  
        public Image playerPortrait;
        public Slider playerHPBar;
        public Text playerHPText;
        public Transform mySlots;
        public Transform handArea;
        public Button endTurnButton;
        public Button resetButton;
        public Button escapeButton;
        
        [Header("Critical Indicators")]
        public Image[] criticalIndicators = new Image[3];
        
        [Header("Settings")]
        public Vector2 cardSize = new Vector2(80, 120);
        public Vector2 slotSize = new Vector2(100, 140);
        public float cardSpacing = 90f;
        public float slotSpacing = 120f;
        
        // Combat System
        public CardCombatSystem combatSystem { get; private set; }
        
        // Card Management
        private Dictionary<string, CardView> cardViewsByUid = new Dictionary<string, CardView>();
        private List<CardView> playerHandViews = new List<CardView>();
        private List<CardView> monsterCardViews = new List<CardView>();
        private HashSet<string> placedCardUids = new HashSet<string>();
        
        // State Flags
        private bool isProcessingAction = false;
        private List<string> battleLogLines = new List<string>();
        
        // Feature Flags
        private Dictionary<string, object> featureFlags;
        
        void Awake()
        {
            LoadFeatureFlags();
            
            // v259 - P0-01 ?�정: 카드 ?�수 콜백 ?�록
            if (SlotManager.Instance != null)
            {
                SlotManager.Instance.onCardReturnedToHand = OnCardReturnedToHand;
            }
        }
        
        void Start()
        {
            // v204 - DISABLED auto-initialization to prevent combat on game start
            // Only initialize when explicitly called
            Debug.Log("[CardCombatUI] Start called - waiting for explicit initialization");
        }
        
        void LoadFeatureFlags()
        {
            var flagsAsset = Resources.Load<TextAsset>("Config/feature_flags");
            if (flagsAsset != null)
            {
                featureFlags = MiniJSON.Json.Deserialize(flagsAsset.text) as Dictionary<string, object>;
                Debug.Log($"[CardCombatUI] Loaded {featureFlags?.Count ?? 0} feature flags");
            }
            else
            {
                featureFlags = new Dictionary<string, object>();
                Debug.LogWarning("[CardCombatUI] feature_flags.json not found, using defaults");
            }
        }
        
        bool GetFlag(string key, bool defaultValue = false)
        {
            if (featureFlags != null && featureFlags.ContainsKey(key))
            {
                return System.Convert.ToBoolean(featureFlags[key]);
            }
            return defaultValue;
        }
        
        float GetFlagFloat(string key, float defaultValue = 0f)
        {
            if (featureFlags != null && featureFlags.ContainsKey(key))
            {
                return System.Convert.ToSingle(featureFlags[key]);
            }
            return defaultValue;
        }
        
        // v259 - P0-01 ?�정: 카드가 ?�패�??�아??콜백
        void OnCardReturnedToHand(CardInstance card)
        {
            if (card == null) return;
            
            Debug.Log($"[CardCombatUI] Card returned to hand: {card.cardData.cardName}");
            
            // 카드�?찾기
            if (cardViewsByUid.TryGetValue(card.instanceId, out var view))
            {
                // ?�패�??�동
                var targetPos = CalculateHandPosition(card);
                view.MoveToHand(handArea, targetPos);
                view.canvasGroup.blocksRaycasts = true;
                view.canvasGroup.interactable = true;
                
                // ?�패?�서 ?�거
                placedCardUids.Remove(card.instanceId);
            }
            else
            {
                // 뷰�? ?�으�??�로 ?�성
                Debug.LogWarning($"[CardCombatUI] View not found for {card.cardData.cardName}, creating new...");
                var cardObj = CreateCard(card, handArea);
                var newView = cardObj.GetComponent<CardView>();
                newView.Initialize(card, this);
                newView.SetDragCanvas(dragCanvas.transform);
                playerHandViews.Add(newView);
                cardViewsByUid[card.instanceId] = newView;
            }
            
            // ?�패 ?�배�?            ArrangeHandManual();
            UpdateBattleButton();
        }
        
        public void Initialize(CardCombatSystem system)
        {
            Debug.Log("[CardCombatUI] Initialize with integrated layout");
            combatSystem = system;
            
            // ?�태 초기??            cardViewsByUid.Clear();
            playerHandViews.Clear();
            monsterCardViews.Clear();
            placedCardUids.Clear();
            battleLogLines.Clear();
            
            // UI ?�성 ?�는 검�?            if (combatRoot == null)
            {
                CreateIntegratedUI();
            }
            
            SetupSlots();
            UpdateUI();
            ShowCombatPanel(true);
            
            // 버튼 초기 ?�태
            UpdateBattleButton();
            
            // ?�태 가???�작
            StartCoroutine(StateGuardRoutine());
            
            Debug.Log("[CardCombatUI] Initialize complete");
        }
        
        void CreateIntegratedUI()
        {
            Debug.Log("[CardCombatUI] Creating integrated UI layout");
            
            // 메인 캔버??찾기/?�성
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                canvas = new GameObject("Canvas");
                var canvasComp = canvas.AddComponent<Canvas>();
                canvasComp.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.AddComponent<CanvasScaler>();
                canvas.AddComponent<GraphicRaycaster>();
            }
            
            // 기존 ?�널 ?�기�?            HideExistingPanels();
            
            // Ensure EventSystem exists
            EnsureEventSystem();
            
            // CombatRoot ?�성
            combatRoot = CreatePanel("CombatRoot", canvas.transform, Vector2.zero, Vector2.one);
            var rootImg = combatRoot.GetComponent<Image>();
            rootImg.color = new Color(0.05f, 0.05f, 0.08f, 1f);
            rootImg.raycastTarget = false; // A) ?�널 ?�릭 차단 ?�거
            
            // VS Area (?�단 58%)
            vsArea = CreatePanel("VSArea", combatRoot.transform, 
                new Vector2(0, 0.42f), Vector2.one);
            vsArea.GetComponent<Image>().raycastTarget = false; // A) VS Area ?�릭 차단 ?�거
            CreateVSAreaElements();
            
            // Player Field (?�단 42%)
            playerField = CreatePanel("PlayerField", combatRoot.transform,
                Vector2.zero, new Vector2(1, 0.42f));
            playerField.GetComponent<Image>().raycastTarget = false; // A) Player Field ?�릭 차단 ?�거
            CreatePlayerFieldElements();
            
            // DragCanvas (최상?? ?�래�??�용)
            dragCanvas = CreatePanel("DragCanvas", combatRoot.transform, 
                Vector2.zero, Vector2.one);
            var dragCanvasComp = dragCanvas.AddComponent<Canvas>();
            dragCanvasComp.overrideSorting = true;
            dragCanvasComp.sortingOrder = 1000;
            dragCanvas.AddComponent<GraphicRaycaster>();
            
            Debug.Log("[CardCombatUI] Integrated UI created successfully");
        }
        
        GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var image = panel.AddComponent<Image>();
            image.color = new Color(0, 0, 0, 0); // ?�명
            
            return panel;
        }
        
        void CreateVSAreaElements()
        {
            // Monster Portrait (240x240, 좌측 ?�단)
            var portraitObj = new GameObject("MonsterPortrait");
            portraitObj.transform.SetParent(vsArea.transform, false);
            var portraitRect = portraitObj.AddComponent<RectTransform>();
            portraitRect.anchorMin = new Vector2(0, 1);
            portraitRect.anchorMax = new Vector2(0, 1);
            portraitRect.anchoredPosition = new Vector2(140, -140);
            portraitRect.sizeDelta = new Vector2(240, 240);
            monsterPortrait = portraitObj.AddComponent<Image>();
            monsterPortrait.color = new Color(0.5f, 0.2f, 0.2f);
            
            // Monster HP Bar (?�측 ?�단)
            CreateMonsterHPBar();
            
            // Monster Illustration (중앙 ??배경)
            var illustObj = new GameObject("MonsterIllustration");
            illustObj.transform.SetParent(vsArea.transform, false);
            var illustRect = illustObj.AddComponent<RectTransform>();
            illustRect.anchorMin = new Vector2(0.2f, 0.2f);
            illustRect.anchorMax = new Vector2(0.8f, 0.8f);
            monsterIllustration = illustObj.AddComponent<Image>();
            monsterIllustration.color = new Color(0.3f, 0.2f, 0.2f, 0.3f);
            monsterIllustration.raycastTarget = false; // A) 배경 ?��?지 ?�릭 차단 ?�거
            
            // Enemy Slots (중앙 ?�단, ??540)
            var enemySlotsObj = new GameObject("EnemySlots");
            enemySlotsObj.transform.SetParent(vsArea.transform, false);
            var enemySlotsRect = enemySlotsObj.AddComponent<RectTransform>();
            enemySlotsRect.anchorMin = new Vector2(0.5f, 0);
            enemySlotsRect.anchorMax = new Vector2(0.5f, 0);
            enemySlotsRect.anchoredPosition = new Vector2(0, 80);
            enemySlotsRect.sizeDelta = new Vector2(540, 140);
            enemySlots = enemySlotsObj.transform;
            
            // Battle Log (반투�? ?�측)
            CreateBattleLog();
        }
        
        void CreatePlayerFieldElements()
        {
            // Player Portrait (200x200, 좌측 ?�단)
            var portraitObj = new GameObject("PlayerPortrait");
            portraitObj.transform.SetParent(playerField.transform, false);
            var portraitRect = portraitObj.AddComponent<RectTransform>();
            portraitRect.anchorMin = Vector2.zero;
            portraitRect.anchorMax = Vector2.zero;
            portraitRect.anchoredPosition = new Vector2(120, 120);
            portraitRect.sizeDelta = new Vector2(200, 200);
            playerPortrait = portraitObj.AddComponent<Image>();
            playerPortrait.color = new Color(0.2f, 0.3f, 0.5f);
            
            // Player HP Bar (좌측 ?�단)
            CreatePlayerHPBar();
            
            // My Slots (중앙 ?�단, Enemy Slots?� ?�직 ?�렬)
            var mySlotsObj = new GameObject("MySlots");
            mySlotsObj.transform.SetParent(playerField.transform, false);
            var mySlotsRect = mySlotsObj.AddComponent<RectTransform>();
            mySlotsRect.anchorMin = new Vector2(0.5f, 1);
            mySlotsRect.anchorMax = new Vector2(0.5f, 1);
            mySlotsRect.anchoredPosition = new Vector2(0, -80);
            mySlotsRect.sizeDelta = new Vector2(540, 140);
            mySlots = mySlotsObj.transform;
            
            // Buttons (?�측 ?�단)
            CreateButtons();
            
            // Hand Area (중앙 ?�단)
            var handAreaObj = new GameObject("HandArea");
            handAreaObj.transform.SetParent(playerField.transform, false);
            var handRect = handAreaObj.AddComponent<RectTransform>();
            handRect.anchorMin = new Vector2(0.5f, 0);
            handRect.anchorMax = new Vector2(0.5f, 0);
            handRect.anchoredPosition = new Vector2(0, 60);
            handRect.sizeDelta = new Vector2(800, 120);
            handArea = handAreaObj.transform;
        }
        
        void CreateMonsterHPBar()
        {
            var hpBarObj = new GameObject("MonsterHP");
            hpBarObj.transform.SetParent(vsArea.transform, false);
            var hpRect = hpBarObj.AddComponent<RectTransform>();
            hpRect.anchorMin = new Vector2(1, 1);
            hpRect.anchorMax = new Vector2(1, 1);
            hpRect.anchoredPosition = new Vector2(-150, -40);
            hpRect.sizeDelta = new Vector2(250, 30);
            
            var bg = hpBarObj.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            monsterHPBar = hpBarObj.AddComponent<Slider>();
            monsterHPBar.fillRect = CreateHPFill(hpBarObj.transform, Color.red);
            monsterHPBar.value = 1f;
            monsterHPBar.interactable = false;  // HP�??�래�?방�?
            
            // HP Text
            var textObj = new GameObject("HPText");
            textObj.transform.SetParent(hpBarObj.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            monsterHPText = textObj.AddComponent<Text>();
            monsterHPText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            monsterHPText.text = "Monster: 100/100";
            monsterHPText.fontSize = 16;
            monsterHPText.color = Color.white;
            monsterHPText.alignment = TextAnchor.MiddleCenter;
        }
        
        void CreatePlayerHPBar()
        {
            var hpBarObj = new GameObject("PlayerHP");
            hpBarObj.transform.SetParent(playerField.transform, false);
            var hpRect = hpBarObj.AddComponent<RectTransform>();
            hpRect.anchorMin = new Vector2(0, 1);
            hpRect.anchorMax = new Vector2(0, 1);
            hpRect.anchoredPosition = new Vector2(150, -40);
            hpRect.sizeDelta = new Vector2(250, 30);
            
            var bg = hpBarObj.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            playerHPBar = hpBarObj.AddComponent<Slider>();
            playerHPBar.fillRect = CreateHPFill(hpBarObj.transform, Color.green);
            playerHPBar.value = 1f;
            playerHPBar.interactable = false;  // HP�??�래�?방�?
            
            // HP Text
            var textObj = new GameObject("HPText");
            textObj.transform.SetParent(hpBarObj.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            playerHPText = textObj.AddComponent<Text>();
            playerHPText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            playerHPText.text = "Player: 100/100";
            playerHPText.fontSize = 16;
            playerHPText.color = Color.white;
            playerHPText.alignment = TextAnchor.MiddleCenter;
        }
        
        void CreateBattleLog()
        {
            // Battle Log Container with Mask
            var logContainer = new GameObject("BattleLogMask");
            logContainer.transform.SetParent(vsArea.transform, false);
            var containerRect = logContainer.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.7f, 0);
            containerRect.anchorMax = new Vector2(1, 0.3f);
            containerRect.offsetMin = new Vector2(10, 10);
            containerRect.offsetMax = new Vector2(-10, -10);
            
            var containerBg = logContainer.AddComponent<Image>();
            containerBg.color = new Color(0, 0, 0, 0.6f);
            
            var mask = logContainer.AddComponent<Mask>();
            mask.showMaskGraphic = true;
            
            battleLogMask = logContainer;
            
            // Battle Log Text
            var logTextObj = new GameObject("BattleLog");
            logTextObj.transform.SetParent(logContainer.transform, false);
            var logRect = logTextObj.AddComponent<RectTransform>();
            logRect.anchorMin = Vector2.zero;
            logRect.anchorMax = Vector2.one;
            logRect.offsetMin = new Vector2(5, 5);
            logRect.offsetMax = new Vector2(-5, -5);
            
            battleLog = logTextObj.AddComponent<Text>();
            battleLog.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            battleLog.fontSize = 12;
            battleLog.color = new Color(0.9f, 0.9f, 0.9f);
            battleLog.alignment = TextAnchor.UpperLeft;
            battleLog.text = "";
        }
        
        void CreateButtons()
        {
            var buttonContainer = new GameObject("Buttons");
            buttonContainer.transform.SetParent(playerField.transform, false);
            var containerRect = buttonContainer.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(1, 1);
            containerRect.anchorMax = new Vector2(1, 1);
            containerRect.anchoredPosition = new Vector2(-100, -40);
            containerRect.sizeDelta = new Vector2(200, 100);
            
            // End Turn Button (빨강)
            endTurnButton = CreateButton("EndTurn", buttonContainer.transform,
                new Vector2(0, 0), "END TURN", new Color(0.7f, 0.2f, 0.2f));
            endTurnButton.onClick.AddListener(OnEndTurnClick);
            
            // Reset Button (?�색)
            resetButton = CreateButton("Reset", buttonContainer.transform,
                new Vector2(-70, 0), "RESET", new Color(0.2f, 0.6f, 0.2f));
            resetButton.onClick.AddListener(OnResetClick);
            
            // Escape Button (?�색)
            escapeButton = CreateButton("Escape", buttonContainer.transform,
                new Vector2(-140, 0), "ESCAPE", new Color(0.4f, 0.4f, 0.4f));
            escapeButton.onClick.AddListener(OnEscapeClick);
        }
        
        Button CreateButton(string name, Transform parent, Vector2 position, string text, Color color)
        {
            var buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(parent, false);
            var rect = buttonObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(60, 30);
            
            var image = buttonObj.AddComponent<Image>();
            image.color = color;
            
            var button = buttonObj.AddComponent<Button>();
            
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var textComp = textObj.AddComponent<Text>();
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComp.text = text;
            textComp.fontSize = 12;
            textComp.color = Color.white;
            textComp.alignment = TextAnchor.MiddleCenter;
            
            return button;
        }
        
        RectTransform CreateHPFill(Transform parent, Color color)
        {
            var fillArea = new GameObject("FillArea");
            fillArea.transform.SetParent(parent, false);
            var fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = Vector2.zero;
            fillAreaRect.offsetMax = Vector2.zero;
            
            var fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            var fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(1, 1);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            
            var fillImage = fill.AddComponent<Image>();
            fillImage.color = color;
            
            return fillRect;
        }
        
        void SetupSlots()
        {
            if (combatSystem == null) return;
            
            // Enemy Slots (3) - 중앙 ?�렬
            for (int i = 0; i < 3; i++)
            {
                var slotObj = CreateSlot($"EnemySlot_{i}", enemySlots);
                var slotRect = slotObj.GetComponent<RectTransform>();
                slotRect.anchoredPosition = new Vector2((i - 1) * slotSpacing, 0);
                
                // IMPORTANT: Ensure slot can receive clicks
                var slotImg = slotObj.GetComponent<Image>();
                slotImg.raycastTarget = true;
                
                var slot = slotObj.GetComponent<CardSlot>();
                if (slot == null)
                    slot = slotObj.AddComponent<CardSlot>();
                slot.Initialize(combatSystem, this, i, SlotType.Monster);
                combatSystem.monsterSlots[i] = slot;
            }
            
            // My Slots (3) - 중앙 ?�렬
            for (int i = 0; i < 3; i++)
            {
                var slotObj = CreateSlot($"MySlot_{i}", mySlots);
                var slotRect = slotObj.GetComponent<RectTransform>();
                slotRect.anchoredPosition = new Vector2((i - 1) * slotSpacing, 0);
                
                // IMPORTANT: Ensure slot can receive clicks
                var slotImg = slotObj.GetComponent<Image>();
                slotImg.raycastTarget = true;
                
                var slot = slotObj.GetComponent<CardSlot>();
                if (slot == null)
                    slot = slotObj.AddComponent<CardSlot>();
                slot.Initialize(combatSystem, this, i, SlotType.Player);
                combatSystem.playerSlots[i] = slot;
                
                // Critical Indicator
                var critObj = new GameObject($"CritIndicator_{i}");
                critObj.transform.SetParent(slotObj.transform, false);
                var critRect = critObj.AddComponent<RectTransform>();
                critRect.anchorMin = new Vector2(0.5f, 1);
                critRect.anchorMax = new Vector2(0.5f, 1);
                critRect.anchoredPosition = new Vector2(0, 15);
                critRect.sizeDelta = new Vector2(30, 30);
                
                var critImg = critObj.AddComponent<Image>();
                critImg.color = new Color(1f, 0.8f, 0f, 0f);
                criticalIndicators[i] = critImg;
                
                var critText = new GameObject("Star");
                critText.transform.SetParent(critObj.transform, false);
                var starRect = critText.AddComponent<RectTransform>();
                starRect.anchorMin = Vector2.zero;
                starRect.anchorMax = Vector2.one;
                starRect.offsetMin = Vector2.zero;
                starRect.offsetMax = Vector2.zero;
                
                var star = critText.AddComponent<Text>();
                star.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                star.text = "★";
                star.fontSize = 20;
                star.color = Color.yellow;
                star.alignment = TextAnchor.MiddleCenter;
            }
        }
        
        GameObject CreateSlot(string name, Transform parent)
        {
            var slot = new GameObject(name);
            slot.transform.SetParent(parent, false);
            var rect = slot.AddComponent<RectTransform>();
            rect.sizeDelta = slotSize;
            
            var image = slot.AddComponent<Image>();
            image.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            image.raycastTarget = true;
            
            return slot;
        }
        
        void EnsureEventSystem()
        {
            var eventSystem = GameObject.Find("EventSystem");
            if (eventSystem == null)
            {
                Debug.Log("[CardCombatUI] Creating EventSystem");
                eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<EventSystem>();
                eventSystem.AddComponent<StandaloneInputModule>();
            }
            
            // Ensure only one EventSystem
            var allSystems = FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
            if (allSystems.Length > 1)
            {
                Debug.LogWarning($"[CardCombatUI] Multiple EventSystems found ({allSystems.Length}), removing extras");
                for (int i = 1; i < allSystems.Length; i++)
                {
                    Destroy(allSystems[i].gameObject);
                }
            }
        }
        
        void HideExistingPanels()
        {
            var panels = new string[] { "CombatIntro", "GamePlayPanel", "CardCombatPanel" };
            foreach (var panelName in panels)
            {
                var panel = GameObject.Find(panelName);
                if (panel != null) panel.SetActive(false);
            }
        }
        
        // === 카드 ?�성 �??�시 ===
        public void UpdateCards()
        {
            isProcessingAction = false;
            
            // 기존 카드 ?�리
            foreach (var view in playerHandViews)
            {
                if (view != null) Destroy(view.gameObject);
            }
            playerHandViews.Clear();
            cardViewsByUid.Clear();
            placedCardUids.Clear();
            
            // C) DragLayer 비우�?            if (dragCanvas != null)
            {
                for (int i = dragCanvas.transform.childCount - 1; i >= 0; i--)
                {
                    Destroy(dragCanvas.transform.GetChild(i).gameObject);
                }
            }
            
            // ?�레?�어 카드 ?�성 - 부채꼴 배치
            int cardIndex = 0;
            foreach (var card in combatSystem.playerHand)
            {
                var cardObj = CreateCard(card, handArea);
                var cardRect = cardObj.GetComponent<RectTransform>();
                
                var view = cardObj.GetComponent<CardView>();
                view.Initialize(card, this);
                view.SetDragCanvas(dragCanvas.transform);
                playerHandViews.Add(view);
                cardViewsByUid[card.instanceId] = view;
                cardIndex++;
            }
            
            // C) ?�패 배치 - B?? ?�동 좌표�??�용
            ArrangeHandManual();
            
            // 몬스??카드 ?�성 (?��? ?�태)
            foreach (var view in monsterCardViews)
            {
                if (view != null) Destroy(view.gameObject);
            }
            monsterCardViews.Clear();
            
            foreach (var card in combatSystem.monsterHand)
            {
                var cardObj = CreateCard(card, enemySlots);
                cardObj.SetActive(false); // 초기?�는 ?��?
                
                var view = cardObj.GetComponent<CardView>();
                view.Initialize(card, this);
                monsterCardViews.Add(view);
            }
        }
        
        GameObject CreateCard(CardInstance card, Transform parent)
        {
            var cardObj = new GameObject($"Card_{card.instanceId.Substring(0, 8)}");
            cardObj.transform.SetParent(parent, false);
            var rect = cardObj.AddComponent<RectTransform>();
            rect.sizeDelta = cardSize;
            
            var canvasGroup = cardObj.AddComponent<CanvasGroup>();
            var view = cardObj.AddComponent<CardView>();
            
            var bg = cardObj.AddComponent<Image>();
            bg.color = card.cardData.GetCardColor();
            bg.raycastTarget = true;
            
            // 카드 UI ?�소??            CreateCardUIElements(cardObj, card);
            
            view.cardBackground = bg;
            view.cardNameText = cardObj.transform.Find("Name")?.GetComponent<Text>();
            view.cardTypeIcon = cardObj.transform.Find("Icon")?.GetComponent<Text>();
            view.cardDescText = cardObj.transform.Find("Desc")?.GetComponent<Text>();
            view.canvasGroup = canvasGroup;
            
            // ?�식 raycastTarget 비활?�화
            var allGraphics = cardObj.GetComponentsInChildren<Graphic>(true);
            foreach (var graphic in allGraphics)
            {
                if (graphic.gameObject != cardObj)
                {
                    graphic.raycastTarget = false;
                }
            }
            
            return cardObj;
        }
        
        void CreateCardUIElements(GameObject cardObj, CardInstance card)
        {
            // Name
            var nameObj = new GameObject("Name");
            nameObj.transform.SetParent(cardObj.transform, false);
            var nameRect = nameObj.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0.5f, 0.8f);
            nameRect.anchorMax = new Vector2(0.5f, 0.8f);
            nameRect.sizeDelta = new Vector2(70, 20);
            nameRect.anchoredPosition = Vector2.zero;
            
            var nameText = nameObj.AddComponent<Text>();
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameText.text = card.cardData.cardName;
            nameText.fontSize = 10;
            nameText.color = Color.white;
            nameText.alignment = TextAnchor.MiddleCenter;
            nameText.fontStyle = FontStyle.Bold;
            nameText.raycastTarget = false;
            
            // Icon
            var iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(cardObj.transform, false);
            var iconRect = iconObj.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.sizeDelta = new Vector2(40, 40);
            iconRect.anchoredPosition = Vector2.zero;
            
            var iconText = iconObj.AddComponent<Text>();
            iconText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            iconText.text = card.cardData.GetCardIcon();
            iconText.fontSize = 30;
            iconText.color = Color.white;
            iconText.alignment = TextAnchor.MiddleCenter;
            iconText.raycastTarget = false;
            
            // Desc
            var descObj = new GameObject("Desc");
            descObj.transform.SetParent(cardObj.transform, false);
            var descRect = descObj.AddComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0.5f, 0.2f);
            descRect.anchorMax = new Vector2(0.5f, 0.2f);
            descRect.sizeDelta = new Vector2(70, 30);
            descRect.anchoredPosition = Vector2.zero;
            
            var descText = descObj.AddComponent<Text>();
            descText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            descText.text = card.cardData.description;
            descText.fontSize = 9;
            descText.color = new Color(0.9f, 0.9f, 0.9f);
            descText.alignment = TextAnchor.MiddleCenter;
            descText.lineSpacing = 0.9f;
            descText.raycastTarget = false;
        }
        
        // === ?�력 처리 ===
        public void RequestPlaceCard(CardInstance card, int slotIndex)
        {
            if (isProcessingAction || card == null) return;
            
            StartCoroutine(ProcessPlaceCard(card, slotIndex));
        }
        
        IEnumerator ProcessPlaceCard(CardInstance card, int slotIndex)
        {
            isProcessingAction = true;
            
            if (slotIndex < 0 || slotIndex >= 3)
            {
                isProcessingAction = false;
                yield break;
            }
            
            var targetSlot = combatSystem.playerSlots[slotIndex];
            if (targetSlot.placedCard != null)
            {
                isProcessingAction = false;
                yield break;
            }
            
            if (SlotManager.Instance.TryPlaceCard(card, targetSlot))
            {
                placedCardUids.Add(card.instanceId);
                card.currentSlotIndex = slotIndex;
                UpdateBattleButton();
            }
            
            Canvas.ForceUpdateCanvases();
            yield return null;
            isProcessingAction = false;
        }
        
        public void RequestReturnCard(CardInstance card)
        {
            if (isProcessingAction || card == null) return;
            
            StartCoroutine(ProcessReturnCard(card));
        }
        
        IEnumerator ProcessReturnCard(CardInstance card)
        {
            isProcessingAction = true;
            
            if (card.currentSlotIndex >= 0)
            {
                var slot = combatSystem.playerSlots[card.currentSlotIndex];
                if (SlotManager.Instance.TryRemoveCard(card, slot))
                {
                    placedCardUids.Remove(card.instanceId);
                    card.currentSlotIndex = -1;
                    
                    // ?�패�?복�?
                    if (cardViewsByUid.TryGetValue(card.instanceId, out var view))
                    {
                        var targetPos = CalculateHandPosition(card);
                        view.MoveToHand(handArea, targetPos);
                    }
                    
                    UpdateBattleButton();
                }
            }
            
            Canvas.ForceUpdateCanvases();
            yield return null;
            isProcessingAction = false;
        }
        
        Vector2 CalculateHandPosition(CardInstance card)
        {
            int index = 0;
            int totalInHand = 0;
            
            foreach (var kvp in cardViewsByUid)
            {
                if (!placedCardUids.Contains(kvp.Key))
                {
                    if (kvp.Key == card.instanceId)
                        index = totalInHand;
                    totalInHand++;
                }
            }
            
            float startX = -(totalInHand - 1) * cardSpacing * 0.5f;
            return new Vector2(startX + index * cardSpacing, 0);
        }
        
        void UpdateBattleButton()
        {
            if (endTurnButton == null) return;
            
            int placedCount = placedCardUids.Count;
            bool canBattle = placedCount == 3;
            
            // Auto end turn when 3 cards placed (if enabled)
            if (canBattle && GetFlag("Combat.AutoEndTurnWhen3", false))
            {
                OnEndTurnClick();
                return;
            }
            
            endTurnButton.interactable = canBattle;
            var buttonText = endTurnButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = canBattle ? "END TURN" : $"Place {3 - placedCount}";
            }
        }
        
        // === UI ?�데?�트 ===
        public void UpdateUI(bool animated = false)
        {
            if (combatSystem == null) return;
            
            // HP ?�데?�트
            int playerMaxHP = 20 + (combatSystem.player.CON / 3);
            if (playerHPText != null)
                playerHPText.text = $"Player: {combatSystem.player.HP}/{playerMaxHP}";
            
            if (playerHPBar != null)
            {
                float targetValue = (float)combatSystem.player.HP / playerMaxHP;
                if (animated)
                    StartCoroutine(AnimateHPBar(playerHPBar, targetValue));
                else
                    playerHPBar.value = targetValue;
            }
            
            if (monsterHPText != null && combatSystem.currentMonster != null)
            {
                monsterHPText.text = $"{combatSystem.currentMonster.name}: {combatSystem.currentMonster.currentHP}/{combatSystem.currentMonster.hp}";
            }
            
            if (monsterHPBar != null && combatSystem.currentMonster != null)
            {
                float targetValue = (float)combatSystem.currentMonster.currentHP / combatSystem.currentMonster.hp;
                if (animated)
                    StartCoroutine(AnimateHPBar(monsterHPBar, targetValue));
                else
                    monsterHPBar.value = targetValue;
            }
            
            UpdateCriticalIndicator();
            UpdateCards();
        }
        
        void UpdateCriticalIndicator()
        {
            if (!GetFlag("Combat.Critical.Enabled", true)) return;
            
            for (int i = 0; i < criticalIndicators.Length; i++)
            {
                if (criticalIndicators[i] != null)
                {
                    bool isCritical = (i == combatSystem.criticalSlotIndex);
                    if (isCritical)
                    {
                        // ?�스 ?�니메이??                        float pulse = Mathf.Sin(Time.time * 3f) * 0.2f + 0.8f;
                        criticalIndicators[i].color = new Color(1f, 0.8f, 0f, pulse);
                        criticalIndicators[i].transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 2f) * 0.1f);
                    }
                    else
                    {
                        criticalIndicators[i].color = new Color(1f, 0.8f, 0f, 0f);
                        criticalIndicators[i].transform.localScale = Vector3.one;
                    }
                }
            }
        }
        
        IEnumerator AnimateHPBar(Slider hpBar, float targetValue)
        {
            float startValue = hpBar.value;
            float animTime = 0.5f;
            float elapsed = 0;
            
            while (elapsed < animTime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / animTime;
                t = t * t * (3f - 2f * t); // Easing
                hpBar.value = Mathf.Lerp(startValue, targetValue, t);
                yield return null;
            }
            hpBar.value = targetValue;
        }
        
        public void ShowCombatPanel(bool show)
        {
            if (combatRoot != null)
                combatRoot.SetActive(show);
        }
        
        // === ?�투 로그 ===
        void AddBattleLog(string message)
        {
            battleLogLines.Add($"[{Time.time:F1}] {message}");
            if (battleLogLines.Count > 4)
            {
                battleLogLines.RemoveAt(0);
            }
            
            if (battleLog != null)
            {
                battleLog.text = string.Join("\n", battleLogLines);
            }
        }
        
        // === 버튼 ?�벤??===
        void OnEndTurnClick()
        {
            if (combatSystem != null && endTurnButton.interactable)
            {
                Debug.Log("[CardCombat] Executing battle...");
                endTurnButton.interactable = false;
                StartCoroutine(BattleAnimation());
            }
        }
        
        void OnResetClick()
        {
            Debug.Log("[CardCombat] Reset clicked");
            
            isProcessingAction = false;
            
            // 모든 카드 ?�수
            var cardsToReturn = new List<CardInstance>();
            foreach (var uid in placedCardUids)
            {
                if (cardViewsByUid.TryGetValue(uid, out var view))
                {
                    cardsToReturn.Add(view.cardInstance);
                }
            }
            
            placedCardUids.Clear();
            SlotManager.Instance.ResetAllSlots();
            
            foreach (var card in cardsToReturn)
            {
                card.currentSlotIndex = -1;
                if (cardViewsByUid.TryGetValue(card.instanceId, out var view))
                {
                    var targetPos = CalculateHandPosition(card);
                    view.MoveToHand(handArea, targetPos);
                    view.canvasGroup.blocksRaycasts = true;
                    view.canvasGroup.interactable = true;
                }
            }
            
            // ?�투 ????카드 뽑기
            if (!combatSystem.isInCombat)
            {
                combatSystem.DrawCards();
                combatSystem.GenerateMonsterCards();
                UpdateCards();
            }
            
            UpdateBattleButton();
            Canvas.ForceUpdateCanvases();
        }
        
        void OnEscapeClick()
        {
            Debug.Log("[CardCombat] Escape clicked");
            // TODO: Escape logic
        }
        
        // === ?�투 ?�니메이??===
        IEnumerator BattleAnimation()
        {
            AddBattleLog($"=== Turn {combatSystem.currentTurn + 1} Battle ===");
            
            // v259 - P0-03 ?�정: ?�투 ?�결 �??�금
            var stateController = FindFirstObjectByType<CombatStateController>();
            if (stateController == null)
            {
                stateController = gameObject.AddComponent<CombatStateController>();
            }
            stateController.StartResolving();
            
            // ?�투 �?버튼 비활?�화
            endTurnButton.interactable = false;
            resetButton.interactable = false;
            escapeButton.interactable = false;
            
            // 몬스??카드 배치
            for (int i = 0; i < 3 && i < combatSystem.monsterHand.Count; i++)
            {
                var monsterCard = combatSystem.monsterHand[i];
                var monsterSlot = combatSystem.monsterSlots[i];
                if (monsterSlot != null)
                {
                    monsterSlot.placedCard = monsterCard;
                    monsterCard.currentSlotIndex = i;
                }
            }
            
            // ?�리?�컬 �?강조
            AddBattleLog($"Critical Zone: Slot {combatSystem.criticalSlotIndex + 1} ??);
            
            yield return new WaitForSeconds(0.3f);
            
            // 카드 ?�집�??�출
            yield return StartCoroutine(RevealMonsterCards());
            
            // 카드 충돌 ?�출
            yield return StartCoroutine(CardClashAnimation());
            
            // ?�롯�??�투 ?�결
            for (int i = 0; i < 3; i++)
            {
                var playerSlot = combatSystem?.playerSlots[i];
                var monsterSlot = combatSystem?.monsterSlots[i];
                
                if (playerSlot?.placedCard != null && monsterSlot?.placedCard != null)
                {
                    bool isCritical = (i == combatSystem.criticalSlotIndex);
                    
                    if (isCritical)
                    {
                        AddBattleLog($">>> Slot {i+1} CRITICAL! <<<");
                        yield return StartCoroutine(ShowCriticalEffect(i));
                    }
                    
                    ResolveCombat(playerSlot.placedCard, monsterSlot.placedCard, isCritical);
                    UpdateUI(true);
                    
                    yield return new WaitForSeconds(0.3f);
                }
            }
            
            // ?�투 종료 체크
            bool combatEnded = false;
            if (combatSystem.player.HP <= 0)
            {
                AddBattleLog("=== DEFEAT ===");
                combatSystem.EndCombat();
                combatEnded = true;
            }
            else if (combatSystem.currentMonster.currentHP <= 0)
            {
                AddBattleLog("=== VICTORY! ===");
                combatSystem.EndCombat();
                combatEnded = true;
            }
            else
            {
                combatSystem.NextTurn();
                AddBattleLog($"Turn {combatSystem.currentTurn + 1} ready");
            }
            
            // v259 - P0-04 ?�정: 결과 ?�면 ?�시
            if (combatEnded)
            {
                // CombatStateController?�서 결과 ?�면 처리
                if (stateController != null)
                {
                    bool victory = combatSystem.currentMonster.currentHP <= 0;
                    stateController.ShowResult(victory);
                }
                
                // BATTLE 버튼 ?�구 비활?�화
                endTurnButton.interactable = false;
                var buttonText = endTurnButton.GetComponentInChildren<Text>();
                if (buttonText != null)
                {
                    buttonText.text = "COMBAT ENDED";
                }
            }
            else
            {
                // ?�투 계속 - ?�금 ?�제
                stateController.StartCombat();
                resetButton.interactable = true;
                escapeButton.interactable = true;
                // 리셋
                OnResetClick();
            }
        }
        
        IEnumerator RevealMonsterCards()
        {
            for (int i = 0; i < monsterCardViews.Count && i < 3; i++)
            {
                var view = monsterCardViews[i];
                if (view != null)
                {
                    view.gameObject.SetActive(true);
                    var rect = view.GetComponent<RectTransform>();
                    
                    // ?�집�??�출 (0.15s)
                    float flipTime = 0.15f;
                    float elapsed = 0;
                    while (elapsed < flipTime)
                    {
                        elapsed += Time.deltaTime;
                        float t = elapsed / flipTime;
                        rect.localScale = new Vector3(1f - t, 1f, 1f);
                        yield return null;
                    }
                    
                    // 카드 ?�보 공개
                    view.cardBackground.color = view.cardInstance.cardData.GetCardColor();
                    view.cardNameText.text = view.cardInstance.cardData.cardName;
                    view.cardTypeIcon.text = view.cardInstance.cardData.GetCardIcon();
                    
                    elapsed = 0;
                    while (elapsed < flipTime)
                    {
                        elapsed += Time.deltaTime;
                        float t = elapsed / flipTime;
                        rect.localScale = new Vector3(t, 1f, 1f);
                        yield return null;
                    }
                    rect.localScale = Vector3.one;
                    
                    yield return new WaitForSeconds(0.1f);
                }
            }
        }
        
        IEnumerator CardClashAnimation()
        {
            // 카드?�이 중앙?�로 ?�진
            for (int i = 0; i < 3; i++)
            {
                // TODO: 충돌 ?�니메이??                yield return new WaitForSeconds(0.2f);
            }
        }
        
        IEnumerator ShowCriticalEffect(int slotIndex)
        {
            if (criticalIndicators[slotIndex] != null)
            {
                // ?�리?�컬 ?�스 3??                for (int i = 0; i < 3; i++)
                {
                    criticalIndicators[slotIndex].color = new Color(1f, 1f, 0f, 1f);
                    yield return new WaitForSeconds(0.1f);
                    criticalIndicators[slotIndex].color = new Color(1f, 0.8f, 0f, 0.8f);
                    yield return new WaitForSeconds(0.1f);
                }
            }
        }
        
        void ResolveCombat(CardInstance playerCard, CardInstance monsterCard, bool isCritical)
        {
            var pType = playerCard.cardData.cardType;
            var mType = monsterCard.cardData.cardType;
            
            float critMultiplier = isCritical ? 2.0f : 1.0f;
            string critText = isCritical ? " CRIT " : "";
            
            // ?�투 로그??카드 ?��??�시
            AddBattleLog($"[{playerCard.cardData.cardName}] vs [{monsterCard.cardData.cardName}]");
            
            if (pType == CombatCardType.Attack && mType == CombatCardType.Attack)
            {
                int pDamage = Mathf.RoundToInt(playerCard.cardData.baseDamage * 0.5f * critMultiplier);
                int mDamage = Mathf.RoundToInt(monsterCard.cardData.baseDamage * 0.5f);
                combatSystem.currentMonster.currentHP -= pDamage;
                combatSystem.player.HP -= mDamage;
                AddBattleLog($"??Clash! P:{pDamage}{critText} / M:{mDamage}");
            }
            else if (pType == CombatCardType.Attack && mType == CombatCardType.Defense)
            {
                AddBattleLog($"?�� Monster blocked!");
            }
            else if (pType == CombatCardType.Attack && mType == CombatCardType.Evade)
            {
                float hitChance = 0.4f;
                if (UnityEngine.Random.value < hitChance)
                {
                    int damage = Mathf.RoundToInt(playerCard.cardData.baseDamage * critMultiplier);
                    combatSystem.currentMonster.currentHP -= damage;
                    AddBattleLog($"Hit through evade! -{damage}{critText}");
                }
                else
                {
                    AddBattleLog($"?�� Monster evaded!");
                }
            }
            else if (pType == CombatCardType.Defense && mType == CombatCardType.Attack)
            {
                AddBattleLog("?�� Player blocked!");
            }
            else if (pType == CombatCardType.Evade && mType == CombatCardType.Attack)
            {
                float evadeChance = GetFlagFloat("Combat.Evade.BaseChance", 0.6f);
                if (UnityEngine.Random.value > evadeChance)
                {
                    int damage = monsterCard.cardData.baseDamage;
                    combatSystem.player.HP -= damage;
                    AddBattleLog($"??Monster hit! -{damage}");
                }
                else
                {
                    AddBattleLog("Player evaded!");
                }
            }
            else if (pType == CombatCardType.Defense && mType == CombatCardType.Defense)
            {
                AddBattleLog("?�� Both defending!");
            }
            else if (pType == CombatCardType.Evade && mType == CombatCardType.Evade)
            {
                AddBattleLog("?�� Double evade!");
            }
        }
        
        // === C) ?�패 ?�동 배치 (LayoutGroup ?�거) ===
        void ArrangeHandManual()
        {
            int n = playerHandViews.Count;
            if (n == 0) return;
            
            float radius = 380f;
            float maxAngle = 28f;
            float start = -maxAngle;
            float step = (n == 1) ? 0f : (2f * maxAngle) / (n - 1);
            
            for (int i = 0; i < n; i++)
            {
                if (playerHandViews[i] == null) continue;
                
                var cardRect = playerHandViews[i].GetComponent<RectTransform>();
                float angle = (start + step * i) * Mathf.Deg2Rad;
                
                float x = radius * Mathf.Sin(angle);
                float y = -Mathf.Abs(radius * 0.1f * Mathf.Sin(angle));
                
                cardRect.anchoredPosition = new Vector2(x, y);
                cardRect.localRotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg * 0.6f);
                cardRect.SetAsLastSibling();
            }
        }
        
        // === ?�태 가??루틴 ===
        IEnumerator StateGuardRoutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);
                
                // DragCanvas 체크
                if (dragCanvas != null && dragCanvas.transform.childCount > 0)
                {
                    Debug.LogWarning($"[StateGuard] DragCanvas has {dragCanvas.transform.childCount} orphaned children");
                    for (int i = dragCanvas.transform.childCount - 1; i >= 0; i--)
                    {
                        var child = dragCanvas.transform.GetChild(i);
                        var view = child.GetComponent<CardView>();
                        if (view != null && !view.IsDragging)
                        {
                            // ?�패�?복�?
                            child.SetParent(handArea, false);
                            view.canvasGroup.blocksRaycasts = true;
                        }
                    }
                }
                
                // blocksRaycasts 체크
                foreach (var view in playerHandViews)
                {
                    if (view != null && !view.IsDragging && view.canvasGroup.blocksRaycasts == false)
                    {
                        Debug.LogWarning($"[StateGuard] Fixing blocksRaycasts for {view.name}");
                        view.canvasGroup.blocksRaycasts = true;
                    }
                }
            }
        }
        
        // CardSlot ?�벤??        public void OnSlotClicked(CardSlot slot)
        {
            if (slot.placedCard != null)
            {
                RequestReturnCard(slot.placedCard);
            }
        }
    }
    
    // 간단??JSON ?�서 (Unity ?�장 JsonUtility ?�???�용)
    public static class MiniJSON
    {
        public static class Json
        {
            public static object Deserialize(string json)
            {
                // 간단??JSON ?�싱 (?�제로는 Unity??JsonUtility ?�용 권장)
                var dict = new Dictionary<string, object>();
                
                // 간단???�싱 로직
                json = json.Trim();
                if (json.StartsWith("{") && json.EndsWith("}"))
                {
                    json = json.Substring(1, json.Length - 2);
                    var pairs = json.Split(',');
                    foreach (var pair in pairs)
                    {
                        var keyValue = pair.Split(':');
                        if (keyValue.Length == 2)
                        {
                            var key = keyValue[0].Trim().Trim('"');
                            var value = keyValue[1].Trim();
                            
                            if (value == "true")
                                dict[key] = true;
                            else if (value == "false")
                                dict[key] = false;
                            else if (float.TryParse(value, out float f))
                                dict[key] = f;
                            else
                                dict[key] = value.Trim('"');
                        }
                    }
                }
                
                return dict;
            }
        }
    }
}