// Version: v246 - Use GDD-based Combat System
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    /// <summary>
    /// CombatScene Í∞ïÏ†ú UI ?ùÏÑ±Í∏?    /// ??Î°úÎìú ??Î¨¥Ï°∞Í±?UI ?ùÏÑ±
    /// </summary>
    public class CombatUIForcer : MonoBehaviour
    {
        private static CombatUIForcer instance;
        private static bool isInitialized = false;
        
        // ?¨Î°ØÍ≥?Ïπ¥Îìú Ï∂îÏ†Å
        private GameObject[] playerSlots = new GameObject[3];
        private GameObject[] placedCards = new GameObject[3];
        private List<GameObject> handCards = new List<GameObject>();
        private Button battleButton;
        
        // ??Î°úÎìú ???êÎèô ?§Ìñâ
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OnSceneLoaded()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
            
            // ?ÑÏû¨ ?¨Ïù¥ ?¥Î? CombatScene?¥Î©¥ Î∞îÎ°ú ?§Ìñâ
            if (SceneManager.GetActiveScene().name == "CombatScene")
            {
                Debug.Log("[CombatUIV246] Using new GDD-based combat system");
                InitializeGDDCombatSystem();
            }
        }
        
        static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "CombatScene")
            {
                Debug.Log("[CombatUIV246] CombatScene loaded - initializing GDD combat");
                InitializeGDDCombatSystem();
            }
        }
        
        static void InitializeGDDCombatSystem()
        {
            Debug.Log("[CombatUIV246] === INITIALIZING GDD COMBAT SYSTEM ===");
            
            // CombatSceneManager Ï∞æÍ∏∞ ?êÎäî ?ùÏÑ±
            var combatManager = FindFirstObjectByType<CombatSceneManager>();
            
            if (combatManager == null)
            {
                Debug.Log("[CombatUIV246] Creating CombatSceneManager");
                var go = GameObject.Find("CombatSceneManager");
                if (go == null)
                {
                    go = new GameObject("CombatSceneManager");
                }
                
                // Í∏∞Ï°¥ Îß§Îãà?Ä ?úÍ±∞
                var oldManager = go.GetComponent<CombatSceneManager>();
                if (oldManager != null)
                {
                    Debug.Log("[CombatUIV246] Removing old CombatSceneManager");
                    Destroy(oldManager);
                }
                
                // ??Îß§Îãà?Ä Ï∂îÍ?
                combatManager = go.AddComponent<CombatSceneManager>();
            }
            else
            {
                Debug.Log("[CombatUIV246] CombatSceneManager already exists");
            }
        }
        
        static void ForceCreateCombatUI()
        {
            Debug.Log("[CombatUI] === FORCE CREATING COMBAT UI ===");
            
            // Í∏∞Ï°¥ ?∏Ïä§?¥Ïä§ Ï∞æÍ∏∞
            instance = FindFirstObjectByType<CombatUIForcer>();
            
            if (instance == null)
            {
                Debug.Log("[CombatUI] No instance found, creating new");
                var go = new GameObject("CombatUIForcer");
                instance = go.AddComponent<CombatUIForcer>();
            }
            
            // Ï°∞Í∏à Í∏∞Îã§?∏Îã§Í∞Ä UI ?ùÏÑ± (??Î°úÎìú ?ÑÎ£å ?ÄÍ∏?
            instance.StartCoroutine(instance.DelayedUICreation());
        }
        
        IEnumerator DelayedUICreation()
        {
            Debug.Log("[CombatUI] Creating UI immediately...");
            yield return new WaitForEndOfFrame();
            
            // EventSystem ?ïÏù∏/?ùÏÑ± (Ï§ëÏöî!)
            if (UnityEngine.EventSystems.EventSystem.current == null)
            {
                Debug.Log("[CombatUI] Creating EventSystem");
                var eventSystemObj = new GameObject("EventSystem");
                eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
            
            // Í∏∞Ï°¥ UI Ï≤¥ÌÅ¨
            var existingCanvas = GameObject.Find("CombatUICanvas");
            if (existingCanvas != null)
            {
                Debug.Log("[CombatUI] UI already exists, skipping");
                yield break;
            }
            
            Debug.Log("[CombatUI] Creating UI now!");
            CreateCombatUI();
        }
        
        void CreateCombatUI()
        {
            // 1. Canvas
            var canvasObj = new GameObject("CombatUICanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;
            
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // 2. ?ÑÏ≤¥ Î∞∞Í≤Ω
            var bgObj = CreateUIElement("Background", canvasObj.transform);
            var bgImage = bgObj.AddComponent<Image>();
            bgImage.color = new Color(0.15f, 0.1f, 0.25f, 1f);
            SetFullScreen(bgObj);
            
            // 3. ?ÅÎã® ?ïÎ≥¥ Î∞?            var topBar = CreateUIElement("TopBar", canvasObj.transform);
            SetRectTransform(topBar, new Vector2(0, 0.85f), new Vector2(1, 1));
            var topBg = topBar.AddComponent<Image>();
            topBg.color = new Color(0.05f, 0.05f, 0.1f, 0.9f);
            
            // Î™¨Ïä§???ïÎ≥¥
            string monsterName = PlayerPrefs.GetString("CombatMonsterName", "?åÏä§??Î™¨Ïä§??);
            int monsterHP = PlayerPrefs.GetInt("CombatMonsterHP", 50);
            int monsterMaxHP = PlayerPrefs.GetInt("CombatMonsterMaxHP", 50);
            int playerHP = PlayerPrefs.GetInt("CombatPlayerHP", 100);
            
            // ?úÎ™© - ??Î™ÖÌôï??Í∞ÑÍ≤©
            CreateText($"=== ?ÑÌà¨: {monsterName} ===", topBar.transform, 32, 
                new Vector2(0.5f, 0.6f), Color.yellow);
            
            // HP ?úÏãú - ?ÑÏπò Ï°∞Ï†ï
            CreateText($"Player HP: {playerHP}/100", topBar.transform, 20,
                new Vector2(0.15f, 0.3f), Color.green);
            CreateText($"{monsterName} HP: {monsterHP}/{monsterMaxHP}", topBar.transform, 20,
                new Vector2(0.85f, 0.3f), Color.red);
            
            // 4. ?ÑÌà¨ ?ÅÏó≠ + Í∑úÏπô ?§Î™Ö
            var battleArea = CreateUIElement("BattleArea", canvasObj.transform);
            SetRectTransform(battleArea, new Vector2(0.1f, 0.3f), new Vector2(0.9f, 0.8f));
            var battleBg = battleArea.AddComponent<Image>();
            battleBg.color = new Color(0.2f, 0.15f, 0.3f, 0.5f);
            
            // ?ÑÌà¨ Í∑úÏπô ?§Î™Ö Ï∂îÍ?
            CreateText("???¨Î°Ø Ïπ¥Îìú Î∞∞Ïπò ?ÑÌà¨??nÏπ¥ÎìúÎ•?3Í∞??¨Î°Ø??Î∞∞Ïπò?òÎ©¥ ?ÑÌà¨ ?úÏûë!", 
                battleArea.transform, 18, new Vector2(0.5f, 0.95f), Color.cyan);
            
            // 5. ?¨Î¶¨?∞Ïª¨ Ï°??úÏãú (DEX Í∏∞Î∞ò ?úÎç§)
            int criticalSlot = Random.Range(0, 3);
            int playerDEX = PlayerPrefs.GetInt("PlayerDEX", 5);
            
            // DEXÍ∞Ä ?íÏúºÎ©?Ï§ëÏïô ?¨Î°Ø ?ïÎ•† Ï¶ùÍ?
            if (playerDEX >= 20 && Random.value < 0.15f)
            {
                criticalSlot = 1; // Ï§ëÏïô ?¨Î°Ø
            }
            
            // 6. Ïπ¥Îìú ?¨Î°Ø??            for (int i = 0; i < 3; i++)
            {
                // ?åÎ†à?¥Ïñ¥ ?¨Î°Ø
                var pSlot = CreateUIElement($"PlayerSlot{i}", battleArea.transform);
                float x = 0.25f + i * 0.25f;
                SetRectTransform(pSlot, new Vector2(x - 0.1f, 0.1f), new Vector2(x + 0.1f, 0.4f));
                var pImg = pSlot.AddComponent<Image>();
                
                // ?¨Î¶¨?∞Ïª¨ Ï°¥Ï? ?©Í∏à???åÎëêÎ¶?                if (i == criticalSlot)
                {
                    pImg.color = new Color(0.8f, 0.7f, 0.2f, 0.9f);
                    CreateText($"??CRITICAL ??, pSlot.transform, 14, new Vector2(0.5f, 1.1f), Color.yellow);
                }
                else
                {
                    pImg.color = new Color(0.2f, 0.3f, 0.5f, 0.8f);
                }
                CreateText($"P{i+1}", pSlot.transform, 18, new Vector2(0.5f, 0.9f), Color.white);
                
                // ?¨Î°Ø ?Ä??                instance.playerSlots[i] = pSlot;
                
                // ?¨Î°Ø ?¥Î¶≠ ?¥Î≤§??Ï∂îÍ?
                var slotButton = pSlot.AddComponent<Button>();
                int slotIndex = i;
                slotButton.onClick.AddListener(() => {
                    instance.OnSlotClicked(slotIndex);
                });
                
                // Î™¨Ïä§???¨Î°Ø
                var mSlot = CreateUIElement($"MonsterSlot{i}", battleArea.transform);
                SetRectTransform(mSlot, new Vector2(x - 0.1f, 0.6f), new Vector2(x + 0.1f, 0.9f));
                var mImg = mSlot.AddComponent<Image>();
                mImg.color = new Color(0.5f, 0.2f, 0.2f, 0.8f);
                CreateText($"M{i+1}", mSlot.transform, 18, new Vector2(0.5f, 0.9f), Color.white);
            }
            
            // 7. Ïπ¥Îìú ???úÏãú
            var handArea = CreateUIElement("HandArea", canvasObj.transform);
            SetRectTransform(handArea, new Vector2(0.15f, 0.05f), new Vector2(0.85f, 0.25f));
            
            // CP Í∏∞Î∞ò ???¨Í∏∞ Í≤∞Ï†ï
            int playerCP = PlayerPrefs.GetInt("PlayerSTR", 5) + PlayerPrefs.GetInt("PlayerDEX", 5);
            int deckSize = 3;
            if (playerCP > 20) deckSize = 4;
            if (playerCP > 40) deckSize = 5;
            if (playerCP > 60) deckSize = 6;
            if (playerCP > 80) deckSize = 7;
            
            // Ïπ¥Îìú ?ùÏÑ±
            Color[] cardColors = {
                new Color(1f, 0.4f, 0.4f, 1f),    // Í≥µÍ≤©(Îπ®Í∞ï)
                new Color(0.4f, 0.4f, 1f, 1f),    // Î∞©Ïñ¥(?åÎûë)
                new Color(0.4f, 1f, 0.4f, 1f),    // ?åÌîº(Ï¥àÎ°ù)
                new Color(1f, 1f, 0.4f, 1f),      // ?πÏàò(?∏Îûë)
                new Color(0.9f, 0.5f, 0.9f, 1f)   // Î≤ÑÌîÑ(Î≥¥Îùº)
            };
            
            string[] cardTypes = { "?îÔ∏è Í≥µÍ≤©", "?õ°Ô∏?Î∞©Ïñ¥", "?í® ?åÌîº", "???πÏàò", "?í™ Î≤ÑÌîÑ" };
            
            for (int i = 0; i < deckSize; i++)
            {
                var card = CreateUIElement($"Card{i}", handArea.transform);
                float cardWidth = 0.12f;
                float spacing = 0.02f;
                float totalWidth = deckSize * cardWidth + (deckSize - 1) * spacing;
                float startX = 0.5f - totalWidth / 2;
                float x = startX + i * (cardWidth + spacing);
                
                SetRectTransform(card, new Vector2(x, 0.2f), new Vector2(x + cardWidth, 0.9f));
                
                var cardImg = card.AddComponent<Image>();
                int cardType = Random.Range(0, 4); // Í≥µÍ≤©/Î∞©Ïñ¥/?åÌîº/?πÏàò
                cardImg.color = cardColors[cardType];
                
                CreateText(cardTypes[cardType], card.transform, 14, new Vector2(0.5f, 0.5f), Color.white);
                CreateText($"PWR: {Random.Range(5, 15)}", card.transform, 12, new Vector2(0.5f, 0.2f), Color.white);
                
                // Ïπ¥Îìú Î≤ÑÌäºÍ≥??∏ÌÑ∞?ôÏÖò Ï∂îÍ?
                var button = card.AddComponent<Button>();
                button.transition = Button.Transition.ColorTint;
                
                // Ïπ¥Îìú ?∏Îç±???Ä??                card.name = $"HandCard_{i}";
                int cardIndex = i;
                
                // ?¥Î¶≠ ?¥Î≤§??- Îπ??¨Î°Ø???êÎèô Î∞∞Ïπò
                button.onClick.AddListener(() => {
                    Debug.Log($"[Combat] Card {cardIndex} clicked");
                    instance.TryPlaceCardInSlot(card, cardIndex);
                });
                
                // Ïπ¥Îìú ?Ä??                instance.handCards.Add(card);
            }
            
            CreateText($"\n???¨Í∏∞: {deckSize}??| CP: {playerCP} | ?´Ïûê??1-3?ºÎ°ú Îπ†Î•∏ Î∞∞Ïπò", handArea.transform, 16, 
                new Vector2(0.5f, 0.05f), Color.cyan);
            
            // 8. ?òÎã® Ïª®Ìä∏Î°?            var controlBar = CreateUIElement("ControlBar", canvasObj.transform);
            SetRectTransform(controlBar, new Vector2(0, 0), new Vector2(0.15f, 0.25f));
            var controlBg = controlBar.AddComponent<Image>();
            controlBg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);
            
            // Î≤ÑÌäº??            instance.battleButton = CreateButton("BATTLE!", controlBar.transform, 
                new Vector2(0.1f, 0.6f), new Vector2(0.9f, 0.8f),
                new Color(0.8f, 0.2f, 0.2f, 1f), () => instance.OnBattleClick());
            instance.battleButton.interactable = false; // Ï≤òÏùå?êÎäî ÎπÑÌôú?±Ìôî
            
            CreateButton("?åÏïÑÍ∞ÄÍ∏?(F5)", controlBar.transform,
                new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.4f),
                new Color(0.3f, 0.3f, 0.5f, 1f), () => ReturnToPrevious());
            
            // 9. CP Í≤©Ï∞® Î≥¥Ï†ï ?úÏãú
            int monsterCP = PlayerPrefs.GetInt("CombatMonsterCP", 30);
            float cpRatio = (float)playerCP / monsterCP;
            string cpBonus = "";
            Color bonusColor = Color.white;
            
            if (cpRatio < 0.7f)
            {
                cpBonus = "???ΩÏûê Î≥¥ÎÑà?? ?¨Î¶¨?∞Ïª¨ 2.5Î∞?;
                bonusColor = Color.green;
            }
            else if (cpRatio > 1.5f)
            {
                cpBonus = "??Í∞ïÏûê ?òÎÑê?? Ïπ¥Îìú Í≥µÍ∞ú";
                bonusColor = Color.red;
            }
            else
            {
                cpBonus = "?úÏ? ?ÑÌà¨";
                bonusColor = Color.gray;
            }
            
            var cpInfo = CreateUIElement("CPInfo", canvasObj.transform);
            SetRectTransform(cpInfo, new Vector2(0.85f, 0.05f), new Vector2(0.99f, 0.25f));
            var cpBg = cpInfo.AddComponent<Image>();
            cpBg.color = new Color(0.1f, 0.1f, 0.15f, 0.8f);
            
            CreateText($"CP ÎπÑÍµê\n?åÎ†à?¥Ïñ¥: {playerCP}\nÎ™¨Ïä§?? {monsterCP}\nÎπÑÏú®: {cpRatio:F1}\n\n{cpBonus}", 
                cpInfo.transform, 14, new Vector2(0.5f, 0.5f), bonusColor);
            
            Debug.Log("[CombatUI] === UI CREATION COMPLETE ===");
        }
        
        GameObject CreateUIElement(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            return go;
        }
        
        void SetRectTransform(GameObject obj, Vector2 min, Vector2 max)
        {
            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        
        void SetFullScreen(GameObject obj)
        {
            SetRectTransform(obj, Vector2.zero, Vector2.one);
        }
        
        Text CreateText(string text, Transform parent, int size, Vector2 anchor, Color color)
        {
            var textObj = CreateUIElement("Text", parent);
            var rect = textObj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(400, 100);
            
            var textComp = textObj.AddComponent<Text>();
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComp.text = text;
            textComp.fontSize = size;
            textComp.color = color;
            textComp.alignment = TextAnchor.MiddleCenter;
            
            return textComp;
        }
        
        Button CreateButton(string label, Transform parent, Vector2 min, Vector2 max, Color color, System.Action onClick)
        {
            var buttonObj = CreateUIElement($"Button_{label}", parent);
            SetRectTransform(buttonObj, min, max);
            
            var img = buttonObj.AddComponent<Image>();
            img.color = color;
            
            var button = buttonObj.AddComponent<Button>();
            button.onClick.AddListener(() => onClick());
            
            CreateText(label, buttonObj.transform, 20, new Vector2(0.5f, 0.5f), Color.white);
            
            return button;
        }
        
        void ReturnToPrevious()
        {
            Debug.Log("[CombatUI] Returning to previous scene");
            string prev = PlayerPrefs.GetString("PreviousScene", "Main");
            SceneManager.LoadScene(prev);
        }
        
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                ReturnToPrevious();
            }
            
            // ?´Ïûê??Îπ†Î•∏ Î∞∞Ïπò
            for (int i = 0; i < 3; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    QuickPlaceCard(i);
                }
            }
        }
        
        // Ïπ¥Îìú Î∞∞Ïπò Î©îÏÑú?úÎì§
        void TryPlaceCardInSlot(GameObject card, int cardIndex)
        {
            // ?¥Î? Î∞∞Ïπò??Ïπ¥Îìú?∏Ï? ?ïÏù∏
            for (int i = 0; i < 3; i++)
            {
                if (placedCards[i] == card)
                {
                    Debug.Log("[Combat] Card already placed");
                    return;
                }
            }
            
            // Îπ??¨Î°Ø Ï∞æÍ∏∞
            for (int i = 0; i < 3; i++)
            {
                if (placedCards[i] == null)
                {
                    PlaceCardInSlot(card, i);
                    break;
                }
            }
        }
        
        void PlaceCardInSlot(GameObject card, int slotIndex)
        {
            Debug.Log($"[Combat] Placing card in slot {slotIndex}");
            
            placedCards[slotIndex] = card;
            
            // Ïπ¥ÎìúÎ•??¨Î°Ø?ºÎ°ú ?¥Îèô
            card.transform.SetParent(playerSlots[slotIndex].transform);
            var rect = card.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.1f, 0.1f);
            rect.anchorMax = new Vector2(0.9f, 0.75f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
            
            // Î™®Îì† ?¨Î°Ø??Ï±ÑÏõåÏ°åÎäîÏßÄ ?ïÏù∏
            CheckReadyForBattle();
        }
        
        void OnSlotClicked(int slotIndex)
        {
            Debug.Log($"[Combat] Slot {slotIndex} clicked");
            
            // ?¨Î°Ø??Ïπ¥ÎìúÍ∞Ä ?àÏúºÎ©??úÍ±∞
            if (placedCards[slotIndex] != null)
            {
                ReturnCardToHand(placedCards[slotIndex], slotIndex);
                placedCards[slotIndex] = null;
                CheckReadyForBattle();
            }
        }
        
        void ReturnCardToHand(GameObject card, int slotIndex)
        {
            Debug.Log($"[Combat] Returning card to hand");
            
            var handArea = GameObject.Find("HandArea");
            if (handArea)
            {
                card.transform.SetParent(handArea.transform);
                
                // ?êÎûò ?ÑÏπòÎ°?Î≥µÍ? (?Ä?µÏ†Å???ÑÏπò)
                int index = handCards.IndexOf(card);
                if (index >= 0)
                {
                    float cardWidth = 0.12f;
                    float spacing = 0.02f;
                    int deckSize = handCards.Count;
                    float totalWidth = deckSize * cardWidth + (deckSize - 1) * spacing;
                    float startX = 0.5f - totalWidth / 2;
                    float x = startX + index * (cardWidth + spacing);
                    
                    var rect = card.GetComponent<RectTransform>();
                    rect.anchorMin = new Vector2(x, 0.2f);
                    rect.anchorMax = new Vector2(x + cardWidth * 0.9f, 0.9f);
                    rect.offsetMin = Vector2.zero;
                    rect.offsetMax = Vector2.zero;
                    rect.localScale = Vector3.one;
                }
            }
        }
        
        void CheckReadyForBattle()
        {
            int placedCount = 0;
            for (int i = 0; i < 3; i++)
            {
                if (placedCards[i] != null) placedCount++;
            }
            
            Debug.Log($"[Combat] Cards placed: {placedCount}/3");
            
            // BATTLE Î≤ÑÌäº ?úÏÑ±???¨Î?
            if (battleButton != null)
            {
                battleButton.interactable = (placedCount == 3);
            }
        }
        
        void QuickPlaceCard(int slotIndex)
        {
            if (placedCards[slotIndex] != null)
            {
                // ?¥Î? Ïπ¥ÎìúÍ∞Ä ?àÏúºÎ©??úÍ±∞
                ReturnCardToHand(placedCards[slotIndex], slotIndex);
                placedCards[slotIndex] = null;
            }
            else
            {
                // Ï≤?Î≤àÏß∏ ?¨Ïö© Í∞Ä?•Ìïú Ïπ¥Îìú Î∞∞Ïπò
                foreach (var card in handCards)
                {
                    bool isPlaced = false;
                    for (int i = 0; i < 3; i++)
                    {
                        if (placedCards[i] == card)
                        {
                            isPlaced = true;
                            break;
                        }
                    }
                    
                    if (!isPlaced)
                    {
                        PlaceCardInSlot(card, slotIndex);
                        break;
                    }
                }
            }
        }
        
        void OnBattleClick()
        {
            Debug.Log("[Combat] BATTLE!");
            StartCoroutine(BattleAnimation());
        }
        
        IEnumerator FlashColor(Image img, Color targetColor, float duration)
        {
            float elapsed = 0;
            Color startColor = img.color;
            
            while(elapsed < duration)
            {
                elapsed += Time.deltaTime;
                img.color = Color.Lerp(startColor, targetColor, elapsed / duration);
                yield return null;
            }
            
            img.color = targetColor;
        }
        
        IEnumerator BattleAnimation()
        {
            Debug.Log("[Combat] Battle animation playing");
            
            var battleArea = GameObject.Find("BattleArea");
            if (!battleArea) yield break;
            
            // Î™¨Ïä§??Ïπ¥Îìú ?ùÏÑ±
            for (int i = 0; i < 3; i++)
            {
                var monsterSlot = GameObject.Find($"MonsterSlot{i}");
                if (monsterSlot)
                {
                    var monsterCard = CreateUIElement($"MonsterCard{i}", monsterSlot.transform);
                    SetRectTransform(monsterCard, new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.8f));
                    var img = monsterCard.AddComponent<Image>();
                    img.color = new Color(0.8f, 0.3f, 0.3f, 1f);
                    CreateText("Î™¨Ïä§??, monsterCard.transform, 14, new Vector2(0.5f, 0.5f), Color.white);
                }
                
                yield return new WaitForSeconds(0.2f);
            }
            
            yield return new WaitForSeconds(1f);
            Debug.Log("[Combat] Battle complete!");
            
            // ?ÑÌà¨ Í≤∞Í≥º ?úÏãú
            CreateText("?ÑÌà¨ ?ÑÎ£å!", battleArea.transform, 30, new Vector2(0.5f, 0.5f), Color.yellow);
            
            // Î¶¨ÏÖã
            yield return new WaitForSeconds(2f);
            
            for (int i = 0; i < 3; i++)
            {
                if (placedCards[i] != null)
                {
                    ReturnCardToHand(placedCards[i], i);
                    placedCards[i] = null;
                }
                
                // Î™¨Ïä§??Ïπ¥Îìú ?úÍ±∞
                var monsterCard = GameObject.Find($"MonsterCard{i}");
                if (monsterCard) Destroy(monsterCard);
            }
            
            CheckReadyForBattle();
        }
    }
}