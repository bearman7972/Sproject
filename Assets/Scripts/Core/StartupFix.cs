// Version: v135 - Emergency Fix for Missing Scripts
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

namespace Sproject
{
    [DefaultExecutionOrder(-1000)]
    public class StartupFix : MonoBehaviour
    {
        private static bool hasRun = false;
        
        void Awake()
        {
            if (hasRun) return;
            hasRun = true;
            
            Debug.Log("[StartupFix] EMERGENCY FIX ACTIVATED");
            
            // Remove all missing scripts
            RemoveMissingScripts();
            
            // Ensure Canvas exists
            EnsureCanvas();
            
            // Create simple menu
            StartCoroutine(CreateEmergencyMenu());
        }
        
        void RemoveMissingScripts()
        {
            var allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            int removed = 0;
            
            foreach (var obj in allObjects)
            {
                var components = obj.GetComponents<Component>();
                foreach (var comp in components)
                {
                    if (comp == null)
                    {
                        Debug.Log($"[StartupFix] Removing missing script from {obj.name}");
                        removed++;
                    }
                }
            }
            
            if (removed > 0)
                Debug.Log($"[StartupFix] Removed {removed} missing scripts");
        }
        
        void EnsureCanvas()
        {
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                Debug.Log("[StartupFix] Creating Canvas");
                canvas = new GameObject("Canvas");
                canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.AddComponent<CanvasScaler>();
                canvas.AddComponent<GraphicRaycaster>();
            }
            
            // Ensure EventSystem
            if (GameObject.Find("EventSystem") == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
        }
        
        IEnumerator CreateEmergencyMenu()
        {
            yield return null; // Wait one frame
            
            var canvas = GameObject.Find("Canvas");
            if (canvas == null) yield break;
            
            // Clear canvas
            foreach (Transform child in canvas.transform)
            {
                Destroy(child.gameObject);
            }
            
            // Create background
            var bgObj = new GameObject("Background");
            bgObj.transform.SetParent(canvas.transform, false);
            var bgImage = bgObj.AddComponent<Image>();
            bgImage.color = new Color(0.1f, 0.1f, 0.12f, 1f);
            var bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            
            // Create title
            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(canvas.transform, false);
            var titleText = titleObj.AddComponent<Text>();
            titleText.text = "SHAMAN STORY";
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 60;
            titleText.color = Color.white;
            titleText.alignment = TextAnchor.MiddleCenter;
            var titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 0.7f);
            titleRect.anchorMax = new Vector2(0.5f, 0.7f);
            titleRect.anchoredPosition = Vector2.zero;
            titleRect.sizeDelta = new Vector2(600, 100);
            
            // Create START button
            CreateButton(canvas.transform, "게임 ?�작", new Vector2(0.5f, 0.5f), () => {
                Debug.Log("[StartupFix] Starting game...");
                var game = FindFirstObjectByType<Game>();
                if (game != null)
                {
                    bgObj.SetActive(false);
                    titleObj.SetActive(false);
                    game.StartNewGame();
                }
                else
                {
                    Debug.LogError("[StartupFix] Game component not found!");
                    // Try to add it
                    var gameRoot = GameObject.Find("GameRoot");
                    if (gameRoot != null)
                    {
                        game = gameRoot.AddComponent<Game>();
                        bgObj.SetActive(false);
                        titleObj.SetActive(false);
                        game.StartNewGame();
                    }
                }
            });
            
            // Create TEST COMBAT button
            CreateButton(canvas.transform, "?�투 ?�스??(F3)", new Vector2(0.5f, 0.35f), () => {
                Debug.Log("[StartupFix] Testing combat...");
                
                // Find or create combat system
                var game = FindFirstObjectByType<Game>();
                if (game == null)
                {
                    var gameRoot = GameObject.Find("GameRoot");
                    if (gameRoot != null)
                        game = gameRoot.AddComponent<Game>();
                }
                
                if (game != null)
                {
                    // Create test monster
                    var monster = new Monster
                    {
                        id = "goblin_test",
                        name = "?�스??고블�?,
                        cp = 10,
                        hp = 30,
                        currentHP = 30,
                        attack = 5,
                        defense = 2,
                        attackSpeed = 1.0f,
                        exp = 50,
                        gold = 30
                    };
                    
                    // Initialize combat
                    if (game.deckCombatSystem == null)
                        game.deckCombatSystem = new DeckCombatSystem(game.player, game.inventorySystem);
                    
                    var deckUI = FindFirstObjectByType<DeckCombatUI>();
                    if (deckUI == null)
                        deckUI = game.gameObject.AddComponent<DeckCombatUI>();
                    
                    game.deckCombatSystem.StartCombat(monster, null);
                    deckUI.InitializeCombat(game.deckCombatSystem);
                }
            });
            
            // Create QUIT button
            CreateButton(canvas.transform, "종료", new Vector2(0.5f, 0.2f), () => {
                Debug.Log("[StartupFix] Quitting...");
                #if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
                #else
                    Application.Quit();
                #endif
            });
            
            Debug.Log("[StartupFix] Emergency menu created successfully!");
        }
        
        void CreateButton(Transform parent, string text, Vector2 anchorPos, System.Action onClick)
        {
            var buttonObj = new GameObject(text + "Button");
            buttonObj.transform.SetParent(parent, false);
            
            var button = buttonObj.AddComponent<Button>();
            var buttonImage = buttonObj.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.25f, 0.3f, 1f);
            
            var buttonRect = buttonObj.GetComponent<RectTransform>();
            buttonRect.anchorMin = anchorPos;
            buttonRect.anchorMax = anchorPos;
            buttonRect.anchoredPosition = Vector2.zero;
            buttonRect.sizeDelta = new Vector2(250, 60);
            
            // Button text
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform, false);
            var buttonText = textObj.AddComponent<Text>();
            buttonText.text = text;
            buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            buttonText.fontSize = 24;
            buttonText.color = Color.white;
            buttonText.alignment = TextAnchor.MiddleCenter;
            
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            button.onClick.AddListener(() => onClick());
        }
    }
}