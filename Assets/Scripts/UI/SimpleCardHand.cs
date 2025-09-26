// Version: v106
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

namespace Sproject
{
    // 간단한 부채꼴 카드 매니저
    public class SimpleCardHand : MonoBehaviour
    {
        [Header("Layout")]
        public float fanRadius = 400f;
        public float fanAngle = 5f; // 카드당 각도
        public float maxFanAngle = 30f;
        
        [Header("Animation")]  
        public float animSpeed = 10f;
        public float hoverRaise = 30f;
        public float hoverScale = 1.15f;
        
        private List<GameObject> cards = new List<GameObject>();
        private GameObject hoveredCard;
        
        void Start()
        {
            StartCoroutine(TestCards());
        }
        
        IEnumerator TestCards()
        {
            yield return new WaitForSeconds(0.5f);
            
            // 테스트 카드 5장 생성
            for (int i = 0; i < 5; i++)
            {
                CreateCard($"Card_{i}");
                yield return new WaitForSeconds(0.1f);
            }
        }
        
        void CreateCard(string cardName)
        {
            // UI 카드 생성
            GameObject card = new GameObject(cardName);
            card.transform.SetParent(transform);
            
            RectTransform rt = card.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(100, 140);
            rt.anchoredPosition = new Vector2(500, 0); // 시작 위치
            rt.localScale = Vector3.zero;
            
            // 카드 이미지
            Image img = card.AddComponent<Image>();
            img.color = new Color(Random.Range(0.5f, 1f), Random.Range(0.5f, 1f), Random.Range(0.3f, 0.7f));
            
            // 카드 추가
            cards.Add(card);
            
            // 애니메이션
            StartCoroutine(DrawCardAnimation(card));
            
            UpdateHandLayout();
        }
        
        IEnumerator DrawCardAnimation(GameObject card)
        {
            RectTransform rt = card.GetComponent<RectTransform>();
            Vector2 startPos = rt.anchoredPosition;
            Vector2 targetPos = GetCardPosition(cards.IndexOf(card));
            
            float elapsed = 0f;
            while (elapsed < 0.4f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.4f;
                
                // Ease out
                t = 1f - Mathf.Pow(1f - t, 3f);
                
                rt.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                rt.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
                
                yield return null;
            }
        }
        
        void UpdateHandLayout()
        {
            int count = cards.Count;
            if (count == 0) return;
            
            float totalAngle = Mathf.Min(fanAngle * (count - 1), maxFanAngle * 2);
            float startAngle = -totalAngle / 2f;
            
            for (int i = 0; i < count; i++)
            {
                if (cards[i] == null) continue;
                
                float angle = startAngle + (totalAngle / Mathf.Max(1, count - 1)) * i;
                if (count == 1) angle = 0;
                
                // 부채꼴 위치
                float rad = angle * Mathf.Deg2Rad;
                float x = Mathf.Sin(rad) * fanRadius;
                float y = -Mathf.Cos(rad) * fanRadius + fanRadius - 300;
                
                RectTransform rt = cards[i].GetComponent<RectTransform>();
                
                // 목표 위치/회전
                Vector2 targetPos = new Vector2(x, y);
                Quaternion targetRot = Quaternion.Euler(0, 0, -angle * 0.5f);
                Vector3 targetScale = Vector3.one;
                
                // 호버 체크
                if (cards[i] == hoveredCard)
                {
                    targetPos.y += hoverRaise;
                    targetScale *= hoverScale;
                }
                
                // 부드러운 이동
                StartCoroutine(SmoothMove(rt, targetPos, targetRot, targetScale));
                
                // Z순서
                cards[i].transform.SetSiblingIndex(i);
            }
        }
        
        IEnumerator SmoothMove(RectTransform rt, Vector2 targetPos, Quaternion targetRot, Vector3 targetScale)
        {
            float elapsed = 0;
            Vector2 startPos = rt.anchoredPosition;
            Quaternion startRot = rt.localRotation;
            Vector3 startScale = rt.localScale;
            
            while (elapsed < 0.3f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.3f;
                t = t * t * (3f - 2f * t); // Smooth step
                
                rt.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                rt.localRotation = Quaternion.Lerp(startRot, targetRot, t);
                rt.localScale = Vector3.Lerp(startScale, targetScale, t);
                
                yield return null;
            }
        }
        
        Vector2 GetCardPosition(int index)
        {
            int count = cards.Count;
            if (count == 0) return Vector2.zero;
            
            float totalAngle = Mathf.Min(fanAngle * (count - 1), maxFanAngle * 2);
            float startAngle = -totalAngle / 2f;
            float angle = startAngle + (totalAngle / Mathf.Max(1, count - 1)) * index;
            if (count == 1) angle = 0;
            
            float rad = angle * Mathf.Deg2Rad;
            float x = Mathf.Sin(rad) * fanRadius;
            float y = -Mathf.Cos(rad) * fanRadius + fanRadius - 300;
            
            return new Vector2(x, y);
        }
        
        void Update()
        {
            // 마우스 호버 체크
            GameObject newHover = null;
            
            foreach (var card in cards)
            {
                if (card == null) continue;
                
                RectTransform rt = card.GetComponent<RectTransform>();
                if (RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition))
                {
                    newHover = card;
                    break;
                }
            }
            
            if (newHover != hoveredCard)
            {
                hoveredCard = newHover;
                
                if (hoveredCard != null)
                    hoveredCard.transform.SetAsLastSibling();
                
                UpdateHandLayout();
            }
        }
    }
}