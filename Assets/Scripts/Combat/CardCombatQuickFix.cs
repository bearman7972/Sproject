// Version: v201 - CardCombat Quick Fix
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Sproject
{
    public class CardCombatQuickFix : MonoBehaviour
    {
        private CardCombatUI combatUI;
        private CardCombatSystem combatSystem;
        
        void Start()
        {
            Debug.Log("[QuickFix] Starting CardCombat fix...");
            StartCoroutine(DelayedFix());
        }
        
        IEnumerator DelayedFix()
        {
            yield return new WaitForSeconds(0.5f);
            
            // Find GameRoot
            var game = GameObject.Find("GameRoot")?.GetComponent<Game>();
            if (game == null)
            {
                Debug.LogError("[QuickFix] Game not found!");
                yield break;
            }
            
            // Get or create CardCombatUI
            combatUI = game.GetComponent<CardCombatUI>();
            if (combatUI == null)
            {
                combatUI = game.gameObject.AddComponent<CardCombatUI>();
                Debug.Log("[QuickFix] CardCombatUI added");
            }
            
            // v165: Get or create system using proper pattern
            if (game.cardCombatSystem == null)
            {
                game.cardCombatSystem = game.GetComponent<CardCombatSystem>();
                if (game.cardCombatSystem == null)
                {
                    game.cardCombatSystem = game.gameObject.AddComponent<CardCombatSystem>();
                    game.cardCombatSystem.Initialize(game.player, game.inventorySystem);
                    Debug.Log("[QuickFix] CardCombatSystem component added and initialized");
                }
            }
            combatSystem = game.cardCombatSystem;
            
            yield return null;
            
            // Create proper UI structure
            CreateProperCombatUI();
            
            Debug.Log("[QuickFix] Fix completed!");
        }
        
        void CreateProperCombatUI()
        {
            var canvas = GameObject.Find("Canvas");
            if (canvas == null) return;
            
            // Create CombatRoot
            var combatRoot = new GameObject("CardCombatRoot");
            combatRoot.transform.SetParent(canvas.transform, false);
            var rootRect = combatRoot.AddComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;
            
            // Background (raycastTarget = false!)
            var bg = combatRoot.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.05f, 0.08f, 1f);
            bg.raycastTarget = false; // Critical!
            
            // VS Area (top 58%)
            var vsArea = CreatePanel("VSArea", combatRoot.transform);
            var vsRect = vsArea.GetComponent<RectTransform>();
            vsRect.anchorMin = new Vector2(0, 0.42f);
            vsRect.anchorMax = Vector2.one;
            vsRect.offsetMin = Vector2.zero;
            vsRect.offsetMax = Vector2.zero;
            
            var vsImg = vsArea.GetComponent<Image>();
            vsImg.color = new Color(0.3f, 0.1f, 0.1f, 0.3f);
            vsImg.raycastTarget = false; // Critical!
            
            // Player Field (bottom 42%)
            var playerField = CreatePanel("PlayerField", combatRoot.transform);
            var pfRect = playerField.GetComponent<RectTransform>();
            pfRect.anchorMin = Vector2.zero;
            pfRect.anchorMax = new Vector2(1, 0.42f);
            pfRect.offsetMin = Vector2.zero;
            pfRect.offsetMax = Vector2.zero;
            
            var pfImg = playerField.GetComponent<Image>();
            pfImg.color = new Color(0.1f, 0.1f, 0.3f, 0.3f);
            pfImg.raycastTarget = false; // Critical!
            
            // Enemy Slots (3)
            var enemySlots = new GameObject("EnemySlots");
            enemySlots.transform.SetParent(vsArea.transform, false);
            var enemyRect = enemySlots.AddComponent<RectTransform>();
            enemyRect.anchorMin = new Vector2(0.5f, 0.1f);
            enemyRect.anchorMax = new Vector2(0.5f, 0.1f);
            enemyRect.anchoredPosition = new Vector2(0, 0);
            enemyRect.sizeDelta = new Vector2(400, 140);
            
            for (int i = 0; i < 3; i++)
            {
                CreateSlot($"EnemySlot_{i}", enemySlots.transform, new Vector2((i - 1) * 120, 0));
            }
            
            // My Slots (3)
            var mySlots = new GameObject("MySlots");
            mySlots.transform.SetParent(playerField.transform, false);
            var myRect = mySlots.AddComponent<RectTransform>();
            myRect.anchorMin = new Vector2(0.5f, 0.7f);
            myRect.anchorMax = new Vector2(0.5f, 0.7f);
            myRect.anchoredPosition = new Vector2(0, 0);
            myRect.sizeDelta = new Vector2(400, 140);
            
            for (int i = 0; i < 3; i++)
            {
                CreateSlot($"MySlot_{i}", mySlots.transform, new Vector2((i - 1) * 120, 0));
            }
            
            // Hand Area
            var handArea = new GameObject("HandArea");
            handArea.transform.SetParent(playerField.transform, false);
            var handRect = handArea.AddComponent<RectTransform>();
            handRect.anchorMin = new Vector2(0.5f, 0);
            handRect.anchorMax = new Vector2(0.5f, 0);
            handRect.anchoredPosition = new Vector2(0, 100);
            handRect.sizeDelta = new Vector2(800, 200);
            
            // Battle Log
            var battleLog = new GameObject("BattleLog");
            battleLog.transform.SetParent(vsArea.transform, false);
            var logRect = battleLog.AddComponent<RectTransform>();
            logRect.anchorMin = new Vector2(0.5f, 0);
            logRect.anchorMax = new Vector2(0.5f, 0);
            logRect.anchoredPosition = new Vector2(0, 70);
            logRect.sizeDelta = new Vector2(680, 120);
            
            var logBg = battleLog.AddComponent<Image>();
            logBg.color = new Color(0, 0, 0, 0.6f);
            logBg.raycastTarget = false; // Critical!
            
            // Buttons
            var buttonContainer = new GameObject("Buttons");
            buttonContainer.transform.SetParent(playerField.transform, false);
            var btnRect = buttonContainer.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.9f, 0.5f);
            btnRect.anchorMax = new Vector2(0.9f, 0.5f);
            btnRect.anchoredPosition = Vector2.zero;
            btnRect.sizeDelta = new Vector2(100, 200);
            
            CreateButton("EndTurn", buttonContainer.transform, new Vector2(0, 50), "END TURN");
            CreateButton("Reset", buttonContainer.transform, new Vector2(0, 0), "RESET");
            CreateButton("Escape", buttonContainer.transform, new Vector2(0, -50), "ESCAPE");
            
            // DragCanvas (critical for drag&drop)
            var dragCanvas = new GameObject("DragCanvas");
            dragCanvas.transform.SetParent(combatRoot.transform, false);
            var dragRect = dragCanvas.AddComponent<RectTransform>();
            dragRect.anchorMin = Vector2.zero;
            dragRect.anchorMax = Vector2.one;
            dragRect.offsetMin = Vector2.zero;
            dragRect.offsetMax = Vector2.zero;
            
            var dragCanvasComp = dragCanvas.AddComponent<Canvas>();
            dragCanvasComp.overrideSorting = true;
            dragCanvasComp.sortingOrder = 1000;
            dragCanvas.AddComponent<GraphicRaycaster>();
            
            // Store references in CardCombatUI
            if (combatUI != null)
            {
                var uiType = combatUI.GetType();
                uiType.GetField("combatRoot").SetValue(combatUI, combatRoot);
                uiType.GetField("vsArea").SetValue(combatUI, vsArea);
                uiType.GetField("playerField").SetValue(combatUI, playerField);
                uiType.GetField("dragCanvas").SetValue(combatUI, dragCanvas);
                uiType.GetField("enemySlots").SetValue(combatUI, enemySlots.transform);
                uiType.GetField("mySlots").SetValue(combatUI, mySlots.transform);
                uiType.GetField("handArea").SetValue(combatUI, handArea.transform);
                uiType.GetField("battleLog").SetValue(combatUI, battleLog.GetComponentInChildren<Text>());
                
                Debug.Log("[QuickFix] UI references stored in CardCombatUI");
            }
            
            combatRoot.SetActive(false); // Hide until F3
            Debug.Log("[QuickFix] Combat UI structure created!");
        }
        
        GameObject CreatePanel(string name, Transform parent)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            
            var rect = panel.AddComponent<RectTransform>();
            var image = panel.AddComponent<Image>();
            image.color = Color.clear;
            image.raycastTarget = false; // Default to false
            
            return panel;
        }
        
        void CreateSlot(string name, Transform parent, Vector2 position)
        {
            var slot = new GameObject(name);
            slot.transform.SetParent(parent, false);
            
            var rect = slot.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(100, 140);
            
            var image = slot.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            image.raycastTarget = true; // Slots should receive raycasts!
            
            // Add CardSlot component
            var cardSlot = slot.AddComponent<CardSlot>();
            
            // Add visual indicator
            var label = new GameObject("Label");
            label.transform.SetParent(slot.transform, false);
            var labelRect = label.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            
            var text = label.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = name.Contains("Enemy") ? "E" : "P";
            text.fontSize = 20;
            text.color = new Color(1, 1, 1, 0.3f);
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false; // Text should NOT block!
        }
        
        void CreateButton(string name, Transform parent, Vector2 position, string label)
        {
            var button = new GameObject(name);
            button.transform.SetParent(parent, false);
            
            var rect = button.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(80, 30);
            
            var image = button.AddComponent<Image>();
            image.color = new Color(0.3f, 0.3f, 0.3f, 0.9f);
            
            var btn = button.AddComponent<Button>();
            
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(button.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = label;
            text.fontSize = 12;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
        }
        
        void Update()
        {
            // Test F3
            if (Input.GetKeyDown(KeyCode.F3))
            {
                Debug.Log("[QuickFix] F3 pressed - Activating combat UI");
                var combatRoot = GameObject.Find("CardCombatRoot");
                if (combatRoot != null)
                {
                    combatRoot.SetActive(true);
                    
                    // Also trigger the actual combat
                    var game = GameObject.Find("GameRoot")?.GetComponent<Game>();
                    if (game != null)
                    {
                        // Use reflection to call the method
                        var method = game.GetType().GetMethod("StartCardTestCombatWithIntro", 
                            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (method != null)
                        {
                            method.Invoke(game, null);
                        }
                    }
                }
            }
            
            // Test F1 - Check raycasts
            if (Input.GetKeyDown(KeyCode.F1))
            {
                TestRaycast();
            }
        }
        
        void TestRaycast()
        {
            Debug.Log("[QuickFix] Testing raycasts...");
            
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };
            
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);
            
            Debug.Log($"[QuickFix] Found {results.Count} objects under mouse:");
            foreach (var result in results)
            {
                var graphic = result.gameObject.GetComponent<Graphic>();
                Debug.Log($"  - {result.gameObject.name} (raycastTarget={graphic?.raycastTarget})");
            }
        }
    }
}
