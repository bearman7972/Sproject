// Version: v90 - Combat Test Mode for Editor
using UnityEngine;
using UnityEditor;

namespace Sproject
{
    [ExecuteInEditMode]
    public class CombatTestMode : MonoBehaviour
    {
        [Header("Test Mode Settings")]
        public bool enableTestMode = true;
        public bool autoSetupOnAwake = true;
        
        [Header("Test Monster")]
        public string monsterName = "?åÏä§??Í≥†Î∏îÎ¶?;
        public int monsterHP = 50;
        public int monsterAttack = 8;
        public int monsterDefense = 5;
        
        [Header("Test Player")]  
        public int playerHP = 100;
        public int playerMP = 50;
        public int playerEnergy = 3;
        
        [Header("UI References")]
        public GameObject combatUIPrefab;
        public Canvas mainCanvas;
        
        private GameObject currentCombatUI;
        
        void Awake()
        {
            if (!Application.isPlaying && enableTestMode && autoSetupOnAwake)
            {
                SetupTestCombat();
            }
        }
        
        [ContextMenu("Setup Test Combat")]
        public void SetupTestCombat()
        {
            // Create canvas if not exists
            if (mainCanvas == null)
            {
                mainCanvas = FindFirstObjectByType<Canvas>();
                if (mainCanvas == null)
                {
                    var canvasObj = new GameObject("Canvas");
                    mainCanvas = canvasObj.AddComponent<Canvas>();
                    mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
                    canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                }
            }
            
            // Load or create combat UI
            if (combatUIPrefab == null)
            {
                combatUIPrefab = Resources.Load<GameObject>("Prefabs/CombatUI");
            }
            
            if (combatUIPrefab != null)
            {
                if (currentCombatUI != null)
                    DestroyImmediate(currentCombatUI);
                    
                currentCombatUI = Instantiate(combatUIPrefab, mainCanvas.transform);
                currentCombatUI.name = "CombatUI_TestMode";
            }
            else
            {
                CreateDefaultCombatUI();
            }
            
            UpdateTestDisplay();
        }
        
        void CreateDefaultCombatUI()
        {
            if (currentCombatUI != null)
                DestroyImmediate(currentCombatUI);
                
            currentCombatUI = new GameObject("CombatUI_TestMode");
            currentCombatUI.transform.SetParent(mainCanvas.transform, false);
            
            var rect = currentCombatUI.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // Background
            var bgObj = new GameObject("Background");
            bgObj.transform.SetParent(currentCombatUI.transform, false);
            var bgImg = bgObj.AddComponent<UnityEngine.UI.Image>();
            bgImg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            var bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            
            // Player Area (Left)
            CreatePlayerArea();
            
            // Monster Area (Right)
            CreateMonsterArea();
            
            // Card Hand Area (Bottom)
            CreateCardHandArea();
            
            // Battle Log (Center)
            CreateBattleLogArea();
        }
        
        void CreatePlayerArea()
        {
            var playerArea = new GameObject("PlayerArea");
            playerArea.transform.SetParent(currentCombatUI.transform, false);
            var playerRect = playerArea.AddComponent<RectTransform>();
            playerRect.anchorMin = new Vector2(0, 0.5f);
            playerRect.anchorMax = new Vector2(0.3f, 1);
            playerRect.offsetMin = new Vector2(20, 20);
            playerRect.offsetMax = new Vector2(-20, -20);
            
            // Player Portrait placeholder
            var portrait = new GameObject("PlayerPortrait");
            portrait.transform.SetParent(playerArea.transform, false);
            var portraitImg = portrait.AddComponent<UnityEngine.UI.Image>();
            portraitImg.color = new Color(0.3f, 0.5f, 0.3f, 1f);
            var portraitRect = portrait.GetComponent<RectTransform>();
            portraitRect.anchorMin = new Vector2(0.2f, 0.5f);
            portraitRect.anchorMax = new Vector2(0.8f, 0.9f);
            portraitRect.offsetMin = Vector2.zero;
            portraitRect.offsetMax = Vector2.zero;
            
            // HP Bar
            CreateHealthBar(playerArea.transform, "PlayerHP", new Vector2(0.1f, 0.3f), new Vector2(0.9f, 0.35f), Color.green);
            
            // MP Bar  
            CreateHealthBar(playerArea.transform, "PlayerMP", new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.25f), Color.blue);
            
            // Energy Display
            var energyObj = new GameObject("EnergyDisplay");
            energyObj.transform.SetParent(playerArea.transform, false);
            var energyText = energyObj.AddComponent<UnityEngine.UI.Text>();
            energyText.text = $"Energy: {playerEnergy}/3";
            energyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            energyText.fontSize = 18;
            energyText.color = Color.yellow;
            energyText.alignment = TextAnchor.MiddleCenter;
            var energyRect = energyObj.GetComponent<RectTransform>();
            energyRect.anchorMin = new Vector2(0.1f, 0.05f);
            energyRect.anchorMax = new Vector2(0.9f, 0.15f);
            energyRect.offsetMin = Vector2.zero;
            energyRect.offsetMax = Vector2.zero;
        }
        
        void CreateMonsterArea()
        {
            var monsterArea = new GameObject("MonsterArea");
            monsterArea.transform.SetParent(currentCombatUI.transform, false);
            var monsterRect = monsterArea.AddComponent<RectTransform>();
            monsterRect.anchorMin = new Vector2(0.7f, 0.5f);
            monsterRect.anchorMax = new Vector2(1, 1);
            monsterRect.offsetMin = new Vector2(20, 20);
            monsterRect.offsetMax = new Vector2(-20, -20);
            
            // Monster Portrait placeholder
            var portrait = new GameObject("MonsterPortrait");
            portrait.transform.SetParent(monsterArea.transform, false);
            var portraitImg = portrait.AddComponent<UnityEngine.UI.Image>();
            portraitImg.color = new Color(0.5f, 0.2f, 0.2f, 1f);
            var portraitRect = portrait.GetComponent<RectTransform>();
            portraitRect.anchorMin = new Vector2(0.2f, 0.5f);
            portraitRect.anchorMax = new Vector2(0.8f, 0.9f);
            portraitRect.offsetMin = Vector2.zero;
            portraitRect.offsetMax = Vector2.zero;
            
            // Monster Name
            var nameObj = new GameObject("MonsterName");
            nameObj.transform.SetParent(monsterArea.transform, false);
            var nameText = nameObj.AddComponent<UnityEngine.UI.Text>();
            nameText.text = monsterName;
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameText.fontSize = 20;
            nameText.color = Color.white;
            nameText.alignment = TextAnchor.MiddleCenter;
            var nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0.1f, 0.35f);
            nameRect.anchorMax = new Vector2(0.9f, 0.45f);
            nameRect.offsetMin = Vector2.zero;
            nameRect.offsetMax = Vector2.zero;
            
            // HP Bar
            CreateHealthBar(monsterArea.transform, "MonsterHP", new Vector2(0.1f, 0.25f), new Vector2(0.9f, 0.3f), Color.red);
            
            // Intent Icon
            var intentObj = new GameObject("MonsterIntent");
            intentObj.transform.SetParent(monsterArea.transform, false);
            var intentText = intentObj.AddComponent<UnityEngine.UI.Text>();
            intentText.text = "?îÔ∏è";
            intentText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            intentText.fontSize = 36;
            intentText.color = Color.white;
            intentText.alignment = TextAnchor.MiddleCenter;
            var intentRect = intentObj.GetComponent<RectTransform>();
            intentRect.anchorMin = new Vector2(0.4f, 0.05f);
            intentRect.anchorMax = new Vector2(0.6f, 0.2f);
            intentRect.offsetMin = Vector2.zero;
            intentRect.offsetMax = Vector2.zero;
        }
        
        void CreateCardHandArea()
        {
            var handArea = new GameObject("CardHandArea");
            handArea.transform.SetParent(currentCombatUI.transform, false);
            var handRect = handArea.AddComponent<RectTransform>();
            handRect.anchorMin = new Vector2(0, 0);
            handRect.anchorMax = new Vector2(1, 0.25f);
            handRect.offsetMin = new Vector2(50, 20);
            handRect.offsetMax = new Vector2(-50, -20);
            
            // Create sample cards
            for (int i = 0; i < 5; i++)
            {
                CreateSampleCard(handArea.transform, i);
            }
        }
        
        void CreateSampleCard(Transform parent, int index)
        {
            var cardObj = new GameObject($"Card_{index}");
            cardObj.transform.SetParent(parent, false);
            
            var cardImg = cardObj.AddComponent<UnityEngine.UI.Image>();
            cardImg.color = index % 2 == 0 ? new Color(0.8f, 0.3f, 0.3f, 1f) : new Color(0.3f, 0.3f, 0.8f, 1f);
            
            var cardRect = cardObj.GetComponent<RectTransform>();
            float cardWidth = 100;
            float cardHeight = 140;
            float spacing = 110;
            float startX = -spacing * 2;
            
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = new Vector2(cardWidth, cardHeight);
            cardRect.anchoredPosition = new Vector2(startX + index * spacing, 0);
            
            // Card text
            var textObj = new GameObject("CardText");
            textObj.transform.SetParent(cardObj.transform, false);
            var text = textObj.AddComponent<UnityEngine.UI.Text>();
            text.text = index % 2 == 0 ? "Í≥µÍ≤©\n6 ?∞Î?ÏßÄ" : "Î∞©Ïñ¥\n5 Î∏îÎ°ù";
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 14;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(5, 5);
            textRect.offsetMax = new Vector2(-5, -5);
            
            // Add button for interaction
            var button = cardObj.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = cardImg;
        }
        
        void CreateBattleLogArea()
        {
            var logArea = new GameObject("BattleLogArea");
            logArea.transform.SetParent(currentCombatUI.transform, false);
            var logRect = logArea.AddComponent<RectTransform>();
            logRect.anchorMin = new Vector2(0.3f, 0.3f);
            logRect.anchorMax = new Vector2(0.7f, 0.7f);
            logRect.offsetMin = new Vector2(10, 10);
            logRect.offsetMax = new Vector2(-10, -10);
            
            // Semi-transparent background
            var bgImg = logArea.AddComponent<UnityEngine.UI.Image>();
            bgImg.color = new Color(0, 0, 0, 0.5f);
            
            // Log text
            var textObj = new GameObject("LogText");
            textObj.transform.SetParent(logArea.transform, false);
            var text = textObj.AddComponent<UnityEngine.UI.Text>();
            text.text = "=== ?ÑÌà¨ ?úÏûë ===\n?åÎ†à?¥Ïñ¥ ??nÏπ¥ÎìúÎ•??†ÌÉù?òÏÑ∏??..";
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 16;
            text.color = Color.white;
            text.alignment = TextAnchor.UpperCenter;
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(10, 10);
            textRect.offsetMax = new Vector2(-10, -10);
        }
        
        void CreateHealthBar(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var barObj = new GameObject(name);
            barObj.transform.SetParent(parent, false);
            
            // Background
            var bgImg = barObj.AddComponent<UnityEngine.UI.Image>();
            bgImg.color = Color.black;
            var barRect = barObj.GetComponent<RectTransform>();
            barRect.anchorMin = anchorMin;
            barRect.anchorMax = anchorMax;
            barRect.offsetMin = Vector2.zero;
            barRect.offsetMax = Vector2.zero;
            
            // Fill
            var fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(barObj.transform, false);
            var fillImg = fillObj.AddComponent<UnityEngine.UI.Image>();
            fillImg.color = color;
            var fillRect = fillObj.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0.8f, 1);
            fillRect.offsetMin = new Vector2(2, 2);
            fillRect.offsetMax = new Vector2(-2, -2);
            
            // Text
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(barObj.transform, false);
            var text = textObj.AddComponent<UnityEngine.UI.Text>();
            text.text = name.Contains("HP") ? $"{playerHP}/{playerHP}" : $"{playerMP}/{playerMP}";
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 12;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
        }
        
        void UpdateTestDisplay()
        {
            Debug.Log($"[CombatTestMode] Combat UI setup complete. You can now edit the UI in Scene view.");
        }
        
        [ContextMenu("Save as Prefab")]
        public void SaveAsPrefab()
        {
            if (currentCombatUI == null)
            {
                Debug.LogError("No combat UI to save!");
                return;
            }
            
            // Create prefabs folder if not exists
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");
            if (!AssetDatabase.IsValidFolder("Assets/Resources/Prefabs"))
                AssetDatabase.CreateFolder("Assets/Resources", "Prefabs");
                
            string path = "Assets/Resources/Prefabs/CombatUI.prefab";
            
            // Save as prefab
            PrefabUtility.SaveAsPrefabAssetAndConnect(currentCombatUI, path, InteractionMode.UserAction);
            
            Debug.Log($"Combat UI saved as prefab at: {path}");
        }
        
        void OnDrawGizmos()
        {
            if (enableTestMode)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireCube(transform.position, Vector3.one * 0.5f);
            }
        }
    }
}