// Version: v92 - Complete UI Setup for 2D Game
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Sproject
{
    public class CompleteUISetup : MonoBehaviour
    {
        [Header("UI Panels - Set in Inspector")]
        public GameObject mainMenuUI;
        public GameObject gamePlayUI;
        public GameObject combatUI;
        public GameObject inventoryUI;
        public GameObject merchantUI;
        public GameObject pauseMenuUI;
        public GameObject endingUI;
        public GameObject collectionUI;
        public GameObject settingsUI;
        public GameObject skillUI;
        public GameObject saveLoadUI;
        
        [Header("Current State")]
        public string currentActiveUI = "MainMenu";
        
#if UNITY_EDITOR
        [ContextMenu("Create All UI Panels")]
        public void CreateAllUIPanels()
        {
            Debug.Log("[CompleteUISetup] Creating all UI panels...");
            
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                Debug.LogError("Canvas not found!");
                return;
            }
            
            // 1. Main Menu UI
            if (mainMenuUI == null)
            {
                mainMenuUI = CreateUIPanel(canvas.transform, "MainMenuUI", true);
                AddMainMenuContent(mainMenuUI.transform);
            }
            
            // 2. GamePlay UI (Story & Choices)
            if (gamePlayUI == null)
            {
                gamePlayUI = CreateUIPanel(canvas.transform, "GamePlayUI", false);
                AddGamePlayContent(gamePlayUI.transform);
            }
            
            // 3. Combat UI (Already created as CombatUI_Edit, just rename)
            var existingCombat = GameObject.Find("CombatUI_Edit");
            if (existingCombat != null)
            {
                existingCombat.name = "CombatUI";
                combatUI = existingCombat;
                combatUI.SetActive(false);
            }
            else if (combatUI == null)
            {
                combatUI = CreateUIPanel(canvas.transform, "CombatUI", false);
                AddCombatContent(combatUI.transform);
            }
            
            // 4. Inventory UI
            if (inventoryUI == null)
            {
                inventoryUI = CreateUIPanel(canvas.transform, "InventoryUI", false);
                AddInventoryContent(inventoryUI.transform);
            }
            
            // 5. Merchant UI
            if (merchantUI == null)
            {
                merchantUI = CreateUIPanel(canvas.transform, "MerchantUI", false);
                AddMerchantContent(merchantUI.transform);
            }
            
            // 6. Pause Menu UI
            if (pauseMenuUI == null)
            {
                pauseMenuUI = CreateUIPanel(canvas.transform, "PauseMenuUI", false);
                AddPauseMenuContent(pauseMenuUI.transform);
            }
            
            // 7. Ending UI
            if (endingUI == null)
            {
                endingUI = CreateUIPanel(canvas.transform, "EndingUI", false);
                AddEndingContent(endingUI.transform);
            }
            
            // 8. Collection UI
            if (collectionUI == null)
            {
                collectionUI = CreateUIPanel(canvas.transform, "CollectionUI", false);
                AddCollectionContent(collectionUI.transform);
            }
            
            // 9. Settings UI
            if (settingsUI == null)
            {
                settingsUI = CreateUIPanel(canvas.transform, "SettingsUI", false);
                AddSettingsContent(settingsUI.transform);
            }
            
            // 10. Skill UI
            if (skillUI == null)
            {
                skillUI = CreateUIPanel(canvas.transform, "SkillUI", false);
                AddSkillContent(skillUI.transform);
            }
            
            // 11. SaveLoad UI
            if (saveLoadUI == null)
            {
                saveLoadUI = CreateUIPanel(canvas.transform, "SaveLoadUI", false);
                AddSaveLoadContent(saveLoadUI.transform);
            }
            
            EditorUtility.SetDirty(this);
            EditorUtility.SetDirty(canvas);
            
            Debug.Log("[CompleteUISetup] All UI panels created! They are disabled by default.");
            EditorUtility.DisplayDialog("UI Setup Complete", 
                "All UI panels have been created!\n\n" +
                "• MainMenuUI (Active)\n" +
                "• GamePlayUI\n" +
                "• CombatUI\n" +
                "• InventoryUI\n" +
                "• MerchantUI\n" +
                "• PauseMenuUI\n" +
                "• EndingUI\n" +
                "• CollectionUI\n" +
                "• SettingsUI\n" +
                "• SkillUI\n" +
                "• SaveLoadUI\n\n" +
                "Edit them in Scene view and use ShowUI() to switch between them.", "OK");
        }
        
        GameObject CreateUIPanel(Transform parent, string name, bool active)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var img = panel.AddComponent<Image>();
            img.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            
            panel.SetActive(active);
            
            return panel;
        }
        
        void AddMainMenuContent(Transform parent)
        {
            // Title
            CreateText(parent, "Title", "Shaman Story", new Vector2(0.5f, 0.7f), 48);
            
            // Buttons
            CreateButton(parent, "StartBtn", "게임 시작", new Vector2(0.5f, 0.5f));
            CreateButton(parent, "ContinueBtn", "이어하기", new Vector2(0.5f, 0.4f));
            CreateButton(parent, "CollectionBtn", "도감", new Vector2(0.5f, 0.3f));
            CreateButton(parent, "SettingsBtn", "설정", new Vector2(0.5f, 0.2f));
            CreateButton(parent, "ExitBtn", "종료", new Vector2(0.5f, 0.1f));
        }
        
        void AddGamePlayContent(Transform parent)
        {
            // Top Panel - Stats
            var topPanel = CreateSubPanel(parent, "TopPanel", new Vector2(0, 0.9f), new Vector2(1, 1));
            CreateText(topPanel.transform, "StatsText", "HP: 100 | MP: 50 | Gold: 1000", new Vector2(0.5f, 0.5f), 16);
            
            // Center - Story Text
            var storyPanel = CreateSubPanel(parent, "StoryPanel", new Vector2(0.1f, 0.3f), new Vector2(0.9f, 0.85f));
            CreateText(storyPanel.transform, "StoryText", "스토리 텍스트가 여기 표시됩니다...", new Vector2(0.5f, 0.5f), 20);
            
            // Bottom - Choices
            var choicePanel = CreateSubPanel(parent, "ChoicePanel", new Vector2(0.1f, 0.05f), new Vector2(0.9f, 0.25f));
        }
        
        void AddCombatContent(Transform parent)
        {
            // Already has content from CombatUI_Edit
        }
        
        void AddInventoryContent(Transform parent)
        {
            CreateText(parent, "Title", "인벤토리", new Vector2(0.5f, 0.9f), 24);
            
            // Grid for items
            var gridPanel = CreateSubPanel(parent, "ItemGrid", new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.8f));
            
            // Close button
            CreateButton(parent, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        void AddMerchantContent(Transform parent)
        {
            CreateText(parent, "Title", "상점", new Vector2(0.5f, 0.9f), 24);
            
            // Shop items (left)
            var shopPanel = CreateSubPanel(parent, "ShopPanel", new Vector2(0.05f, 0.2f), new Vector2(0.45f, 0.8f));
            
            // Player inventory (right)
            var invPanel = CreateSubPanel(parent, "PlayerInv", new Vector2(0.55f, 0.2f), new Vector2(0.95f, 0.8f));
            
            CreateButton(parent, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        void AddPauseMenuContent(Transform parent)
        {
            CreateText(parent, "Title", "일시정지", new Vector2(0.5f, 0.7f), 36);
            
            CreateButton(parent, "ResumeBtn", "계속하기", new Vector2(0.5f, 0.5f));
            CreateButton(parent, "SaveBtn", "저장", new Vector2(0.5f, 0.4f));
            CreateButton(parent, "SettingsBtn", "설정", new Vector2(0.5f, 0.3f));
            CreateButton(parent, "MainMenuBtn", "메인메뉴", new Vector2(0.5f, 0.2f));
        }
        
        void AddEndingContent(Transform parent)
        {
            CreateText(parent, "Title", "엔딩", new Vector2(0.5f, 0.7f), 36);
            CreateText(parent, "Score", "점수: 0", new Vector2(0.5f, 0.5f), 24);
            
            CreateButton(parent, "MainMenuBtn", "메인메뉴로", new Vector2(0.5f, 0.2f));
        }
        
        void AddCollectionContent(Transform parent)
        {
            CreateText(parent, "Title", "도감", new Vector2(0.5f, 0.9f), 24);
            
            // Tabs
            CreateButton(parent, "EndingTab", "엔딩", new Vector2(0.2f, 0.8f));
            CreateButton(parent, "MonsterTab", "몬스터", new Vector2(0.4f, 0.8f));
            CreateButton(parent, "ItemTab", "아이템", new Vector2(0.6f, 0.8f));
            
            // Content area
            var contentPanel = CreateSubPanel(parent, "ContentPanel", new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.7f));
            
            CreateButton(parent, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        void AddSettingsContent(Transform parent)
        {
            CreateText(parent, "Title", "설정", new Vector2(0.5f, 0.9f), 24);
            
            CreateText(parent, "VolumeLabel", "볼륨", new Vector2(0.3f, 0.7f), 18);
            CreateText(parent, "SpeedLabel", "텍스트 속도", new Vector2(0.3f, 0.6f), 18);
            
            CreateButton(parent, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        void AddSkillContent(Transform parent)
        {
            CreateText(parent, "Title", "스킬", new Vector2(0.5f, 0.9f), 24);
            
            var skillList = CreateSubPanel(parent, "SkillList", new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.8f));
            
            CreateButton(parent, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        void AddSaveLoadContent(Transform parent)
        {
            CreateText(parent, "Title", "저장/불러오기", new Vector2(0.5f, 0.9f), 24);
            
            // Save slots
            for (int i = 0; i < 3; i++)
            {
                CreateButton(parent, $"Slot{i+1}", $"슬롯 {i+1}: 비어있음", new Vector2(0.5f, 0.6f - i * 0.15f));
            }
            
            CreateButton(parent, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        GameObject CreateSubPanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var img = panel.AddComponent<Image>();
            img.color = new Color(0.15f, 0.15f, 0.2f, 0.5f);
            
            return panel;
        }
        
        GameObject CreateText(Transform parent, string name, string text, Vector2 pos, int fontSize)
        {
            var textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            
            var txt = textObj.AddComponent<Text>();
            txt.text = text;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = fontSize;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            
            var rect = textObj.GetComponent<RectTransform>();
            rect.anchorMin = pos - new Vector2(0.3f, 0.05f);
            rect.anchorMax = pos + new Vector2(0.3f, 0.05f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            return textObj;
        }
        
        GameObject CreateButton(Transform parent, string name, string text, Vector2 pos)
        {
            var btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            
            var img = btnObj.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.3f, 1f);
            
            var btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;
            
            var rect = btnObj.GetComponent<RectTransform>();
            rect.anchorMin = pos - new Vector2(0.15f, 0.04f);
            rect.anchorMax = pos + new Vector2(0.15f, 0.04f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // Button text
            var txtObj = new GameObject("Text");
            txtObj.transform.SetParent(btnObj.transform, false);
            var txt = txtObj.AddComponent<Text>();
            txt.text = text;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 18;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            
            var txtRect = txtObj.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = Vector2.zero;
            txtRect.offsetMax = Vector2.zero;
            
            return btnObj;
        }
#endif
        
        public void ShowUI(string uiName)
        {
            // Hide all
            if (mainMenuUI) mainMenuUI.SetActive(false);
            if (gamePlayUI) gamePlayUI.SetActive(false);
            if (combatUI) combatUI.SetActive(false);
            if (inventoryUI) inventoryUI.SetActive(false);
            if (merchantUI) merchantUI.SetActive(false);
            if (pauseMenuUI) pauseMenuUI.SetActive(false);
            if (endingUI) endingUI.SetActive(false);
            if (collectionUI) collectionUI.SetActive(false);
            if (settingsUI) settingsUI.SetActive(false);
            if (skillUI) skillUI.SetActive(false);
            if (saveLoadUI) saveLoadUI.SetActive(false);
            
            // Show selected
            switch(uiName)
            {
                case "MainMenu": if (mainMenuUI) mainMenuUI.SetActive(true); break;
                case "GamePlay": if (gamePlayUI) gamePlayUI.SetActive(true); break;
                case "Combat": if (combatUI) combatUI.SetActive(true); break;
                case "Inventory": if (inventoryUI) inventoryUI.SetActive(true); break;
                case "Merchant": if (merchantUI) merchantUI.SetActive(true); break;
                case "Pause": if (pauseMenuUI) pauseMenuUI.SetActive(true); break;
                case "Ending": if (endingUI) endingUI.SetActive(true); break;
                case "Collection": if (collectionUI) collectionUI.SetActive(true); break;
                case "Settings": if (settingsUI) settingsUI.SetActive(true); break;
                case "Skill": if (skillUI) skillUI.SetActive(true); break;
                case "SaveLoad": if (saveLoadUI) saveLoadUI.SetActive(true); break;
            }
            
            currentActiveUI = uiName;
            Debug.Log($"[CompleteUISetup] Showing UI: {uiName}");
        }
    }
}