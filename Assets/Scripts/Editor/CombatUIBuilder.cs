// Version: v93 - Combat UI Prefab Builder
using UnityEngine;
using UnityEngine.UI;

namespace Sproject
{
    [ExecuteInEditMode]
    public class CombatUIBuilder : MonoBehaviour
    {
        void Awake()
        {
            // Only run in editor
            if (Application.isPlaying) return;
            
            BuildCombatUI();
        }
        
        void BuildCombatUI()
        {
            var panel = gameObject;
            
            // Ensure RectTransform
            var rect = panel.GetComponent<RectTransform>();
            if (rect == null)
            {
                rect = panel.AddComponent<RectTransform>();
            }
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // Add Image component for background
            var img = panel.GetComponent<Image>();
            if (img == null)
            {
                img = panel.AddComponent<Image>();
            }
            img.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            
            // Add CanvasGroup for fade effects
            var canvasGroup = panel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = panel.AddComponent<CanvasGroup>();
            }
            
            // Create player slots
            CreateSlots("PlayerSlot", 3, 0.34f, 0.51f, new Color(0.2f, 0.4f, 0.2f, 0.3f));
            
            // Create monster slots  
            CreateSlots("MonsterSlot", 3, 0.67f, 0.84f, new Color(0.4f, 0.2f, 0.2f, 0.3f));
            
            // Create HP bars
            CreateHPBar("PlayerHPBar", new Vector2(0.05f, 0.91f), new Vector2(0.35f, 0.96f), Color.green);
            CreateHPBar("MonsterHPBar", new Vector2(0.65f, 0.91f), new Vector2(0.95f, 0.96f), Color.red);
            
            // Create info texts
            CreateInfoText("MonsterName", "몬스터 이름", new Vector2(0.5f, 0.85f), 18, Color.yellow, TextAnchor.MiddleCenter);
            CreateInfoText("TurnText", "턴 1", new Vector2(0.06f, 0.87f), 14, Color.white, TextAnchor.MiddleLeft);
            CreateInfoText("PhaseText", "배치 단계", new Vector2(0.94f, 0.87f), 14, Color.cyan, TextAnchor.MiddleRight);
            CreateInfoText("PlacementTimer", "시간: 30초", new Vector2(0.5f, 0.87f), 14, Color.yellow, TextAnchor.MiddleCenter);
            
            // Create card hand container
            CreateCardHandContainer();
            
            // Create button panel
            CreateButtonPanel();
            
            // Create combat log
            CreateCombatLog();
            
            // Create critical zone indicator
            CreateCriticalZone();
        }
        
        void CreateSlots(string prefix, int count, float yMin, float yMax, Color color)
        {
            for (int i = 0; i < count; i++)
            {
                var existing = transform.Find($"{prefix}{i}");
                if (existing != null) continue;
                
                var slotObj = new GameObject($"{prefix}{i}", typeof(RectTransform));
                slotObj.transform.SetParent(transform, false);
                
                var slotRect = slotObj.GetComponent<RectTransform>();
                float xPos = 0.25f + (i * 0.25f);
                slotRect.anchorMin = new Vector2(xPos - 0.06f, yMin);
                slotRect.anchorMax = new Vector2(xPos + 0.06f, yMax);
                slotRect.offsetMin = Vector2.zero;
                slotRect.offsetMax = Vector2.zero;
                
                var slotImage = slotObj.AddComponent<Image>();
                slotImage.color = color;
                
                // Add outline for visibility
                var outline = slotObj.AddComponent<Outline>();
                outline.effectColor = Color.black;
                outline.effectDistance = new Vector2(2, 2);
                
                // Add slot label
                var labelObj = new GameObject("Label", typeof(RectTransform));
                labelObj.transform.SetParent(slotObj.transform, false);
                
                var labelRect = labelObj.GetComponent<RectTransform>();
                labelRect.anchorMin = new Vector2(0, 0.9f);
                labelRect.anchorMax = new Vector2(1, 1);
                labelRect.offsetMin = Vector2.zero;
                labelRect.offsetMax = Vector2.zero;
                
                var labelText = labelObj.AddComponent<Text>();
                labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                labelText.text = $"{prefix[0]}{i + 1}";
                labelText.fontSize = 12;
                labelText.color = new Color(1, 1, 1, 0.8f);
                labelText.alignment = TextAnchor.MiddleCenter;
            }
        }
        
        void CreateHPBar(string name, Vector2 anchorMin, Vector2 anchorMax, Color fillColor)
        {
            var existing = transform.Find(name);
            if (existing != null) return;
            
            var hpContainer = new GameObject(name, typeof(RectTransform));
            hpContainer.transform.SetParent(transform, false);
            
            var hpRect = hpContainer.GetComponent<RectTransform>();
            hpRect.anchorMin = anchorMin;
            hpRect.anchorMax = anchorMax;
            hpRect.offsetMin = Vector2.zero;
            hpRect.offsetMax = Vector2.zero;
            
            // Background
            var bgImage = hpContainer.AddComponent<Image>();
            bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            // Slider component
            var slider = hpContainer.AddComponent<Slider>();
            slider.interactable = false;
            
            // Fill area
            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(hpContainer.transform, false);
            var fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = new Vector2(5, 5);
            fillAreaRect.offsetMax = new Vector2(-5, -5);
            
            // Fill
            var fill = new GameObject("Fill", typeof(RectTransform));
            fill.transform.SetParent(fillArea.transform, false);
            var fillImage = fill.AddComponent<Image>();
            fillImage.color = fillColor;
            var fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            
            slider.fillRect = fillRect;
            slider.value = 1f;
            
            // HP Text
            var hpTextObj = new GameObject("HPText", typeof(RectTransform));
            hpTextObj.transform.SetParent(hpContainer.transform, false);
            var hpTextRect = hpTextObj.GetComponent<RectTransform>();
            hpTextRect.anchorMin = Vector2.zero;
            hpTextRect.anchorMax = Vector2.one;
            
            var hpText = hpTextObj.AddComponent<Text>();
            hpText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hpText.text = "30/30";
            hpText.fontSize = 14;
            hpText.alignment = TextAnchor.MiddleCenter;
            hpText.color = Color.white;
            
            var outline = hpTextObj.AddComponent<Outline>();
            outline.effectColor = Color.black;
        }
        
        void CreateInfoText(string name, string text, Vector2 anchor, int fontSize, Color color, TextAnchor alignment)
        {
            var existing = transform.Find(name);
            if (existing != null) return;
            
            var textObj = new GameObject(name, typeof(RectTransform));
            textObj.transform.SetParent(transform, false);
            
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = anchor - new Vector2(0.1f, 0.02f);
            textRect.anchorMax = anchor + new Vector2(0.1f, 0.02f);
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var textComp = textObj.AddComponent<Text>();
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComp.text = text;
            textComp.fontSize = fontSize;
            textComp.color = color;
            textComp.alignment = alignment;
            
            var outline = textObj.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.8f);
        }
        
        void CreateCardHandContainer()
        {
            var existing = transform.Find("CardHandContainer");
            if (existing != null) return;
            
            var handObj = new GameObject("CardHandContainer", typeof(RectTransform));
            handObj.transform.SetParent(transform, false);
            
            var handRect = handObj.GetComponent<RectTransform>();
            handRect.anchorMin = new Vector2(0.15f, 0.14f);
            handRect.anchorMax = new Vector2(0.85f, 0.32f);
            handRect.offsetMin = Vector2.zero;
            handRect.offsetMax = Vector2.zero;
            
            var layout = handObj.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            
            // Sample card for preview
            CreateSampleCard(handObj.transform);
        }
        
        void CreateSampleCard(Transform parent)
        {
            var cardObj = new GameObject("SampleCard", typeof(RectTransform));
            cardObj.transform.SetParent(parent, false);
            
            var cardRect = cardObj.GetComponent<RectTransform>();
            cardRect.sizeDelta = new Vector2(100, 140);
            
            var cardImage = cardObj.AddComponent<Image>();
            cardImage.color = new Color(0.2f, 0.2f, 0.3f, 1f);
            
            var layoutElement = cardObj.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 100;
            layoutElement.preferredHeight = 140;
            
            // Card icon
            var iconObj = new GameObject("Icon", typeof(RectTransform));
            iconObj.transform.SetParent(cardObj.transform, false);
            var iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.1f, 0.55f);
            iconRect.anchorMax = new Vector2(0.9f, 0.9f);
            
            var iconText = iconObj.AddComponent<Text>();
            iconText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            iconText.text = "⚔️";
            iconText.fontSize = 32;
            iconText.alignment = TextAnchor.MiddleCenter;
            iconText.color = Color.white;
            
            // Card text
            var textObj = new GameObject("CardText", typeof(RectTransform));
            textObj.transform.SetParent(cardObj.transform, false);
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.05f, 0.02f);
            textRect.anchorMax = new Vector2(0.95f, 0.52f);
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = "<b>공격</b>\n데미지: 5\n성공률: 80%";
            text.fontSize = 11;
            text.alignment = TextAnchor.UpperCenter;
            text.color = Color.white;
            text.supportRichText = true;
        }
        
        void CreateButtonPanel()
        {
            var existing = transform.Find("ButtonPanel");
            if (existing != null) return;
            
            var btnPanelObj = new GameObject("ButtonPanel", typeof(RectTransform));
            btnPanelObj.transform.SetParent(transform, false);
            var btnPanelRect = btnPanelObj.GetComponent<RectTransform>();
            btnPanelRect.anchorMin = new Vector2(0.35f, 0.03f);
            btnPanelRect.anchorMax = new Vector2(0.65f, 0.09f);
            
            // Create buttons
            CreateButton(btnPanelObj.transform, "ConfirmButton", "턴 종료", new Vector2(0.35f, 0), new Vector2(0.65f, 1), Color.green);
            CreateButton(btnPanelObj.transform, "ResetButton", "초기화", new Vector2(0, 0), new Vector2(0.3f, 1), Color.yellow);
            CreateButton(btnPanelObj.transform, "QuickButton", "빠른진행", new Vector2(0.7f, 0), new Vector2(1f, 1), Color.cyan);
        }
        
        void CreateButton(Transform parent, string name, string text, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var btnObj = new GameObject(name, typeof(RectTransform));
            btnObj.transform.SetParent(parent, false);
            
            var btnRect = btnObj.GetComponent<RectTransform>();
            btnRect.anchorMin = anchorMin;
            btnRect.anchorMax = anchorMax;
            btnRect.offsetMin = Vector2.zero;
            btnRect.offsetMax = Vector2.zero;
            
            var btnImage = btnObj.AddComponent<Image>();
            btnImage.color = color * 0.8f;
            
            var button = btnObj.AddComponent<Button>();
            
            var btnTextObj = new GameObject("Text", typeof(RectTransform));
            btnTextObj.transform.SetParent(btnObj.transform, false);
            var btnTextRect = btnTextObj.GetComponent<RectTransform>();
            btnTextRect.anchorMin = Vector2.zero;
            btnTextRect.anchorMax = Vector2.one;
            
            var btnText = btnTextObj.AddComponent<Text>();
            btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            btnText.text = text;
            btnText.fontSize = 12;
            btnText.alignment = TextAnchor.MiddleCenter;
            btnText.color = Color.white;
            btnText.fontStyle = FontStyle.Bold;
        }
        
        void CreateCombatLog()
        {
            var existing = transform.Find("CombatLog");
            if (existing != null) return;
            
            var logObj = new GameObject("CombatLog", typeof(RectTransform));
            logObj.transform.SetParent(transform, false);
            
            var logRect = logObj.GetComponent<RectTransform>();
            logRect.anchorMin = new Vector2(0.15f, 0.53f);
            logRect.anchorMax = new Vector2(0.85f, 0.65f);
            
            var logBg = logObj.AddComponent<Image>();
            logBg.color = new Color(0, 0, 0, 0.5f);
            
            // Sample log text
            var logTextObj = new GameObject("LogText", typeof(RectTransform));
            logTextObj.transform.SetParent(logObj.transform, false);
            var logTextRect = logTextObj.GetComponent<RectTransform>();
            logTextRect.anchorMin = Vector2.zero;
            logTextRect.anchorMax = Vector2.one;
            logTextRect.offsetMin = new Vector2(10, 10);
            logTextRect.offsetMax = new Vector2(-10, -10);
            
            var logText = logTextObj.AddComponent<Text>();
            logText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            logText.text = "전투 로그가 여기에 표시됩니다...";
            logText.fontSize = 12;
            logText.color = Color.white;
            logText.alignment = TextAnchor.UpperLeft;
        }
        
        void CreateCriticalZone()
        {
            // Create critical zone indicator on slot 1 (middle slot)
            var slot = transform.Find("PlayerSlot1");
            if (slot == null) return;
            
            var existing = slot.Find("CriticalZone");
            if (existing != null) return;
            
            var critObj = new GameObject("CriticalZone", typeof(RectTransform));
            critObj.transform.SetParent(slot, false);
            
            var critRect = critObj.GetComponent<RectTransform>();
            critRect.anchorMin = Vector2.zero;
            critRect.anchorMax = Vector2.one;
            critRect.offsetMin = new Vector2(-10, -10);
            critRect.offsetMax = new Vector2(10, 10);
            critObj.transform.SetAsFirstSibling();
            
            var critImage = critObj.AddComponent<Image>();
            critImage.color = new Color(1, 0.9f, 0, 0.3f);  // Yellow glow
            critImage.raycastTarget = false;
            
            // Lightning icon
            var iconObj = new GameObject("Icon", typeof(RectTransform));
            iconObj.transform.SetParent(critObj.transform, false);
            var iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.4f, 0.4f);
            iconRect.anchorMax = new Vector2(0.6f, 0.6f);
            
            var iconText = iconObj.AddComponent<Text>();
            iconText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            iconText.text = "⚡";
            iconText.fontSize = 24;
            iconText.color = Color.yellow;
            iconText.alignment = TextAnchor.MiddleCenter;
            
            // Critical text
            var critTextObj = new GameObject("CriticalText", typeof(RectTransform));
            critTextObj.transform.SetParent(critObj.transform, false);
            var critTextRect = critTextObj.GetComponent<RectTransform>();
            critTextRect.anchorMin = new Vector2(0, -0.3f);
            critTextRect.anchorMax = new Vector2(1, 0);
            
            var critText = critTextObj.AddComponent<Text>();
            critText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            critText.text = "CRITICAL!";
            critText.fontSize = 10;
            critText.color = Color.yellow;
            critText.alignment = TextAnchor.MiddleCenter;
            critText.fontStyle = FontStyle.Bold;
        }
    }
}