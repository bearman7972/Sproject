// Version: v264 - Card Visual Integration Component
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    /// <summary>
    /// CardHouse 에셋을 실제 전투 UI에 적용하는 통합 컴포넌트
    /// 카드의 시각적 표현을 담당
    /// </summary>
    public class CardVisualIntegration : MonoBehaviour
    {
        [Header("Card Visual Settings")]
        [SerializeField] private bool useCardAssets = true;
        [SerializeField] private int cardBackStyle = 0; // 카드 뒷면 스타일
        
        [Header("Card Layout")]
        [SerializeField] private Vector2 cardSize = new Vector2(120, 180);
        [SerializeField] private float cardSpacing = 10f;
        [SerializeField] private float hoverScale = 1.15f;
        [SerializeField] private float hoverLift = 20f;
        
        [Header("Animation Settings")]
        [SerializeField] private float flipDuration = 0.3f;
        [SerializeField] private float moveDuration = 0.4f;
        [SerializeField] private float drawDuration = 0.5f;
        
        private CardVisualManager visualManager;
        private CardResourceLoader resourceLoader;
        
        void Awake()
        {
            // 매니저 참조
            visualManager = CardVisualManager.Instance;
            resourceLoader = CardResourceLoader.Instance;
            
            Debug.Log("[CardVisualIntegration] Initialized");
        }
        
        /// <summary>
        /// 카드 GameObject 생성 및 비주얼 설정
        /// </summary>
        public GameObject CreateCardVisual(CombatCardData cardData, Transform parent = null)
        {
            GameObject cardGO = new GameObject($"Card_{cardData.cardName}");
            
            if (parent != null)
                cardGO.transform.SetParent(parent, false);
            
            // RectTransform 설정
            RectTransform rect = cardGO.AddComponent<RectTransform>();
            rect.sizeDelta = cardSize;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            
            // 카드 베이스 이미지
            Image cardImage = cardGO.AddComponent<Image>();
            cardImage.raycastTarget = true;
            
            // 카드 비주얼 적용
            if (useCardAssets)
            {
                ApplyCardAssetVisual(cardGO, cardData);
            }
            else
            {
                ApplyFallbackVisual(cardGO, cardData);
            }
            
            // 카드 정보 오버레이 추가
            AddCardInfoOverlay(cardGO, cardData);
            
            // 인터랙션 컴포넌트 추가
            AddCardInteraction(cardGO, cardData);
            
            // Canvas Group (페이드 효과용)
            CanvasGroup canvasGroup = cardGO.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
            
            return cardGO;
        }
        
        /// <summary>
        /// CardHouse 에셋 비주얼 적용
        /// </summary>
        void ApplyCardAssetVisual(GameObject cardGO, CombatCardData cardData)
        {
            Image cardImage = cardGO.GetComponent<Image>();
            
            // CardVisualManager를 통해 스프라이트 로드
            if (visualManager != null)
            {
                // 카드 타입에 따른 스프라이트 가져오기 (랜덤 번호)
                Sprite cardSprite = visualManager.GetCardSprite(cardData.cardType);
                
                if (cardSprite != null)
                {
                    cardImage.sprite = cardSprite;
                    cardImage.color = Color.white;
                    cardImage.type = Image.Type.Simple;
                    cardImage.preserveAspect = true;
                    Debug.Log($"[CardVisual] Applied CardHouse sprite: {cardSprite.name} for {cardData.cardType}");
                    return;
                }
            }
            
            // 스프라이트 로드 실패시 폴백
            Debug.LogWarning($"[CardVisual] Using fallback visual for {cardData.cardType}");
            ApplyFallbackVisual(cardGO, cardData);
        }
        
        /// <summary>
        /// 폴백 비주얼 (색상 기반)
        /// </summary>
        void ApplyFallbackVisual(GameObject cardGO, CombatCardData cardData)
        {
            Image cardImage = cardGO.GetComponent<Image>();
            
            // 타입별 색상
            switch (cardData.cardType)
            {
                case CombatCardType.Attack:
                    cardImage.color = new Color(0.8f, 0.2f, 0.2f, 1f); // Red
                    break;
                case CombatCardType.Defense:
                    cardImage.color = new Color(0.2f, 0.4f, 0.8f, 1f); // Blue
                    break;
                case CombatCardType.Evade:
                    cardImage.color = new Color(0.2f, 0.8f, 0.2f, 1f); // Green
                    break;
                case CombatCardType.Special:
                    cardImage.color = new Color(0.8f, 0.8f, 0.2f, 1f); // Yellow
                    break;
                default:
                    cardImage.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray
                    break;
            }
        }
        
        /// <summary>
        /// 카드 정보 오버레이 추가
        /// </summary>
        void AddCardInfoOverlay(GameObject cardGO, CombatCardData cardData)
        {
            // 카드 이름
            GameObject nameGO = new GameObject("CardName");
            nameGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform nameRect = nameGO.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0.7f);
            nameRect.anchorMax = new Vector2(1, 0.9f);
            nameRect.offsetMin = new Vector2(5, 0);
            nameRect.offsetMax = new Vector2(-5, 0);
            
            TextMeshProUGUI nameText = nameGO.AddComponent<TextMeshProUGUI>();
            nameText.text = cardData.cardName;
            nameText.fontSize = 14;
            nameText.color = Color.white;
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.fontStyle = FontStyles.Bold;
            
            // 카드 설명
            GameObject descGO = new GameObject("CardDescription");
            descGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform descRect = descGO.AddComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0, 0.2f);
            descRect.anchorMax = new Vector2(1, 0.6f);
            descRect.offsetMin = new Vector2(5, 0);
            descRect.offsetMax = new Vector2(-5, 0);
            
            TextMeshProUGUI descText = descGO.AddComponent<TextMeshProUGUI>();
            descText.text = cardData.description;
            descText.fontSize = 10;
            descText.color = Color.white;
            descText.alignment = TextAlignmentOptions.Center;
            
            // 수치 표시 (데미지/방어력 등)
            if (cardData.baseDamage > 0 || cardData.baseDefense > 0)
            {
                GameObject statsGO = new GameObject("CardStats");
                statsGO.transform.SetParent(cardGO.transform, false);
                
                RectTransform statsRect = statsGO.AddComponent<RectTransform>();
                statsRect.anchorMin = new Vector2(0, 0.05f);
                statsRect.anchorMax = new Vector2(1, 0.2f);
                statsRect.offsetMin = Vector2.zero;
                statsRect.offsetMax = Vector2.zero;
                
                TextMeshProUGUI statsText = statsGO.AddComponent<TextMeshProUGUI>();
                if (cardData.baseDamage > 0)
                    statsText.text = $"⚔ {cardData.baseDamage}";
                else if (cardData.baseDefense > 0)
                    statsText.text = $"🛡 {cardData.baseDefense}";
                
                statsText.fontSize = 16;
                statsText.color = Color.yellow;
                statsText.alignment = TextAlignmentOptions.Center;
                statsText.fontStyle = FontStyles.Bold;
            }
            
            // 카드 타입 아이콘
            GameObject typeIconGO = new GameObject("TypeIcon");
            typeIconGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform iconRect = typeIconGO.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.05f, 0.85f);
            iconRect.anchorMax = new Vector2(0.2f, 0.95f);
            iconRect.sizeDelta = new Vector2(20, 20);
            
            Image iconImage = typeIconGO.AddComponent<Image>();
            string iconName = GetTypeIconName(cardData.cardType);
            Sprite iconSprite = resourceLoader.LoadSprite(iconName, CardResourceLoader.ResourceType.Icon);
            if (iconSprite != null)
            {
                iconImage.sprite = iconSprite;
                iconImage.color = Color.white;
            }
        }
        
        /// <summary>
        /// 카드 인터랙션 컴포넌트 추가
        /// </summary>
        void AddCardInteraction(GameObject cardGO, CombatCardData cardData)
        {
            // Button 컴포넌트
            Button cardButton = cardGO.AddComponent<Button>();
            cardButton.transition = Selectable.Transition.None; // 커스텀 애니메이션 사용
            
            // 호버 효과
            EventTrigger trigger = cardGO.AddComponent<EventTrigger>();
            
            // 마우스 오버
            EventTrigger.Entry enterEntry = new EventTrigger.Entry();
            enterEntry.eventID = EventTriggerType.PointerEnter;
            enterEntry.callback.AddListener((data) => OnCardHover(cardGO, true));
            trigger.triggers.Add(enterEntry);
            
            // 마우스 아웃
            EventTrigger.Entry exitEntry = new EventTrigger.Entry();
            exitEntry.eventID = EventTriggerType.PointerExit;
            exitEntry.callback.AddListener((data) => OnCardHover(cardGO, false));
            trigger.triggers.Add(exitEntry);
            
            // Outline 컴포넌트 (하이라이트용)
            Outline outline = cardGO.AddComponent<Outline>();
            outline.enabled = false;
            outline.effectColor = Color.yellow;
            outline.effectDistance = new Vector2(2, 2);
        }
        
        /// <summary>
        /// 카드 호버 효과
        /// </summary>
        void OnCardHover(GameObject cardGO, bool isHovering)
        {
            if (cardGO == null) return;
            
            StartCoroutine(AnimateHover(cardGO, isHovering));
        }
        
        IEnumerator AnimateHover(GameObject card, bool hover)
        {
            float elapsed = 0;
            float duration = 0.2f;
            
            Vector3 startScale = card.transform.localScale;
            Vector3 targetScale = hover ? Vector3.one * hoverScale : Vector3.one;
            
            Vector3 startPos = card.transform.localPosition;
            Vector3 targetPos = startPos;
            if (hover)
                targetPos.y += hoverLift;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                card.transform.localScale = Vector3.Lerp(startScale, targetScale, t);
                card.transform.localPosition = Vector3.Lerp(startPos, targetPos, t);
                
                yield return null;
            }
            
            card.transform.localScale = targetScale;
            card.transform.localPosition = targetPos;
        }
        
        /// <summary>
        /// 카드 뒤집기 애니메이션
        /// </summary>
        public void FlipCard(GameObject card, bool showFront)
        {
            if (visualManager != null)
            {
                visualManager.FlipCard(card, showFront, flipDuration);
            }
        }
        
        /// <summary>
        /// 카드 이동 애니메이션
        /// </summary>
        public void MoveCard(GameObject card, Vector3 targetPosition, float duration = -1)
        {
            if (duration < 0) duration = moveDuration;
            StartCoroutine(MoveCardCoroutine(card, targetPosition, duration));
        }
        
        IEnumerator MoveCardCoroutine(GameObject card, Vector3 targetPos, float duration)
        {
            if (card == null) yield break;
            
            float elapsed = 0;
            Vector3 startPos = card.transform.position;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Ease Out Cubic
                t = 1 - Mathf.Pow(1 - t, 3);
                
                card.transform.position = Vector3.Lerp(startPos, targetPos, t);
                yield return null;
            }
            
            card.transform.position = targetPos;
        }
        
        /// <summary>
        /// 카드 드로우 애니메이션
        /// </summary>
        public void DrawCardAnimation(GameObject card, Vector3 fromPos, Vector3 toPos)
        {
            if (card == null) return;
            
            card.transform.position = fromPos;
            card.transform.localScale = Vector3.zero;
            
            StartCoroutine(DrawCardCoroutine(card, toPos));
        }
        
        IEnumerator DrawCardCoroutine(GameObject card, Vector3 targetPos)
        {
            // 카드 뒷면에서 시작
            FlipCard(card, false);
            
            float elapsed = 0;
            Vector3 startPos = card.transform.position;
            
            // 위치 이동 + 크기 확대
            while (elapsed < drawDuration * 0.6f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (drawDuration * 0.6f);
                
                card.transform.position = Vector3.Lerp(startPos, targetPos, t);
                card.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
                
                yield return null;
            }
            
            card.transform.position = targetPos;
            card.transform.localScale = Vector3.one;
            
            // 카드 뒤집기
            yield return new WaitForSeconds(0.1f);
            FlipCard(card, true);
        }
        
        /// <summary>
        /// 타입별 아이콘 이름 반환
        /// </summary>
        string GetTypeIconName(CombatCardType type)
        {
            switch (type)
            {
                case CombatCardType.Attack: return "icon_wand";
                case CombatCardType.Defense: return "icon_security";
                case CombatCardType.Evade: return "action_refresh";
                case CombatCardType.Special: return "icon_favourites";
                default: return "icon_info";
            }
        }
        
        /// <summary>
        /// 몬스터 비주얼 생성
        /// </summary>
        public GameObject CreateMonsterVisual(Monster monster, Transform parent = null)
        {
            GameObject monsterGO = new GameObject($"Monster_{monster.name}");
            
            if (parent != null)
                monsterGO.transform.SetParent(parent, false);
            
            // RectTransform 설정
            RectTransform rect = monsterGO.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 200);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            
            // 몬스터 이미지
            Image monsterImage = monsterGO.AddComponent<Image>();
            monsterImage.raycastTarget = true;
            
            // 몬스터 스프라이트 적용
            if (visualManager != null)
            {
                Sprite monsterSprite = visualManager.GetMonsterSprite(monster.name);
                if (monsterSprite != null)
                {
                    monsterImage.sprite = monsterSprite;
                    monsterImage.color = Color.white;
                    monsterImage.type = Image.Type.Simple;
                    monsterImage.preserveAspect = true;
                    Debug.Log($"[CardVisual] Applied monster sprite: {monsterSprite.name}");
                }
                else
                {
                    // 폴백: 색상으로 표시
                    monsterImage.color = new Color(0.6f, 0.2f, 0.2f, 1f);
                }
            }
            else
            {
                // 폴백: 색상으로 표시
                monsterImage.color = new Color(0.6f, 0.2f, 0.2f, 1f);
            }
            
            // HP 바 추가
            AddMonsterHPBar(monsterGO, monster);
            
            // 몬스터 이름
            AddMonsterName(monsterGO, monster);
            
            return monsterGO;
        }
        
        /// <summary>
        /// 몬스터 HP 바 추가
        /// </summary>
        void AddMonsterHPBar(GameObject monsterGO, Monster monster)
        {
            GameObject hpBarGO = new GameObject("HPBar");
            hpBarGO.transform.SetParent(monsterGO.transform, false);
            
            RectTransform hpRect = hpBarGO.AddComponent<RectTransform>();
            hpRect.anchorMin = new Vector2(0, -0.15f);
            hpRect.anchorMax = new Vector2(1, -0.05f);
            hpRect.sizeDelta = new Vector2(0, 20);
            hpRect.offsetMin = new Vector2(-50, 0);
            hpRect.offsetMax = new Vector2(50, 0);
            
            // 배경
            Image bgImage = hpBarGO.AddComponent<Image>();
            bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            // HP 채우기
            GameObject fillGO = new GameObject("Fill");
            fillGO.transform.SetParent(hpBarGO.transform, false);
            
            RectTransform fillRect = fillGO.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            
            Image fillImage = fillGO.AddComponent<Image>();
            fillImage.color = Color.red;
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillAmount = (float)monster.currentHP / monster.hp;
            
            // HP 텍스트
            GameObject hpTextGO = new GameObject("HPText");
            hpTextGO.transform.SetParent(hpBarGO.transform, false);
            
            RectTransform textRect = hpTextGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            TextMeshProUGUI hpText = hpTextGO.AddComponent<TextMeshProUGUI>();
            hpText.text = $"{monster.currentHP}/{monster.hp}";
            hpText.fontSize = 12;
            hpText.color = Color.white;
            hpText.alignment = TextAlignmentOptions.Center;
        }
        
        /// <summary>
        /// 몬스터 이름 추가
        /// </summary>
        void AddMonsterName(GameObject monsterGO, Monster monster)
        {
            GameObject nameGO = new GameObject("MonsterName");
            nameGO.transform.SetParent(monsterGO.transform, false);
            
            RectTransform nameRect = nameGO.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 1.05f);
            nameRect.anchorMax = new Vector2(1, 1.15f);
            nameRect.sizeDelta = new Vector2(0, 30);
            nameRect.offsetMin = new Vector2(-50, 0);
            nameRect.offsetMax = new Vector2(50, 0);
            
            TextMeshProUGUI nameText = nameGO.AddComponent<TextMeshProUGUI>();
            nameText.text = monster.name;
            nameText.fontSize = 18;
            nameText.color = Color.white;
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.fontStyle = FontStyles.Bold;
        }
    }
}
