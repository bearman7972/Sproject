// Version: v165 - Dedicated Drag Layer System
using UnityEngine;
using UnityEngine.UI;

namespace Sproject
{
    /// <summary>
    /// ?œë˜ê·?ì¤‘ì¸ ì¹´ë“œë¥??œì‹œ?˜ê¸° ?„í•œ ?„ìš© ?ˆì´??ê´€ë¦¬ì
    /// </summary>
    public class DragLayerManager : MonoBehaviour
    {
        private static DragLayerManager instance;
        public static DragLayerManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<DragLayerManager>();
                    if (instance == null)
                    {
                        instance = CreateDragLayer();
                    }
                }
                return instance;
            }
        }
        
        private Canvas dragCanvas;
        private CanvasGroup canvasGroup;
        
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            
            SetupDragLayer();
        }
        
        void SetupDragLayer()
        {
            // Canvas ì»´í¬?ŒíŠ¸ ?¤ì •
            dragCanvas = GetComponent<Canvas>();
            if (dragCanvas == null)
            {
                dragCanvas = gameObject.AddComponent<Canvas>();
            }
            
            // ìµœìƒ???Œë”ë§??¤ì •
            dragCanvas.overrideSorting = true;
            dragCanvas.sortingOrder = 9999; // ìµœìƒ??            dragCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            // CanvasScaler ì¶”ê? (ë©”ì¸ Canvas?€ ?™ì¼?˜ê²Œ)
            var scaler = GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;
            }
            
            // GraphicRaycaster ì¶”ê?
            var raycaster = GetComponent<GraphicRaycaster>();
            if (raycaster == null)
            {
                raycaster = gameObject.AddComponent<GraphicRaycaster>();
            }
            
            // CanvasGroup ì¶”ê? (?ŒíŒŒ ì¡°ì •??
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            
            Debug.Log("[v165] DragLayer setup complete - sortingOrder: 9999");
        }
        
        /// <summary>
        /// DragLayer ?ì„± (?†ì„ ê²½ìš°)
        /// </summary>
        static DragLayerManager CreateDragLayer()
        {
            // ë©”ì¸ Canvas ì°¾ê¸°
            var mainCanvas = GameObject.Find("Canvas");
            if (mainCanvas == null)
            {
                mainCanvas = FindFirstObjectByType<Canvas>()?.gameObject;
            }
            
            // DragLayer GameObject ?ì„±
            var dragLayerObj = new GameObject("DragLayer");
            
            // ë©”ì¸ Canvas?€ ?™ì¼??ë¶€ëª¨ì— ë°°ì¹˜
            if (mainCanvas != null)
            {
                dragLayerObj.transform.SetParent(mainCanvas.transform.parent);
            }
            
            // RectTransform ?¤ì •
            var rect = dragLayerObj.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // DragLayerManager ì»´í¬?ŒíŠ¸ ì¶”ê?
            var manager = dragLayerObj.AddComponent<DragLayerManager>();
            
            Debug.Log("[v165] DragLayer created dynamically");
            return manager;
        }
        
        /// <summary>
        /// ì¹´ë“œë¥?DragLayerë¡??´ë™
        /// </summary>
        public void MoveCardToDragLayer(Transform card)
        {
            if (card == null) return;
            
            card.SetParent(transform);
            card.SetAsLastSibling();
            
            Debug.Log($"[v165] Card moved to DragLayer: {card.name}");
        }
        
        /// <summary>
        /// DragLayerê°€ ë¹„ì–´?ˆëŠ”ì§€ ?•ì¸
        /// </summary>
        public bool IsEmpty()
        {
            return transform.childCount == 0;
        }
        
        /// <summary>
        /// DragLayer ?•ë¦¬ (?ˆì „?¥ì¹˜)
        /// </summary>
        public void ClearDragLayer()
        {
            int childCount = transform.childCount;
            if (childCount > 0)
            {
                Debug.LogWarning($"[v165] DragLayer not empty! Clearing {childCount} orphaned objects");
                
                // ??ˆœ?¼ë¡œ ?œê±° (?¸ë±??ë³€ê²?ë°©ì?)
                for (int i = childCount - 1; i >= 0; i--)
                {
                    var child = transform.GetChild(i);
                    
                    // CardDragHandlerê°€ ?ˆìœ¼ë©??ìœ„ì¹˜ë¡œ
                    var dragHandler = child.GetComponent<CardDragHandler>();
                    if (dragHandler != null)
                    {
                        dragHandler.ForceReturnToHand();
                    }
                    else
                    {
                        // ?†ìœ¼ë©??? œ
                        Destroy(child.gameObject);
                    }
                }
            }
        }
        
        void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
        
        /// <summary>
        /// ?”ë²„ê·¸ìš© - DragLayer ?íƒœ ì¶œë ¥
        /// </summary>
        [ContextMenu("Debug DragLayer Status")]
        public void DebugStatus()
        {
            Debug.Log($"[v165] DragLayer Status:");
            Debug.Log($"  - Active: {gameObject.activeInHierarchy}");
            Debug.Log($"  - Child Count: {transform.childCount}");
            Debug.Log($"  - Sorting Order: {dragCanvas?.sortingOrder}");
            
            for (int i = 0; i < transform.childCount; i++)
            {
                Debug.Log($"  - Child {i}: {transform.GetChild(i).name}");
            }
        }
    }
}
