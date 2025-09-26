// Version: v93 - Combat Panel Prefab Creator
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace Sproject
{
    public class CombatPanelCreator : EditorWindow
    {
        [MenuItem("Sproject/Create Combat Panel Prefab")]
        public static void CreateCombatPanelPrefab()
        {
            // Find or create canvas
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                Debug.LogError("Canvas not found! Please ensure a Canvas exists in the scene.");
                return;
            }
            
            // Check if CombatPanel already exists
            var existingPanel = canvas.transform.Find("CombatPanel");
            if (existingPanel != null)
            {
                Debug.Log("CombatPanel already exists. Updating it...");
                BuildCombatPanel(existingPanel.gameObject);
            }
            else
            {
                Debug.Log("Creating new CombatPanel...");
                var combatPanel = new GameObject("CombatPanel");
                combatPanel.transform.SetParent(canvas.transform, false);
                BuildCombatPanel(combatPanel);
            }
            
            Debug.Log("CombatPanel created/updated successfully in scene!");
            Debug.Log("To make it a prefab, drag CombatPanel from the Hierarchy to Assets/Prefabs/UI/");
        }
        
        static void BuildCombatPanel(GameObject panel)
        {
            // Setup RectTransform
            var rect = panel.GetComponent<RectTransform>();
            if (rect == null)
                rect = panel.AddComponent<RectTransform>();
            
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // Add Image component for background
            var img = panel.GetComponent<Image>();
            if (img == null)
                img = panel.AddComponent<Image>();
            img.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            
            // Add CanvasGroup for fade effects
            var canvasGroup = panel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = panel.AddComponent<CanvasGroup>();
            
            // Create combat UI structure
            CreateSlots(panel.transform, "PlayerSlot", 3, 0.34f, 0.51f, new Color(0.2f, 0.4f, 0.2f, 0.3f), "P");
            CreateSlots(panel.transform, "MonsterSlot", 3, 0.67f, 0.84f, new Color(0.4f, 0.2f, 0.2f, 0.3f), "M");
            
            CreateHPBar(panel.transform, "PlayerHPBar", new Vector2(0.05f, 0.91f), new Vector2(0.35f, 0.96f), Color.green);
            CreateHPBar(panel.transform, "MonsterHPBar", new Vector2(0.65f, 0.91f), new Vector2(0.95f, 0.96f), Color.red);
            
            CreateInfoTexts(panel.transform);
            CreateCardHandContainer(panel.transform);
            CreateButtonPanel(panel.transform);
            CreateCombatLog(panel.transform);
            
            // Set initially inactive (will be activated when combat starts)
            panel.SetActive(false);
            
            // Mark as dirty for saving
            EditorUtility.SetDirty(panel);
        }
        
        static void CreateSlots(Transform parent, string prefix, int count, float yMin, float yMax, Color color, string labelPrefix)
        {
            for (int i = 0; i < count; i++)
            {
                var slotName = $"{prefix}{i}";
                var existing = parent.Find(slotName);
                
                GameObject slotObj;
                if (existing != null)
                {
                    slotObj = existing.gameObject;
                }
                else
                {
                    slotObj = new GameObject(slotName);
                    slotObj.transform.SetParent(parent, false);
                }
                
                var slotRect = slotObj.GetComponent<RectTransform>();
                if (slotRect == null)
                    slotRect = slotObj.AddComponent<RectTransform>();
                
                float xPos = 0.25f + (i * 0.25f);
                slotRect.anchorMin = new Vector2(xPos - 0.06f, yMin);
                slotRect.anchorMax = new Vector2(xPos + 0.06f, yMax);
                slotRect.offsetMin = Vector2.zero;
                slotRect.offsetMax = Vector2.zero;
                
                var slotImage = slotObj.GetComponent<Image>();
                if (slotImage == null)
                    slotImage = slotObj.AddComponent<Image>();
                slotImage.color = color;
                
                // Critical zone indicator for middle slot
                if (i == 1)
                {
                    CreateCriticalZoneIndicator(slotObj.transform);
                }
            }
        }
        
        static void CreateCriticalZoneIndicator(Transform slotTransform)
        {
            var existing = slotTransform.Find("CriticalIndicator");
            
            GameObject indicator;
            if (existing != null)
            {
                indicator = existing.gameObject;
            }
            else
            {
                indicator = new GameObject("CriticalIndicator");
                indicator.transform.SetParent(slotTransform, false);
            }
            
            var rect = indicator.GetComponent<RectTransform>();
            if (rect == null)
                rect = indicator.AddComponent<RectTransform>();
            
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-15, -15);
            rect.offsetMax = new Vector2(15, 15);
            indicator.transform.SetAsFirstSibling();
            
            var img = indicator.GetComponent<Image>();
            if (img == null)
                img = indicator.AddComponent<Image>();
            img.color = new Color(1, 0.9f, 0, 0.2f);
            img.raycastTarget = false;
            
            // Lightning symbol
            var symbolObj = indicator.transform.Find("Symbol");
            if (symbolObj == null)
            {
                symbolObj = new GameObject("Symbol").transform;
                symbolObj.SetParent(indicator.transform, false);
            }
            
            var symbolRect = symbolObj.GetComponent<RectTransform>();
            if (symbolRect == null)
                symbolRect = symbolObj.gameObject.AddComponent<RectTransform>();
            
            symbolRect.anchorMin = new Vector2(0.3f, 0.3f);
            symbolRect.anchorMax = new Vector2(0.7f, 0.7f);
            symbolRect.offsetMin = Vector2.zero;
            symbolRect.offsetMax = Vector2.zero;
            
            var symbolText = symbolObj.GetComponent<Text>();
            if (symbolText == null)
                symbolText = symbolObj.gameObject.AddComponent<Text>();
            
            symbolText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            symbolText.text = "⚡";
            symbolText.fontSize = 28;
            symbolText.color = Color.yellow;
            symbolText.alignment = TextAnchor.MiddleCenter;
            
            // Initially inactive (will be activated dynamically)
            indicator.SetActive(false);
        }
        
        static void CreateHPBar(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color fillColor)
        {
            var existing = parent.Find(name);
            
            GameObject hpContainer;
            if (existing != null)
            {
                hpContainer = existing.gameObject;
            }
            else
            {
                hpContainer = new GameObject(name);
                hpContainer.transform.SetParent(parent, false);
            }
            
            var hpRect = hpContainer.GetComponent<RectTransform>();
            if (hpRect == null)
                hpRect = hpContainer.AddComponent<RectTransform>();
            
            hpRect.anchorMin = anchorMin;
            hpRect.anchorMax = anchorMax;
            hpRect.offsetMin = Vector2.zero;
            hpRect.offsetMax = Vector2.zero;
            
            // Background
            var bgImage = hpContainer.GetComponent<Image>();
            if (bgImage == null)
                bgImage = hpContainer.AddComponent<Image>();
            bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            // Slider
            var slider = hpContainer.GetComponent<Slider>();
            if (slider == null)
                slider = hpContainer.AddComponent<Slider>();
            slider.interactable = false;
            
            // Fill area
            var fillArea = hpContainer.transform.Find("Fill Area");
            if (fillArea == null)
            {
                fillArea = new GameObject("Fill Area").transform;
                fillArea.SetParent(hpContainer.transform, false);
            }
            
            var fillAreaRect = fillArea.GetComponent<RectTransform>();
            if (fillAreaRect == null)
                fillAreaRect = fillArea.gameObject.AddComponent<RectTransform>();
            
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = new Vector2(2, 2);
            fillAreaRect.offsetMax = new Vector2(-2, -2);
            
            // Fill
            var fill = fillArea.Find("Fill");
            if (fill == null)
            {
                fill = new GameObject("Fill").transform;
                fill.SetParent(fillArea, false);
            }
            
            var fillRect = fill.GetComponent<RectTransform>();
            if (fillRect == null)
                fillRect = fill.gameObject.AddComponent<RectTransform>();
            
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            
            var fillImage = fill.GetComponent<Image>();
            if (fillImage == null)
                fillImage = fill.gameObject.AddComponent<Image>();
            fillImage.color = fillColor;
            
            slider.fillRect = fillRect;
            slider.value = 1f;
            
            // HP Text
            var hpTextObj = hpContainer.transform.Find("HPText");
            if (hpTextObj == null)
            {
                hpTextObj = new GameObject("HPText").transform;
                hpTextObj.SetParent(hpContainer.transform, false);
            }
            
            var hpTextRect = hpTextObj.GetComponent<RectTransform>();
            if (hpTextRect == null)
                hpTextRect = hpTextObj.gameObject.AddComponent<RectTransform>();
            
            hpTextRect.anchorMin = Vector2.zero;
            hpTextRect.anchorMax = Vector2.one;
            hpTextRect.offsetMin = Vector2.zero;
            hpTextRect.offsetMax = Vector2.zero;
            
            var hpText = hpTextObj.GetComponent<Text>();
            if (hpText == null)
                hpText = hpTextObj.gameObject.AddComponent<Text>();
            
            hpText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hpText.text = "30/30";
            hpText.fontSize = 14;
            hpText.alignment = TextAnchor.MiddleCenter;
            hpText.color = Color.white;
        }
        
        static void CreateInfoTexts(Transform parent)
        {
            CreateInfoText(parent, "MonsterName", "몬스터 이름", new Vector2(0.5f, 0.85f), 18, Color.yellow, TextAnchor.MiddleCenter);
            CreateInfoText(parent, "TurnText", "턴 1", new Vector2(0.06f, 0.87f), 14, Color.white, TextAnchor.MiddleLeft);
            CreateInfoText(parent, "PhaseText", "배치 단계", new Vector2(0.94f, 0.87f), 14, Color.cyan, TextAnchor.MiddleRight);
        }
        
        static void CreateInfoText(Transform parent, string name, string text, Vector2 anchor, int fontSize, Color color, TextAnchor alignment)
        {
            var existing = parent.Find(name);
            
            GameObject textObj;
            if (existing != null)
            {
                textObj = existing.gameObject;
            }
            else
            {
                textObj = new GameObject(name);
                textObj.transform.SetParent(parent, false);
            }
            
            var textRect = textObj.GetComponent<RectTransform>();
            if (textRect == null)
                textRect = textObj.AddComponent<RectTransform>();
            
            textRect.anchorMin = anchor - new Vector2(0.15f, 0.02f);
            textRect.anchorMax = anchor + new Vector2(0.15f, 0.02f);
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var textComp = textObj.GetComponent<Text>();
            if (textComp == null)
                textComp = textObj.AddComponent<Text>();
            
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComp.text = text;
            textComp.fontSize = fontSize;
            textComp.color = color;
            textComp.alignment = alignment;
        }
        
        static void CreateCardHandContainer(Transform parent)
        {
            var existing = parent.Find("CardHandContainer");
            
            GameObject handObj;
            if (existing != null)
            {
                handObj = existing.gameObject;
            }
            else
            {
                handObj = new GameObject("CardHandContainer");
                handObj.transform.SetParent(parent, false);
            }
            
            var handRect = handObj.GetComponent<RectTransform>();
            if (handRect == null)
                handRect = handObj.AddComponent<RectTransform>();
            
            handRect.anchorMin = new Vector2(0.15f, 0.14f);
            handRect.anchorMax = new Vector2(0.85f, 0.32f);
            handRect.offsetMin = Vector2.zero;
            handRect.offsetMax = Vector2.zero;
            
            var layout = handObj.GetComponent<HorizontalLayoutGroup>();
            if (layout == null)
                layout = handObj.AddComponent<HorizontalLayoutGroup>();
            
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
        }
        
        static void CreateButtonPanel(Transform parent)
        {
            var existing = parent.Find("ButtonPanel");
            
            GameObject btnPanelObj;
            if (existing != null)
            {
                btnPanelObj = existing.gameObject;
            }
            else
            {
                btnPanelObj = new GameObject("ButtonPanel");
                btnPanelObj.transform.SetParent(parent, false);
            }
            
            var btnPanelRect = btnPanelObj.GetComponent<RectTransform>();
            if (btnPanelRect == null)
                btnPanelRect = btnPanelObj.AddComponent<RectTransform>();
            
            btnPanelRect.anchorMin = new Vector2(0.35f, 0.03f);
            btnPanelRect.anchorMax = new Vector2(0.65f, 0.09f);
            btnPanelRect.offsetMin = Vector2.zero;
            btnPanelRect.offsetMax = Vector2.zero;
            
            CreateButton(btnPanelObj.transform, "ConfirmButton", "턴 종료", new Vector2(0.35f, 0), new Vector2(0.65f, 1), new Color(0.2f, 0.8f, 0.2f, 0.8f));
            CreateButton(btnPanelObj.transform, "ResetButton", "초기화", new Vector2(0, 0), new Vector2(0.3f, 1), new Color(0.8f, 0.8f, 0.2f, 0.8f));
            CreateButton(btnPanelObj.transform, "QuickButton", "빠른진행", new Vector2(0.7f, 0), new Vector2(1f, 1), new Color(0.2f, 0.8f, 0.8f, 0.8f));
        }
        
        static void CreateButton(Transform parent, string name, string text, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var existing = parent.Find(name);
            
            GameObject btnObj;
            if (existing != null)
            {
                btnObj = existing.gameObject;
            }
            else
            {
                btnObj = new GameObject(name);
                btnObj.transform.SetParent(parent, false);
            }
            
            var btnRect = btnObj.GetComponent<RectTransform>();
            if (btnRect == null)
                btnRect = btnObj.AddComponent<RectTransform>();
            
            btnRect.anchorMin = anchorMin;
            btnRect.anchorMax = anchorMax;
            btnRect.offsetMin = Vector2.zero;
            btnRect.offsetMax = Vector2.zero;
            
            var btnImage = btnObj.GetComponent<Image>();
            if (btnImage == null)
                btnImage = btnObj.AddComponent<Image>();
            btnImage.color = color;
            
            var button = btnObj.GetComponent<Button>();
            if (button == null)
                button = btnObj.AddComponent<Button>();
            
            // Button text
            var btnTextObj = btnObj.transform.Find("Text");
            if (btnTextObj == null)
            {
                btnTextObj = new GameObject("Text").transform;
                btnTextObj.SetParent(btnObj.transform, false);
            }
            
            var btnTextRect = btnTextObj.GetComponent<RectTransform>();
            if (btnTextRect == null)
                btnTextRect = btnTextObj.gameObject.AddComponent<RectTransform>();
            
            btnTextRect.anchorMin = Vector2.zero;
            btnTextRect.anchorMax = Vector2.one;
            btnTextRect.offsetMin = Vector2.zero;
            btnTextRect.offsetMax = Vector2.zero;
            
            var btnText = btnTextObj.GetComponent<Text>();
            if (btnText == null)
                btnText = btnTextObj.gameObject.AddComponent<Text>();
            
            btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            btnText.text = text;
            btnText.fontSize = 12;
            btnText.alignment = TextAnchor.MiddleCenter;
            btnText.color = Color.white;
            btnText.fontStyle = FontStyle.Bold;
        }
        
        static void CreateCombatLog(Transform parent)
        {
            var existing = parent.Find("CombatLog");
            
            GameObject logObj;
            if (existing != null)
            {
                logObj = existing.gameObject;
            }
            else
            {
                logObj = new GameObject("CombatLog");
                logObj.transform.SetParent(parent, false);
            }
            
            var logRect = logObj.GetComponent<RectTransform>();
            if (logRect == null)
                logRect = logObj.AddComponent<RectTransform>();
            
            logRect.anchorMin = new Vector2(0.15f, 0.53f);
            logRect.anchorMax = new Vector2(0.85f, 0.65f);
            logRect.offsetMin = Vector2.zero;
            logRect.offsetMax = Vector2.zero;
            
            var logBg = logObj.GetComponent<Image>();
            if (logBg == null)
                logBg = logObj.AddComponent<Image>();
            logBg.color = new Color(0, 0, 0, 0.5f);
        }
    }
}