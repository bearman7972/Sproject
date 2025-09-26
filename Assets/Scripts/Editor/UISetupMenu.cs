// Version: v92.1 - Complete UI Setup Editor Menu
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace Sproject.Editor
{
    public class UISetupMenu : EditorWindow
    {
        [MenuItem("Sproject/Setup All UI Panels")]
        public static void SetupAllUIPanels()
        {
            Debug.Log("[UISetupMenu] Creating all UI panels...");
            
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                canvas = new GameObject("Canvas");
                canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.AddComponent<CanvasScaler>();
                canvas.AddComponent<GraphicRaycaster>();
            }
            
            // Create UI Manager
            var uiManager = GameObject.Find("UIManager");
            if (uiManager == null)
            {
                uiManager = new GameObject("UIManager");
            }
            
            var setup = uiManager.GetComponent<CompleteUISetup>();
            if (setup == null)
            {
                setup = uiManager.AddComponent<CompleteUISetup>();
            }
            
            // Rename existing CombatUI_Edit if exists
            var existingCombat = GameObject.Find("CombatUI_Edit");
            if (existingCombat != null)
            {
                existingCombat.name = "CombatUI";
                existingCombat.SetActive(false);
            }
            
            // Create all UI panels
            CreateMainMenuUI(canvas.transform);
            CreateGamePlayUI(canvas.transform);
            CreateCombatUI(canvas.transform);
            CreateInventoryUI(canvas.transform);
            CreateMerchantUI(canvas.transform);
            CreatePauseMenuUI(canvas.transform);
            CreateEndingUI(canvas.transform);
            CreateCollectionUI(canvas.transform);
            CreateSettingsUI(canvas.transform);
            CreateSkillUI(canvas.transform);
            CreateSaveLoadUI(canvas.transform);
            
            EditorUtility.DisplayDialog("Success", 
                "All UI panels created!\n\n" +
                "Check Canvas in Hierarchy:\n" +
                "• MainMenuUI (Active)\n" +
                "• GamePlayUI (Hidden)\n" +
                "• CombatUI (Hidden)\n" +
                "• InventoryUI (Hidden)\n" +
                "• MerchantUI (Hidden)\n" +
                "• PauseMenuUI (Hidden)\n" +
                "• EndingUI (Hidden)\n" +
                "• CollectionUI (Hidden)\n" +
                "• SettingsUI (Hidden)\n" +
                "• SkillUI (Hidden)\n" +
                "• SaveLoadUI (Hidden)\n\n" +
                "Edit them in Scene view!", "OK");
        }
        
        static void CreateMainMenuUI(Transform canvas)
        {
            var panel = CreatePanel(canvas, "MainMenuUI", true);
            
            // Title
            CreateText(panel.transform, "Title", "Shaman Story", 
                new Vector2(0.5f, 0.7f), 48, Color.white);
            
            // Menu buttons
            CreateButton(panel.transform, "StartBtn", "게임 시작", new Vector2(0.5f, 0.5f));
            CreateButton(panel.transform, "ContinueBtn", "이어하기", new Vector2(0.5f, 0.4f));
            CreateButton(panel.transform, "CollectionBtn", "도감", new Vector2(0.5f, 0.3f));
            CreateButton(panel.transform, "SettingsBtn", "설정", new Vector2(0.5f, 0.2f));
            CreateButton(panel.transform, "ExitBtn", "종료", new Vector2(0.5f, 0.1f));
        }
        
        static void CreateGamePlayUI(Transform canvas)
        {
            var panel = CreatePanel(canvas, "GamePlayUI", false);
            
            // Top bar - stats
            var topBar = CreateSubPanel(panel.transform, "TopBar", 
                new Vector2(0, 0.9f), new Vector2(1, 1),
                new Color(0.1f, 0.1f, 0.15f, 0.9f));
            
            CreateText(topBar.transform, "StatsText", 
                "HP: 100/100 | MP: 50/50 | Gold: 1000 | Lv.1",
                new Vector2(0.5f, 0.5f), 16, Color.yellow);
            
            // Story panel
            var storyPanel = CreateSubPanel(panel.transform, "StoryPanel",
                new Vector2(0.1f, 0.3f), new Vector2(0.9f, 0.85f),
                new Color(0.08f, 0.08f, 0.12f, 0.9f));
            
            CreateText(storyPanel.transform, "StoryText",
                "스토리 텍스트가 여기에 표시됩니다...",
                new Vector2(0.5f, 0.5f), 20, Color.white);
            
            // Choice panel
            var choicePanel = CreateSubPanel(panel.transform, "ChoicePanel",
                new Vector2(0.1f, 0.05f), new Vector2(0.9f, 0.25f),
                new Color(0.1f, 0.1f, 0.15f, 0.5f));
            
            // Side buttons
            CreateIconButton(panel.transform, "InvBtn", "🎒", new Vector2(0.95f, 0.8f));
            CreateIconButton(panel.transform, "SkillBtn", "✨", new Vector2(0.95f, 0.7f));
            CreateIconButton(panel.transform, "SaveBtn", "💾", new Vector2(0.95f, 0.6f));
            CreateIconButton(panel.transform, "MenuBtn", "☰", new Vector2(0.95f, 0.5f));
        }
        
        static void CreateCombatUI(Transform canvas)
        {
            // Check if already exists
            var existing = GameObject.Find("CombatUI");
            if (existing != null) return;
            
            var panel = CreatePanel(canvas, "CombatUI", false);
            
            // Use existing content if CombatUI_Edit exists
            var combatEdit = GameObject.Find("CombatUI_Edit");
            if (combatEdit != null)
            {
                // Move children to new panel
                while (combatEdit.transform.childCount > 0)
                {
                    combatEdit.transform.GetChild(0).SetParent(panel.transform, false);
                }
                GameObject.DestroyImmediate(combatEdit);
            }
        }
        
        static void CreateInventoryUI(Transform canvas)
        {
            var panel = CreatePanel(canvas, "InventoryUI", false);
            
            CreateText(panel.transform, "Title", "인벤토리",
                new Vector2(0.5f, 0.9f), 24, Color.white);
            
            // Item grid
            var gridPanel = CreateSubPanel(panel.transform, "ItemGrid",
                new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.8f),
                new Color(0.15f, 0.15f, 0.2f, 0.8f));
            
            // Close button
            CreateButton(panel.transform, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        static void CreateMerchantUI(Transform canvas)
        {
            var panel = CreatePanel(canvas, "MerchantUI", false);
            
            CreateText(panel.transform, "Title", "상점",
                new Vector2(0.5f, 0.9f), 24, Color.white);
            
            // Shop panel (left)
            var shopPanel = CreateSubPanel(panel.transform, "ShopPanel",
                new Vector2(0.05f, 0.15f), new Vector2(0.45f, 0.8f),
                new Color(0.2f, 0.15f, 0.1f, 0.8f));
            
            // Player inventory (right)
            var invPanel = CreateSubPanel(panel.transform, "PlayerInventory",
                new Vector2(0.55f, 0.15f), new Vector2(0.95f, 0.8f),
                new Color(0.1f, 0.15f, 0.2f, 0.8f));
            
            CreateButton(panel.transform, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        static void CreatePauseMenuUI(Transform canvas)
        {
            var panel = CreatePanel(canvas, "PauseMenuUI", false);
            panel.GetComponent<Image>().color = new Color(0, 0, 0, 0.95f);
            
            CreateText(panel.transform, "Title", "일시정지",
                new Vector2(0.5f, 0.7f), 36, Color.white);
            
            CreateButton(panel.transform, "ResumeBtn", "계속하기", new Vector2(0.5f, 0.5f));
            CreateButton(panel.transform, "SaveBtn", "저장", new Vector2(0.5f, 0.4f));
            CreateButton(panel.transform, "SettingsBtn", "설정", new Vector2(0.5f, 0.3f));
            CreateButton(panel.transform, "MainMenuBtn", "메인 메뉴", new Vector2(0.5f, 0.2f));
        }
        
        static void CreateEndingUI(Transform canvas)
        {
            var panel = CreatePanel(canvas, "EndingUI", false);
            
            CreateText(panel.transform, "Title", "엔딩",
                new Vector2(0.5f, 0.7f), 36, Color.yellow);
            
            CreateText(panel.transform, "EndingText", "축하합니다!",
                new Vector2(0.5f, 0.5f), 24, Color.white);
            
            CreateText(panel.transform, "Score", "점수: 0",
                new Vector2(0.5f, 0.3f), 20, Color.cyan);
            
            CreateButton(panel.transform, "MainMenuBtn", "메인 메뉴로", new Vector2(0.5f, 0.1f));
        }
        
        static void CreateCollectionUI(Transform canvas)
        {
            var panel = CreatePanel(canvas, "CollectionUI", false);
            
            CreateText(panel.transform, "Title", "도감",
                new Vector2(0.5f, 0.9f), 24, Color.white);
            
            // Tab buttons
            CreateButton(panel.transform, "EndingTab", "엔딩", new Vector2(0.2f, 0.8f));
            CreateButton(panel.transform, "MonsterTab", "몬스터", new Vector2(0.4f, 0.8f));
            CreateButton(panel.transform, "ItemTab", "아이템", new Vector2(0.6f, 0.8f));
            CreateButton(panel.transform, "SkillTab", "스킬", new Vector2(0.8f, 0.8f));
            
            // Content area
            var contentArea = CreateSubPanel(panel.transform, "ContentArea",
                new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.7f),
                new Color(0.15f, 0.15f, 0.2f, 0.8f));
            
            CreateButton(panel.transform, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        static void CreateSettingsUI(Transform canvas)
        {
            var panel = CreatePanel(canvas, "SettingsUI", false);
            
            CreateText(panel.transform, "Title", "설정",
                new Vector2(0.5f, 0.9f), 24, Color.white);
            
            CreateText(panel.transform, "VolumeLabel", "볼륨",
                new Vector2(0.3f, 0.7f), 18, Color.white);
            
            CreateText(panel.transform, "SpeedLabel", "텍스트 속도",
                new Vector2(0.3f, 0.6f), 18, Color.white);
            
            CreateText(panel.transform, "AutoLabel", "자동 진행",
                new Vector2(0.3f, 0.5f), 18, Color.white);
            
            CreateButton(panel.transform, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        static void CreateSkillUI(Transform canvas)
        {
            var panel = CreatePanel(canvas, "SkillUI", false);
            
            CreateText(panel.transform, "Title", "스킬",
                new Vector2(0.5f, 0.9f), 24, Color.white);
            
            var skillList = CreateSubPanel(panel.transform, "SkillList",
                new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.8f),
                new Color(0.15f, 0.15f, 0.2f, 0.8f));
            
            CreateButton(panel.transform, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        static void CreateSaveLoadUI(Transform canvas)
        {
            var panel = CreatePanel(canvas, "SaveLoadUI", false);
            
            CreateText(panel.transform, "Title", "저장/불러오기",
                new Vector2(0.5f, 0.9f), 24, Color.white);
            
            // Save slots
            for (int i = 0; i < 3; i++)
            {
                CreateButton(panel.transform, $"Slot{i+1}", 
                    $"슬롯 {i+1}: 비어있음", 
                    new Vector2(0.5f, 0.6f - i * 0.15f));
            }
            
            CreateButton(panel.transform, "CloseBtn", "X", new Vector2(0.95f, 0.95f));
        }
        
        // Helper methods
        static GameObject CreatePanel(Transform parent, string name, bool active)
        {
            var panel = GameObject.Find(name);
            if (panel != null) return panel;
            
            panel = new GameObject(name);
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
        
        static GameObject CreateSubPanel(Transform parent, string name, 
            Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var img = panel.AddComponent<Image>();
            img.color = color;
            
            return panel;
        }
        
        static GameObject CreateText(Transform parent, string name, string text,
            Vector2 pos, int fontSize, Color color)
        {
            var textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            
            var txt = textObj.AddComponent<Text>();
            txt.text = text;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            
            var rect = textObj.GetComponent<RectTransform>();
            rect.anchorMin = pos - new Vector2(0.3f, 0.05f);
            rect.anchorMax = pos + new Vector2(0.3f, 0.05f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            return textObj;
        }
        
        static GameObject CreateButton(Transform parent, string name, string text, Vector2 pos)
        {
            var btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            
            var img = btnObj.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.3f, 1f);
            
            var btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;
            
            var rect = btnObj.GetComponent<RectTransform>();
            if (text == "X") // Close button
            {
                rect.anchorMin = pos - new Vector2(0.02f, 0.02f);
                rect.anchorMax = pos + new Vector2(0.02f, 0.02f);
            }
            else
            {
                rect.anchorMin = pos - new Vector2(0.15f, 0.04f);
                rect.anchorMax = pos + new Vector2(0.15f, 0.04f);
            }
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // Button text
            var txtObj = new GameObject("Text");
            txtObj.transform.SetParent(btnObj.transform, false);
            var txt = txtObj.AddComponent<Text>();
            txt.text = text;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = text == "X" ? 20 : 18;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            
            var txtRect = txtObj.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = Vector2.zero;
            txtRect.offsetMax = Vector2.zero;
            
            return btnObj;
        }
        
        static GameObject CreateIconButton(Transform parent, string name, string icon, Vector2 pos)
        {
            var btnObj = CreateButton(parent, name, icon, pos);
            var rect = btnObj.GetComponent<RectTransform>();
            rect.anchorMin = pos - new Vector2(0.025f, 0.025f);
            rect.anchorMax = pos + new Vector2(0.025f, 0.025f);
            
            var txt = btnObj.GetComponentInChildren<Text>();
            txt.fontSize = 24;
            
            return btnObj;
        }
    }
}