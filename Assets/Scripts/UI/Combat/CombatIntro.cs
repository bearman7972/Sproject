// Version: v150 - Combat Intro Animation
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Sproject
{
    /// <summary>
    /// 전투 시작 시 FIGHT! 연출을 담당하는 컴포넌트
    /// 기획: "등장 연출을 2초정도 재생 후 전투 시작"
    /// </summary>
    public class CombatIntro : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private GameObject introPanel;
        [SerializeField] private TextMeshProUGUI fightText;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image backgroundImage;
        
        [Header("Animation Settings")]
        [SerializeField] private float introDuration = 2f;
        [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField] private AnimationCurve alphaCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField] private float maxScale = 3f;
        
        [Header("Effects")]
        [SerializeField] private bool useShake = true;
        [SerializeField] private float shakeIntensity = 10f;
        [SerializeField] private Color fightTextColor = Color.red;
        
        private bool isPlaying = false;
        private Coroutine currentAnimation;
        
        private void Awake()
        {
            // 초기 설정
            if (introPanel != null)
            {
                introPanel.SetActive(false);
                
                // v165: raycastTarget 비활성화로 입력 차단 방지
                var graphics = introPanel.GetComponentsInChildren<Graphic>(true);
                foreach (var graphic in graphics)
                {
                    graphic.raycastTarget = false;
                }
            }
                
            if (fightText != null)
            {
                fightText.text = "FIGHT!";
                fightText.color = fightTextColor;
                // v165: 텍스트도 raycastTarget 비활성화
                fightText.raycastTarget = false;
            }
            
            if (backgroundImage != null)
            {
                // v165: 배경 이미지도 raycastTarget 비활성화
                backgroundImage.raycastTarget = false;
            }
            
            if (canvasGroup == null && introPanel != null)
                canvasGroup = introPanel.GetComponent<CanvasGroup>();
        }
        
        /// <summary>
        /// 전투 시작 연출 재생
        /// </summary>
        public void PlayIntro(System.Action onComplete = null)
        {
            if (isPlaying) return;
            
            if (currentAnimation != null)
                StopCoroutine(currentAnimation);
                
            currentAnimation = StartCoroutine(PlayIntroAnimation(onComplete));
        }
        
        /// <summary>
        /// 연출 즉시 중단
        /// </summary>
        public void StopIntro()
        {
            if (currentAnimation != null)
            {
                StopCoroutine(currentAnimation);
                currentAnimation = null;
            }
            
            isPlaying = false;
            
            if (introPanel != null)
                introPanel.SetActive(false);
        }
        
        private IEnumerator PlayIntroAnimation(System.Action onComplete)
        {
            isPlaying = true;
            
            // UI 준비
            if (introPanel != null)
                introPanel.SetActive(true);
                
            if (canvasGroup != null)
                canvasGroup.alpha = 0f;
                
            if (fightText != null)
                fightText.transform.localScale = Vector3.zero;
            
            float elapsed = 0f;
            Vector3 originalTextPos = fightText != null ? fightText.transform.localPosition : Vector3.zero;
            
            // 애니메이션 루프
            while (elapsed < introDuration)
            {
                float t = elapsed / introDuration;
                
                // 배경 페이드
                if (canvasGroup != null)
                {
                    float alpha = alphaCurve.Evaluate(t);
                    canvasGroup.alpha = alpha;
                }
                
                // 텍스트 스케일 애니메이션
                if (fightText != null)
                {
                    float scale = scaleCurve.Evaluate(t) * maxScale;
                    fightText.transform.localScale = Vector3.one * scale;
                    
                    // 흔들림 효과
                    if (useShake && t > 0.3f && t < 0.7f)
                    {
                        float shakeX = Random.Range(-shakeIntensity, shakeIntensity);
                        float shakeY = Random.Range(-shakeIntensity, shakeIntensity);
                        fightText.transform.localPosition = originalTextPos + new Vector3(shakeX, shakeY, 0);
                    }
                    else
                    {
                        fightText.transform.localPosition = originalTextPos;
                    }
                    
                    // 색상 펄스 효과
                    if (t > 0.4f && t < 0.6f)
                    {
                        float pulse = Mathf.Sin(elapsed * 20f) * 0.5f + 0.5f;
                        fightText.color = Color.Lerp(fightTextColor, Color.white, pulse * 0.5f);
                    }
                }
                
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            // 종료 처리
            if (introPanel != null)
            {
                introPanel.SetActive(false);
                
                // v165: 혹시 모를 차단 완전 해제
                var parentCombatIntro = GameObject.Find("CombatIntro");
                if (parentCombatIntro != null)
                {
                    parentCombatIntro.SetActive(false);
                }
            }
                
            isPlaying = false;
            currentAnimation = null;
            
            // v165: 완료 로그
            Debug.Log("[v165] CombatIntro complete and disabled");
            
            // 콜백 실행
            onComplete?.Invoke();
        }
        
        /// <summary>
        /// 테스트용 메서드 - Inspector에서 호출 가능
        /// </summary>
        [ContextMenu("Test Intro")]
        public void TestIntro()
        {
            PlayIntro(() => Debug.Log("Combat Intro Complete!"));
        }
    }
}