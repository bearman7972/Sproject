// Version: v265 - Card Visual Tester (Fixed)
using UnityEngine;
using UnityEngine.UI;

namespace Sproject
{
    /// <summary>
    /// F3로 카드 비주얼 테스트
    /// </summary>
    public class CardVisualTester : MonoBehaviour
    {
        private CardVisualManager visualManager;
        private CardVisualIntegration visualIntegration;
        private GameObject testCanvas;
        private GameObject cardContainer;
        
        void Start()
        {
            Debug.Log("[CardVisual] Tester ready - Press F3 to test card visuals");
        }
        
        void Update()
        {
            // F3: 카드 비주얼 테스트
            if (Input.GetKeyDown(KeyCode.F3))
            {
                if (testCanvas == null)
                {
                    CreateTestUI();
                }
                else
                {
                    Destroy(testCanvas);
                    testCanvas = null;
                }
            }
            
            // F4: 카드 타입 변경 테스트
            if (Input.GetKeyDown(KeyCode.F4) && visualIntegration != null)
            {
                TestCardTypeChange();
            }
        }
        
        void CreateTestUI()
        {
            Debug.Log("[CardVisual] Creating test UI...");
            
            // Canvas 생성
            testCanvas = new GameObject("CardVisualTestCanvas");
            var canvas = testCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            
            var scaler = testCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            testCanvas.AddComponent<GraphicRaycaster>();
            
            // 배경
            var bg = new GameObject("Background");
            bg.transform.SetParent(testCanvas.transform, false);
            var bgImage = bg.AddComponent<Image>();
            bgImage.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            var bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            
            // 컨테이너
            cardContainer = new GameObject("CardContainer");
            cardContainer.transform.SetParent(testCanvas.transform, false);
            var containerRect = cardContainer.GetComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.1f, 0.3f);
            containerRect.anchorMax = new Vector2(0.9f, 0.7f);
            containerRect.offsetMin = Vector2.zero;
            containerRect.offsetMax = Vector2.zero;
            
            // CardVisualManager 초기화
            if (visualManager == null)
            {
                var managerObj = new GameObject("CardVisualManager");
                visualManager = managerObj.AddComponent<CardVisualManager>();
            }
            
            // CardVisualIntegration 초기화
            if (visualIntegration == null)
            {
                var integrationObj = new GameObject("CardVisualIntegration");
                visualIntegration = integrationObj.AddComponent<CardVisualIntegration>();
            }
            
            // 테스트 카드 생성
            CreateTestCards();
            
            // 테스트 몬스터 생성
            CreateTestMonster();
            
            // 안내 텍스트
            CreateInfoText();
        }
        
        void CreateTestCards()
        {
            Debug.Log("[CardVisual] Creating test cards...");
            
            // 카드 타입별로 하나씩 생성
            var cardTypes = new[] 
            { 
                CombatCardType.Attack, 
                CombatCardType.Defense, 
                CombatCardType.Evade, 
                CombatCardType.Special 
            };
            
            var cardNames = new[] { "공격", "방어", "회피", "특수" };
            var cardDescs = new[] 
            { 
                "10 데미지", 
                "모든 공격 방어", 
                "60% 회피", 
                "특수 효과" 
            };
            
            float spacing = 250f;
            float startX = -375f;
            
            for (int i = 0; i < cardTypes.Length; i++)
            {
                var cardData = new CombatCardData
                {
                    cardId = $"test_{cardTypes[i]}",
                    cardName = cardNames[i],
                    cardType = cardTypes[i],
                    description = cardDescs[i],
                    baseDamage = 10,
                    baseDefense = 8
                };
                
                // 카드 GameObject 생성
                var cardObj = visualIntegration.CreateCardVisual(
                    cardData,
                    cardContainer.transform
                );
                
                // 위치 설정
                if (cardObj != null)
                {
                    var rectTransform = cardObj.GetComponent<RectTransform>();
                    rectTransform.anchoredPosition = new Vector2(startX + i * spacing, 0);
                    
                    // 호버 효과 추가
                    AddHoverEffect(cardObj);
                    
                    // 카드 번호 표시 (에셋 이미지 확인용)
                    var numberText = new GameObject("CardNumber");
                    numberText.transform.SetParent(cardObj.transform, false);
                    var text = numberText.AddComponent<Text>();
                    text.text = $"Card {i+1}";
                    text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    text.fontSize = 20;
                    text.color = Color.white;
                    text.alignment = TextAnchor.LowerCenter;
                    var textRect = numberText.GetComponent<RectTransform>();
                    textRect.anchorMin = new Vector2(0, 0);
                    textRect.anchorMax = new Vector2(1, 0.3f);
                    textRect.offsetMin = Vector2.zero;
                    textRect.offsetMax = Vector2.zero;
                }
            }
        }
        
        void CreateTestMonster()
        {
            Debug.Log("[CardVisual] Creating test monster...");
            
            // 몬스터 컨테이너
            var monsterContainer = new GameObject("MonsterContainer");
            monsterContainer.transform.SetParent(testCanvas.transform, false);
            var monsterRect = monsterContainer.GetComponent<RectTransform>();
            monsterRect.anchorMin = new Vector2(0.4f, 0.75f);
            monsterRect.anchorMax = new Vector2(0.6f, 0.95f);
            monsterRect.offsetMin = Vector2.zero;
            monsterRect.offsetMax = Vector2.zero;
            
            var testMonster = new Monster
            {
                id = "slime_test",
                name = "슬라임",
                hp = 30,
                currentHP = 30,
                attack = 5,
                defense = 2
            };
            
            // 몬스터 비주얼 생성
            var monsterVisual = visualIntegration.CreateMonsterVisual(
                testMonster,
                monsterContainer.transform
            );
        }
        
        void CreateInfoText()
        {
            // 안내 텍스트
            var infoObj = new GameObject("InfoText");
            infoObj.transform.SetParent(testCanvas.transform, false);
            var infoText = infoObj.AddComponent<Text>();
            infoText.text = "F3: 닫기 | F4: 카드 타입 변경 | 마우스 호버: 카드 확대";
            infoText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            infoText.fontSize = 24;
            infoText.color = Color.white;
            infoText.alignment = TextAnchor.UpperCenter;
            
            var infoRect = infoObj.GetComponent<RectTransform>();
            infoRect.anchorMin = new Vector2(0, 0.05f);
            infoRect.anchorMax = new Vector2(1, 0.15f);
            infoRect.offsetMin = Vector2.zero;
            infoRect.offsetMax = Vector2.zero;
        }
        
        void AddHoverEffect(GameObject cardObj)
        {
            var eventTrigger = cardObj.GetComponent<UnityEngine.EventSystems.EventTrigger>();
            if (eventTrigger == null)
            {
                eventTrigger = cardObj.AddComponent<UnityEngine.EventSystems.EventTrigger>();
            }
            
            // 호버 시작
            var pointerEnter = new UnityEngine.EventSystems.EventTrigger.Entry();
            pointerEnter.eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter;
            pointerEnter.callback.AddListener((data) => 
            {
                cardObj.transform.localScale = Vector3.one * 1.2f;
                cardObj.transform.localPosition += Vector3.up * 30f;
            });
            eventTrigger.triggers.Add(pointerEnter);
            
            // 호버 종료
            var pointerExit = new UnityEngine.EventSystems.EventTrigger.Entry();
            pointerExit.eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit;
            pointerExit.callback.AddListener((data) => 
            {
                cardObj.transform.localScale = Vector3.one;
                cardObj.transform.localPosition -= Vector3.up * 30f;
            });
            eventTrigger.triggers.Add(pointerExit);
        }
        
        void TestCardTypeChange()
        {
            Debug.Log("[CardVisual] Testing card type change...");
            
            // 모든 카드의 타입을 랜덤하게 변경
            var cards = cardContainer.GetComponentsInChildren<Image>();
            foreach (var card in cards)
            {
                if (card.gameObject.name.StartsWith("Card_"))
                {
                    var randomType = (CombatCardType)Random.Range(0, 4);
                    var color = GetCardTypeColor(randomType);
                    card.color = color;
                    
                    // 타입 텍스트 업데이트
                    var texts = card.GetComponentsInChildren<Text>();
                    if (texts.Length > 0)
                    {
                        texts[0].text = GetCardTypeName(randomType);
                    }
                }
            }
        }
        
        Color GetCardTypeColor(CombatCardType type)
        {
            switch (type)
            {
                case CombatCardType.Attack: return new Color(1f, 0.3f, 0.3f);
                case CombatCardType.Defense: return new Color(0.3f, 0.5f, 1f);
                case CombatCardType.Evade: return new Color(0.3f, 1f, 0.3f);
                case CombatCardType.Special: return new Color(1f, 0.8f, 0.3f);
                default: return Color.white;
            }
        }
        
        string GetCardTypeName(CombatCardType type)
        {
            switch (type)
            {
                case CombatCardType.Attack: return "공격";
                case CombatCardType.Defense: return "방어";
                case CombatCardType.Evade: return "회피";
                case CombatCardType.Special: return "특수";
                default: return "기본";
            }
        }
    }
}