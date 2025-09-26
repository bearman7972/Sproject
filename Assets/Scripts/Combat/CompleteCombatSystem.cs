// Version: v211 - DISABLED (Use SimpleCombatStarter instead)
// THIS FILE IS DISABLED - DO NOT USE
/*
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    /// <summary>
    /// 완전히 처음부터 만드는 전투 시스템
    /// 모든 UI를 코드로 생성하여 클릭/드래그 문제 해결
    /// </summary>
    [DefaultExecutionOrder(-1000)]  // 가장 먼저 실행
    public class CompleteCombatSystem : MonoBehaviour
    {
        private static CompleteCombatSystem instance;
        public static CompleteCombatSystem Instance => instance;
        
        // [DISABLED] 자동 시작 비활성화 - CombatInitializer 사용
        // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        // static void AutoStart() { }
        
        // UI 루트
        private GameObject mainCanvas;
        private GameObject eventSystemObj;
        
        // 전투 UI 요소들
        private GameObject combatPanel;
        private GameObject monsterArea;
        private GameObject playerArea;
        private GameObject cardSlotsArea;
        private GameObject handArea;
        private GameObject buttonArea;
        
        // 카드와 슬롯
        private List<GameObject> handCards = new List<GameObject>();
        private List<GameObject> cardSlots = new List<GameObject>();
        private GameObject currentDraggingCard = null;
        
        // 상태
        private bool isInCombat = false;
        private int playerHP = 100;
        private int playerMaxHP = 100;
        private int monsterHP = 50;
        private int monsterMaxHP = 50;
        private int energy = 3;
        private int maxEnergy = 3;
        
        void Awake()
        {
            Debug.Log("[v211] CompleteCombatSystem Awake called on " + gameObject.name);
            if (instance != null && instance != this)
            {
                Debug.Log("[v211] Duplicate instance found, destroying");
                Destroy(gameObject);
                return;
            }
            instance = this;
            
            Debug.Log("[v211] CompleteCombatSystem Awake - Instance set, Ready to use");
            
            // EventSystem 확인/생성
            EnsureEventSystem();
        }
        
        void Start()
        {
            Debug.Log("[v211] CompleteCombatSystem Start - Press F3 to start combat");
            Debug.Log($"[v211] Instance is: {instance}");
        }
        
        void Update()
        {
            // F3: 전투 시작
            if (Input.GetKeyDown(KeyCode.F3))
            {
                Debug.Log("[v210] F3 pressed!");
                if (!isInCombat)
                {
                    StartCombat();
                }
                else
                {
                    Debug.Log("[v210] Already in combat");
                }
            }
            
            // F5: 전투 종료
            if (Input.GetKeyDown(KeyCode.F5))
            {
                Debug.Log("[v210] F5 pressed - Ending combat");
                EndCombat();
            }
            
            // ESC: 디버그 정보
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                DebugCurrentState();
            }
        }
        
        void EnsureEventSystem()
        {
            if (EventSystem.current == null)
            {
                Debug.Log("[v210] Creating EventSystem");
                eventSystemObj = new GameObject("EventSystem");
                eventSystemObj.AddComponent<EventSystem>();
                eventSystemObj.AddComponent<StandaloneInputModule>();
                DontDestroyOnLoad(eventSystemObj);
            }
            else
            {
                Debug.Log("[v210] EventSystem already exists");
            }
        }
        
        public void StartCombat()
        {
            if (isInCombat)
            {
                Debug.LogWarning("[v210] Combat already started");
                return;
            }
            
            Debug.Log("[v210] === STARTING COMBAT ===");
            isInCombat = true;
            
            // 1. Canvas 생성
            CreateMainCanvas();
            
            // 2. 전투 패널 생성
            CreateCombatPanel();
            
            // 3. 몬스터 영역
            CreateMonsterArea();
            
            // 4. 플레이어 영역
            CreatePlayerArea();
            
            // 5. 카드 슬롯
            CreateCardSlots();
            
            // 6. 손패 영역
            CreateHandArea();
            
            // 7. 버튼들
            CreateButtons();
            
            // 8. 초기 카드 드로우
            DrawInitialCards();
            
            Debug.Log("[v210] === COMBAT STARTED SUCCESSFULLY ===");
            Debug.Log("[v210] Click cards to select, drag to slots, click buttons to test");
        }
        
        void CreateMainCanvas()
        {
            Debug.Log("[v210] Creating main canvas");
            
            mainCanvas = new GameObject("CombatCanvas");
            
            var canvas = mainCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            
            var scaler = mainCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            
            var raycaster = mainCanvas.AddComponent<GraphicRaycaster>();
            
            DontDestroyOnLoad(mainCanvas);
        }
        
        void CreateCombatPanel()
        {
            Debug.Log("[v210] Creating combat panel");
            
            combatPanel = CreateUIElement("CombatPanel", mainCanvas.transform);
            var panelImage = combatPanel.AddComponent<Image>();
            panelImage.color = new Color(0.1f, 0.1f, 0.2f, 0.95f);
            panelImage.raycastTarget = true;  // 배경 클릭 가능
            
            SetFullScreen(combatPanel);
            
            // 배경 클릭 테스트
            var bgButton = combatPanel.AddComponent<Button>();
            bgButton.transition = Selectable.Transition.None;
            bgButton.onClick.AddListener(() => {
                Debug.Log("[v210] Background clicked");
            });
        }
        
        void CreateMonsterArea()
        {
            Debug.Log("[v210] Creating monster area");
            
            monsterArea = CreateUIElement("MonsterArea", combatPanel.transform);
            SetRectTransform(monsterArea, new Vector2(0.3f, 0.6f), new Vector2(0.7f, 0.9f));
            
            // 몬스터 이미지
            var monsterCard = CreateUIElement("MonsterCard", monsterArea.transform);
            SetRectTransform(monsterCard, new Vector2(0.3f, 0.2f), new Vector2(0.7f, 0.8f));
            
            var monsterImage = monsterCard.AddComponent<Image>();
            monsterImage.color = new Color(0.8f, 0.2f, 0.2f, 1f);
            monsterImage.raycastTarget = true;
            
            // 몬스터 HP 바
            var hpBar = CreateUIElement("MonsterHP", monsterArea.transform);
            SetRectTransform(hpBar, new Vector2(0.2f, 0.05f), new Vector2(0.8f, 0.15f));
            
            var hpBg = hpBar.AddComponent<Image>();
            hpBg.color = Color.black;
            
            var hpFill = CreateUIElement("HPFill", hpBar.transform);
            SetFullScreen(hpFill);
            var fillImage = hpFill.AddComponent<Image>();
            fillImage.color = Color.red;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.type = Image.Type.Filled;
            fillImage.fillAmount = (float)monsterHP / monsterMaxHP;
            
            // HP 텍스트
            var hpText = CreateText($"{monsterHP}/{monsterMaxHP}", hpBar.transform, 16);
            
            // 몬스터 클릭 가능
            var monsterButton = monsterCard.AddComponent<Button>();
            monsterButton.onClick.AddListener(() => {
                Debug.Log("[v210] Monster clicked!");
                AttackMonster(5);
            });
        }
        
        void CreatePlayerArea()
        {
            Debug.Log("[v210] Creating player area");
            
            playerArea = CreateUIElement("PlayerArea", combatPanel.transform);
            SetRectTransform(playerArea, new Vector2(0.05f, 0.85f), new Vector2(0.25f, 0.95f));
            
            // 플레이어 HP
            var hpLabel = CreateText($"HP: {playerHP}/{playerMaxHP}", playerArea.transform, 18);
            SetRectTransform(hpLabel.gameObject, new Vector2(0, 0.5f), new Vector2(1, 1));
            
            // 에너지
            var energyLabel = CreateText($"Energy: {energy}/{maxEnergy}", playerArea.transform, 18);
            SetRectTransform(energyLabel.gameObject, new Vector2(0, 0), new Vector2(1, 0.5f));
        }
        
        void CreateCardSlots()
        {
            Debug.Log("[v210] Creating card slots");
            
            cardSlotsArea = CreateUIElement("CardSlots", combatPanel.transform);
            SetRectTransform(cardSlotsArea, new Vector2(0.25f, 0.35f), new Vector2(0.75f, 0.55f));
            
            // 3개 슬롯 생성
            for (int i = 0; i < 3; i++)
            {
                var slot = CreateCardSlot(i);
                cardSlots.Add(slot);
            }
        }
        
        GameObject CreateCardSlot(int index)
        {
            var slot = CreateUIElement($"Slot_{index}", cardSlotsArea.transform);
            
            float width = 0.3f;
            float spacing = 0.35f;
            float startX = 0.5f - spacing;
            
            SetRectTransform(slot,
                new Vector2(startX + index * spacing - width/2, 0),
                new Vector2(startX + index * spacing + width/2, 1));
            
            var slotImage = slot.AddComponent<Image>();
            slotImage.color = new Color(0.3f, 0.3f, 0.4f, 0.7f);
            slotImage.raycastTarget = true;
            
            // 슬롯 번호 표시
            var slotText = CreateText($"Slot {index + 1}", slot.transform, 14);
            
            // 슬롯 클릭/드롭 처리
            var slotButton = slot.AddComponent<Button>();
            int slotIndex = index;
            slotButton.onClick.AddListener(() => {
                Debug.Log($"[v210] Slot {slotIndex} clicked");
                OnSlotClicked(slotIndex);
            });
            
            // 드롭 처리
            var dropHandler = slot.AddComponent<SimpleDropHandler>();
            dropHandler.slotIndex = slotIndex;
            dropHandler.onCardDropped = OnCardDropped;
            
            return slot;
        }
        
        void CreateHandArea()
        {
            Debug.Log("[v210] Creating hand area");
            
            handArea = CreateUIElement("HandArea", combatPanel.transform);
            SetRectTransform(handArea, new Vector2(0.15f, 0.05f), new Vector2(0.85f, 0.25f));
        }
        
        void DrawInitialCards()
        {
            Debug.Log("[v210] Drawing initial cards");
            
            for (int i = 0; i < 5; i++)
            {
                CreateHandCard(i);
            }
            
            ArrangeHandCards();
        }
        
        void CreateHandCard(int cardNumber)
        {
            var card = CreateUIElement($"Card_{cardNumber}", handArea.transform);
            
            var cardImage = card.AddComponent<Image>();
            cardImage.color = new Color(0.9f, 0.8f, 0.6f, 1f);
            cardImage.raycastTarget = true;
            
            // 카드 정보
            var cardTitle = CreateText($"Card {cardNumber}", card.transform, 12);
            SetRectTransform(cardTitle.gameObject, new Vector2(0, 0.6f), new Vector2(1, 1));
            
            var cardCost = CreateText($"Cost: {Random.Range(1, 4)}", card.transform, 10);
            SetRectTransform(cardCost.gameObject, new Vector2(0, 0.3f), new Vector2(1, 0.6f));
            
            var cardDesc = CreateText("Deal 5 damage", card.transform, 10);
            SetRectTransform(cardDesc.gameObject, new Vector2(0, 0), new Vector2(1, 0.3f));
            
            // 카드 클릭
            var cardButton = card.AddComponent<Button>();
            int cardId = cardNumber;
            cardButton.onClick.AddListener(() => {
                Debug.Log($"[v210] Card {cardId} clicked");
                OnCardClicked(card);
            });
            
            // 드래그 처리
            var dragHandler = card.AddComponent<CombatCardDragHandler>();
            dragHandler.canvas = mainCanvas;
            dragHandler.onDragStart = () => { currentDraggingCard = card; };
            dragHandler.onDragEnd = () => { currentDraggingCard = null; };
            
            handCards.Add(card);
        }
        
        void CreateButtons()
        {
            Debug.Log("[v210] Creating buttons");
            
            buttonArea = CreateUIElement("ButtonArea", combatPanel.transform);
            SetRectTransform(buttonArea, new Vector2(0.8f, 0.1f), new Vector2(0.95f, 0.3f));
            
            // End Turn 버튼
            CreateActionButton("End Turn", 0, () => {
                Debug.Log("[v210] End Turn clicked");
                EndTurn();
            });
            
            // Draw Card 버튼
            CreateActionButton("Draw Card", 1, () => {
                Debug.Log("[v210] Draw Card clicked");
                DrawCard();
            });
            
            // Attack 버튼
            CreateActionButton("Attack", 2, () => {
                Debug.Log("[v210] Attack clicked");
                AttackMonster(10);
            });
        }
        
        void CreateActionButton(string label, int index, System.Action onClick)
        {
            var button = CreateUIElement($"Button_{label}", buttonArea.transform);
            
            float height = 0.25f;
            float spacing = 0.05f;
            float y = 1 - (index + 1) * (height + spacing);
            
            SetRectTransform(button, new Vector2(0, y), new Vector2(1, y + height));
            
            var buttonImage = button.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.5f, 0.8f, 1f);
            buttonImage.raycastTarget = true;
            
            var buttonComp = button.AddComponent<Button>();
            buttonComp.onClick.AddListener(() => onClick());
            
            var buttonText = CreateText(label, button.transform, 14);
        }
        
        // === 게임 로직 ===
        
        void OnCardClicked(GameObject card)
        {
            // 카드 하이라이트
            var image = card.GetComponent<Image>();
            image.color = Color.yellow;
            StartCoroutine(ResetColorAfterDelay(image, new Color(0.9f, 0.8f, 0.6f, 1f), 0.3f));
        }
        
        void OnSlotClicked(int slotIndex)
        {
            Debug.Log($"[v210] Slot {slotIndex} interaction");
        }
        
        void OnCardDropped(GameObject card, int slotIndex)
        {
            Debug.Log($"[v210] Card dropped on slot {slotIndex}");
            
            // 카드를 슬롯으로 이동
            card.transform.SetParent(cardSlots[slotIndex].transform);
            var rect = card.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.1f, 0.1f);
            rect.anchorMax = new Vector2(0.9f, 0.9f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // 손패에서 제거
            handCards.Remove(card);
            
            // 에너지 소모
            if (energy > 0)
            {
                energy--;
                UpdateUI();
            }
        }
        
        void AttackMonster(int damage)
        {
            monsterHP = Mathf.Max(0, monsterHP - damage);
            Debug.Log($"[v210] Monster takes {damage} damage! HP: {monsterHP}/{monsterMaxHP}");
            
            UpdateUI();
            
            if (monsterHP <= 0)
            {
                Debug.Log("[v210] Monster defeated!");
                Victory();
            }
        }
        
        void EndTurn()
        {
            Debug.Log("[v210] Ending turn");
            energy = maxEnergy;
            UpdateUI();
            
            // 몬스터 턴
            StartCoroutine(MonsterTurn());
        }
        
        IEnumerator MonsterTurn()
        {
            Debug.Log("[v210] Monster turn");
            yield return new WaitForSeconds(1f);
            
            playerHP = Mathf.Max(0, playerHP - 5);
            Debug.Log($"[v210] Player takes 5 damage! HP: {playerHP}/{playerMaxHP}");
            
            UpdateUI();
            
            if (playerHP <= 0)
            {
                Debug.Log("[v210] Player defeated!");
                Defeat();
            }
        }
        
        void DrawCard()
        {
            Debug.Log("[v210] Drawing card");
            CreateHandCard(handCards.Count);
            ArrangeHandCards();
        }
        
        void ArrangeHandCards()
        {
            int count = handCards.Count;
            if (count == 0) return;
            
            float cardWidth = 0.12f;
            float spacing = 0.02f;
            float totalWidth = count * cardWidth + (count - 1) * spacing;
            float startX = 0.5f - totalWidth / 2;
            
            for (int i = 0; i < count; i++)
            {
                var card = handCards[i];
                float x = startX + i * (cardWidth + spacing);
                SetRectTransform(card, new Vector2(x, 0), new Vector2(x + cardWidth, 1));
            }
        }
        
        void UpdateUI()
        {
            // 플레이어 HP 업데이트
            var hpText = GameObject.Find("PlayerArea")?.GetComponentInChildren<TextMeshProUGUI>();
            if (hpText != null && hpText.text.StartsWith("HP:"))
            {
                hpText.text = $"HP: {playerHP}/{playerMaxHP}";
            }
            
            // 에너지 업데이트
            var energyTexts = GameObject.Find("PlayerArea")?.GetComponentsInChildren<TextMeshProUGUI>();
            if (energyTexts != null)
            {
                foreach (var text in energyTexts)
                {
                    if (text.text.StartsWith("Energy:"))
                    {
                        text.text = $"Energy: {energy}/{maxEnergy}";
                        break;
                    }
                }
            }
            
            // 몬스터 HP 업데이트
            var hpFill = GameObject.Find("HPFill")?.GetComponent<Image>();
            if (hpFill != null)
            {
                hpFill.fillAmount = (float)monsterHP / monsterMaxHP;
            }
        }
        
        void Victory()
        {
            Debug.Log("[v210] === VICTORY! ===");
            CreatePopup("VICTORY!", Color.green);
        }
        
        void Defeat()
        {
            Debug.Log("[v210] === DEFEAT! ===");
            CreatePopup("DEFEAT!", Color.red);
        }
        
        void CreatePopup(string message, Color color)
        {
            var popup = CreateUIElement("Popup", combatPanel.transform);
            SetRectTransform(popup, new Vector2(0.3f, 0.4f), new Vector2(0.7f, 0.6f));
            
            var bg = popup.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.9f);
            
            var text = CreateText(message, popup.transform, 48);
            text.color = color;
        }
        
        public void EndCombat()
        {
            Debug.Log("[v210] Ending combat");
            
            if (mainCanvas != null)
            {
                Destroy(mainCanvas);
                mainCanvas = null;
            }
            
            handCards.Clear();
            cardSlots.Clear();
            isInCombat = false;
            
            // 상태 초기화
            playerHP = playerMaxHP;
            monsterHP = monsterMaxHP;
            energy = maxEnergy;
        }
        
        void DebugCurrentState()
        {
            Debug.Log("[v210] === Debug Info ===");
            Debug.Log($"In Combat: {isInCombat}");
            Debug.Log($"Player HP: {playerHP}/{playerMaxHP}");
            Debug.Log($"Monster HP: {monsterHP}/{monsterMaxHP}");
            Debug.Log($"Energy: {energy}/{maxEnergy}");
            Debug.Log($"Hand Cards: {handCards.Count}");
            Debug.Log($"Card Slots: {cardSlots.Count}");
            
            if (EventSystem.current != null)
            {
                Debug.Log($"EventSystem active: {EventSystem.current.enabled}");
                Debug.Log($"Current selected: {EventSystem.current.currentSelectedGameObject}");
            }
        }
        
        // === 유틸리티 함수들 ===
        
        GameObject CreateUIElement(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            return go;
        }
        
        void SetRectTransform(GameObject go, Vector2 anchorMin, Vector2 anchorMax)
        {
            var rect = go.GetComponent<RectTransform>();
            if (rect == null) rect = go.AddComponent<RectTransform>();
            
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        
        void SetFullScreen(GameObject go)
        {
            SetRectTransform(go, Vector2.zero, Vector2.one);
        }
        
        TextMeshProUGUI CreateText(string text, Transform parent, int fontSize)
        {
            var textObj = CreateUIElement("Text", parent);
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;  // 텍스트는 클릭 차단 안함
            return tmp;
        }
        
        IEnumerator ResetColorAfterDelay(Image image, Color originalColor, float delay)
        {
            yield return new WaitForSeconds(delay);
            image.color = originalColor;
        }
    }
    
    // === 간단한 드래그 핸들러 ===
    public class CombatCardDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public GameObject canvas;
        public System.Action onDragStart;
        public System.Action onDragEnd;
        
        private RectTransform rectTransform;
        private Vector3 originalPosition;
        private Transform originalParent;
        private CanvasGroup canvasGroup;
        
        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            Debug.Log($"[v210] Start dragging {gameObject.name}");
            
            originalPosition = transform.position;
            originalParent = transform.parent;
            
            transform.SetParent(canvas.transform);
            transform.SetAsLastSibling();
            
            canvasGroup.alpha = 0.7f;
            canvasGroup.blocksRaycasts = false;
            
            onDragStart?.Invoke();
        }
        
        public void OnDrag(PointerEventData eventData)
        {
            rectTransform.position = eventData.position;
        }
        
        public void OnEndDrag(PointerEventData eventData)
        {
            Debug.Log($"[v210] End dragging {gameObject.name}");
            
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            
            // 드롭 위치 확인
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            
            bool dropped = false;
            foreach (var result in results)
            {
                var dropHandler = result.gameObject.GetComponent<SimpleDropHandler>();
                if (dropHandler != null)
                {
                    dropHandler.HandleDrop(gameObject);
                    dropped = true;
                    break;
                }
            }
            
            if (!dropped)
            {
                // 원위치로
                transform.SetParent(originalParent);
                transform.position = originalPosition;
            }
            
            onDragEnd?.Invoke();
        }
    }
    
    // === 간단한 드롭 핸들러 ===
    public class SimpleDropHandler : MonoBehaviour
    {
        public int slotIndex;
        public System.Action<GameObject, int> onCardDropped;
        
        public void HandleDrop(GameObject droppedObject)
        {
            Debug.Log($"[v210] Dropped {droppedObject.name} on slot {slotIndex}");
            onCardDropped?.Invoke(droppedObject, slotIndex);
        }
    }
}
*/