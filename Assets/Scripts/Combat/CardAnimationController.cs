// Version: v264 - Card Animation Controller (Renamed from CardAnimator)
using UnityEngine;
using System.Collections;

namespace Sproject
{
    /// <summary>
    /// 카드 애니메이션 컨트롤러
    /// CardHouse의 Seeker 시스템을 참고한 부드러운 애니메이션 구현
    /// </summary>
    public class CardAnimationController : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float positionSpeed = 8f;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private float scaleSpeed = 12f;
        
        [Header("Target Values")]
        private Vector3 targetPosition;
        private Quaternion targetRotation;
        private Vector3 targetScale = Vector3.one;
        
        [Header("State")]
        private bool isAnimating = false;
        private bool isHovering = false;
        
        // 애니메이션 완료 콜백
        public System.Action OnAnimationComplete;
        
        private void Awake()
        {
            targetPosition = transform.position;
            targetRotation = transform.rotation;
            targetScale = transform.localScale;
        }
        
        private void Update()
        {
            if (!isAnimating) return;
            
            // Exponential decay 방식
            bool positionReached = AnimatePosition();
            bool rotationReached = AnimateRotation();
            bool scaleReached = AnimateScale();
            
            // 모든 애니메이션 완료 체크
            if (positionReached && rotationReached && scaleReached)
            {
                isAnimating = false;
                OnAnimationComplete?.Invoke();
                OnAnimationComplete = null;
            }
        }
        
        private bool AnimatePosition()
        {
            Vector3 delta = targetPosition - transform.position;
            if (delta.magnitude < 0.01f)
            {
                transform.position = targetPosition;
                return true;
            }
            
            transform.position += delta * positionSpeed * Time.deltaTime;
            return false;
        }
        
        private bool AnimateRotation()
        {
            float angle = Quaternion.Angle(transform.rotation, targetRotation);
            if (angle < 0.1f)
            {
                transform.rotation = targetRotation;
                return true;
            }
            
            transform.rotation = Quaternion.Slerp(
                transform.rotation, 
                targetRotation, 
                rotationSpeed * Time.deltaTime
            );
            return false;
        }
        
        private bool AnimateScale()
        {
            Vector3 delta = targetScale - transform.localScale;
            if (delta.magnitude < 0.01f)
            {
                transform.localScale = targetScale;
                return true;
            }
            
            transform.localScale += delta * scaleSpeed * Time.deltaTime;
            return false;
        }
        
        // Public API
        public void MoveTo(Vector3 position, float duration = 0f)
        {
            targetPosition = position;
            isAnimating = true;
            
            if (duration > 0)
            {
                positionSpeed = 1f / duration;
            }
        }
        
        public void RotateTo(Quaternion rotation, float duration = 0f)
        {
            targetRotation = rotation;
            isAnimating = true;
            
            if (duration > 0)
            {
                rotationSpeed = 1f / duration;
            }
        }
        
        public void ScaleTo(Vector3 scale, float duration = 0f)
        {
            targetScale = scale;
            isAnimating = true;
            
            if (duration > 0)
            {
                scaleSpeed = 1f / duration;
            }
        }
        
        // 호버 효과
        public void SetHover(bool hover)
        {
            isHovering = hover;
            if (hover)
            {
                ScaleTo(Vector3.one * 1.1f, 0.2f);
                // Y 위치 살짝 올리기
                Vector3 pos = targetPosition;
                pos.y += 20f;
                MoveTo(pos, 0.2f);
            }
            else
            {
                ScaleTo(Vector3.one, 0.2f);
                // 원래 위치로
                Vector3 pos = targetPosition;
                pos.y -= 20f;
                MoveTo(pos, 0.2f);
            }
        }
        
        // 뒤집기 애니메이션
        public void FlipCard(bool faceUp, System.Action onFlipMiddle = null)
        {
            StartCoroutine(FlipCoroutine(faceUp, onFlipMiddle));
        }
        
        private IEnumerator FlipCoroutine(bool faceUp, System.Action onFlipMiddle)
        {
            // Y축 회전으로 뒤집기
            float startRotY = faceUp ? 180f : 0f;
            float endRotY = faceUp ? 0f : 180f;
            
            float elapsed = 0f;
            float duration = 0.3f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // 중간 지점에서 콜백
                if (t >= 0.5f && onFlipMiddle != null)
                {
                    onFlipMiddle.Invoke();
                    onFlipMiddle = null;
                }
                
                float rotY = Mathf.Lerp(startRotY, endRotY, t);
                transform.rotation = Quaternion.Euler(0, rotY, 0);
                
                yield return null;
            }
            
            transform.rotation = Quaternion.Euler(0, endRotY, 0);
        }
        
        // 흔들기 효과 (피격 시)
        public void Shake(float intensity = 10f, float duration = 0.3f)
        {
            StartCoroutine(ShakeCoroutine(intensity, duration));
        }
        
        private IEnumerator ShakeCoroutine(float intensity, float duration)
        {
            Vector3 originalPos = transform.position;
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float strength = Mathf.Lerp(intensity, 0, elapsed / duration);
                
                transform.position = originalPos + new Vector3(
                    Random.Range(-1f, 1f) * strength,
                    Random.Range(-1f, 1f) * strength * 0.5f,
                    0
                );
                
                yield return null;
            }
            
            transform.position = originalPos;
        }
        
        // 펄스 효과 (강조)
        public void Pulse(float scale = 1.2f, float duration = 0.5f)
        {
            StartCoroutine(PulseCoroutine(scale, duration));
        }
        
        private IEnumerator PulseCoroutine(float maxScale, float duration)
        {
            Vector3 originalScale = transform.localScale;
            float elapsed = 0f;
            
            // 커지기
            while (elapsed < duration * 0.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration * 0.5f);
                transform.localScale = Vector3.Lerp(originalScale, originalScale * maxScale, t);
                yield return null;
            }
            
            // 작아지기
            elapsed = 0f;
            while (elapsed < duration * 0.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration * 0.5f);
                transform.localScale = Vector3.Lerp(originalScale * maxScale, originalScale, t);
                yield return null;
            }
            
            transform.localScale = originalScale;
        }
        
        // 즉시 위치 설정 (애니메이션 없이)
        public void SetPositionInstant(Vector3 position)
        {
            transform.position = position;
            targetPosition = position;
        }
        
        // 즉시 회전 설정
        public void SetRotationInstant(Quaternion rotation)
        {
            transform.rotation = rotation;
            targetRotation = rotation;
        }
        
        // 즉시 크기 설정
        public void SetScaleInstant(Vector3 scale)
        {
            transform.localScale = scale;
            targetScale = scale;
        }
    }
}
