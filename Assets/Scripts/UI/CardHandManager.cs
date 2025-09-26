// Version: v120 - Canvas 에러 완전 해결 버전
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Collections;

namespace Sproject
{
    // 카드를 부채꼴로 관리하는 핸드 매니저
    public class CardHandManager : MonoBehaviour
    {
        [Header("Hand Layout")]
        public float handRadius = 400f; // 부채꼴 반지름
        public float maxFanAngle = 25f; // 최대 펼침 각도 (카드 많을 때)
        public float cardAngleStep = 5f; // 카드 하나당 각도
        public Vector3 handPivot = new Vector3(0, -500, 0); // 부채꼴 중심점 (화면 아래)
        public float cardTiltMultiplier = 0.3f; // 카드 기울기 정도
        
        [Header("Animation")]
        public float rearrangeSpeed = 10f;
        public float selectRaiseHeight = 50f;
        public float selectMoveForward = 30f;
        public float hoverScale = 1.15f;
        
        [Header("References")]
        public GameObject cardPrefab; // 카드 프리팹
        public Transform[] cardSlots; // 배치할 슬롯들
        public Transform discardPile; // 버림 위치
        
        private List<CardInHand> cardsInHand = new List<CardInHand>();
        private CardInHand selectedCard;
        private CardInHand hoveredCard;
        
        public class CardInHand
        {
            public GameObject gameObject;
            public RectTransform rectTransform;
            public CardAnimation animComponent;
            public int index;
            public Vector3 targetPosition;
            public Quaternion targetRotation;
            public Vector3 targetScale;
            public bool isSelected;
            public bool isHovered;
            
            public CardInHand(GameObject obj, int idx)
            {
                gameObject = obj;
                rectTransform = obj.GetComponent<RectTransform>();
                animComponent = obj.GetComponent<CardAnimation>();
                
                // CardAnimation 추가
                if (animComponent == null)
                {
                    animComponent = obj.AddComponent<CardAnimation>();
                }
                
                index = idx;
                targetScale = Vector3.one;
            }
        }
        
        void Start()
        {
            var rt = GetComponent<RectTransform>();
            if (rt == null)
            {
                Debug.LogError("CardHandManager needs RectTransform!");
                return;
            }
            
            // 테스트용 카드 자동 생성
            if (Application.isPlaying)
            {
                StartCoroutine(InitialDrawCards());
            }
        }
        
        IEnumerator InitialDrawCards()
        {
            yield return new WaitForSeconds(0.5f);
            
            // 5장 드로우
            for (int i = 0; i < 5; i++)
            {
                DrawCard();
                yield return new WaitForSeconds(0.1f);
            }
        }
        
        public void DrawCard()
        {
            if (cardPrefab == null)
            {
                // 테스트 카드 생성
                GameObject testCard = new GameObject($"Card_{cardsInHand.Count}");
                testCard.transform.SetParent(transform, false);
                
                // RectTransform 추가 및 설정
                RectTransform rt = testCard.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(100, 140);
                rt.anchoredPosition = Vector2.zero;
                
                // 카드 이미지 추가
                var img = testCard.AddComponent<UnityEngine.UI.Image>();
                img.color = new Color(0.8f, 0.7f, 0.5f);
                img.raycastTarget = true;
                
                // 카드 테두리 추가
                var outline = testCard.AddComponent<UnityEngine.UI.Outline>();
                outline.effectColor = Color.black;
                outline.effectDistance = new Vector2(2, -2);
                
                // 카드 번호 텍스트 추가
                GameObject textObj = new GameObject("CardText");
                textObj.transform.SetParent(testCard.transform, false);
                RectTransform textRt = textObj.AddComponent<RectTransform>();
                textRt.anchorMin = Vector2.zero;
                textRt.anchorMax = Vector2.one;
                textRt.offsetMin = Vector2.zero;
                textRt.offsetMax = Vector2.zero;
                
                var text = textObj.AddComponent<UnityEngine.UI.Text>();
                text.text = $"Card {cardsInHand.Count + 1}";
                text.alignment = TextAnchor.MiddleCenter;
                text.fontSize = 14;
                text.color = Color.white;
                text.font = UnityEngine.Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                
                // 카드 컴포넌트 추가
                var card = new CardInHand(testCard, cardsInHand.Count);
                cardsInHand.Add(card);
                
                // 드로우 애니메이션
                StartCoroutine(DrawAnimation(card));
            }
            else
            {
                GameObject newCard = Instantiate(cardPrefab, transform);
                var card = new CardInHand(newCard, cardsInHand.Count);
                cardsInHand.Add(card);
                StartCoroutine(DrawAnimation(card));
            }
            
            RearrangeHand();
        }
        
        IEnumerator DrawAnimation(CardInHand card)
        {
            // 덱 위치에서 시작
            card.rectTransform.anchoredPosition = new Vector3(500, -200, 0);
            card.rectTransform.localScale = Vector3.zero;
            
            float elapsed = 0f;
            float duration = 0.4f;
            Vector3 startPos = card.rectTransform.anchoredPosition;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Ease out elastic
                float elasticT = 1f - Mathf.Pow(2f, -10f * t) * Mathf.Cos(t * Mathf.PI * 2f);
                
                card.rectTransform.anchoredPosition = Vector3.Lerp(startPos, card.targetPosition, elasticT);
                card.rectTransform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, elasticT);
                card.rectTransform.localRotation = Quaternion.Lerp(Quaternion.identity, card.targetRotation, elasticT);
                
                yield return null;
            }
        }
        
        // v165: Manual positioning only - no LayoutGroup
        void RearrangeHand()
        {
            int count = cardsInHand.Count;
            if (count == 0) return;
            
            // 전체 각도 계산
            float totalAngle = Mathf.Min(cardAngleStep * (count - 1), maxFanAngle * 2);
            float startAngle = -totalAngle / 2f;
            
            // v165: Disable any LayoutGroup if exists
            var layoutGroup = GetComponent<UnityEngine.UI.LayoutGroup>();
            if (layoutGroup != null)
            {
                layoutGroup.enabled = false;
                Debug.LogWarning("[v165] LayoutGroup disabled on CardHandManager - using manual positioning");
            }
            
            for (int i = 0; i < count; i++)
            {
                var card = cardsInHand[i];
                if (card == null || card.gameObject == null) continue;
                
                card.index = i;
                
                // 부채꼴 각도 계산
                float angle = startAngle + (totalAngle / (count - 1)) * i;
                if (count == 1) angle = 0;
                
                // 위치 계산 (부채꼴)
                float radian = angle * Mathf.Deg2Rad;
                float x = Mathf.Sin(radian) * handRadius;
                float y = -Mathf.Cos(radian) * handRadius + handRadius;
                
                card.targetPosition = handPivot + new Vector3(x, y, 0);
                
                // 회전 계산
                card.targetRotation = Quaternion.Euler(0, 0, -angle * cardTiltMultiplier);
                
                // 선택/호버 상태 처리
                if (card.isSelected)
                {
                    card.targetPosition.y += selectRaiseHeight;
                    card.targetPosition.z -= selectMoveForward;
                    card.targetScale = Vector3.one * 1.2f;
                }
                else if (card.isHovered)
                {
                    card.targetPosition.y += selectRaiseHeight * 0.5f;
                    card.targetScale = Vector3.one * hoverScale;
                }
                else
                {
                    card.targetScale = Vector3.one;
                }
                
                // SetSiblingIndex 사용 안함 - Canvas 에러 방지
            }
        }
        
        void Update()
        {
            // 카드 위치 부드럽게 업데이트
            foreach (var card in cardsInHand)
            {
                if (card != null && card.rectTransform != null)
                {
                    card.rectTransform.anchoredPosition = Vector3.Lerp(
                        card.rectTransform.anchoredPosition,
                        card.targetPosition,
                        Time.deltaTime * rearrangeSpeed
                    );
                    
                    card.rectTransform.localRotation = Quaternion.Lerp(
                        card.rectTransform.localRotation,
                        card.targetRotation,
                        Time.deltaTime * rearrangeSpeed
                    );
                    
                    card.rectTransform.localScale = Vector3.Lerp(
                        card.rectTransform.localScale,
                        card.targetScale,
                        Time.deltaTime * rearrangeSpeed
                    );
                }
            }
            
            // 마우스 호버 체크
            CheckMouseHover();
        }
        
        void CheckMouseHover()
        {
            // EventSystem으로 UI 호버 체크
            if (EventSystem.current == null) return;
            
            var eventData = new PointerEventData(EventSystem.current);
            eventData.position = Input.mousePosition;
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            
            CardInHand newHovered = null;
            foreach (var result in results)
            {
                var card = cardsInHand.Find(c => c != null && c.gameObject == result.gameObject);
                if (card != null)
                {
                    newHovered = card;
                    break;
                }
            }
            
            if (newHovered != hoveredCard)
            {
                if (hoveredCard != null)
                {
                    hoveredCard.isHovered = false;
                }
                
                hoveredCard = newHovered;
                
                if (hoveredCard != null)
                {
                    hoveredCard.isHovered = true;
                }
                
                RearrangeHand();
            }
            
            // 클릭으로 선택
            if (Input.GetMouseButtonDown(0) && hoveredCard != null)
            {
                SelectCard(hoveredCard);
            }
        }
        
        public void SelectCard(CardInHand card)
        {
            if (card == null) return;
            
            if (selectedCard == card)
            {
                // 이미 선택된 카드 다시 클릭 시 선택 해제
                selectedCard.isSelected = false;
                selectedCard = null;
            }
            else
            {
                // 이전 선택 해제
                if (selectedCard != null)
                {
                    selectedCard.isSelected = false;
                }
                
                // 새 카드 선택
                selectedCard = card;
                selectedCard.isSelected = true;
            }
            
            RearrangeHand();
        }
        
        public void PlayCardToSlot(int slotIndex)
        {
            if (selectedCard == null || cardSlots == null || slotIndex >= cardSlots.Length)
                return;
            
            StartCoroutine(PlayCardAnimation(selectedCard, cardSlots[slotIndex]));
        }
        
        IEnumerator PlayCardAnimation(CardInHand card, Transform targetSlot)
        {
            // 손패에서 제거
            cardsInHand.Remove(card);
            selectedCard = null;
            RearrangeHand();
            
            // 슬롯으로 이동 애니메이션
            float elapsed = 0f;
            float duration = 0.5f;
            Vector3 startPos = card.rectTransform.position;
            Quaternion startRot = card.rectTransform.rotation;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = t * t * (3f - 2f * t); // Smooth step
                
                card.rectTransform.position = Vector3.Lerp(startPos, targetSlot.position, t);
                card.rectTransform.rotation = Quaternion.Lerp(startRot, Quaternion.identity, t);
                card.rectTransform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 0.8f, t);
                
                yield return null;
            }
            
            // 슬롯에 배치
            card.rectTransform.SetParent(targetSlot);
            card.rectTransform.anchoredPosition = Vector2.zero;
        }
        
        public void DiscardCard(CardInHand card)
        {
            if (card == null) return;
            
            StartCoroutine(DiscardAnimation(card));
        }
        
        IEnumerator DiscardAnimation(CardInHand card)
        {
            cardsInHand.Remove(card);
            if (selectedCard == card) selectedCard = null;
            RearrangeHand();
            
            // 버림 애니메이션
            float elapsed = 0f;
            float duration = 0.3f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                card.rectTransform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, t);
                card.rectTransform.Rotate(0, 0, 360f * Time.deltaTime);
                
                yield return null;
            }
            
            Destroy(card.gameObject);
        }
    }
}