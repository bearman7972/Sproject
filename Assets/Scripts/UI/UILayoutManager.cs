// Version: v7-layout
using UnityEngine;
using UnityEngine.UI;

namespace Sproject
{
    public class UILayoutManager : MonoBehaviour
    {
        // UI Layer depths
        public const int LAYER_BACKGROUND = 0;
        public const int LAYER_GAME_UI = 10;
        public const int LAYER_INVENTORY = 20;
        public const int LAYER_MERCHANT = 30;
        public const int LAYER_COMBAT = 40;
        public const int LAYER_POPUP = 50;
        public const int LAYER_SYSTEM = 100;
        
        private static UILayoutManager instance;
        public static UILayoutManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<UILayoutManager>();
                }
                return instance;
            }
        }
        
        void Awake()
        {
            instance = this;
        }
        
        public static void SetUILayer(GameObject uiObject, int layer)
        {
            if (uiObject == null) return;
            
            var canvas = uiObject.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = uiObject.AddComponent<Canvas>();
                uiObject.AddComponent<GraphicRaycaster>();
            }
            
            canvas.overrideSorting = true;
            canvas.sortingOrder = layer;
        }
        
        public static void EnsureCanvasGroup(GameObject uiObject)
        {
            if (uiObject.GetComponent<CanvasGroup>() == null)
            {
                uiObject.AddComponent<CanvasGroup>();
            }
        }
        
        public static void ShowUI(GameObject uiObject, int layer = -1)
        {
            if (uiObject == null) return;
            
            if (layer >= 0)
            {
                SetUILayer(uiObject, layer);
            }
            
            uiObject.SetActive(true);
        }
        
        public static void HideUI(GameObject uiObject)
        {
            if (uiObject != null)
                uiObject.SetActive(false);
        }
        
        public static void EnsureNonOverlapping(RectTransform rect1, RectTransform rect2)
        {
            if (rect1 == null || rect2 == null) return;
            
            // Get world corners
            Vector3[] corners1 = new Vector3[4];
            Vector3[] corners2 = new Vector3[4];
            rect1.GetWorldCorners(corners1);
            rect2.GetWorldCorners(corners2);
            
            // Check overlap
            bool overlaps = !(corners1[2].x < corners2[0].x || 
                            corners2[2].x < corners1[0].x || 
                            corners1[2].y < corners2[0].y || 
                            corners2[2].y < corners1[0].y);
            
            if (overlaps)
            {
                // Move rect2 to the right of rect1
                float offset = corners1[2].x - corners2[0].x + 20;
                rect2.position = new Vector3(rect2.position.x + offset, rect2.position.y, rect2.position.z);
            }
        }
        
        // Standard UI sizes for consistency
        public static class StandardSizes
        {
            public static readonly Vector2 PopupSize = new Vector2(400, 300);
            public static readonly Vector2 InventorySize = new Vector2(450, 600);
            public static readonly Vector2 MerchantSize = new Vector2(800, 600);
            public static readonly Vector2 CombatSize = new Vector2(900, 650);
            public static readonly Vector2 ButtonSize = new Vector2(150, 40);
            public static readonly Vector2 ItemSlotSize = new Vector2(60, 60);
        }
        
        // Standard positions (anchor-based)
        public static class StandardPositions
        {
            public static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
            public static readonly Vector2 TopRight = new Vector2(0.85f, 0.85f);
            public static readonly Vector2 TopLeft = new Vector2(0.15f, 0.85f);
            public static readonly Vector2 BottomCenter = new Vector2(0.5f, 0.15f);
            public static readonly Vector2 RightPanel = new Vector2(0.75f, 0.5f);
            public static readonly Vector2 LeftPanel = new Vector2(0.25f, 0.5f);
        }
        
        public static void ApplyStandardLayout(GameObject panel, string layoutType)
        {
            var rect = panel.GetComponent<RectTransform>();
            if (rect == null) return;
            
            switch(layoutType.ToLower())
            {
                case "popup":
                    rect.anchorMin = new Vector2(0.3f, 0.35f);
                    rect.anchorMax = new Vector2(0.7f, 0.65f);
                    break;
                    
                case "inventory":
                    rect.anchorMin = new Vector2(0.6f, 0.1f);
                    rect.anchorMax = new Vector2(0.95f, 0.9f);
                    break;
                    
                case "merchant":
                    rect.anchorMin = new Vector2(0.1f, 0.1f);
                    rect.anchorMax = new Vector2(0.9f, 0.9f);
                    break;
                    
                case "combat":
                    rect.anchorMin = new Vector2(0.05f, 0.05f);
                    rect.anchorMax = new Vector2(0.95f, 0.95f);
                    break;
                    
                case "fullscreen":
                    rect.anchorMin = Vector2.zero;
                    rect.anchorMax = Vector2.one;
                    break;
            }
            
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}