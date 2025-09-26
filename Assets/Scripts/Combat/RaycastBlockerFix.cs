// Version: v209 - Raycast Blocker Fix
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace Sproject
{
    /// <summary>
    /// ?�투 UI ?�이캐스??차단 문제�??�결?�는 매니?�
    /// </summary>
    public class RaycastBlockerFix : MonoBehaviour
    {
        private static RaycastBlockerFix instance;
        public static RaycastBlockerFix Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("RaycastBlockerFix");
                    instance = go.AddComponent<RaycastBlockerFix>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }
        
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }
        
        /// <summary>
        /// 모든 ?�이캐스??차단 문제 ?�결
        /// </summary>
        public void FixAllBlockers()
        {
            Debug.Log("[v209] === Starting Raycast Blocker Fix ===");
            
            // 1. EventSystem ?�인
            if (EventSystem.current == null)
            {
                Debug.LogError("[v209] No EventSystem found! Creating one...");
                var eventSystemGO = new GameObject("EventSystem");
                eventSystemGO.AddComponent<EventSystem>();
                eventSystemGO.AddComponent<StandaloneInputModule>();
            }
            
            // 2. Canvas?�의 GraphicRaycaster ?�인
            var canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var canvas in canvases)
            {
                if (canvas.GetComponent<GraphicRaycaster>() == null)
                {
                    canvas.gameObject.AddComponent<GraphicRaycaster>();
                    Debug.Log($"[v209] Added GraphicRaycaster to {canvas.name}");
                }
            }
            
            // 3. 모든 UI ?�소 검??�??�정
            var allImages = FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var allTexts = FindObjectsOfType<TMPro.TextMeshProUGUI>(true);
            
            int fixedImages = 0;
            int fixedTexts = 0;
            
            // 차단?�야 ???�브?�트 ?�름 ?�턴
            string[] blockPatterns = {
                "Background", "BG", "Panel", "Mask", "Fill", 
                "Overlay", "Backdrop", "Shadow", "Glow", "Frame"
            };
            
            // ?�릭 가?�해????컴포?�트
            System.Type[] interactableTypes = {
                typeof(Button), typeof(CardView), typeof(CardSlot),
                typeof(CardDragHandler), typeof(IPointerClickHandler)
            };
            
            // Image 처리
            foreach (var img in allImages)
            {
                bool shouldBeInteractable = false;
                
                // ?�터?�션 가?�한 컴포?�트 체크
                foreach (var type in interactableTypes)
                {
                    if (img.GetComponent(type) != null)
                    {
                        shouldBeInteractable = true;
                        break;
                    }
                }
                
                // 차단 ?�턴 체크
                bool isBlocker = false;
                foreach (var pattern in blockPatterns)
                {
                    if (img.name.Contains(pattern))
                    {
                        isBlocker = true;
                        break;
                    }
                }
                
                // IntroPanel ?�별 처리
                if (img.name == "IntroPanel" || img.transform.parent?.name == "CombatIntro")
                {
                    if (img.raycastTarget)
                    {
                        img.raycastTarget = false;
                        fixedImages++;
                        Debug.Log($"[v209] Disabled raycast on IntroPanel child: {img.name}");
                    }
                }
                // 차단?�이면서 ?�터?�션 불�??�한 경우
                else if (isBlocker && !shouldBeInteractable)
                {
                    if (img.raycastTarget)
                    {
                        img.raycastTarget = false;
                        fixedImages++;
                        Debug.Log($"[v209] Disabled raycast on blocker: {img.name}");
                    }
                }
                // ?�터?�션 가?�해???�는??raycast가 꺼져?�는 경우
                else if (shouldBeInteractable && !img.raycastTarget)
                {
                    img.raycastTarget = true;
                    fixedImages++;
                    Debug.Log($"[v209] Enabled raycast on interactable: {img.name}");
                }
            }
            
            // Text 처리 (?�부�?raycast 불필??
            foreach (var txt in allTexts)
            {
                // 버튼???�식 ?�스?�는 raycast 불필??                if (txt.GetComponentInParent<Button>() != null)
                {
                    if (txt.raycastTarget)
                    {
                        txt.raycastTarget = false;
                        fixedTexts++;
                    }
                }
                // ?�반 ?�스?�도 raycast 불필??                else if (txt.raycastTarget)
                {
                    txt.raycastTarget = false;
                    fixedTexts++;
                }
            }
            
            // 4. DragLayer ?�인
            var dragLayer = GameObject.Find("DragLayerCanvas");
            if (dragLayer != null)
            {
                var dragCanvas = dragLayer.GetComponent<Canvas>();
                if (dragCanvas != null)
                {
                    dragCanvas.sortingOrder = 9999;
                    Debug.Log("[v209] DragLayer sorting order set to 9999");
                }
            }
            
            // 5. CombatPanel ?�성???�인
            var combatPanel = GameObject.Find("CombatPanel");
            if (combatPanel != null && !combatPanel.activeInHierarchy)
            {
                combatPanel.SetActive(true);
                Debug.Log("[v209] CombatPanel activated");
            }
            
            Debug.Log($"[v209] === Fix Complete ===");
            Debug.Log($"[v209] Fixed {fixedImages} images, {fixedTexts} texts");
            Debug.Log($"[v209] Total canvases: {canvases.Length}");
            
            // 6. ?�재 마우???�치 ?�스??            TestCurrentMousePosition();
        }
        
        /// <summary>
        /// ?�재 마우???�치???�이캐스???�스??        /// </summary>
        public void TestCurrentMousePosition()
        {
            if (EventSystem.current == null)
            {
                Debug.LogError("[v209] No EventSystem to test!");
                return;
            }
            
            var eventData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };
            
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            
            Debug.Log($"[v209] Mouse at {Input.mousePosition} hits {results.Count} objects:");
            foreach (var result in results)
            {
                var img = result.gameObject.GetComponent<Image>();
                var txt = result.gameObject.GetComponent<TMPro.TextMeshProUGUI>();
                var btn = result.gameObject.GetComponent<Button>();
                var card = result.gameObject.GetComponent<CardView>();
                var slot = result.gameObject.GetComponent<CardSlot>();
                
                string components = "";
                if (img != null) components += "IMG ";
                if (txt != null) components += "TXT ";
                if (btn != null) components += "BTN ";
                if (card != null) components += "CARD ";
                if (slot != null) components += "SLOT ";
                
                Debug.Log($"  - {result.gameObject.name} [{components}] depth={result.depth}");
            }
        }
        
        /// <summary>
        /// ?�정 ?�브?�트???�이캐스??강제 ?�성??        /// </summary>
        public void ForceEnableRaycast(string objectName)
        {
            var obj = GameObject.Find(objectName);
            if (obj != null)
            {
                var img = obj.GetComponent<Image>();
                if (img != null)
                {
                    img.raycastTarget = true;
                    Debug.Log($"[v209] Force enabled raycast on {objectName}");
                }
                
                // ?�식?�도 처리
                var childImages = obj.GetComponentsInChildren<Image>();
                foreach (var child in childImages)
                {
                    if (child.GetComponent<Button>() != null || 
                        child.GetComponent<CardView>() != null ||
                        child.GetComponent<CardSlot>() != null)
                    {
                        child.raycastTarget = true;
                    }
                }
            }
        }
    }
}