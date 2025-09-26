// Version: v153 - CardCombat Animations
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Sproject
{
    public class CardAnimations : MonoBehaviour
    {
        [Header("Animation Settings")]
        public float cardMoveSpeed = 8f;
        public float cardRotateSpeed = 10f;
        public float impactShakeDuration = 0.3f;
        public float impactShakeIntensity = 10f;
        
        // 카드 충돌 애니메이션
        public IEnumerator PlayCardCollision(GameObject playerCard, GameObject monsterCard, CardCombatSystem.CombatResult result)
        {
            if (playerCard == null || monsterCard == null)
                yield break;
            
            Vector3 playerStart = playerCard.transform.position;
            Vector3 monsterStart = monsterCard.transform.position;
            Vector3 centerPoint = (playerStart + monsterStart) / 2;
            
            // 카드들이 중앙으로 이동
            float moveTime = 0.5f;
            float elapsed = 0;
            
            while (elapsed < moveTime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / moveTime;
                
                playerCard.transform.position = Vector3.Lerp(playerStart, centerPoint + Vector3.left * 50, t);
                monsterCard.transform.position = Vector3.Lerp(monsterStart, centerPoint + Vector3.right * 50, t);
                
                // 회전 효과
                playerCard.transform.rotation = Quaternion.Euler(0, 0, Mathf.Sin(t * Mathf.PI) * 15);
                monsterCard.transform.rotation = Quaternion.Euler(0, 0, -Mathf.Sin(t * Mathf.PI) * 15);
                
                yield return null;
            }
            
            // 충돌 효과
            yield return PlayImpactEffect(centerPoint, result);
            
            // 결과에 따른 애니메이션
            switch (result)
            {
                case CardCombatSystem.CombatResult.PlayerWin:
                    yield return PlayVictoryAnimation(playerCard, monsterCard);
                    break;
                case CardCombatSystem.CombatResult.MonsterWin:
                    yield return PlayDefeatAnimation(playerCard, monsterCard);
                    break;
                case CardCombatSystem.CombatResult.Draw:
                    yield return PlayDrawAnimation(playerCard, monsterCard);
                    break;
                case CardCombatSystem.CombatResult.Evaded:
                    yield return PlayEvadeAnimation(playerCard, monsterCard);
                    break;
                case CardCombatSystem.CombatResult.Blocked:
                    yield return PlayBlockAnimation(playerCard, monsterCard);
                    break;
            }
            
            // 카드 페이드 아웃
            yield return FadeOutCards(playerCard, monsterCard);
        }
        
        // 충돌 임팩트 효과
        IEnumerator PlayImpactEffect(Vector3 position, CardCombatSystem.CombatResult result)
        {
            // 충돌 파티클 (간단한 이미지 애니메이션으로 대체)
            GameObject impact = new GameObject("Impact");
            impact.transform.SetParent(transform, false);
            impact.transform.position = position;
            
            var image = impact.AddComponent<Image>();
            image.sprite = null; // 실제로는 충돌 스프라이트 사용
            image.color = GetImpactColor(result);
            
            var rect = impact.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100, 100);
            
            // 확대 & 페이드 아웃
            float duration = 0.3f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                rect.localScale = Vector3.one * (1 + t * 2);
                image.color = new Color(image.color.r, image.color.g, image.color.b, 1 - t);
                
                yield return null;
            }
            
            Destroy(impact);
            
            // 화면 흔들기
            if (result == CardCombatSystem.CombatResult.PlayerWin || result == CardCombatSystem.CombatResult.MonsterWin)
            {
                yield return ScreenShake(impactShakeDuration, impactShakeIntensity);
            }
        }
        
        // 색상 결정
        Color GetImpactColor(CardCombatSystem.CombatResult result)
        {
            switch (result)
            {
                case CardCombatSystem.CombatResult.PlayerWin:
                    return Color.green;
                case CardCombatSystem.CombatResult.MonsterWin:
                    return Color.red;
                case CardCombatSystem.CombatResult.Draw:
                    return Color.yellow;
                case CardCombatSystem.CombatResult.Evaded:
                    return Color.cyan;
                case CardCombatSystem.CombatResult.Blocked:
                    return Color.blue;
                default:
                    return Color.white;
            }
        }
        
        // 승리 애니메이션
        IEnumerator PlayVictoryAnimation(GameObject playerCard, GameObject monsterCard)
        {
            // 플레이어 카드는 위로, 몬스터 카드는 아래로
            float duration = 0.5f;
            float elapsed = 0;
            
            Vector3 playerStart = playerCard.transform.position;
            Vector3 monsterStart = monsterCard.transform.position;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                playerCard.transform.position = playerStart + Vector3.up * (t * 100);
                monsterCard.transform.position = monsterStart + Vector3.down * (t * 200);
                monsterCard.transform.rotation = Quaternion.Euler(0, 0, t * 180);
                
                yield return null;
            }
        }
        
        // 패배 애니메이션
        IEnumerator PlayDefeatAnimation(GameObject playerCard, GameObject monsterCard)
        {
            // 반대로
            float duration = 0.5f;
            float elapsed = 0;
            
            Vector3 playerStart = playerCard.transform.position;
            Vector3 monsterStart = monsterCard.transform.position;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                playerCard.transform.position = playerStart + Vector3.down * (t * 200);
                playerCard.transform.rotation = Quaternion.Euler(0, 0, t * 180);
                monsterCard.transform.position = monsterStart + Vector3.up * (t * 100);
                
                yield return null;
            }
        }
        
        // 무승부 애니메이션
        IEnumerator PlayDrawAnimation(GameObject playerCard, GameObject monsterCard)
        {
            // 양쪽으로 튕겨나감
            float duration = 0.3f;
            float elapsed = 0;
            
            Vector3 playerStart = playerCard.transform.position;
            Vector3 monsterStart = monsterCard.transform.position;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                playerCard.transform.position = playerStart + Vector3.left * (t * 150);
                monsterCard.transform.position = monsterStart + Vector3.right * (t * 150);
                
                // 진동 효과
                float shake = Mathf.Sin(t * Mathf.PI * 8) * 5;
                playerCard.transform.position += Vector3.up * shake;
                monsterCard.transform.position += Vector3.up * shake;
                
                yield return null;
            }
        }
        
        // 회피 애니메이션
        IEnumerator PlayEvadeAnimation(GameObject playerCard, GameObject monsterCard)
        {
            // 한쪽이 빠르게 옆으로 피함
            float duration = 0.3f;
            float elapsed = 0;
            
            Vector3 evaderStart = playerCard.transform.position;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // 지그재그 회피 동작
                float dodge = Mathf.Sin(t * Mathf.PI * 2) * 100;
                playerCard.transform.position = evaderStart + Vector3.right * dodge;
                
                yield return null;
            }
        }
        
        // 방어 애니메이션
        IEnumerator PlayBlockAnimation(GameObject playerCard, GameObject monsterCard)
        {
            // 방어 카드가 앞으로 나와서 막음
            float duration = 0.3f;
            float elapsed = 0;
            
            Vector3 defenderStart = monsterCard.transform.position;
            
            // 방어 이펙트 생성
            GameObject shield = new GameObject("Shield");
            shield.transform.SetParent(monsterCard.transform, false);
            var shieldImage = shield.AddComponent<Image>();
            shieldImage.color = new Color(0, 0.5f, 1, 0.5f);
            var shieldRect = shield.GetComponent<RectTransform>();
            shieldRect.sizeDelta = new Vector2(120, 120);
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // 방어 카드 진동
                float vibrate = Mathf.Sin(t * Mathf.PI * 20) * 2;
                monsterCard.transform.position = defenderStart + Vector3.right * vibrate;
                
                // 방패 회전
                shieldRect.rotation = Quaternion.Euler(0, 0, t * 360);
                
                yield return null;
            }
            
            Destroy(shield);
        }
        
        // 카드 페이드 아웃
        IEnumerator FadeOutCards(GameObject card1, GameObject card2)
        {
            var image1 = card1?.GetComponent<Image>();
            var image2 = card2?.GetComponent<Image>();
            
            if (image1 == null && image2 == null)
                yield break;
            
            float duration = 0.5f;
            float elapsed = 0;
            
            Color color1 = image1 ? image1.color : Color.white;
            Color color2 = image2 ? image2.color : Color.white;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                if (image1 != null)
                    image1.color = new Color(color1.r, color1.g, color1.b, 1 - t);
                if (image2 != null)
                    image2.color = new Color(color2.r, color2.g, color2.b, 1 - t);
                
                yield return null;
            }
        }
        
        // 화면 흔들기
        IEnumerator ScreenShake(float duration, float intensity)
        {
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
                yield break;
            
            Vector3 originalPos = canvas.transform.position;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                
                float x = Random.Range(-1f, 1f) * intensity;
                float y = Random.Range(-1f, 1f) * intensity;
                
                canvas.transform.position = originalPos + new Vector3(x, y, 0);
                
                yield return null;
            }
            
            canvas.transform.position = originalPos;
        }
        
        // 카드 뽑기 애니메이션
        public IEnumerator DrawCardAnimation(GameObject card, Vector3 targetPosition)
        {
            if (card == null)
                yield break;
            
            // 시작 위치 (화면 아래)
            Vector3 startPos = targetPosition + Vector3.down * 300;
            card.transform.position = startPos;
            
            // 크기 시작
            card.transform.localScale = Vector3.zero;
            
            float duration = 0.5f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // 이징 커브
                float eased = 1 - Mathf.Pow(1 - t, 3);
                
                card.transform.position = Vector3.Lerp(startPos, targetPosition, eased);
                card.transform.localScale = Vector3.one * eased;
                card.transform.rotation = Quaternion.Euler(0, 0, (1 - eased) * 180);
                
                yield return null;
            }
            
            card.transform.position = targetPosition;
            card.transform.localScale = Vector3.one;
            card.transform.rotation = Quaternion.identity;
        }
        
        // 크리티컬 슬롯 강조
        public IEnumerator HighlightCriticalSlot(GameObject criticalSlot)
        {
            if (criticalSlot == null)
                yield break;
            
            var image = criticalSlot.GetComponent<Image>();
            if (image == null)
                yield break;
            
            Color originalColor = image.color;
            
            // 펄스 효과
            float duration = 2f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                float pulse = Mathf.Sin(t * Mathf.PI * 4) * 0.5f + 0.5f;
                image.color = Color.Lerp(originalColor, Color.yellow, pulse * 0.5f);
                
                yield return null;
            }
            
            image.color = originalColor;
        }
    }
}
