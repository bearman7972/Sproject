// Version: v231 - Card Animation System
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Sproject
{
    /// <summary>
    /// 카드 애니메이션을 담당하는 클래스
    /// 호버, 드로우, 플레이, 충돌 등 다양한 애니메이션 제공
    /// </summary>
    public static class CardAnimator
    {
        // 카드 드로우 애니메이션
        public static IEnumerator DrawCardAnimation(Transform card, Vector2 startPos, Vector2 endPos, float duration = 0.3f)
        {
            var rect = card.GetComponent<RectTransform>();
            var canvasGroup = card.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = card.gameObject.AddComponent<CanvasGroup>();
            
            rect.anchoredPosition = startPos;
            card.localScale = Vector3.zero;
            canvasGroup.alpha = 0;
            
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = EaseOutBack(t);
                
                rect.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
                card.localScale = Vector3.one * t;
                canvasGroup.alpha = t;
                
                yield return null;
            }
            
            rect.anchoredPosition = endPos;
            card.localScale = Vector3.one;
            canvasGroup.alpha = 1;
        }
        
        // 카드 호버 애니메이션
        public static IEnumerator HoverAnimation(Transform card, bool isHovering)
        {
            float targetScale = isHovering ? 1.15f : 1.0f;
            float targetY = isHovering ? 20f : 0f;
            float duration = 0.15f;
            
            var rect = card.GetComponent<RectTransform>();
            Vector2 startPos = rect.anchoredPosition;
            Vector2 targetPos = new Vector2(startPos.x, targetY);
            Vector3 startScale = card.localScale;
            
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = EaseOutQuad(t);
                
                card.localScale = Vector3.Lerp(startScale, Vector3.one * targetScale, t);
                if (isHovering)
                {
                    rect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                }
                
                yield return null;
            }
            
            card.localScale = Vector3.one * targetScale;
            if (isHovering)
                rect.anchoredPosition = targetPos;
        }
        
        // 카드 플레이 애니메이션 (슬롯으로 이동)
        public static IEnumerator PlayCardAnimation(Transform card, Transform targetSlot, float duration = 0.4f)
        {
            var cardRect = card.GetComponent<RectTransform>();
            var targetRect = targetSlot.GetComponent<RectTransform>();
            
            // 월드 좌표 계산
            Vector3 startWorldPos = card.position;
            Vector3 targetWorldPos = targetSlot.position;
            
            // 부모 변경
            card.SetParent(targetSlot, true);
            card.position = startWorldPos;
            
            // 회전 추가
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = EaseInOutQuad(t);
                
                // 위치 이동
                card.position = Vector3.Lerp(startWorldPos, targetWorldPos, t);
                
                // 회전 효과
                float rotation = Mathf.Sin(t * Mathf.PI) * 360f;
                card.localRotation = Quaternion.Euler(0, rotation, 0);
                
                // 크기 변화
                float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.2f;
                card.localScale = Vector3.one * scale;
                
                yield return null;
            }
            
            // 최종 위치 설정
            cardRect.anchoredPosition = Vector2.zero;
            card.localRotation = Quaternion.identity;
            card.localScale = Vector3.one;
        }
        
        // 카드 충돌 애니메이션
        public static IEnumerator CardClashAnimation(Transform playerCard, Transform monsterCard, float duration = 0.5f)
        {
            if (playerCard == null || monsterCard == null) yield break;
            
            var playerRect = playerCard.GetComponent<RectTransform>();
            var monsterRect = monsterCard.GetComponent<RectTransform>();
            
            Vector2 playerStart = playerRect.anchoredPosition;
            Vector2 monsterStart = monsterRect.anchoredPosition;
            
            // 중앙으로 돌진
            float elapsed = 0;
            while (elapsed < duration * 0.4f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration * 0.4f);
                t = EaseInQuad(t);
                
                playerRect.anchoredPosition = Vector2.Lerp(playerStart, Vector2.zero, t);
                monsterRect.anchoredPosition = Vector2.Lerp(monsterStart, Vector2.zero, t);
                
                yield return null;
            }
            
            // 충돌 효과 (흔들림)
            float shakeTime = 0.2f;
            float shakeIntensity = 10f;
            elapsed = 0;
            
            while (elapsed < shakeTime)
            {
                elapsed += Time.deltaTime;
                float shake = (1f - elapsed / shakeTime) * shakeIntensity;
                
                playerRect.anchoredPosition = Vector2.zero + Random.insideUnitCircle * shake;
                monsterRect.anchoredPosition = Vector2.zero + Random.insideUnitCircle * shake;
                
                yield return null;
            }
            
            // 원위치로 복귀
            elapsed = 0;
            while (elapsed < duration * 0.4f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration * 0.4f);
                t = EaseOutQuad(t);
                
                playerRect.anchoredPosition = Vector2.Lerp(Vector2.zero, playerStart, t);
                monsterRect.anchoredPosition = Vector2.Lerp(Vector2.zero, monsterStart, t);
                
                yield return null;
            }
            
            playerRect.anchoredPosition = playerStart;
            monsterRect.anchoredPosition = monsterStart;
        }
        
        // 크리티컬 이펙트 애니메이션
        public static IEnumerator CriticalEffectAnimation(Transform slot, Image indicator)
        {
            if (indicator == null) yield break;
            
            // 번개 효과
            float duration = 0.8f;
            float elapsed = 0;
            
            // 노란색 플래시
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // 펄스 효과
                float pulse = Mathf.Sin(t * Mathf.PI * 6f) * 0.5f + 0.5f;
                indicator.color = new Color(1f, 1f, 0f, pulse);
                
                // 크기 변화
                float scale = 1f + Mathf.Sin(t * Mathf.PI * 4f) * 0.3f;
                slot.localScale = Vector3.one * scale;
                
                yield return null;
            }
            
            indicator.color = new Color(1f, 1f, 0f, 0f);
            slot.localScale = Vector3.one;
        }
        
        // 데미지 숫자 표시 애니메이션
        public static IEnumerator ShowDamageNumber(Transform parent, int damage, bool isCritical = false)
        {
            var damageObj = new GameObject("DamageText");
            damageObj.transform.SetParent(parent, false);
            
            var rect = damageObj.AddComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(100, 50);
            
            var text = damageObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = damage.ToString();
            text.fontSize = isCritical ? 36 : 24;
            text.color = isCritical ? Color.yellow : Color.red;
            text.alignment = TextAnchor.MiddleCenter;
            text.fontStyle = isCritical ? FontStyle.Bold : FontStyle.Normal;
            
            var outline = damageObj.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(2, -2);
            
            // 위로 올라가며 사라지는 애니메이션
            float duration = 1f;
            float elapsed = 0;
            Vector2 startPos = rect.anchoredPosition;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // 위로 이동
                rect.anchoredPosition = startPos + Vector2.up * (t * 100f);
                
                // 페이드 아웃
                Color c = text.color;
                c.a = 1f - t;
                text.color = c;
                
                // 크기 변화
                float scale = 1f + t * 0.5f;
                damageObj.transform.localScale = Vector3.one * scale;
                
                yield return null;
            }
            
            GameObject.Destroy(damageObj);
        }
        
        // Easing Functions
        private static float EaseOutBack(float t)
        {
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }
        
        private static float EaseOutQuad(float t)
        {
            return 1f - (1f - t) * (1f - t);
        }
        
        private static float EaseInQuad(float t)
        {
            return t * t;
        }
        
        private static float EaseInOutQuad(float t)
        {
            return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
        }
    }
}
