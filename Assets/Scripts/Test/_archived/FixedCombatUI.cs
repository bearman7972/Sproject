// Version: v199 - Fixed Combat UI Layout
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Sproject
{
    public class FixedCombatUI : MonoBehaviour
    {
        [Header("Layout References")]
        public GameObject vsArea;
        public GameObject playerField;
        public GameObject battleLog;
        public GameObject dragCanvas;
        
        [Header("Slot References")]
        public Transform[] enemySlots = new Transform[3];
        public Transform[] mySlots = new Transform[3];
        
        [Header("UI Elements")]
        public Button endTurnButton;
        public Button resetButton;
        public Button escapeButton;
        
        void Start()
        {
            Debug.Log("[FixedCombatUI] Starting UI setup...");
            SetupCombatUI();
        }
        
        void SetupCombatUI()
        {
            // Find or create main canvas
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                Debug.LogError("[FixedCombatUI] Canvas not found!");
                return;
            }
            
            // Clear existing UI
            ClearExistingUI(canvas);
            
            // Create VS Area (top 58%)
            vsArea = CreatePanel("VSArea", canvas.transform);
            var vsRect = vsArea.GetComponent<RectTransform>();
            vsRect.anchorMin = new Vector2(0, 0.42f);
            vsRect.anchorMax = Vector2.one;
            vsRect.offsetMin = Vector2.zero;
            vsRect.offsetMax = Vector2.zero;
            
            // VS Area background (dark red)
            var vsBg = vsArea.GetComponent<Image>();
            vsBg.color = new Color(0.3f, 0.1f, 0.1f, 0.8f);
            vsBg.raycastTarget = false; // Important: Don't block raycasts
            
            // Create Player Field (bottom 42%)
            playerField = CreatePanel("PlayerField", canvas.transform);
            var pfRect = playerField.GetComponent<RectTransform>();
            pfRect.anchorMin = Vector2.zero;
            pfRect.anchorMax = new Vector2(1, 0.42f);
            pfRect.offsetMin = Vector2.zero;
            pfRect.offsetMax = Vector2.zero;
            
            // Player Field background (dark blue)
            var pfBg = playerField.GetComponent<Image>();
            pfBg.color = new Color(0.1f, 0.1f, 0.3f, 0.8f);
            pfBg.raycastTarget = false; // Important: Don't block raycasts
            
            // Create Enemy Slots (in VS Area)
            CreateSlots(enemySlots, vsArea.transform, new Vector2(0, -80), "Enemy");
            
            // Create My Slots (in Player Field)
            CreateSlots(mySlots, playerField.transform, new Vector2(0, 80), "My");
            
            // Create Battle Log (center bottom of VS Area)
            CreateBattleLog();
            
            // Create Buttons (right side of Player Field)
            CreateButtons();
            
            // Create DragCanvas (for dragging cards)
            CreateDragCanvas(canvas.transform);
            
            Debug.Log("[FixedCombatUI] UI setup complete!");
        }
        
        void ClearExistingUI(GameObject canvas)
        {
            // Remove GameViewP1 if it exists
            var gameView = canvas.transform.Find("GameViewP1");
            if (gameView != null)
            {
                Debug.Log("[FixedCombatUI] Removing existing GameViewP1");
                DestroyImmediate(gameView.gameObject);
            }
        }
        
        GameObject CreatePanel(string name, Transform parent)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            
            var rect = panel.AddComponent<RectTransform>();
            var image = panel.AddComponent<Image>();
            image.color = Color.clear;
            
            return panel;
        }
        
        void CreateSlots(Transform[] slots, Transform parent, Vector2 basePos, string prefix)
        {
            for (int i = 0; i < 3; i++)
            {
                var slotObj = new GameObject($"{prefix}Slot_{i}");
                slotObj.transform.SetParent(parent, false);
                
                var rect = slotObj.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(100, 140);
                rect.anchoredPosition = new Vector2((i - 1) * 120 + basePos.x, basePos.y);
                
                var image = slotObj.AddComponent<Image>();
                image.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
                image.raycastTarget = true; // Slots should receive raycasts
                
                // Add outline
                var outline = slotObj.AddComponent<Outline>();
                outline.effectColor = Color.white;
                outline.effectDistance = new Vector2(2, 2);
                
                slots[i] = slotObj.transform;
                
                // Add slot label
                var labelObj = new GameObject("Label");
                labelObj.transform.SetParent(slotObj.transform, false);
                var labelRect = labelObj.AddComponent<RectTransform>();
                labelRect.anchorMin = Vector2.zero;
                labelRect.anchorMax = Vector2.one;
                labelRect.offsetMin = Vector2.zero;
                labelRect.offsetMax = Vector2.zero;
                
                var text = labelObj.AddComponent<Text>();
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                text.text = $"{prefix} {i+1}";
                text.fontSize = 14;
                text.color = new Color(1, 1, 1, 0.3f);
                text.alignment = TextAnchor.MiddleCenter;
                text.raycastTarget = false; // Text should NOT block raycasts
            }
        }
        
        void CreateBattleLog()
        {
            battleLog = new GameObject("BattleLog");
            battleLog.transform.SetParent(vsArea.transform, false);
            
            var rect = battleLog.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0);
            rect.anchorMax = new Vector2(0.5f, 0);
            rect.sizeDelta = new Vector2(680, 120);
            rect.anchoredPosition = new Vector2(0, 70);
            
            var image = battleLog.AddComponent<Image>();
            image.color = new Color(0, 0, 0, 0.6f);
            image.raycastTarget = false; // Important: Don't block raycasts
            
            // Add text
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(battleLog.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(10, 10);
            textRect.offsetMax = new Vector2(-10, -10);
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = "=== Battle Log ===\n[Ready for combat]";
            text.fontSize = 12;
            text.color = Color.white;
            text.alignment = TextAnchor.UpperLeft;
            text.raycastTarget = false; // Text should NOT block raycasts
        }
        
        void CreateButtons()
        {
            // Button container
            var buttonContainer = new GameObject("Buttons");
            buttonContainer.transform.SetParent(playerField.transform, false);
            
            var containerRect = buttonContainer.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(1, 0.5f);
            containerRect.anchorMax = new Vector2(1, 0.5f);
            containerRect.sizeDelta = new Vector2(200, 150);
            containerRect.anchoredPosition = new Vector2(-110, 0);
            
            // End Turn Button
            endTurnButton = CreateButton("EndTurn", buttonContainer.transform, 
                new Vector2(0, 50), "END TURN", new Color(0.8f, 0.2f, 0.2f));
            
            // Reset Button
            resetButton = CreateButton("Reset", buttonContainer.transform,
                new Vector2(0, 0), "RESET", new Color(0.2f, 0.6f, 0.2f));
            
            // Escape Button
            escapeButton = CreateButton("Escape", buttonContainer.transform,
                new Vector2(0, -50), "ESCAPE", new Color(0.5f, 0.5f, 0.5f));
        }
        
        Button CreateButton(string name, Transform parent, Vector2 pos, string label, Color color)
        {
            var buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(parent, false);
            
            var rect = buttonObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(80, 30);
            rect.anchoredPosition = pos;
            
            var image = buttonObj.AddComponent<Image>();
            image.color = color;
            
            var button = buttonObj.AddComponent<Button>();
            button.onClick.AddListener(() => Debug.Log($"[FixedCombatUI] {name} clicked"));
            
            // Button text
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = label;
            text.fontSize = 14;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false; // Text should NOT block raycasts
            
            return button;
        }
        
        void CreateDragCanvas(Transform parent)
        {
            dragCanvas = new GameObject("DragCanvas");
            dragCanvas.transform.SetParent(parent, false);
            
            var rect = dragCanvas.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // This canvas is for dragging only, no background
            var canvasComp = dragCanvas.AddComponent<Canvas>();
            canvasComp.overrideSorting = true;
            canvasComp.sortingOrder = 1000;
            
            dragCanvas.AddComponent<GraphicRaycaster>();
            
            Debug.Log("[FixedCombatUI] DragCanvas created with sortingOrder=1000");
        }
        
        void Update()
        {
            // Test input
            if (Input.GetKeyDown(KeyCode.F1))
            {
                TestRaycast();
            }
        }
        
        void TestRaycast()
        {
            Debug.Log("[FixedCombatUI] Testing raycasts...");
            
            // Check what's under mouse
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };
            
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);
            
            Debug.Log($"[FixedCombatUI] Found {results.Count} objects under mouse:");
            foreach (var result in results)
            {
                Debug.Log($"  - {result.gameObject.name} (raycastTarget={result.gameObject.GetComponent<Graphic>()?.raycastTarget})");
            }
        }
    }
}
