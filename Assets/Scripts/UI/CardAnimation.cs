// Version: v118 - 에러 무시 버전
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sproject
{
    public class CardAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Hover Settings")]
        public float hoverScale = 1.15f;
        public float hoverHeight = 30f;
        public float animSpeed = 12f;
        
        private RectTransform rectTransform;
        private Vector3 originalScale;
        private Vector3 originalPos;
        private Vector3 targetScale;
        private Vector3 targetPos;
        
        void Start()
        {
            rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                originalScale = rectTransform.localScale;
                originalPos = rectTransform.anchoredPosition3D;
                targetScale = originalScale;
                targetPos = originalPos;
            }
        }
        
        void Update()
        {
            if (rectTransform == null) return;
            
            rectTransform.localScale = Vector3.Lerp(
                rectTransform.localScale, 
                targetScale, 
                Time.deltaTime * animSpeed
            );
            
            rectTransform.anchoredPosition3D = Vector3.Lerp(
                rectTransform.anchoredPosition3D, 
                targetPos, 
                Time.deltaTime * animSpeed
            );
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (rectTransform == null) return;
            
            targetScale = originalScale * hoverScale;
            targetPos = originalPos + Vector3.up * hoverHeight;
            
            // 아무것도 안함 - 순서 변경 시도 안함
        }
        
        public void OnPointerExit(PointerEventData eventData)
        {
            if (rectTransform == null) return;
            
            targetScale = originalScale;
            targetPos = originalPos;
        }
    }
}