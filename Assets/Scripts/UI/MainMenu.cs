// Version: v54
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    public class MainMenu : MonoBehaviour
    {
        public GameObject mainMenuPanel;
        public GameObject characterCreationPanel;
        
        // Character Creation UI
        public InputField nameInput;
        public Dropdown ageDropdown;
        public Dropdown originDropdown;
        public Dropdown personalityDropdown;
        public Text statsPreview;
        
        private int[] tempStats = new int[6];
        private GameObject continueButton;
        private SettingsUI settingsUI;
        private RankingUI rankingUI;
        
        void Awake()
        {
            Debug.Log("[MainMenu] Awake called on " + gameObject.name);
            
            // Initialize Sound System
            if (SoundSystem.Instance != null)
            {
                SoundSystem.Instance.PlayContextBGM("main_menu");
            }
            
            // Find SettingsUI
            settingsUI = FindFirstObjectByType<SettingsUI>();
            
            // Initialize Ranking UI
            rankingUI = gameObject.AddComponent<RankingUI>();
            if (rankingUI != null)
                rankingUI.Initialize();
                
            // v137 - Force initialize UI in Awake if Start doesn't get called
            StartCoroutine(ForceInitialize());
        }
        
        System.Collections.IEnumerator ForceInitialize()
        {
            yield return new WaitForEndOfFrame();
            
            Debug.Log("[MainMenu] ForceInitialize - checking if UI exists");
            if (mainMenuPanel == null)
            {
                Debug.Log("[MainMenu] ForceInitialize - Creating UI now!");
                ShowMainMenu();
                CheckContinueButton();
                SetupEventSystem();
            }
        }
        
        void Start()
        {
            Debug.Log("[MainMenu] Start called on " + gameObject.name + " active=" + gameObject.activeInHierarchy);
            
            // Game Instance가 없으면 찾기
            if (Game.Instance == null)
            {
                var gameComponent = FindFirstObjectByType<Game>();
                if (gameComponent != null)
                {
                    Debug.Log("[MainMenu] Found Game component, using it");
                }
            }
            
            // 바로 메인 메뉴 표시
            ShowMainMenu();
            CheckContinueButton();
            SetupEventSystem();
            
            // Show tutorial for new players
            if (!PlayerPrefs.HasKey("TutorialCompleted"))
            {
                StartCoroutine(ShowTutorialDelayed());
            }
            
            // v132 - Auto combat test disabled
            // Debug.Log("[MainMenu] Auto-starting combat test in 1 second...");
            // StartCoroutine(AutoStartCombatTest());
        }
        
        IEnumerator AutoStartCombatTest()
        {
            // Wait for everything to initialize
            yield return new WaitForSeconds(1f);
            
            Debug.Log("[MainMenu] Auto-starting DECK combat test NOW!");
            
            // Call the DECK combat test method
            StartDeckCombatTest();
        }
        
        IEnumerator ShowTutorialDelayed()
        {
            yield return new WaitForSeconds(1f);
            
            if (TutorialSystem.Instance != null)
            {
                TutorialSystem.Instance.StartTutorial();
            }
        }
        
        System.Collections.IEnumerator WaitForGameInstance()
        {
            while (Game.Instance == null)
            {
                yield return null;
            }
            ShowMainMenu();
            CheckContinueButton();
            SetupEventSystem();
            
            // Show tutorial for new players
            if (!PlayerPrefs.HasKey("TutorialCompleted"))
            {
                StartCoroutine(ShowTutorialDelayed());
            }
        }
        
        void SetupEventSystem()
        {
            var eventSystem = GameObject.Find("EventSystem");
            if (eventSystem == null)
            {
                eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<EventSystem>();
                eventSystem.AddComponent<StandaloneInputModule>();
            }
        }
        
        public void ShowMainMenu()
        {
            Debug.Log("[MainMenu] ShowMainMenu called");
            
            if (mainMenuPanel == null) 
            {
                Debug.Log("[MainMenu] mainMenuPanel is null, creating UI");
                CreateMainMenuUI();
            }
            
            if (mainMenuPanel != null)
            {
                Debug.Log("[MainMenu] Activating mainMenuPanel");
                mainMenuPanel.SetActive(true);
            }
            else
            {
                Debug.LogError("[MainMenu] mainMenuPanel is still null after CreateMainMenuUI!");
            }
            
            if (characterCreationPanel != null) characterCreationPanel.SetActive(false);
        }
        
        void SetButtonTargetGraphic(GameObject buttonObj)
        {
            if (buttonObj == null) return;
            
            var button = buttonObj.GetComponent<Button>();
            if (button != null)
            {
                var image = buttonObj.GetComponent<Image>();
                if (image != null)
                {
                    button.targetGraphic = image;
                }
            }
        }
        
        void CreateMainMenuUI()
        {
            Debug.Log("[MainMenu] CreateMainMenuUI started");
            
            try
            {
                var canvas = UIHelper.GetCanvas();
                if (canvas == null)
                {
                    Debug.LogError("[MainMenu] Canvas is null!");
                    return;
                }
                
                Debug.Log($"[MainMenu] Canvas found: {canvas.name}");
                
                mainMenuPanel = UIHelper.CreatePanel(canvas, "MainMenuPanel");
                if (mainMenuPanel == null)
                {
                    Debug.LogError("[MainMenu] Failed to create mainMenuPanel!");
                    return;
                }
                
                Debug.Log("[MainMenu] mainMenuPanel created successfully");
                
                var bg = mainMenuPanel.GetComponent<Image>();
                if (bg != null)
                    bg.color = new Color(0.1f, 0.1f, 0.2f, 1f);
            
                // Add story background image
                var storyBG = new GameObject("StoryBG", typeof(RectTransform));
                storyBG.transform.SetParent(mainMenuPanel.transform, false);
                var bgImage = storyBG.AddComponent<Image>();
                bgImage.color = new Color(0.2f, 0.15f, 0.3f, 0.5f);
                var bgRect = storyBG.GetComponent<RectTransform>();
                bgRect.anchorMin = Vector2.zero;
                bgRect.anchorMax = Vector2.one;
                bgRect.offsetMin = Vector2.zero;
                bgRect.offsetMax = Vector2.zero;
                
                UIHelper.CreateText(mainMenuPanel.transform, "Title", "🔮 SHAMAN STORY 🔮", 48, 
                           new Vector2(0.5f, 0.7f), Color.yellow);
                
                UIHelper.CreateText(mainMenuPanel.transform, "Subtitle", "⚔️ 텍스트 RPG 어드벤처 ⚔️", 24, 
                           new Vector2(0.5f, 0.6f), Color.gray);
                
                var startBtn = UIHelper.CreateButton(mainMenuPanel.transform, "StartButton", "🎮 새 게임", 
                            new Vector2(0.5f, 0.45f), () => ShowCharacterCreation());
                startBtn.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;
                SetButtonTargetGraphic(startBtn);
                
                continueButton = UIHelper.CreateButton(mainMenuPanel.transform, "ContinueButton", "💾 이어하기", 
                            new Vector2(0.5f, 0.35f), () => ContinueGame());
                continueButton.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;
                SetButtonTargetGraphic(continueButton);
                
                var collectionBtn = UIHelper.CreateButton(mainMenuPanel.transform, "CollectionButton", "📚 도감", 
                            new Vector2(0.5f, 0.25f), () => ShowCollection());
                collectionBtn.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;
                SetButtonTargetGraphic(collectionBtn);
                
                var rankingBtn = UIHelper.CreateButton(mainMenuPanel.transform, "RankingButton", "🏆 랭킹", 
                            new Vector2(0.5f, 0.2f), () => ShowRanking());
                rankingBtn.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;
                SetButtonTargetGraphic(rankingBtn);
                
                var settingsBtn = UIHelper.CreateButton(mainMenuPanel.transform, "SettingsButton", "⚙️ 설정", 
                            new Vector2(0.5f, 0.15f), () => ShowSettings());
                settingsBtn.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;
                SetButtonTargetGraphic(settingsBtn);
                
                var tutorialBtn = UIHelper.CreateButton(mainMenuPanel.transform, "TutorialButton", "❓ 튜토리얼", 
                            new Vector2(0.5f, 0.1f), () => ShowTutorial());
                tutorialBtn.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;
                SetButtonTargetGraphic(tutorialBtn);
                
                // Combat Test Button - Hidden (auto-starts)
                // var combatBtn = UIHelper.CreateButton(mainMenuPanel.transform, "CombatButton", "🎴 덱 전투 테스트", 
                //             new Vector2(0.5f, 0.05f), () => StartDeckCombatTest());
                // combatBtn.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;
                // SetButtonTargetGraphic(combatBtn);
                
                var exitBtn = UIHelper.CreateButton(mainMenuPanel.transform, "ExitButton", "🚪 종료", 
                            new Vector2(0.5f, 0.0f), () => Application.Quit());
                exitBtn.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleCenter;
                SetButtonTargetGraphic(exitBtn);
                
                // Add button sounds
                AddButtonSounds(startBtn.GetComponent<Button>());
                AddButtonSounds(continueButton.GetComponent<Button>());
                AddButtonSounds(collectionBtn.GetComponent<Button>());
                AddButtonSounds(rankingBtn.GetComponent<Button>());
                AddButtonSounds(settingsBtn.GetComponent<Button>());
                AddButtonSounds(tutorialBtn.GetComponent<Button>());
                // AddButtonSounds(combatBtn.GetComponent<Button>()); // Hidden
                AddButtonSounds(exitBtn.GetComponent<Button>());
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[MainMenu] Error creating main menu UI: {e.Message}\n{e.StackTrace}");
            }
        }
        
        void CheckContinueButton()
        {
            bool hasSaveData = PlayerPrefs.HasKey("SaveData");
            
            if (continueButton != null)
            {
                var button = continueButton.GetComponent<Button>();
                if (button != null)
                {
                    button.interactable = hasSaveData;
                    
                    // Change button appearance
                    var text = continueButton.GetComponentInChildren<Text>();
                    if (text != null)
                    {
                        if (!hasSaveData)
                        {
                            text.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                            text.text = "💾 이어하기 (저장 없음)";
                        }
                        else
                        {
                            text.color = Color.white;
                            text.text = "💾 이어하기";
                        }
                    }
                }
                
                Debug.Log($"[MainMenu] Continue button - Save exists: {hasSaveData}");
            }
        }
        
        void AddButtonSounds(Button button)
        {
            if (button == null) return;
            
            // Add click sound
            button.onClick.AddListener(() => {
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayButtonClick();
            });
        }
        
        public void ShowCharacterCreation()
        {
            if (characterCreationPanel == null) CreateCharacterCreationUI();
            
            mainMenuPanel.SetActive(false);
            characterCreationPanel.SetActive(true);
            RollStats();
            
            if (SoundSystem.Instance != null)
                SoundSystem.Instance.PlayPageTurn();
        }
        
        void CreateCharacterCreationUI()
        {
            var canvas = UIHelper.GetCanvas();
            
            characterCreationPanel = UIHelper.CreatePanel(canvas, "CharacterCreationPanel");
            var bg2 = characterCreationPanel.GetComponent<Image>();
            if (bg2 != null)
                bg2.color = new Color(0.15f, 0.1f, 0.1f, 1f);
            
            UIHelper.CreateText(characterCreationPanel.transform, "Title", "캐릭터 생성", 36,
                      new Vector2(0.5f, 0.85f), Color.white);
            
            // Name Input
            UIHelper.CreateText(characterCreationPanel.transform, "NameLabel", "이름:", 20,
                      new Vector2(0.3f, 0.7f), Color.white);
            
            nameInput = UIHelper.CreateInputField(characterCreationPanel.transform, "NameInput",
                                                  new Vector2(0.4f, 0.68f), new Vector2(0.7f, 0.72f));
            nameInput.text = "모험가";  // Default name
            
            // Age Dropdown
            UIHelper.CreateText(characterCreationPanel.transform, "AgeLabel", "나이:", 20,
                      new Vector2(0.3f, 0.6f), Color.white);
            
            ageDropdown = UIHelper.CreateDropdown(characterCreationPanel.transform, "AgeDropdown",
                                         new Vector2(0.4f, 0.58f), new Vector2(0.7f, 0.62f),
                                         new List<string> {"20대 (민첩+)", "40대 (균형)", "60대 (지능+)"});
            ageDropdown.value = 1;  // Default to 40대
            
            // Origin Dropdown
            UIHelper.CreateText(characterCreationPanel.transform, "OriginLabel", "출신:", 20,
                      new Vector2(0.3f, 0.5f), Color.white);
            
            originDropdown = UIHelper.CreateDropdown(characterCreationPanel.transform, "OriginDropdown",
                                           new Vector2(0.4f, 0.48f), new Vector2(0.7f, 0.52f),
                                           new List<string> {"농부 (체력+)", "병사 (힘+)", "학자 (지능+)"});
            originDropdown.value = 0;  // Default to 농부
            
            // Personality Dropdown
            UIHelper.CreateText(characterCreationPanel.transform, "PersonalityLabel", "성격:", 20,
                      new Vector2(0.3f, 0.4f), Color.white);
            
            personalityDropdown = UIHelper.CreateDropdown(characterCreationPanel.transform, "PersonalityDropdown",
                                                new Vector2(0.4f, 0.38f), new Vector2(0.7f, 0.42f),
                                                new List<string> {"소심 (회피+)", "보통", "대범 (공격+)"});
            personalityDropdown.value = 1;  // Default to 보통
            
            // Stats Preview
            statsPreview = UIHelper.CreateText(characterCreationPanel.transform, "StatsPreview", "", 18,
                                     new Vector2(0.5f, 0.25f), Color.cyan);
            
            var rerollBtn = UIHelper.CreateButton(characterCreationPanel.transform, "RerollButton", "🎲 스탯 재굴림",
                        new Vector2(0.35f, 0.1f), () => RollStats());
            
            var startGameBtn = UIHelper.CreateButton(characterCreationPanel.transform, "StartGameButton", "✅ 게임 시작",
                        new Vector2(0.65f, 0.1f), () => StartGame());
            
            var backBtn = UIHelper.CreateButton(characterCreationPanel.transform, "BackButton", "↩️ 뒤로",
                        new Vector2(0.5f, 0.05f), () => ShowMainMenu());
            
            // Add sounds to character creation buttons
            AddButtonSounds(rerollBtn.GetComponent<Button>());
            AddButtonSounds(startGameBtn.GetComponent<Button>());
            AddButtonSounds(backBtn.GetComponent<Button>());
        }
        
        void RollStats()
        {
            int total = 0;
            for (int i = 0; i < 6; i++)
            {
                tempStats[i] = Random.Range(4, 11);
                total += tempStats[i];
            }
            
            while (total != 40)
            {
                int idx = Random.Range(0, 6);
                if (total > 40 && tempStats[idx] > 4)
                {
                    tempStats[idx]--;
                    total--;
                }
                else if (total < 40 && tempStats[idx] < 10)
                {
                    tempStats[idx]++;
                    total++;
                }
            }
            
            UpdateStatsPreview();
            
            if (SoundSystem.Instance != null)
                SoundSystem.Instance.PlaySFXRandomPitch("page_turn", 0.9f, 1.1f);
        }
        
        void UpdateStatsPreview()
        {
            if (statsPreview != null)
            {
                statsPreview.text = $"💪 CON:{tempStats[0]}  🧠 MNT:{tempStats[1]}\n" +
                                   $"⚔️ STR:{tempStats[2]}  🏃 DEX:{tempStats[3]}\n" +
                                   $"📚 INT:{tempStats[4]}  ✨ DIV:{tempStats[5]}\n" +
                                   $"📊 총합: 40";
            }
        }
        
        void StartGame()
        {
            // v166 - Activate GameRoot first
            GameObject gameRoot = GameObject.Find("GameRoot");
            if (gameRoot != null && !gameRoot.activeSelf)
            {
                Debug.Log("[MainMenu] Activating GameRoot");
                gameRoot.SetActive(true);
            }
            
            // Ensure Game Instance exists and is active
            if (Game.Instance == null)
            {
                Debug.LogError("[MainMenu] Game Instance is null! Creating one...");
                if (gameRoot == null)
                {
                    gameRoot = new GameObject("GameRoot");
                    gameRoot.AddComponent<Game>();
                }
                else if (gameRoot.GetComponent<Game>() == null)
                {
                    gameRoot.AddComponent<Game>();
                }
                
                // Wait a frame for initialization
                StartCoroutine(StartGameDelayed());
                return;
            }
            
            // Ensure Game GameObject is active
            if (!Game.Instance.gameObject.activeSelf)
            {
                Debug.Log("[MainMenu] Activating Game GameObject");
                Game.Instance.gameObject.SetActive(true);
            }
            
            ContinueGameStart();
        }
        
        IEnumerator StartGameDelayed()
        {
            yield return new WaitForEndOfFrame();
            if (Game.Instance != null)
            {
                ContinueGameStart();
            }
        }
        
        void ContinueGameStart()
        {
            // v54 - Ensure GameRoot is fully active before starting game
            GameObject gameRoot = GameObject.Find("GameRoot");
            if (gameRoot != null && !gameRoot.activeInHierarchy)
            {
                Debug.Log("[MainMenu] Activating GameRoot before game start");
                gameRoot.SetActive(true);
            }
            
            // Also ensure Game.Instance GameObject is active
            if (Game.Instance != null && !Game.Instance.gameObject.activeInHierarchy)
            {
                Debug.Log("[MainMenu] Activating Game.Instance GameObject");
                Game.Instance.gameObject.SetActive(true);
            }
            
            var player = Game.Instance.player;
            
            // Set name with null check
            if (nameInput != null && !string.IsNullOrEmpty(nameInput.text))
            {
                player.name = nameInput.text;
            }
            else
            {
                player.name = "모험가";
            }
            
            // Set base stats
            player.CON = tempStats[0];
            player.MNT = tempStats[1];
            player.STR = tempStats[2];
            player.DEX = tempStats[3];
            player.INT = tempStats[4];
            player.DIV = tempStats[5];
            
            player.HP = 20 + (player.CON / 3) * 1;
            player.MP = 10 + (player.MNT / 3) * 1;
            
            // Apply bonuses with null checks
            ApplyCharacterBonuses();
            
            characterCreationPanel.SetActive(false);
            
            if (SoundSystem.Instance != null)
            {
                SoundSystem.Instance.PlaySuccess();
                SoundSystem.Instance.StopBGM(1f);
            }
            
            Debug.Log("[MainMenu] Starting new game...");
            
            // v54 - Delay StartNewGame to ensure GameObject is fully active
            StartCoroutine(DelayedGameStart());
        }
        
        void ApplyCharacterBonuses()
        {
            var player = Game.Instance.player;
            
            // Age bonuses with null check
            if (ageDropdown != null)
            {
                switch(ageDropdown.value)
                {
                    case 0: // 20대
                        player.DEX += 2; 
                        player.age = 20;
                        break;
                    case 1: // 40대
                        player.age = 40;
                        break;
                    case 2: // 60대
                        player.INT += 2; 
                        player.age = 60;
                        break;
                }
            }
            else
            {
                player.age = 40;  // Default
            }
            
            // Origin bonuses with null check
            if (originDropdown != null)
            {
                switch(originDropdown.value)
                {
                    case 0: // 농부
                        player.CON += 2; 
                        player.gold += 50;
                        player.origin = "농부";
                        break;
                    case 1: // 병사
                        player.STR += 2; 
                        player.HP += 5;
                        player.origin = "병사";
                        break;
                    case 2: // 학자
                        player.INT += 2; 
                        player.MP += 5;
                        player.origin = "학자";
                        break;
                }
            }
            else
            {
                player.origin = "농부";  // Default
            }
            
            // Personality bonuses with null check
            if (personalityDropdown != null)
            {
                switch(personalityDropdown.value)
                {
                    case 0: // 소심
                        player.EVA += 5;
                        player.personality = "소심";
                        break;
                    case 1: // 보통
                        player.personality = "보통";
                        break;
                    case 2: // 대범
                        player.ATK += 5;
                        player.personality = "대범";
                        break;
                }
            }
            else
            {
                player.personality = "보통";  // Default
            }
            
            // Set default spirit
            player.spirit = "일반";
        }
        
        void ContinueGame()
        {
            bool hasSave = PlayerPrefs.HasKey("SaveData");
            
            if (!hasSave)
            {
                Debug.Log("[MainMenu] No save data found");
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayError();
                return;
            }
            
            if (GameStateManager.Instance != null && GameStateManager.Instance.LoadGame())
            {
                mainMenuPanel.SetActive(false);
                if (SoundSystem.Instance != null)
                {
                    SoundSystem.Instance.PlaySuccess();
                    SoundSystem.Instance.StopBGM(1f);
                }
                Game.Instance.StartNewGame();
            }
            else
            {
                Debug.Log("Failed to load save game!");
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayError();
            }
        }
        
        void ShowCollection()
        {
            var collectionUI = FindFirstObjectByType<CollectionUI>();
            if (collectionUI != null)
            {
                collectionUI.OpenCollection();
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayUISound("open_menu");
            }
            else
            {
                Debug.Log("Collection UI not found - initializing...");
                var game = Game.Instance;
                if (game != null && game.collectionSystem != null)
                {
                    collectionUI = game.gameObject.AddComponent<CollectionUI>();
                    collectionUI.Initialize(game.collectionSystem);
                    collectionUI.OpenCollection();
                }
            }
        }
        
        void ShowRanking()
        {
            if (rankingUI != null)
            {
                rankingUI.Open();
            }
            else
            {
                Debug.LogWarning("[MainMenu] RankingUI not initialized!");
            }
        }
        
        void ShowTutorial()
        {
            if (TutorialSystem.Instance != null)
            {
                TutorialSystem.Instance.StartTutorial(true); // Force show even if completed
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayUISound("open_menu");
            }
        }
        
        void StartDeckCombatTest()
        {
            Debug.Log("[MainMenu] Starting combat test...");
            
            // Don't hide main menu yet - combat UI will handle that
            
            // Ensure Game.Instance exists
            if (Game.Instance == null)
            {
                Debug.LogError("[MainMenu] Game.Instance is null!");
                ShowMainMenu();
                return;
            }
            
            // Find GameRoot first
            GameObject gameRoot = GameObject.Find("GameRoot");
            if (gameRoot == null)
            {
                Debug.LogError("[MainMenu] GameRoot not found!");
                ShowMainMenu();
                return;
            }
            
            // Find or create DeckCombatUI
            var combatUI = gameRoot.GetComponent<DeckCombatUI>();
            if (combatUI == null)
            {
                Debug.Log("[MainMenu] Creating DeckCombatUI on GameRoot");
                combatUI = gameRoot.AddComponent<DeckCombatUI>();
                if (combatUI == null)
                {
                    Debug.LogError("[MainMenu] Failed to create DeckCombatUI!");
                    ShowMainMenu();
                    return;
                }
            }
            
            // Use Game.Instance.player or create test player
            PlayerState testPlayer = Game.Instance.player;
            if (testPlayer == null)
            {
                Debug.Log("[MainMenu] Creating test player state");
                testPlayer = new PlayerState
                {
                    name = "테스트 플레이어",
                    level = 5,
                    HP = 100,
                    MP = 50,
                    CON = 10,
                    MNT = 8,
                    STR = 12,
                    DEX = 10,
                    INT = 8,
                    DIV = 6,
                    gold = 100,
                    exp = 0
                };
                // Initialize equips to avoid null reference
                testPlayer.equips = new EquipmentSlots();
            }
            
            // Create and start combat system
            // Create inventory system for test
            var inventorySystem = new InventorySystem();
            var combatSystem = new DeckCombatSystem(testPlayer, inventorySystem);
            if (combatSystem == null)
            {
                Debug.LogError("[MainMenu] Failed to create combat system!");
                ShowMainMenu();
                return;
            }
            
            // Initialize test monster with proper stats
            var testMonster = new Monster
            {
                id = "dokkaebi_01",
                name = "도깨비",
                cp = 100,
                hp = 50,
                currentHP = 50,
                attack = 8,
                defense = 5,
                exp = 50,
                gold = 30
            };
            
            // Start combat with Korean monster template
            var template = new MonsterTemplate { id = "dokkaebi_normal", name = "도깨비", cp = 100, hp = 50 };
            combatSystem.StartCombat(testMonster, template);
            combatUI.InitializeCombat(combatSystem);
            
            // NOW hide main menu after combat UI is initialized
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(false);
            
            Debug.Log("[MainMenu] Combat test started!");
        }
        
        IEnumerator DelayedGameStart()
        {
            // v54 - Ensure GameRoot is active BEFORE waiting
            GameObject gameRoot = GameObject.Find("GameRoot");
            if (gameRoot != null && !gameRoot.activeInHierarchy)
            {
                Debug.Log("[MainMenu] Force activating GameRoot before delay");
                gameRoot.SetActive(true);
            }
            
            // Wait a frame to ensure GameRoot is fully active
            yield return new WaitForEndOfFrame();
            
            // Double check Game.Instance is still valid and active
            if (Game.Instance != null)
            {
                if (!Game.Instance.gameObject.activeInHierarchy)
                {
                    Debug.Log("[MainMenu] Re-activating Game.Instance after delay");
                    Game.Instance.gameObject.SetActive(true);
                    yield return new WaitForEndOfFrame(); // Wait one more frame
                }
                
                Game.Instance.StartNewGame();
            }
            else
            {
                Debug.LogError("[MainMenu] Game.Instance is null after delay!");
                ShowMainMenu();
            }
        }
        
        void ShowSettings()
        {
            if (settingsUI == null)
            {
                var gameObj = GameObject.Find("Game");
                if (gameObj != null)
                {
                    settingsUI = gameObj.GetComponent<SettingsUI>();
                    if (settingsUI == null)
                        settingsUI = gameObj.AddComponent<SettingsUI>();
                }
            }
            
            if (settingsUI != null)
            {
                settingsUI.Open();
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayUISound("open_menu");
            }
            else
            {
                Debug.LogWarning("[MainMenu] SettingsUI not found!");
            }
        }
    }
}