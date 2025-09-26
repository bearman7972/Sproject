// Version: v234 - Combat Scene Manager
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;
using TMPro;

namespace Sproject
{
    /// <summary>
    /// CombatScene에서 전투를 관리하는 매니저
    /// 씬이 로드되면 자동으로 전투 UI를 생성하고 관리
    /// </summary>
    public class CombatSceneManager : MonoBehaviour
    {
        private static CombatSceneManager instance;
        
        // UI 요소들
        private GameObject combatCanvas;
        private GameObject[] playerCards = new GameObject[5];
        private GameObject[] playerSlots = new GameObject[3];
        private GameObject[] monsterSlots = new GameObject[3];
        private Button battleButton;
        private Button returnButton;
        private Text statusText;
        
        // 게임 상태
        private int[] placedCards = new int[] { -1, -1, -1 };
        private bool isAnimating = false;
        private int playerHP = 100;
        private int monsterHP = 50;
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] // Enabled
        static void InitializeOnSceneLoad()
        {
            // CombatScene에서만 작동
            if (SceneManager.GetActiveScene().name == "CombatScene")
            {
                Debug.Log("[CombatScene] Auto-creating CombatSceneManager");
                
                // 기존 매니저가 없으면 생성
                if (instance == null)
                {
                    var managerObj = GameObject.Find("CombatSceneManager");
                    if (managerObj == null)
                    {
                        managerObj = new GameObject("CombatSceneManager");
                    }
                    
                    var manager = managerObj.GetComponent<CombatSceneManager>();
                    if (manager == null)
                    {
                        manager = managerObj.AddComponent<CombatSceneManager>();
                    }
                }
            }
        }
        
        void Awake()
        {
            Debug.Log("[CombatScene] Manager Awake");
            
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
        }
        
        void Start()
        {
            Debug.Log("[CombatScene] Starting combat scene");
            
            // EventSystem 확인
            if (EventSystem.current == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<EventSystem>();
                eventSystem.AddComponent<StandaloneInputModule>();
            }
            
            // 저장된 전투 데이터 로드
            string monsterName = PlayerPrefs.GetString("CombatMonsterName", "몬스터");
            int monsterCurrentHP = PlayerPrefs.GetInt("CombatMonsterHP", 50);
            int monsterMaxHP = PlayerPrefs.GetInt("CombatMonsterMaxHP", 50);
            playerHP = PlayerPrefs.GetInt("CombatPlayerHP", 100);
            monsterHP = monsterCurrentHP;
            
            Debug.Log($"[CombatScene] Loaded combat data: {monsterName} HP:{monsterCurrentHP}/{monsterMaxHP}, Player HP:{playerHP}");
            
            // 전투 UI 자동 생성
            SetupCombatUI();
        }
        
        void Update()
        {
            // F5: 메인 씬으로 돌아가기
            if (Input.GetKeyDown(KeyCode.F5))
            {
                ReturnToMainScene();
            }
            
            // 숫자 키로 빠른 배치
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                QuickPlaceCard(0);
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                QuickPlaceCard(1);
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                QuickPlaceCard(2);
            }
        }
        
        void SetupCombatUI()
        {
            CreateCanvas();
            CreateCombatBackground();
            CreateTopBar();
            CreateCards();
            CreateSlots();
            CreateButtons();
            
            UpdateStatus("카드를 슬롯에 배치하세요 (클릭 또는 드래그)", Color.yellow);
        }
        
        void CreateCanvas()
        {
            combatCanvas = new GameObject("CombatCanvas");
            var canvas = combatCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            
            var scaler = combatCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            combatCanvas.AddComponent<GraphicRaycaster>();
        }
        
        void CreateCombatBackground()
        {
            var bg = new GameObject("Background");
            bg.transform.SetParent(combatCanvas.transform, false);
            var bgRect = bg.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            
            var bgImage = bg.AddComponent<Image>();
            bgImage.color = new Color(0.15f, 0.12f, 0.2f, 1f);
        }
        
        void CreateTopBar()
        {
            // 상단 정보 바
            var topBar = new GameObject("TopBar");
            topBar.transform.SetParent(combatCanvas.transform, false);
            var topRect = topBar.AddComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0, 0.9f);
            topRect.anchorMax = new Vector2(1, 1);
            topRect.offsetMin = Vector2.zero;
            topRect.offsetMax = Vector2.zero;
            
            var topBg = topBar.AddComponent<Image>();
            topBg.color = new Color(0.1f, 0.1f, 0.15f, 0.8f);
            
            // 플레이어 HP
            CreateHPDisplay(topBar.transform, $"Player HP: {playerHP}/100", new Vector2(0.1f, 0.5f), Color.green);
            
            // 몬스터 HP
            string monsterName = PlayerPrefs.GetString("CombatMonsterName", "몬스터");
            int monsterMaxHP = PlayerPrefs.GetInt("CombatMonsterMaxHP", 50);
            CreateHPDisplay(topBar.transform, $"{monsterName} HP: {monsterHP}/{monsterMaxHP}", new Vector2(0.9f, 0.5f), Color.red);
            
            // 상태 텍스트
            var statusObj = new GameObject("StatusText");
            statusObj.transform.SetParent(topBar.transform, false);
            var statusRect = statusObj.AddComponent<RectTransform>();
            statusRect.anchorMin = new Vector2(0.5f, 0.5f);
            statusRect.anchorMax = new Vector2(0.5f, 0.5f);
            statusRect.anchoredPosition = Vector2.zero;
            statusRect.sizeDelta = new Vector2(400, 50);
            
            statusText = statusObj.AddComponent<Text>();
            statusText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            statusText.text = "COMBAT SCENE";
            statusText.fontSize = 24;
            statusText.color = Color.white;
            statusText.alignment = TextAnchor.MiddleCenter;
        }
        
        void CreateHPDisplay(Transform parent, string text, Vector2 anchorX, Color color)
        {
            var hpObj = new GameObject("HP");
            hpObj.transform.SetParent(parent, false);
            var hpRect = hpObj.AddComponent<RectTransform>();
            hpRect.anchorMin = new Vector2(anchorX.x, anchorX.y);
            hpRect.anchorMax = new Vector2(anchorX.x, anchorX.y);
            hpRect.anchoredPosition = Vector2.zero;
            hpRect.sizeDelta = new Vector2(200, 40);
            
            var hpText = hpObj.AddComponent<Text>();
            hpText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hpText.text = text;
            hpText.fontSize = 18;
            hpText.color = color;
            hpText.alignment = TextAnchor.MiddleCenter;
        }
        
        void CreateCards()
        {
            Debug.Log("[CombatScene] Creating player cards");
            
            for (int i = 0; i < 5; i++)
            {
                var card = CreateCard($"Card_{i}", i);
                card.transform.SetParent(combatCanvas.transform, false);
                
                var rect = card.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0);
                rect.anchorMax = new Vector2(0.5f, 0);
                rect.anchoredPosition = new Vector2((i - 2) * 130f, 120);
                rect.sizeDelta = new Vector2(110, 160);
                
                playerCards[i] = card;
            }
        }
        
        GameObject CreateCard(string name, int index)
        {
            var card = new GameObject(name);
            var rect = card.AddComponent<RectTransform>();
            
            // 카드 배경
            var image = card.AddComponent<Image>();
            Color[] cardColors = { 
                new Color(1f, 0.6f, 0.6f, 1f),    // 빨강 (공격)
                new Color(0.6f, 0.6f, 1f, 1f),    // 파랑 (방어)
                new Color(0.6f, 1f, 0.6f, 1f),    // 초록 (회피)
                new Color(1f, 1f, 0.6f, 1f),      // 노랑 (특수)
                new Color(0.9f, 0.6f, 0.9f, 1f)   // 보라 (버프)
            };
            image.color = cardColors[index % cardColors.Length];
            
            var button = card.AddComponent<Button>();
            int cardIndex = index;
            button.onClick.AddListener(() => OnCardClick(cardIndex));
            
            // 카드 텍스트
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(card.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            string[] cardTypes = { "⚔️ 공격", "🛡️ 방어", "💨 회피", "✨ 특수", "💪 버프" };
            text.text = $"카드 {index + 1}\n{cardTypes[index % cardTypes.Length]}";
            text.fontSize = 16;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.fontStyle = FontStyle.Bold;
            
            // 드래그 컴포넌트
            var drag = card.AddComponent<CombatCardDragHandler>();
            drag.onDrop = OnCardDrop;
            
            return card;
        }
        
        void CreateSlots()
        {
            Debug.Log("[CombatScene] Creating battle slots");
            
            // 전투 영역 컨테이너
            var battleArea = new GameObject("BattleArea");
            battleArea.transform.SetParent(combatCanvas.transform, false);
            var battleRect = battleArea.AddComponent<RectTransform>();
            battleRect.anchorMin = new Vector2(0.2f, 0.3f);
            battleRect.anchorMax = new Vector2(0.8f, 0.7f);
            battleRect.offsetMin = Vector2.zero;
            battleRect.offsetMax = Vector2.zero;
            
            // 몬스터 슬롯 (상단)
            for (int i = 0; i < 3; i++)
            {
                var slot = CreateSlot($"MonsterSlot_{i}", i, false);
                slot.transform.SetParent(battleArea.transform, false);
                
                var rect = slot.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.65f);
                rect.anchorMax = new Vector2(0.5f, 0.65f);
                rect.anchoredPosition = new Vector2((i - 1) * 170f, 0);
                rect.sizeDelta = new Vector2(140, 200);
                
                monsterSlots[i] = slot;
            }
            
            // 구분선
            var divider = new GameObject("Divider");
            divider.transform.SetParent(battleArea.transform, false);
            var divRect = divider.AddComponent<RectTransform>();
            divRect.anchorMin = new Vector2(0.1f, 0.48f);
            divRect.anchorMax = new Vector2(0.9f, 0.52f);
            divRect.offsetMin = Vector2.zero;
            divRect.offsetMax = Vector2.zero;
            
            var divImage = divider.AddComponent<Image>();
            divImage.color = new Color(1f, 1f, 1f, 0.2f);
            
            // 플레이어 슬롯 (하단)
            for (int i = 0; i < 3; i++)
            {
                var slot = CreateSlot($"PlayerSlot_{i}", i, true);
                slot.transform.SetParent(battleArea.transform, false);
                
                var rect = slot.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.35f);
                rect.anchorMax = new Vector2(0.5f, 0.35f);
                rect.anchoredPosition = new Vector2((i - 1) * 170f, 0);
                rect.sizeDelta = new Vector2(140, 200);
                
                playerSlots[i] = slot;
            }
        }
        
        GameObject CreateSlot(string name, int index, bool isPlayer)
        {
            var slot = new GameObject(name);
            var rect = slot.AddComponent<RectTransform>();
            
            var image = slot.AddComponent<Image>();
            image.color = isPlayer ? 
                new Color(0.2f, 0.3f, 0.5f, 0.6f) : 
                new Color(0.5f, 0.2f, 0.2f, 0.6f);
            
            if (isPlayer)
            {
                var dropZone = slot.AddComponent<CombatDropZone>();
                dropZone.slotIndex = index;
                dropZone.onCardDropped = OnSlotDrop;
            }
            
            // 슬롯 라벨
            var label = new GameObject("Label");
            label.transform.SetParent(slot.transform, false);
            var labelRect = label.AddComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.5f, 0.9f);
            labelRect.anchorMax = new Vector2(0.5f, 0.9f);
            labelRect.anchoredPosition = Vector2.zero;
            labelRect.sizeDelta = new Vector2(120, 30);
            
            var text = label.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = isPlayer ? $"슬롯 {index + 1}" : $"적 슬롯 {index + 1}";
            text.fontSize = 14;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            
            return slot;
        }
        
        void CreateButtons()
        {
            // 버튼 컨테이너
            var buttonArea = new GameObject("ButtonArea");
            buttonArea.transform.SetParent(combatCanvas.transform, false);
            var areaRect = buttonArea.AddComponent<RectTransform>();
            areaRect.anchorMin = new Vector2(0.85f, 0.3f);
            areaRect.anchorMax = new Vector2(0.98f, 0.7f);
            areaRect.offsetMin = Vector2.zero;
            areaRect.offsetMax = Vector2.zero;
            
            // 전투 버튼
            var battleObj = CreateButton("BattleButton", "⚔️ BATTLE!", 
                new Color(0.9f, 0.3f, 0.3f, 1f), new Vector2(0.5f, 0.7f));
            battleObj.transform.SetParent(buttonArea.transform, false);
            battleButton = battleObj.GetComponent<Button>();
            battleButton.onClick.AddListener(OnBattleClick);
            battleButton.interactable = false;
            
            // 돌아가기 버튼
            var returnObj = CreateButton("ReturnButton", "↩️ 돌아가기", 
                new Color(0.5f, 0.5f, 0.7f, 1f), new Vector2(0.5f, 0.3f));
            returnObj.transform.SetParent(buttonArea.transform, false);
            returnButton = returnObj.GetComponent<Button>();
            returnButton.onClick.AddListener(ReturnToMainScene);
        }
        
        GameObject CreateButton(string name, string label, Color color, Vector2 anchor)
        {
            var buttonObj = new GameObject(name);
            var rect = buttonObj.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(180, 60);
            
            var image = buttonObj.AddComponent<Image>();
            image.color = color;
            
            var button = buttonObj.AddComponent<Button>();
            
            var text = new GameObject("Text");
            text.transform.SetParent(buttonObj.transform, false);
            var textRect = text.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var buttonText = text.AddComponent<Text>();
            buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            buttonText.text = label;
            buttonText.fontSize = 20;
            buttonText.color = Color.white;
            buttonText.alignment = TextAnchor.MiddleCenter;
            buttonText.fontStyle = FontStyle.Bold;
            
            return buttonObj;
        }
        
        void OnCardClick(int cardIndex)
        {
            Debug.Log($"[CombatScene] Card {cardIndex} clicked");
            
            // 빈 슬롯 찾기
            for (int i = 0; i < 3; i++)
            {
                if (placedCards[i] == -1)
                {
                    PlaceCardInSlot(cardIndex, i);
                    break;
                }
            }
        }
        
        void OnSlotDrop(int slotIndex, GameObject card)
        {
            Debug.Log($"[CombatScene] Card dropped on slot {slotIndex}");
            
            // 카드 인덱스 찾기
            for (int i = 0; i < playerCards.Length; i++)
            {
                if (playerCards[i] == card)
                {
                    PlaceCardInSlot(i, slotIndex);
                    break;
                }
            }
        }
        
        void OnCardDrop(GameObject card, Vector2 position)
        {
            // 슬롯 위에 드롭했는지 확인
            for (int i = 0; i < playerSlots.Length; i++)
            {
                var slotRect = playerSlots[i].GetComponent<RectTransform>();
                if (RectTransformUtility.RectangleContainsScreenPoint(slotRect, position, null))
                {
                    OnSlotDrop(i, card);
                    return;
                }
            }
        }
        
        void PlaceCardInSlot(int cardIndex, int slotIndex)
        {
            if (placedCards[slotIndex] != -1) return;
            if (playerCards[cardIndex] == null) return;
            
            placedCards[slotIndex] = cardIndex;
            
            // 카드를 슬롯으로 이동
            var card = playerCards[cardIndex];
            card.transform.SetParent(playerSlots[slotIndex].transform, false);
            var rect = card.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(10, 10);
            rect.offsetMax = new Vector2(-10, -10);
            
            // 애니메이션
            StartCoroutine(CardPlaceAnimation(card));
            
            UpdateCardPlacement();
        }
        
        void QuickPlaceCard(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= 3) return;
            
            // 첫 번째 사용 가능한 카드 찾기
            for (int i = 0; i < playerCards.Length; i++)
            {
                bool isPlaced = false;
                for (int j = 0; j < 3; j++)
                {
                    if (placedCards[j] == i)
                    {
                        isPlaced = true;
                        break;
                    }
                }
                
                if (!isPlaced)
                {
                    PlaceCardInSlot(i, slotIndex);
                    break;
                }
            }
        }
        
        void UpdateCardPlacement()
        {
            int placedCount = 0;
            for (int i = 0; i < 3; i++)
            {
                if (placedCards[i] != -1) placedCount++;
            }
            
            if (placedCount == 3)
            {
                UpdateStatus("준비 완료! BATTLE 버튼을 누르세요", Color.green);
                battleButton.interactable = true;
            }
            else
            {
                UpdateStatus($"카드 {placedCount}/3 배치됨 (숫자키 1,2,3으로 빠른 배치)", Color.yellow);
                battleButton.interactable = false;
            }
        }
        
        void UpdateStatus(string text, Color color)
        {
            if (statusText != null)
            {
                statusText.text = text;
                statusText.color = color;
            }
        }
        
        void OnBattleClick()
        {
            if (isAnimating) return;
            
            Debug.Log("[CombatScene] Battle!");
            StartCoroutine(BattleAnimation());
        }
        
        IEnumerator CardPlaceAnimation(GameObject card)
        {
            var rect = card.GetComponent<RectTransform>();
            float duration = 0.3f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // 스케일 애니메이션
                float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.3f;
                card.transform.localScale = Vector3.one * scale;
                
                yield return null;
            }
            
            card.transform.localScale = Vector3.one;
        }
        
        IEnumerator BattleAnimation()
        {
            isAnimating = true;
            UpdateStatus("전투 중...", Color.red);
            
            // 몬스터 카드 생성
            for (int i = 0; i < 3; i++)
            {
                var monsterCard = CreateCard($"Monster_{i}", 100 + i);
                monsterCard.transform.SetParent(monsterSlots[i].transform, false);
                var rect = monsterCard.GetComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = new Vector2(10, 10);
                rect.offsetMax = new Vector2(-10, -10);
                
                var image = monsterCard.GetComponent<Image>();
                image.color = new Color(0.8f, 0.3f, 0.3f, 1f);
                
                yield return new WaitForSeconds(0.2f);
            }
            
            yield return new WaitForSeconds(1f);
            
            // 전투 효과
            for (int i = 0; i < 3; i++)
            {
                // 공격 효과
                var playerCard = playerSlots[i].GetComponentInChildren<Image>();
                var monsterCard = monsterSlots[i].GetComponentInChildren<Image>();
                
                if (playerCard != null)
                {
                    StartCoroutine(FlashEffect(playerCard, Color.white));
                }
                if (monsterCard != null)
                {
                    StartCoroutine(FlashEffect(monsterCard, Color.yellow));
                }
                
                yield return new WaitForSeconds(0.3f);
            }
            
            // HP 감소
            monsterHP -= 20;
            playerHP -= 10;
            
            UpdateStatus($"전투 완료! 플레이어 HP: {playerHP} / 몬스터 HP: {monsterHP}", Color.cyan);
            
            yield return new WaitForSeconds(2f);
            
            // 승리/패배 체크
            if (monsterHP <= 0)
            {
                UpdateStatus("승리! F5로 돌아가기", Color.green);
            }
            else if (playerHP <= 0)
            {
                UpdateStatus("패배! F5로 돌아가기", Color.red);
            }
            else
            {
                UpdateStatus("다시 카드를 배치하세요", Color.yellow);
                ResetBattle();
            }
            
            isAnimating = false;
        }
        
        IEnumerator FlashEffect(Image image, Color flashColor)
        {
            Color originalColor = image.color;
            image.color = flashColor;
            yield return new WaitForSeconds(0.1f);
            image.color = originalColor;
        }
        
        void ResetBattle()
        {
            // 카드 원위치로
            for (int i = 0; i < playerCards.Length; i++)
            {
                if (playerCards[i] != null && playerCards[i].transform.parent != combatCanvas.transform)
                {
                    playerCards[i].transform.SetParent(combatCanvas.transform, false);
                    var rect = playerCards[i].GetComponent<RectTransform>();
                    rect.anchorMin = new Vector2(0.5f, 0);
                    rect.anchorMax = new Vector2(0.5f, 0);
                    rect.anchoredPosition = new Vector2((i - 2) * 130f, 120);
                    rect.sizeDelta = new Vector2(110, 160);
                }
            }
            
            // 상태 초기화
            placedCards = new int[] { -1, -1, -1 };
            battleButton.interactable = false;
        }
        
        void ReturnToMainScene()
        {
            Debug.Log("[CombatScene] Returning to main scene");
            
            // 전투 결과 저장
            bool victory = monsterHP <= 0;
            PlayerPrefs.SetInt("CombatResult", victory ? 1 : 0);
            PlayerPrefs.SetInt("CombatPlayerFinalHP", playerHP);
            PlayerPrefs.Save();
            
            string previousScene = PlayerPrefs.GetString("PreviousScene", "Main");
            SceneManager.LoadScene(previousScene);
        }
    }
    
    // 전투씬 전용 드래그 핸들러
    public class CombatCardDragHandler : MonoBehaviour, UnityEngine.EventSystems.IBeginDragHandler, 
        UnityEngine.EventSystems.IDragHandler, UnityEngine.EventSystems.IEndDragHandler
    {
        public System.Action<GameObject, Vector2> onDrop;
        private Transform originalParent;
        private Vector3 originalPosition;
        private CanvasGroup canvasGroup;
        
        void Awake()
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        public void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            originalParent = transform.parent;
            originalPosition = transform.position;
            transform.SetParent(transform.root, true);
            transform.SetAsLastSibling();
            
            canvasGroup.alpha = 0.7f;
            canvasGroup.blocksRaycasts = false;
        }
        
        public void OnDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            transform.position = eventData.position;
        }
        
        public void OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            
            onDrop?.Invoke(gameObject, eventData.position);
            
            // 원위치로 복귀 (드롭 처리는 onDrop에서)
            if (transform.parent == transform.root)
            {
                transform.SetParent(originalParent, false);
                transform.position = originalPosition;
            }
        }
    }
    
    // 드롭 존
    public class CombatDropZone : MonoBehaviour
    {
        public int slotIndex;
        public System.Action<int, GameObject> onCardDropped;
    }
}