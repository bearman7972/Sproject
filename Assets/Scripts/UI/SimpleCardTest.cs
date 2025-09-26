// Version: v104
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sproject
{
    public class SimpleCardTest : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, 
                                  IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("Hover Animation")]
        public float hoverScale = 1.2f;
        public float hoverHeight = 0.5f;
        public float animSpeed = 8f;
        
        [Header("Drag Settings")]
        public float dragZ = -2f;
        
        private Vector3 originalScale;
        private Vector3 originalPos;
        private Vector3 targetScale;
        private Vector3 targetPos;
        private bool isHovering;
        private bool isDragging;
        private Camera mainCam;
        
        void Start()
        {
            originalScale = transform.localScale;
            originalPos = transform.position;
            targetScale = originalScale;
            targetPos = originalPos;
            mainCam = Camera.main;
            
            // Set sprite color for visibility
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite == null)
            {
                sr.color = new Color(0.8f, 0.6f, 0.4f, 1f);
            }
        }
        
        void Update()
        {
            // Smooth animation
            if (!isDragging)
            {
                transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * animSpeed);
                transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * animSpeed);
            }
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!isDragging)
            {
                isHovering = true;
                targetScale = originalScale * hoverScale;
                targetPos = originalPos + Vector3.up * hoverHeight;
                Debug.Log($"Card Hover Enter: {gameObject.name}");
            }
        }
        
        public void OnPointerExit(PointerEventData eventData)
        {
            if (!isDragging)
            {
                isHovering = false;
                targetScale = originalScale;
                targetPos = originalPos;
                Debug.Log($"Card Hover Exit: {gameObject.name}");
            }
        }
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
            Debug.Log($"Card Drag Start: {gameObject.name}");
        }
        
        public void OnDrag(PointerEventData eventData)
        {
            if (mainCam != null)
            {
                Vector3 worldPos = mainCam.ScreenToWorldPoint(
                    new Vector3(eventData.position.x, eventData.position.y, 10f));
                worldPos.z = dragZ;
                transform.position = worldPos;
            }
        }
        
        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
            
            // Check if dropped on a zone
            GameObject dropTarget = eventData.pointerCurrentRaycast.gameObject;
            if (dropTarget != null)
            {
                Debug.Log($"Card Dropped on: {dropTarget.name}");
                
                if (dropTarget.name.Contains("DropZone"))
                {
                    originalPos = dropTarget.transform.position;
                    targetPos = originalPos;
                }
                else if (dropTarget.name.Contains("HandZone"))
                {
                    originalPos = dropTarget.transform.position + Vector3.down * 0.5f;
                    targetPos = originalPos;
                }
                else
                {
                    targetPos = originalPos;
                }
            }
            else
            {
                targetPos = originalPos;
            }
            
            targetScale = originalScale;
        }
    }
}