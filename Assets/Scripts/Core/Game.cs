// Version: v151 - Partial class fix for combat intro
// Updated to fix compilation error
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Sproject
{
    public partial class Game : MonoBehaviour
    {
        public static Game Instance { get; private set; }
        
        public PlayerState player;
        public PlayerState CurrentPlayer => player;  // v86 - Compatibility property
        public StoryEngine storyEngine;
        public InventorySystem inventorySystem;
        
        // UI References
        public GameObject gamePlayPanel;
        public Text storyText;
        public Transform choiceContainer;
        public GameObject choiceButtonPrefab;
        public Text statsText;
        public Image storyBackground;
        
        // UI Panels
        private GameObject topPanel;      // Stats & Resources
        private GameObject bottomPanel;    // Choices
        private GameObject centerPanel;    // Story
        private GameObject sidePanel;      // Quick Actions
        
        // Systems
        private MainMenu mainMenu;
        private TextEffectSystem textEffectSystem;
        private GameStateManager stateManager;
        private FeedbackSystem feedbackSystem;
        private InventoryUI inventoryUI;
        private MerchantUI merchantUI;
        private MerchantSystem merchantSystem;
        // v150 - DeckCombat 시스템만 사용
        public DeckCombatSystem deckCombatSystem;       // v32 Korean Monster Combat (public for test)
        private DeckCombatUI deckCombatUI;              // v33 Deck Combat UI Fix
        // v234 - CardCombat 시스템 추가
        public CardCombatSystem cardCombatSystem;
        private CardCombatUI cardCombatUI;
        private TooltipSystem tooltipSystem;            // v32 Tooltip System
        private EndingSystem endingSystem;
        public CollectionSystem collectionSystem { get; private set; }
        private CollectionUI collectionUI;
        private SkillSystem skillSystem;
        private SkillUI skillUI;
        private SettingsUI settingsUI;
        private SaveLoadSystem saveLoadSystem; // v8
        private SaveLoadUI saveLoadUI;         // v8
        
        // HP Bar
        private Image hpBar;
        private Image mpBar;
        private Text hpText;
        private Text mpText;
        private float lastHP;
        
        // Play time tracking
        private int gameStartTime;
        private int totalPlayTime;
        
        // Progress tracking v8
        public int progress;
        
        void Awake()
        {
            Debug.Log("[Game] Awake called");
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            
            // CombatScene에서 돌아왔는지 확인
            if (PlayerPrefs.HasKey("CombatResult"))
            {
                StartCoroutine(HandleCombatReturnDelayed());
            }
            
            // v252 - Initialize Sound Manager
            if (SoundManager.Instance == null)
            {
                Debug.Log("[Game] Initializing SoundManager");
                var soundGO = new GameObject("SoundManager");
                soundGO.AddComponent<SoundManager>();
            }
            // v137 - Remove DontDestroyOnLoad to fix Play mode issue
            // DontDestroyOnLoad(gameObject);
            
            // v245 - MainGameFixes removed (file disabled due to damage)
            // if (!GetComponent<MainGameFixes>())
            // {
            //     gameObject.AddComponent<MainGameFixes>();
            // }
            
            // v135 - Auto-fix missing components
            AutoFixComponents();
            
            // v238 - Add CombatSceneLoader
            if (GetComponent<CombatSceneLoader>() == null)
            {
                Debug.Log("[Game] Adding CombatSceneLoader");
                gameObject.AddComponent<CombatSceneLoader>();
            }
            
            Initialize();
        }
        
        void AutoFixComponents()
        {
            Debug.Log("[Game] Auto-fixing components...");
            
            // Remove duplicate DeckCombatUI
            var deckUIs = GetComponents<DeckCombatUI>();
            if (deckUIs.Length > 1)
            {
                Debug.Log($"[Game] Found {deckUIs.Length} DeckCombatUI, removing duplicates");
                for (int i = 1; i < deckUIs.Length; i++)
                {
                    Destroy(deckUIs[i]);
                }
            }
            
            // Ensure MainMenu exists
            if (GetComponent<MainMenu>() == null)
            {
                Debug.Log("[Game] Adding MainMenu component");
                gameObject.AddComponent<MainMenu>();
            }
            
            // Remove any null/missing components
            var components = GetComponents<Component>();
            foreach (var comp in components)
            {
                if (comp == null)
                {
                    Debug.Log("[Game] Removing missing script");
                }
            }
        }
        
        void Initialize()
        {
            Debug.Log("[Game] Initialize started");
            
            // Ensure GameObject is active
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);
            
            player = new PlayerState();
            inventorySystem = new InventorySystem();
            storyEngine = new StoryEngine(player);
            merchantSystem = new MerchantSystem(player);
            // v150 - DeckCombat 시스템만 사용
            deckCombatSystem = new DeckCombatSystem(player, inventorySystem);     // v32 Korean Monster Combat
            endingSystem = new EndingSystem(player);
            collectionSystem = new CollectionSystem(endingSystem);
            skillSystem = new SkillSystem();
            
            // Add core systems first
            if (GetComponent<SoundSystem>() == null)
                gameObject.AddComponent<SoundSystem>();
            if (GetComponent<TutorialSystem>() == null)
                gameObject.AddComponent<TutorialSystem>();
            if (GetComponent<RankingSystem>() == null)
                gameObject.AddComponent<RankingSystem>();
            
            // Add UI systems
            mainMenu = gameObject.AddComponent<MainMenu>();
            textEffectSystem = gameObject.AddComponent<TextEffectSystem>();
            stateManager = gameObject.AddComponent<GameStateManager>();
            feedbackSystem = gameObject.AddComponent<FeedbackSystem>();
            inventoryUI = gameObject.AddComponent<InventoryUI>();
            merchantUI = gameObject.AddComponent<MerchantUI>();
            // v150 - DeckCombat UI
            deckCombatUI = gameObject.AddComponent<DeckCombatUI>();     // v33 Deck Combat UI Fix
            tooltipSystem = gameObject.AddComponent<TooltipSystem>();    // v32 Tooltip System
            collectionUI = gameObject.AddComponent<CollectionUI>();
            skillUI = gameObject.AddComponent<SkillUI>();
            settingsUI = gameObject.AddComponent<SettingsUI>();
            
            // v8 Save/Load
            saveLoadSystem = new SaveLoadSystem();
            saveLoadUI = gameObject.AddComponent<SaveLoadUI>();
            
            gameObject.AddComponent<UILayoutManager>();
            SetupEventSystem();
            Canvas.ForceUpdateCanvases();
            
            // v135 - Ensure mainMenu is properly assigned
            if (mainMenu == null)
            {
                mainMenu = GetComponent<MainMenu>();
                if (mainMenu == null)
                {
                    Debug.Log("[Game] MainMenu not found, adding it");
                    mainMenu = gameObject.AddComponent<MainMenu>();
                }
            }
            
            Debug.Log("[Game] Initialize completed");
            
            // v166 - Don't auto-start, wait for MainMenu
        }
        
        // v165 - Auto start the game to show story UI
        IEnumerator AutoStartGame()
        {
            yield return new WaitForEndOfFrame();
            
            Debug.Log("[v165] Auto-starting new game...");
            StartNewGame();
        }
        
        void StartQuickTest()
        {
            Debug.Log("[Game] Starting quick test");
            
            // 테스트용 플레이어 설정
            player.name = "TestPlayer";
            player.level = 1;
            player.exp = 0;
            player.gold = 100;
            player.HP = 20;
            player.MP = 10;
            player.CON = 10;
            player.MNT = 10;
            player.STR = 10;
            player.DEX = 10;
            player.INT = 10;
            player.DIV = 10;
            player.fame = 0;
            player.infamy = 0;
            player.progress = 0;
            
            // 게임 UI 시작
            StartNewGame();
        }
        
        void Update()
        {
            if (stateManager != null && stateManager.CurrentState == GameState.Playing)
            {
                // Check HP changes for effects
                if (player.HP < lastHP)
                {
                    OnHPLost(lastHP - player.HP);
                }
                lastHP = player.HP;
                
                // Handle input
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                {
                    if (textEffectSystem != null && textEffectSystem.IsAnimating)
                    {
                        textEffectSystem.CompleteAnimation();
                    }
                }
                
                // v259 - 모든 개발자 키 제거 (P0-04 수정)
                // F1, F2, F3, F5, F9 키 완전 비활성화
                // 정식 빌드에서는 개발자 키 사용 불가
                
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    TogglePause();
                }
                
                // Number keys for choices
                for (int i = 1; i <= 9; i++)
                {
                    if (Input.GetKeyDown(KeyCode.Alpha0 + i))
                    {
                        SelectChoice(i - 1);
                    }
                }
            }
        }
        
        void SetupEventSystem()
        {
            var eventSystem = GameObject.Find("EventSystem");
            if (eventSystem == null)
            {
                eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<EventSystem>();
                var inputModule = eventSystem.AddComponent<StandaloneInputModule>();
                // v86 - Removed deprecated forceModuleActive
            }
            
            var allEventSystems = FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
            if (allEventSystems.Length > 1)
            {
                for (int i = 1; i < allEventSystems.Length; i++)
                {
                    Destroy(allEventSystems[i].gameObject);
                }
            }
        }
        
        public void CloseAllPopups()
        {
            // v53 - Ensure GameRoot is active before calling methods that need coroutines
            if (!gameObject.activeInHierarchy)
            {
                Debug.LogWarning("[Game] CloseAllPopups: GameRoot inactive, activating it");
                gameObject.SetActive(true);
            }
            
            // Close all UI popups using their public methods
            if (inventoryUI != null)
                inventoryUI.CloseInventory();
            
            if (merchantUI != null)
                merchantUI.CloseMerchant();
            
            if (skillUI != null)
                skillUI.Close();
            
            if (collectionUI != null)
                collectionUI.CloseCollection();
            
            if (saveLoadUI != null)
                saveLoadUI.Close();
            
            if (settingsUI != null)
                settingsUI.Close();
            
            // Close combat UI if active - ensure proper cleanup
            if (deckCombatUI != null && deckCombatUI.gameObject.activeInHierarchy)
                deckCombatUI.EndCombat();
            
            // Close pause menu
            if (pauseMenu != null)
                pauseMenu.SetActive(false);
        }
        
        public void StartNewGame()
        {
            Debug.Log("[Game] StartNewGame called");
            
            // Hide main menu first
            if (mainMenu != null && mainMenu.mainMenuPanel != null)
            {
                mainMenu.mainMenuPanel.SetActive(false);
                Debug.Log("[Game] Main menu hidden");
            }
            
            // v53 - Ensure GameObject is active BEFORE closing popups
            if (!gameObject.activeInHierarchy)
            {
                Debug.LogWarning("[Game] Activating GameRoot before StartNewGame operations");
                gameObject.SetActive(true);
            }
            
            // Close any open popups after ensuring GameRoot is active
            CloseAllPopups();
            
            Debug.Log("[Game] Setting up game UI");
            SetupGameUI();
            
            // Make sure game panel is active
            if (gamePlayPanel != null)
            {
                gamePlayPanel.SetActive(true);
                Debug.Log("[Game] Game panel activated");
            }
            else
            {
                Debug.LogError("[Game] gamePlayPanel is null!");
            }
            
            // UILayoutManager 초기화 확인
            if (GetComponent<UILayoutManager>() == null)
            {
                gameObject.AddComponent<UILayoutManager>();
            }
            
            inventoryUI.Initialize(inventorySystem);
            
            if (skillSystem != null && skillUI != null)
            {
                skillSystem.Initialize(player, storyEngine);
                skillUI.Initialize(skillSystem, player);
            }
            
            try
            {
                if (merchantUI != null && merchantSystem != null && inventorySystem != null)
                    merchantUI.Initialize(merchantSystem, inventorySystem);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[Game] Failed to initialize merchant UI: {e.Message}");
            }
            
            // v129 - DeckCombatSystem 초기화 확인
            if (deckCombatSystem == null)
            {
                deckCombatSystem = new DeckCombatSystem(player, inventorySystem);
            }
            
            if (deckCombatUI == null)
            {
                deckCombatUI = gameObject.AddComponent<DeckCombatUI>();
            }
            
            if (collectionUI != null && collectionSystem != null)
                collectionUI.Initialize(collectionSystem);
            
            // v8 SaveLoad 초기화
            if (saveLoadUI != null && saveLoadSystem != null)
                saveLoadUI.Initialize(saveLoadSystem, player, this);
            
            storyEngine.StartGame();
            stateManager.ChangeState(GameState.Playing);
            
            // Record game start time
            gameStartTime = (int)Time.time;
            
            // v55 - Moved item adding to DelayedStartAndDisplay
            gamePlayPanel.SetActive(true);
            
            // v54 - Ensure GameObject is active before any operations
            if (!gameObject.activeInHierarchy)
            {
                Debug.LogWarning("[Game] Forcing GameRoot activation");
                gameObject.SetActive(true);
            }
            
            // v54 - Wait a frame then start display
            StartCoroutine(DelayedStartAndDisplay());
            Debug.Log("[Game] Game started successfully");
        }
        
        System.Collections.IEnumerator DelayedStartAndDisplay()
        {
            // v54 - Wait for GameObject to be fully active
            yield return new WaitForEndOfFrame();
            
            // Add starting items after UI is ready
            inventorySystem.AddItem("potion_health", 3);
            inventorySystem.AddItem("rope", 1);
            inventorySystem.AddItem("sword_basic", 1);
            
            // Now safely call UpdateDisplay
            UpdateDisplay();
            
            // Fade effect
            feedbackSystem?.FadeFromBlack(1f);
            
            // v129 - 자동 전투 테스트 제거 (스토리에서만 전투)
        }
        
        // v129 - 자동 전투 테스트 제거
        
        void DirectStartAndDisplay()
        {
            // v54 - This method should not be called anymore
            Debug.LogError("[Game] DirectStartAndDisplay called - this shouldn't happen!");
            
            // Add starting items
            inventorySystem.AddItem("potion_health", 3);
            inventorySystem.AddItem("rope", 1);
            inventorySystem.AddItem("sword_basic", 1);
            
            UpdateDisplay();
            feedbackSystem?.FadeFromBlack(1f);
        }
        
        void SetupGameUI()
        {
            if (gamePlayPanel != null) return;
            
            var canvas = UIHelper.GetCanvas();
            
            // Main game panel with dark theme
            gamePlayPanel = UIHelper.CreatePanel(canvas, "GamePlayPanel");
            var bg = gamePlayPanel.GetComponent<Image>();
            if (bg != null)
                bg.color = new Color(0.05f, 0.05f, 0.08f, 1f);
            
            // === TOP PANEL - Stats & Resources ===
            topPanel = new GameObject("TopPanel", typeof(RectTransform));
            topPanel.transform.SetParent(gamePlayPanel.transform, false);
            var topBg = topPanel.AddComponent<Image>();
            topBg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            
            var topRect = topPanel.GetComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0, 0.92f);
            topRect.anchorMax = new Vector2(1, 1);
            topRect.offsetMin = Vector2.zero;
            topRect.offsetMax = Vector2.zero;
            
            CreateTopPanelContent();
            
            // === CENTER PANEL - Story Display ===
            centerPanel = new GameObject("CenterPanel", typeof(RectTransform));
            centerPanel.transform.SetParent(gamePlayPanel.transform, false);
            
            var centerRect = centerPanel.GetComponent<RectTransform>();
            centerRect.anchorMin = new Vector2(0.05f, 0.3f);
            centerRect.anchorMax = new Vector2(0.95f, 0.92f);
            centerRect.offsetMin = Vector2.zero;
            centerRect.offsetMax = Vector2.zero;
            
            CreateStoryDisplay();
            
            // === BOTTOM PANEL - Choices ===
            bottomPanel = new GameObject("BottomPanel", typeof(RectTransform));
            bottomPanel.transform.SetParent(gamePlayPanel.transform, false);
            
            var bottomRect = bottomPanel.GetComponent<RectTransform>();
            bottomRect.anchorMin = new Vector2(0.1f, 0.02f);
            bottomRect.anchorMax = new Vector2(0.9f, 0.28f);
            bottomRect.offsetMin = Vector2.zero;
            bottomRect.offsetMax = Vector2.zero;
            
            CreateChoiceContainer();
            
            // === SIDE PANEL - Quick Actions ===
            CreateSidePanel();
            
            // Create button prefab
            CreateButtonPrefab();
        }
        
        void CreateTopPanelContent()
        {
            // Character name & level
            var nameText = UIHelper.CreateText(topPanel.transform, "CharName", "", 18,
                                              new Vector2(0.1f, 0.5f), Color.white);
            
            // HP Bar
            CreateResourceBar(topPanel.transform, "HP", new Vector2(0.3f, 0.5f), 
                            new Vector2(0.45f, 0.5f), Color.red, out hpBar, out hpText);
            
            // MP Bar
            CreateResourceBar(topPanel.transform, "MP", new Vector2(0.5f, 0.5f),
                            new Vector2(0.65f, 0.5f), new Color(0.3f, 0.5f, 1f, 1f), out mpBar, out mpText);
            
            // Resources (Gold, Fame, etc)
            statsText = UIHelper.CreateText(topPanel.transform, "StatsText", "", 14,
                                          new Vector2(0.8f, 0.5f), Color.yellow);
            statsText.alignment = TextAnchor.MiddleCenter;
        }
        
        void CreateResourceBar(Transform parent, string name, Vector2 anchorPos, 
                              Vector2 endPos, Color color, out Image fillBar, out Text valueText)
        {
            var barContainer = new GameObject(name + "Bar", typeof(RectTransform));
            barContainer.transform.SetParent(parent, false);
            
            var barRect = barContainer.GetComponent<RectTransform>();
            barRect.anchorMin = anchorPos - new Vector2(0.08f, 0.2f);
            barRect.anchorMax = endPos + new Vector2(0.08f, 0.2f);
            barRect.offsetMin = Vector2.zero;
            barRect.offsetMax = Vector2.zero;
            
            // Background
            var barBg = barContainer.AddComponent<Image>();
            barBg.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            
            // Fill
            var fillObj = new GameObject("Fill", typeof(RectTransform));
            fillObj.transform.SetParent(barContainer.transform, false);
            fillBar = fillObj.AddComponent<Image>();
            fillBar.color = color;
            
            var fillRect = fillObj.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0, 0);
            fillRect.anchorMax = new Vector2(1, 1);
            fillRect.offsetMin = new Vector2(2, 2);
            fillRect.offsetMax = new Vector2(-2, -2);
            
            // Text
            valueText = UIHelper.CreateText(barContainer.transform, name + "Text", "100/100", 12,
                                          new Vector2(0.5f, 0.5f), Color.white);
            valueText.alignment = TextAnchor.MiddleCenter;
            
            // Add outline for better visibility
            var outline = valueText.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
        }
        
        void CreateStoryDisplay()
        {
            // Background with gradient
            storyBackground = centerPanel.AddComponent<Image>();
            storyBackground.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);
            
            // Add border
            var border = new GameObject("Border", typeof(RectTransform));
            border.transform.SetParent(centerPanel.transform, false);
            var borderImg = border.AddComponent<Image>();
            borderImg.color = new Color(0.3f, 0.3f, 0.4f, 0.3f);
            var borderRect = border.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = new Vector2(-2, -2);
            borderRect.offsetMax = new Vector2(2, 2);
            border.transform.SetAsFirstSibling();
            
            // Story ScrollView
            var scrollView = new GameObject("StoryScroll", typeof(RectTransform));
            scrollView.transform.SetParent(centerPanel.transform, false);
            var scrollRect = scrollView.AddComponent<ScrollRect>();
            
            var scrollRectTrans = scrollView.GetComponent<RectTransform>();
            scrollRectTrans.anchorMin = new Vector2(0.05f, 0.05f);
            scrollRectTrans.anchorMax = new Vector2(0.95f, 0.95f);
            scrollRectTrans.offsetMin = Vector2.zero;
            scrollRectTrans.offsetMax = Vector2.zero;
            
            // Viewport
            var viewport = new GameObject("Viewport", typeof(RectTransform));
            viewport.transform.SetParent(scrollView.transform, false);
            viewport.AddComponent<RectMask2D>();
            viewport.AddComponent<Image>().color = Color.clear;
            
            var viewportRect = viewport.GetComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            
            // Content
            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            
            var contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 100);
            
            // Story text
            storyText = content.AddComponent<Text>();
            storyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            storyText.fontSize = 20;
            storyText.color = new Color(0.95f, 0.95f, 0.95f, 1f);
            storyText.alignment = TextAnchor.UpperCenter;
            storyText.supportRichText = true;
            storyText.lineSpacing = 1.3f;
            
            // Add content size fitter
            var fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            
            // Setup scroll
            scrollRect.viewport = viewportRect;
            scrollRect.content = contentRect;
            scrollRect.vertical = true;
            scrollRect.horizontal = false;
            
            textEffectSystem.Initialize(storyText);
        }
        
        void CreateChoiceContainer()
        {
            // Choice container with grid layout
            choiceContainer = new GameObject("ChoiceContainer", typeof(RectTransform)).transform;
            choiceContainer.SetParent(bottomPanel.transform, false);
            
            var containerRect = choiceContainer.GetComponent<RectTransform>();
            containerRect.anchorMin = Vector2.zero;
            containerRect.anchorMax = Vector2.one;
            containerRect.offsetMin = new Vector2(10, 10);
            containerRect.offsetMax = new Vector2(-10, -10);
            
            var gridLayout = choiceContainer.gameObject.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(250, 60);
            gridLayout.spacing = new Vector2(15, 10);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 3;
            gridLayout.childAlignment = TextAnchor.MiddleCenter;
        }
        
        void CreateSidePanel()
        {
            sidePanel = new GameObject("SidePanel", typeof(RectTransform));
            sidePanel.transform.SetParent(gamePlayPanel.transform, false);
            
            var sideRect = sidePanel.GetComponent<RectTransform>();
            sideRect.anchorMin = new Vector2(0.96f, 0.3f);
            sideRect.anchorMax = new Vector2(1, 0.92f);
            sideRect.offsetMin = Vector2.zero;
            sideRect.offsetMax = Vector2.zero;
            
            // Quick action buttons
            CreateIconButton(sidePanel.transform, "InvBtn", "🎒", 0.9f, 
                           new UnityEngine.Events.UnityAction(() => inventoryUI.ToggleInventory()));
            
            CreateIconButton(sidePanel.transform, "CollectionBtn", "📚", 0.75f,
                           new UnityEngine.Events.UnityAction(() => collectionUI.OpenCollection()));
            
            CreateIconButton(sidePanel.transform, "SkillBtn", "✨", 0.6f,
                           new UnityEngine.Events.UnityAction(() => skillUI.Toggle()));
            
            CreateIconButton(sidePanel.transform, "SaveBtn", "💾", 0.45f,
                           new UnityEngine.Events.UnityAction(() => {
                               if (saveLoadUI != null)
                                   saveLoadUI.ShowSaveMode();
                               else
                               {
                                   stateManager.SaveGame();
                                   feedbackSystem.ShowFloatingText("저장됨!", Vector3.zero, Color.green, 20);
                               }
                           }));
            
            CreateIconButton(sidePanel.transform, "MenuBtn", "☰", 0.3f,
                           new UnityEngine.Events.UnityAction(() => TogglePause()));
        }
        
        void CreateIconButton(Transform parent, string name, string icon, float yPos, UnityEngine.Events.UnityAction onClick)
        {
            var btn = UIHelper.CreateButton(parent, name, icon, new Vector2(0.5f, yPos), onClick);
            var btnRect = btn.GetComponent<RectTransform>();
            btnRect.sizeDelta = new Vector2(35, 35);
            
            var btnText = btn.GetComponentInChildren<Text>();
            btnText.fontSize = 20;
            
            var btnImg = btn.GetComponent<Image>();
            btnImg.color = new Color(0.2f, 0.2f, 0.25f, 0.8f);
            
            // Hover effect
            var colors = btn.GetComponent<Button>().colors;
            colors.highlightedColor = new Color(0.3f, 0.3f, 0.35f, 1f);
            btn.GetComponent<Button>().colors = colors;
        }
        
        void CreateButtonPrefab()
        {
            choiceButtonPrefab = new GameObject("ButtonPrefab", typeof(RectTransform));
            choiceButtonPrefab.transform.SetParent(transform, false);
            
            var btn = choiceButtonPrefab.AddComponent<Button>();
            var btnImg = choiceButtonPrefab.AddComponent<Image>();
            btnImg.color = new Color(0.15f, 0.15f, 0.2f, 0.95f);
            
            // Add canvas group for fade effects
            var canvasGroup = choiceButtonPrefab.AddComponent<CanvasGroup>();
            
            // Button text
            var btnText = new GameObject("Text", typeof(RectTransform));
            btnText.transform.SetParent(choiceButtonPrefab.transform, false);
            var txt = btnText.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 16;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.supportRichText = true;
            
            var txtRect = btnText.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = new Vector2(10, 0);
            txtRect.offsetMax = new Vector2(-10, 0);
            
            // Success rate indicator
            var rateText = new GameObject("RateText", typeof(RectTransform));
            rateText.transform.SetParent(choiceButtonPrefab.transform, false);
            var rate = rateText.AddComponent<Text>();
            rate.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            rate.fontSize = 11;
            rate.color = new Color(0.7f, 0.7f, 0.7f, 0.8f);
            rate.alignment = TextAnchor.LowerRight;
            rate.text = "";
            
            var rateRect = rateText.GetComponent<RectTransform>();
            rateRect.anchorMin = new Vector2(0.7f, 0);
            rateRect.anchorMax = new Vector2(0.98f, 0.3f);
            rateRect.offsetMin = Vector2.zero;
            rateRect.offsetMax = Vector2.zero;
            
            // Button hover effect
            var colors = btn.colors;
            colors.normalColor = new Color(0.15f, 0.15f, 0.2f, 0.95f);
            colors.highlightedColor = new Color(0.25f, 0.25f, 0.3f, 1f);
            colors.pressedColor = new Color(0.1f, 0.1f, 0.15f, 1f);
            colors.disabledColor = new Color(0.1f, 0.1f, 0.1f, 0.5f);
            btn.colors = colors;
            
            choiceButtonPrefab.SetActive(false);
        }
        
        public void UpdateDisplay()
        {
            if (storyEngine.CurrentStory == null)
            {
                Debug.LogWarning("[Game] CurrentStory is null, getting next story");
                // Get a default story if none exists
                var story = storyEngine.GetNextStory();
                if (story == null)
                {
                    Debug.LogError("[Game] Failed to get any story");
                    return;
                }
                storyEngine.SetCurrentStory(story);
            }
            
            // v252 - Play page turn sound
            SoundManager.Instance?.PlayPageTurn();
            
            // Clear old text
            if (textEffectSystem != null && textEffectSystem.IsAnimating)
            {
                textEffectSystem.CompleteAnimation();
            }
            
            // Display story with fade effect
            string storyTextFormatted = ProcessStoryText(storyEngine.CurrentStory.text);
            textEffectSystem.DisplayText(storyTextFormatted);
            
            // Update UI
            UpdateTopPanel();
            UpdateStoryBackground();
            
            // Clear and show choices
            // v53 - Check active state before stopping coroutines
            if (gameObject.activeInHierarchy)
            {
                StopAllCoroutines(); // 이전 코루틴 중지
            }
            
            foreach(Transform child in choiceContainer)
            {
                if (child.gameObject != choiceButtonPrefab)
                    Destroy(child.gameObject);
            }
            
            // v53 - Check if GameObject is active before starting coroutine
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(ShowChoicesWithFade());
            }
            else
            {
                // Direct choice display without fade if can't use coroutine
                ShowChoicesDirectly();
            }
        }
        
        void UpdateTopPanel()
        {
            // Update character info
            var nameText = topPanel.transform.Find("CharName")?.GetComponent<Text>();
            if (nameText != null)
            {
                nameText.text = $"<b>{player.name}</b> Lv.{player.level}";
            }
            
            // Update HP/MP bars
            int maxHP = 20 + (player.CON / 3);
            int maxMP = 10 + (player.MNT / 3);
            
            if (hpBar != null)
            {
                hpBar.fillAmount = (float)player.HP / maxHP;
                if (hpText != null)
                    hpText.text = $"{player.HP}/{maxHP}";
            }
            
            if (mpBar != null)
            {
                mpBar.fillAmount = (float)player.MP / maxMP;
                if (mpText != null)
                    mpText.text = $"{player.MP}/{maxMP}";
            }
            
            // Update resources with visible stats
            if (statsText != null)
            {
                statsText.text = $"💰 {player.gold}  👑 {player.fame}  💀 {player.infamy}\n" +
                                $"📈 {player.progress}/150  EXP: {player.exp}\n" +
                                $"STR:{player.STR} DEX:{player.DEX} INT:{player.INT} DIV:{player.DIV}";
                statsText.fontSize = 12;
            }
        }
        
        void UpdateStoryBackground()
        {
            string text = storyEngine.CurrentStory.text;
            Color targetColor;
            
            if (text.Contains("숲") || text.Contains("나무"))
                targetColor = new Color(0.05f, 0.12f, 0.05f, 0.9f);
            else if (text.Contains("마을") || text.Contains("도시"))
                targetColor = new Color(0.12f, 0.10f, 0.08f, 0.9f);
            else if (text.Contains("전투") || text.Contains("싸움"))
                targetColor = new Color(0.15f, 0.05f, 0.05f, 0.9f);
            else if (text.Contains("동굴") || text.Contains("던전"))
                targetColor = new Color(0.05f, 0.05f, 0.08f, 0.95f);
            else if (text.Contains("바다") || text.Contains("물"))
                targetColor = new Color(0.05f, 0.08f, 0.15f, 0.9f);
            else
                targetColor = new Color(0.08f, 0.08f, 0.12f, 0.9f);
            
            // v53 - Check if GameObject is active before starting coroutine
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(FadeBackground(targetColor));
            }
            else
            {
                // Direct color set if can't use coroutine
                if (storyBackground != null)
                    storyBackground.color = targetColor;
            }
        }
        
        IEnumerator FadeBackground(Color targetColor)
        {
            float duration = 1f;
            float elapsed = 0;
            Color startColor = storyBackground.color;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                storyBackground.color = Color.Lerp(startColor, targetColor, elapsed / duration);
                yield return null;
            }
        }
        
        void ShowChoicesDirectly()
        {
            // v53 - Direct choice display without animation
            var choices = storyEngine.CurrentStory.choices;
            
            for(int i = 0; i < choices.Count; i++)
            {
                var choice = choices[i];
                
                // Check if choice should be visible based on conditions
                if (!CheckChoiceConditions(choice)) continue;
                
                var btnGO = Instantiate(choiceButtonPrefab, choiceContainer);
                btnGO.name = "Choice_" + i;
                
                // Setup button
                var btnText = btnGO.transform.Find("Text").GetComponent<Text>();
                var rateText = btnGO.transform.Find("RateText").GetComponent<Text>();
                var button = btnGO.GetComponent<Button>();
                
                // Choice text with icon
                string icon = GetChoiceIcon(choice);
                btnText.text = $"{icon} {choice.text}";
                
                // Success rate for stat checks
                if (!string.IsNullOrEmpty(choice.stat))
                {
                    int chance = choice.GetSuccessChance(player);
                    string color = chance >= 70 ? "#90EE90" : chance >= 40 ? "#FFFF99" : "#FFB6C1";
                    rateText.text = $"<color={color}>{chance}%</color>";
                    
                    // Disable if impossible
                    if (chance <= 0)
                    {
                        button.interactable = false;
                        btnText.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                    }
                }
                
                // Special choices setup
                SetupSpecialChoice(choice, i, btnGO, rateText);
                
                // Show button immediately
                var canvasGroup = btnGO.GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                    canvasGroup.alpha = 1;
                btnGO.SetActive(true);
            }
        }
        
        bool SetupSpecialChoice(Choice choice, int index, GameObject btnGO, Text rateText)
        {
            // Special choices (merchant, combat, etc)
            bool isMerchant = choice.text.Contains("상인") || choice.text.Contains("거래") || choice.text.Contains("상점");
            bool isCombat = choice.text.Contains("전투") || choice.text.Contains("싸움") || choice.text.Contains("싸운다") || choice.id == "fight";
            bool isEscape = choice.text.Contains("도망") || choice.text.Contains("도주") || choice.text.Contains("피한다") || choice.id == "escape";
            bool isTalk = choice.text.Contains("대화") || choice.text.Contains("설득") || choice.text.Contains("말") || choice.id == "talk";
            
            Debug.Log($"[SetupSpecialChoice] Choice: {choice.text}, isCombat: {isCombat}, id: {choice.id}");
            
            var button = btnGO.GetComponent<Button>();
            
            // 대화 선택지는 DIV 조건 체크
            if (isTalk)
            {
                int requiredDIV = 5;
                if (player.DIV < requiredDIV)
                {
                    Destroy(btnGO);
                    return false;  // v53 - Return false when choice is destroyed
                }
                else
                {
                    rateText.text = $"<color=#90EE90>DIV {player.DIV}/{requiredDIV}</color>";
                }
            }
            
            // 도망 선택지는 확률 표시
            if (isEscape)
            {
                float escapeChance = 0.3f + (player.DEX / 100f);
                escapeChance = Mathf.Clamp(escapeChance, 0.1f, 0.9f);
                rateText.text = $"<color=#FFFF99>{(escapeChance * 100):F0}%</color>";
            }
            
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => 
            {
                // v252 - Play button click sound
                SoundManager.Instance?.PlayButtonClick();
                
                if (isMerchant || choice.id == "open_shop")
                {
                    OpenMerchantShop();
                }
                else if (isCombat)
                {
                    Debug.Log("[Game] Combat button clicked! Starting combat...");
                    StartCombatWithMonster();
                }
                else if (isEscape)
                {
                    TryEscapeFromMonster();
                }
                else if (isTalk)
                {
                    TryTalkToMonster();
                }
                else
                {
                    OnChoiceClick(index);
                }
            });
            
            return true;  // v53 - Return true when choice is valid
        }
        
        IEnumerator ShowChoicesWithFade()
        {
            yield return new WaitForSeconds(0.3f);
            
            var choices = storyEngine.CurrentStory.choices;
            List<GameObject> choiceButtons = new List<GameObject>();
            
            for(int i = 0; i < choices.Count; i++)
            {
                var choice = choices[i];
                
                // Check if choice should be visible based on conditions
                if (!CheckChoiceConditions(choice)) continue;
                
                var btnGO = Instantiate(choiceButtonPrefab, choiceContainer);
                btnGO.name = "Choice_" + i;
                
                // Setup button
                var btnText = btnGO.transform.Find("Text").GetComponent<Text>();
                var rateText = btnGO.transform.Find("RateText").GetComponent<Text>();
                var button = btnGO.GetComponent<Button>();
                
                // Choice text with icon
                string icon = GetChoiceIcon(choice);
                btnText.text = $"{icon} {choice.text}";
                
                // Success rate for stat checks
                if (!string.IsNullOrEmpty(choice.stat))
                {
                    int chance = choice.GetSuccessChance(player);
                    string color = chance >= 70 ? "#90EE90" : chance >= 40 ? "#FFFF99" : "#FFB6C1";
                    rateText.text = $"<color={color}>{chance}%</color>";
                    
                    // Disable if impossible
                    if (chance <= 0)
                    {
                        button.interactable = false;
                        btnText.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                    }
                }
                
                // v53 - Use shared setup method
                if (!SetupSpecialChoice(choice, i, btnGO, rateText))
                {
                    // Choice was destroyed (e.g., talk with insufficient DIV)
                    continue;
                }
                
                // Start with invisible for fade
                var canvasGroup = btnGO.GetComponent<CanvasGroup>();
                canvasGroup.alpha = 0;
                btnGO.SetActive(true);
                choiceButtons.Add(btnGO);
            }
            
            // Fade in all buttons
            foreach(var btn in choiceButtons)
            {
                StartCoroutine(FadeInChoice(btn.GetComponent<CanvasGroup>(), Random.Range(0f, 0.2f)));
            }
        }
        
        bool CheckChoiceConditions(Choice choice)
        {
            // TODO: Add condition checking when Choice class has proper fields
            // For now, always return true
            return true;
        }
        
        string GetChoiceIcon(Choice choice)
        {
            if (!string.IsNullOrEmpty(choice.stat))
            {
                switch(choice.stat.ToUpper())
                {
                    case "STR": return "💪";
                    case "DEX": return "🏃";
                    case "INT": return "🧠";
                    case "DIV": return "✨";
                    case "CON": return "❤️";
                    case "MNT": return "🔮";
                    default: return "⚡";
                }
            }
            
            if (choice.text.Contains("상인") || choice.text.Contains("거래"))
                return "🏪";
            if (choice.text.Contains("전투") || choice.text.Contains("싸"))
                return "⚔️";
            if (choice.text.Contains("도망") || choice.text.Contains("피"))
                return "🏃";
            if (choice.text.Contains("대화") || choice.text.Contains("말"))
                return "💬";
            
            return "▶";
        }
        
        IEnumerator FadeInChoice(CanvasGroup group, float delay)
        {
            yield return new WaitForSeconds(delay);
            
            if (group == null) yield break;
            
            float duration = 0.5f;
            float elapsed = 0;
            
            while (elapsed < duration && group != null)
            {
                elapsed += Time.deltaTime;
                if (group != null)
                    group.alpha = Mathf.Lerp(0, 1, elapsed / duration);
                yield return null;
            }
            
            if (group != null)
                group.alpha = 1;
        }
        
        void SelectChoice(int index)
        {
            var buttons = choiceContainer.GetComponentsInChildren<Button>();
            if (index >= 0 && index < buttons.Length)
            {
                buttons[index].onClick.Invoke();
            }
        }
        
        void OnChoiceClick(int index)
        {
            if (textEffectSystem.IsAnimating) return;
            if (index < 0 || index >= storyEngine.CurrentStory.choices.Count) return;
            
            var selectedChoice = storyEngine.CurrentStory.choices[index];
            
            // Disable all buttons
            foreach(Transform child in choiceContainer)
            {
                var btn = child.GetComponent<Button>();
                if (btn != null) 
                {
                    btn.interactable = false;
                }
            }
            
            bool success = storyEngine.ProcessChoice(index);
            
            stateManager.RecordChoice(success);
            
            // Show feedback
            if (!string.IsNullOrEmpty(selectedChoice.stat))
            {
                if (success)
                {
                    SoundManager.Instance?.PlaySuccess();
                    feedbackSystem.ShowSuccess("성공! ✨");
                }
                else
                {
                    SoundManager.Instance?.PlayFailure();
                    feedbackSystem.ShowFailure("실패... 💔");
                }
            }
            
            ShowRewardsAndPenalties(selectedChoice, success);
            
            // Check game state
            if (player.HP <= 0)
            {
                OnGameOver();
                return;
            }
            
            if (player.progress >= 150)
            {
                OnVictory();
                return;
            }
            
            // Level up check
            CheckLevelUp();
            
            UpdateDisplay();
        }
        
        void OnHPLost(float amount)
        {
            // Screen effects for damage
            feedbackSystem.FlashScreen(new Color(1f, 0f, 0f, 0.3f), 0.3f);
            feedbackSystem.ShakeScreen(5f, 0.2f);
            
            // Pulse HP bar
            if (hpBar != null)
            {
                StartCoroutine(PulseEffect(hpBar.transform));
            }
            
            // Critical HP warning
            int maxHP = 20 + (player.CON / 3);
            if (player.HP <= maxHP * 0.25f)
            {
                StartCoroutine(CriticalHPWarning());
            }
        }
        
        IEnumerator PulseEffect(Transform target)
        {
            float duration = 0.3f;
            float elapsed = 0;
            Vector3 originalScale = target.localScale;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float scale = 1f + Mathf.Sin(elapsed * 10f) * 0.1f;
                target.localScale = originalScale * scale;
                yield return null;
            }
            
            target.localScale = originalScale;
        }
        
        IEnumerator CriticalHPWarning()
        {
            // Red vignette effect
            var canvas = UIHelper.GetCanvas();
            var warning = new GameObject("CriticalWarning", typeof(RectTransform));
            warning.transform.SetParent(canvas.transform, false);
            
            var img = warning.AddComponent<Image>();
            img.color = new Color(1f, 0f, 0f, 0f);
            img.raycastTarget = false;
            
            var rect = warning.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // Create vignette gradient (would need custom shader in real implementation)
            float duration = 2f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.PingPong(elapsed * 2f, 0.3f);
                img.color = new Color(1f, 0f, 0f, alpha);
                yield return null;
            }
            
            Destroy(warning);
        }
        
        void CheckLevelUp()
        {
            int requiredExp = player.level * 50;
            if (player.exp >= requiredExp)
            {
                player.level++;
                player.exp -= requiredExp;
                player.HP = Mathf.Min(player.HP + 5, 20 + (player.CON/3));
                player.MP = Mathf.Min(player.MP + 3, 10 + (player.MNT/3));
                
                // 스탯 포인트 5 추가
                player.CON++;
                player.MNT++;
                player.STR++;
                player.DEX++;
                player.INT++;
                
                // v252 - Play level up sound
                SoundManager.Instance?.PlayLevelUp();
                
                feedbackSystem.ShowFloatingText("LEVEL UP!", Vector3.zero, Color.yellow, 32);
                feedbackSystem.FlashScreen(Color.yellow, 0.5f);
                feedbackSystem.ShowAchievement("레벨 업!", $"레벨 {player.level} 달성!");
                
                // 랜덤 스킬 제공
                if (skillSystem != null && skillUI != null)
                {
                    var skills = skillSystem.GetRandomLevelUpSkills(3);
                    if (skills.Count > 0)
                    {
                        skillUI.ShowLevelUpSkillSelection(skills);
                    }
                }
            }
        }
        
        void ShowRewardsAndPenalties(Choice choice, bool success)
        {
            var rewards = success ? choice.successRewards : choice.failPenalties;
            
            foreach(var reward in rewards)
            {
                if (reward.value > 0)
                    feedbackSystem.ShowReward(reward.type, reward.value);
                else if (reward.value < 0)
                    feedbackSystem.ShowFloatingText($"{reward.value} {reward.type}", 
                                                   Vector3.zero, Color.red, 20);
            }
        }
        
        string ProcessStoryText(string text)
        {
            // Add context-based formatting
            if (text.Contains("죽") || text.Contains("사망"))
                text = $"<color=red>{text}</color>";
            else if (text.Contains("승리") || text.Contains("성공"))
                text = $"<color=#90EE90>{text}</color>";
            else if (text.Contains("보물") || text.Contains("발견"))
                text = $"<color=#FFD700>{text}</color>";
            
            return text;
        }
        
        void OnGameOver()
        {
            storyText.text = "<size=30><color=red>💀 Game Over 💀</color></size>\n\n당신의 여정이 끝났습니다...";
            stateManager.ChangeState(GameState.GameOver);
            
            // Calculate play time
            totalPlayTime = (int)Time.time - gameStartTime;
            
            // Register ending
            endingSystem.ProcessEnding(EndingType.Death, player.progress);
            string endingId = endingSystem.GetCurrentEndingId();
            if (!string.IsNullOrEmpty(endingId))
                collectionSystem.RegisterEnding(endingId);
            
            // Register ranking
            RegisterRanking("Death");
            
            ShowEndingButtons();
        }
        
        void OnVictory()
        {
            storyText.text = "<size=30><color=yellow>👑 Victory! 👑</color></size>\n\n축하합니다! 모험을 완료했습니다!";
            stateManager.ChangeState(GameState.Victory);
            feedbackSystem.ShowAchievement("게임 클리어!", "첫 번째 엔딩 달성!");
            
            // Calculate play time
            totalPlayTime = (int)Time.time - gameStartTime;
            
            // Register ending
            endingSystem.ProcessEnding(EndingType.Main, player.progress);
            string endingId = endingSystem.GetCurrentEndingId();
            if (!string.IsNullOrEmpty(endingId))
                collectionSystem.RegisterEnding(endingId);
            
            // Register ranking
            RegisterRanking("Main");
            
            ShowEndingButtons();
        }
        
        void ShowEndingButtons()
        {
            foreach(Transform child in choiceContainer)
            {
                if (child.gameObject != choiceButtonPrefab)
                    Destroy(child.gameObject);
            }
            
            var btnGO = Instantiate(choiceButtonPrefab, choiceContainer);
            btnGO.SetActive(true);
            btnGO.transform.Find("Text").GetComponent<Text>().text = "🏠 메인 메뉴로";
            btnGO.GetComponent<Button>().onClick.RemoveAllListeners();
            btnGO.GetComponent<Button>().onClick.AddListener(() => 
            {
                feedbackSystem.FadeToBlack(1f);
                StartCoroutine(ReturnToMenuDelayed());
            });
            
            // Add ranking button
            var rankBtn = Instantiate(choiceButtonPrefab, choiceContainer);
            rankBtn.SetActive(true);
            rankBtn.transform.Find("Text").GetComponent<Text>().text = "🏆 랭킹 보기";
            rankBtn.GetComponent<Button>().onClick.RemoveAllListeners();
            rankBtn.GetComponent<Button>().onClick.AddListener(() => 
            {
                var rankingUI = FindFirstObjectByType<RankingUI>();
                if (rankingUI != null)
                    rankingUI.Open();
            });
        }
        
        IEnumerator ReturnToMenuDelayed()
        {
            yield return new WaitForSeconds(1f);
            BackToMenu();
            feedbackSystem.FadeFromBlack(1f);
        }
        
        void RegisterRanking(string endingType)
        {
            // Calculate ending score
            var score = endingSystem.CalculateScore(player);
            
            // Register to ranking system
            if (RankingSystem.Instance != null)
            {
                RankingSystem.Instance.AddRankingEntry(
                    player.name,
                    score,
                    endingType,
                    totalPlayTime
                );
                
                // Show score breakdown
                ShowScoreBreakdown(score);
            }
        }
        
        void ShowScoreBreakdown(EndingScore score)
        {
            string breakdown = "<size=24><b>🏆 최종 점수 🏆</b></size>\n\n";
            breakdown += $"<color=yellow>총점: {score.total:N0}</color>\n\n";
            breakdown += $"경험치: {score.exp:N0}\n";
            breakdown += $"재산: {score.property:N0}\n";
            breakdown += $"명성: {score.reputation:N0}\n";
            breakdown += $"전투: {score.battle:N0}\n";
            breakdown += $"스킬: {score.skill:N0}\n\n";
            
            float percentile = RankingSystem.Instance.GetPercentileRank(score.total);
            breakdown += $"<color=cyan>상위 {percentile:F1}%</color>";
            
            storyText.text += "\n\n" + breakdown;
        }
        
        void TogglePause()
        {
            if (stateManager.CurrentState == GameState.Playing)
            {
                stateManager.ChangeState(GameState.Paused);
                ShowPauseMenu();
            }
            else if (stateManager.CurrentState == GameState.Paused)
            {
                stateManager.ChangeState(GameState.Playing);
                HidePauseMenu();
            }
        }
        
        GameObject pauseMenu;
        
        void ShowPauseMenu()
        {
            if (pauseMenu == null)
            {
                var canvas = GameObject.Find("Canvas");
                if (canvas == null)
                    canvas = UIHelper.GetCanvas();
                pauseMenu = UIHelper.CreatePanel(canvas, "PauseMenu");
                var bg = pauseMenu.GetComponent<Image>();
                if (bg != null)
                    bg.color = new Color(0, 0, 0, 0.95f);
                
                UIHelper.CreateText(pauseMenu.transform, "Title", "⏸️ PAUSED", 48,
                                  new Vector2(0.5f, 0.7f), Color.white);
                
                UIHelper.CreateButton(pauseMenu.transform, "Resume", "▶️ 계속하기",
                                    new Vector2(0.5f, 0.5f), () => TogglePause());
                
                UIHelper.CreateButton(pauseMenu.transform, "Save", "💾 저장하기",
                                    new Vector2(0.5f, 0.4f), () => 
                                    {
                                        stateManager.SaveGame();
                                        feedbackSystem.ShowFloatingText("저장 완료!", Vector3.zero, Color.green, 24);
                                    });
                
                UIHelper.CreateButton(pauseMenu.transform, "MainMenu", "🏠 메인 메뉴",
                                    new Vector2(0.5f, 0.3f), () => 
                                    {
                                        HidePauseMenu();
                                        BackToMenu();
                                    });
            }
            
            pauseMenu.SetActive(true);
        }
        
        void HidePauseMenu()
        {
            if (pauseMenu != null)
                pauseMenu.SetActive(false);
        }
        
        void BackToMenu()
        {
            Debug.Log("[Game] Returning to main menu");
            
            // Close all popups first
            CloseAllPopups();
            
            if (gamePlayPanel != null)
                gamePlayPanel.SetActive(false);
                
            stateManager.ChangeState(GameState.MainMenu);
            
            if (mainMenu != null)
                mainMenu.ShowMainMenu();
        }
        
        void OpenMerchantShop()
        {
            // v248 - GameRoot가 비활성화된 경우 활성화
            if (!gameObject.activeInHierarchy)
            {
                Debug.Log("[v248] Activating GameRoot for merchant shop");
                gameObject.SetActive(true);
            }
            
            merchantUI.OpenMerchant("여행 상인");
        }
        
        public void ContinueStoryAfterMerchant()
        {
            storyEngine.ProcessChoice(0);
            UpdateDisplay();
        }
        
        void StartDeckTestCombat()
        {
            Debug.Log("[v129] StartDeckTestCombat called");
            
            // v129 - F3 키 테스트용 전투
            var monster = new Monster
            {
                id = "goblin_01",
                name = "고블린",
                cp = 10,
                hp = 30,
                currentHP = 30,
                attack = 5,
                defense = 2,
                attackSpeed = 1.0f,
                talkRequireDIV = 5,
                exp = 50,
                gold = 30
            };
            
            Debug.Log($"[v129] Test monster: {monster.name} (HP:{monster.hp}, CP:{monster.cp})");
            
            // 쾜렉션 등록
            if (collectionSystem != null)
                collectionSystem.RegisterMonster(monster.id, false);
            
            // DeckCombatSystem 초기화 확인
            if (deckCombatSystem == null)
            {
                Debug.Log("[v129] Creating DeckCombatSystem");
                deckCombatSystem = new DeckCombatSystem(player, inventorySystem);
            }
            
            if (deckCombatUI == null)
            {
                Debug.Log("[v129] Creating DeckCombatUI");
                deckCombatUI = gameObject.AddComponent<DeckCombatUI>();
            }
            
            // 전투 시작 (크리티컬존, 카드슬롯 3개 포함)
            if (deckCombatSystem != null && deckCombatUI != null)
            {
                Debug.Log("[v129] Starting DeckCombat with critical zone and 3 card slots");
                
                // 몬스터 템플릿 가져오기
                MonsterTemplate template = null;
                if (KoreanMonsters.Templates != null && KoreanMonsters.Templates.ContainsKey("goblin"))
                {
                    template = KoreanMonsters.Templates["goblin"];
                    Debug.Log("[v129] Using goblin template");
                }
                
                // 전투 시작
                deckCombatSystem.StartCombat(monster, template);
                deckCombatUI.InitializeCombat(deckCombatSystem);
                
                Debug.Log("[v129] DeckCombat initialized successfully!");
            }
            else
            {
                Debug.LogError("[v129] Combat system or UI is null!");
            }
        }
        
        public void OnCombatComplete()
        {
            Debug.Log("[v253] Combat completed - ensuring GameRoot stays active");
            
            // v253 - GameRoot 강제 활성화 유지
            if (!gameObject.activeInHierarchy)
            {
                Debug.Log("[v253] Force activating GameRoot");
                gameObject.SetActive(true);
            }
            
            // 즉시 처리하되 안전하게
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(SafeCombatComplete());
            }
            else
            {
                Debug.LogError("[v253] GameRoot still inactive after force activation!");
                gameObject.SetActive(true);
                CompleteCombatImmediate();
            }
        }
        
        IEnumerator CompleteOnCombatAfterActivation()
        {
            yield return new WaitForEndOfFrame();
            CompleteCombatImmediate();
        }
        
        IEnumerator SafeCombatComplete()
        {
            // v253 - 한 프레임 대기 후 안전하게 처리
            yield return null;
            
            // GameRoot 활성 상태 재확인
            if (!gameObject.activeInHierarchy)
            {
                Debug.Log("[v253] Re-activating GameRoot in SafeCombatComplete");
                gameObject.SetActive(true);
            }
            
            CompleteCombatImmediate();
        }
        
        void CompleteCombatImmediate()
        {
            // v253 - 최종 GameRoot 활성화 확인
            if (!gameObject.activeInHierarchy)
            {
                Debug.LogWarning("[v253] GameRoot STILL inactive in CompleteCombatImmediate! Force activating...");
                gameObject.SetActive(true);
                // 한 프레임 대기 후 재시도
                StartCoroutine(RetryCompleteCombat());
                return;
            }
            
            // v147 - Hide DeckCombatUI properly
            if (deckCombatUI != null)
            {
                deckCombatUI.EndCombat();
            }
            
            // v147 - Show story UI again
            if (gamePlayPanel != null)
            {
                gamePlayPanel.SetActive(true);
                Debug.Log("[v253] Story panel reactivated");
            }
            
            // Progress story after combat
            player.progress += 2;
            
            // Get next story after combat
            storyEngine.ProcessChoice(0); // Move to next story
            UpdateDisplay();
            
            // Provide feedback - 안전하게
            if (feedbackSystem != null && gameObject.activeInHierarchy)
            {
                feedbackSystem.ShowFloatingText("전투 종료", Vector3.zero, Color.white, 20);
            }
        }
        
        IEnumerator RetryCompleteCombat()
        {
            yield return new WaitForEndOfFrame();
            CompleteCombatImmediate();
        }
        
        // v234 - CardCombat 시작
        public void StartCardCombat(Monster monster)
        {
            Debug.Log($"[v234 CardCombat] Starting combat vs {monster.name}");
            
            // CardCombatSystem 초기화
            if (cardCombatSystem == null)
            {
                cardCombatSystem = FindFirstObjectByType<CardCombatSystem>();
                if (cardCombatSystem == null)
                {
                    var gameRoot = GameObject.Find("GameRoot");
                    if (gameRoot == null)
                        gameRoot = new GameObject("GameRoot");
                    cardCombatSystem = gameRoot.AddComponent<CardCombatSystem>();
                    Debug.Log("[v234] CardCombatSystem created");
                }
                
                cardCombatSystem.Initialize(player, inventorySystem);
            }
            
            // CardCombatUI 초기화
            if (cardCombatUI == null)
            {
                var uiGO = GameObject.Find("CardCombatUI");
                if (uiGO == null)
                {
                    uiGO = new GameObject("CardCombatUI");
                    cardCombatUI = uiGO.AddComponent<CardCombatUI>();
                }
                else
                {
                    cardCombatUI = uiGO.GetComponent<CardCombatUI>();
                    if (cardCombatUI == null)
                        cardCombatUI = uiGO.AddComponent<CardCombatUI>();
                }
            }
            
            // 전투 콜백 설정
            cardCombatSystem.onCombatEnd = OnCardCombatEnd;
            
            // 스토리 UI 숨기기
            if (gamePlayPanel != null)
                gamePlayPanel.SetActive(false);
            
            // 전투 시작
            cardCombatSystem.StartCombat(monster);
            cardCombatUI.Initialize(cardCombatSystem);
            
            Debug.Log("[v234] CardCombat started successfully");
        }
        
        // v234 - CardCombat 종료 콜백
        void OnCardCombatEnd(Monster monster, bool victory)
        {
            Debug.Log($"[v234] Combat ended - Victory: {victory}");
            
            // 스토리 UI 복원
            if (gamePlayPanel != null)
                gamePlayPanel.SetActive(true);
            
            // 결과 처리
            if (victory)
            {
                player.exp += monster.exp;
                player.gold += monster.gold;
                feedbackSystem?.ShowSuccess("전투 승리!");
                feedbackSystem?.ShowFloatingText($"+{monster.exp} EXP, +{monster.gold} Gold", 
                    Vector3.zero, Color.yellow, 24);
                
                if (collectionSystem != null)
                    collectionSystem.RegisterMonster(monster.id, true);
            }
            else
            {
                feedbackSystem?.ShowFailure("전투 패배...");
                player.HP = Mathf.Max(1, player.HP);
            }
            
            // 진행도 증가
            player.progress += 2;
            
            // 다음 스토리
            storyEngine.ProcessChoice(0);
            UpdateDisplay();
        }
        
        void StartCombatWithMonster()
        {
            Debug.Log("[Fixed] StartCombatWithMonster - Using CombatScene instead of V254");
            
            var monster = GetCurrentMonster();
            
            // 몬스터 정보를 PlayerPrefs에 저장 (CombatScene에서 사용)
            PlayerPrefs.SetString("CombatMonsterName", monster.name);
            PlayerPrefs.SetInt("CombatMonsterHP", monster.currentHP);
            PlayerPrefs.SetInt("CombatMonsterMaxHP", monster.hp);
            PlayerPrefs.SetInt("CombatMonsterATK", monster.attack);
            PlayerPrefs.SetInt("CombatMonsterDEF", monster.defense);
            PlayerPrefs.SetInt("CombatPlayerHP", player.HP);
            
            // 전투 결과 콜백을 위한 설정
            PlayerPrefs.SetString("PreviousScene", "Main");
            PlayerPrefs.SetString("CombatMonsterID", monster.id);
            PlayerPrefs.SetInt("CombatMonsterEXP", monster.exp);
            PlayerPrefs.SetInt("CombatMonsterGold", monster.gold);
            PlayerPrefs.Save();
            
            // CombatScene 로드
            Debug.Log("[Fixed] Loading CombatScene for story combat");
            UnityEngine.SceneManagement.SceneManager.LoadScene("CombatScene");
            
            /* v147 - OLD CODE (now using CardCombat directly) - commented out to fix compilation
            if (deckCombatSystem == null)
            {
                Debug.Log("[v147] Creating DeckCombatSystem");
                deckCombatSystem = new DeckCombatSystem(player, inventorySystem);
            }
            
            if (deckCombatUI == null)
            {
                Debug.Log("[v147] Creating DeckCombatUI component");
                deckCombatUI = gameObject.GetComponent<DeckCombatUI>();
                if (deckCombatUI == null)
                {
                    deckCombatUI = gameObject.AddComponent<DeckCombatUI>();
                }
            }
            
            var oldMonster = GetCurrentMonster();
            Debug.Log($"[v147] Got monster: {oldMonster.name} (HP:{oldMonster.hp}, CP:{oldMonster.cp})");
            
            // Register monster in collection
            if (collectionSystem != null)
                collectionSystem.RegisterMonster(oldMonster.id, false);
            
            // v147 - Hide story UI and show combat UI
            Debug.Log("[v147] Hiding story UI, showing combat UI");
            if (gamePlayPanel != null)
                gamePlayPanel.SetActive(false);
            
            // 몬스터 템플릿 가져오기
            MonsterTemplate template = null;
            if (KoreanMonsters.Templates != null && KoreanMonsters.Templates.ContainsKey(oldMonster.id.Replace("_01", "")))
                template = KoreanMonsters.Templates[oldMonster.id.Replace("_01", "")];
            
            // v147 - Start combat with DeckCombat (3 card slots, critical zone)
            Debug.Log("[v147] Starting DeckCombat with 3-card slot system");
            deckCombatSystem.StartCombat(oldMonster, template);
            deckCombatUI.InitializeCombat(deckCombatSystem);
            
            Debug.Log("[v147] DeckCombat started successfully!");
            */
        }
        
        Monster GetCurrentMonster()
        {
            // 현재 스토리에 따라 다른 몬스터 반환
            // 예시: 스토리 텍스트에 따라 판단
            string storyText = storyEngine?.CurrentStory?.text ?? "";
            
            if (storyText.Contains("늑대") || storyText.Contains("울프"))
            {
                return new Monster
                {
                    id = "wolf_01",
                    name = "늑대",
                    cp = 15,
                    hp = 25,
                    currentHP = 25,
                    attack = 7,
                    defense = 3,
                    attackSpeed = 1.2f,
                    talkRequireDIV = 8,
                    exp = 80,
                    gold = 50
                };
            }
            else if (storyText.Contains("오크") || storyText.Contains("오거"))
            {
                return new Monster
                {
                    id = "orc_01",
                    name = "오크",
                    cp = 30,
                    hp = 40,
                    currentHP = 40,
                    attack = 10,
                    defense = 5,
                    attackSpeed = 0.8f,
                    talkRequireDIV = 10,
                    exp = 150,
                    gold = 100
                };
            }
            else if (storyText.Contains("슬라임"))
            {
                return new Monster
                {
                    id = "slime_01",
                    name = "슬라임",
                    cp = 3,
                    hp = 10,
                    currentHP = 10,
                    attack = 2,
                    defense = 0,
                    attackSpeed = 0.5f,
                    talkRequireDIV = 2,
                    exp = 20,
                    gold = 10
                };
            }
            else
            {
                // 기본 고블린
                return new Monster
                {
                    id = "goblin_01",
                    name = "고블린",
                    cp = 10,
                    hp = 20,
                    currentHP = 20,
                    attack = 5,
                    defense = 2,
                    attackSpeed = 1.0f,
                    talkRequireDIV = 5,
                    exp = 50,
                    gold = 30
                };
            }
        }
        
        void TryEscapeFromMonster()
        {
            // 도망 확률 계산
            float escapeChance = 0.3f + (player.DEX / 100f);
            escapeChance = Mathf.Clamp(escapeChance, 0.1f, 0.9f);
            
            feedbackSystem.ShowFloatingText($"도망 시도... ({(escapeChance * 100):F0}%)", Vector3.zero, Color.yellow, 20);
            
            if (Random.value < escapeChance)
            {
                feedbackSystem.ShowSuccess("도망 성공!");
                player.infamy += 1;  // 악명 증가
                
                // 도망 성공 스토리로 전환
                storyEngine.ProcessChoice(0);  // 다음 스토리로
                UpdateDisplay();
            }
            else
            {
                feedbackSystem.ShowFailure("도망 실패! 전투 시작!");
                // 도망 실패 시 전투
                StartCombatWithMonster();
            }
        }
        
        void TryTalkToMonster()
        {
            var monster = GetCurrentMonster();
            
            if (player.DIV >= monster.talkRequireDIV)
            {
                feedbackSystem.ShowSuccess($"대화 성공! (DIV {player.DIV}/{monster.talkRequireDIV})");
                
                // 대화 보상 (전투 보상의 절반)
                int expGain = monster.exp / 2;
                int goldGain = monster.gold / 2;
                
                player.exp += expGain;
                player.gold += goldGain;
                player.fame += 2;  // 명성 증가
                
                feedbackSystem.ShowFloatingText($"EXP +{expGain}, Gold +{goldGain}, Fame +2", Vector3.zero, Color.green, 20);
                
                // 대화 성공 스토리로 전환
                storyEngine.ProcessChoice(0);  // 다음 스토리로
                UpdateDisplay();
            }
            else
            {
                feedbackSystem.ShowFailure($"대화 실패! DIV 부족 ({player.DIV}/{monster.talkRequireDIV})");
                feedbackSystem.ShowFloatingText("몬스터가 공격해온다!", Vector3.zero, Color.red, 20);
                
                // 대화 실패 시 전투
                StartCombatWithMonster();
            }
        }
        
        // v150 - 불필요한 테스트 메서드 제거됨 (F3에 통합)
        
        // v249 - 전투 결과 지연 표시
        IEnumerator ShowCombatResultsDelayed(bool victory, Monster monster)
        {
            // v253 - GameRoot 활성 확인
            if (!gameObject.activeInHierarchy)
            {
                Debug.Log("[v253] Activating GameRoot for combat results");
                gameObject.SetActive(true);
            }
            
            yield return new WaitForSeconds(0.5f);
            
            if (victory && monster != null)
            {
                feedbackSystem?.ShowSuccess("전투 승리!");
                feedbackSystem?.ShowFloatingText($"+{monster.exp} EXP, +{monster.gold} Gold", 
                    Vector3.zero, Color.yellow, 24);
            }
            else
            {
                feedbackSystem?.ShowFailure("전투 패배...");
            }
        }
        
        // CombatScene에서 돌아온 후 처리
        IEnumerator HandleCombatReturnDelayed()
        {
            yield return new WaitForEndOfFrame();
            
            Debug.Log("[Game] Handling combat return from CombatScene");
            
            // 전투 결과 확인
            bool victory = PlayerPrefs.GetInt("CombatResult", 0) == 1;
            int finalHP = PlayerPrefs.GetInt("CombatPlayerFinalHP", player.HP);
            
            // 플레이어 HP 업데이트
            player.HP = finalHP;
            
            if (victory)
            {
                // 승리 처리
                string monsterId = PlayerPrefs.GetString("CombatMonsterID", "");
                int exp = PlayerPrefs.GetInt("CombatMonsterEXP", 0);
                int gold = PlayerPrefs.GetInt("CombatMonsterGold", 0);
                
                player.exp += exp;
                player.gold += gold;
                
                if (collectionSystem != null && !string.IsNullOrEmpty(monsterId))
                {
                    collectionSystem.RegisterMonster(monsterId, true);
                }
                
                Debug.Log($"[Game] Combat victory! +{exp} EXP, +{gold} Gold");
                
                if (feedbackSystem != null)
                {
                    feedbackSystem.ShowSuccess("전투 승리!");
                    feedbackSystem.ShowFloatingText($"+{exp} EXP, +{gold} Gold", 
                        Vector3.zero, Color.yellow, 24);
                }
            }
            else
            {
                // 패배 처리
                Debug.Log("[Game] Combat defeat");
                player.HP = Mathf.Max(1, player.HP);
                
                if (feedbackSystem != null)
                {
                    feedbackSystem.ShowFailure("전투 패배...");
                }
            }
            
            // PlayerPrefs 정리
            PlayerPrefs.DeleteKey("CombatResult");
            PlayerPrefs.DeleteKey("CombatMonsterID");
            PlayerPrefs.DeleteKey("CombatMonsterEXP");
            PlayerPrefs.DeleteKey("CombatMonsterGold");
            PlayerPrefs.DeleteKey("CombatPlayerFinalHP");
            PlayerPrefs.Save();
            
            // 스토리 UI 복원
            if (gamePlayPanel != null)
            {
                gamePlayPanel.SetActive(true);
            }
            
            // 진행도 증가 및 다음 스토리
            player.progress += 2;
            storyEngine.ProcessChoice(0);
            UpdateDisplay();
        }
    }
}