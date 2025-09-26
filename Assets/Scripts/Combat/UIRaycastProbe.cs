// Version: v201 - UI Raycast Probe for Debugging
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sproject
{
    public class UIRaycastProbe : MonoBehaviour
    {
        public bool enabledProbe = true;
        public bool showAll = false; // Show all hits, not just top
        
        private GraphicRaycaster raycaster;
        private PointerEventData ped;
        private List<RaycastResult> hits = new List<RaycastResult>();
        private float lastLogTime = 0;
        
        void Awake()
        {
            raycaster = FindFirstObjectByType<GraphicRaycaster>();
            if (raycaster == null)
            {
                Debug.LogWarning("[UIProbe] No GraphicRaycaster found! Searching Canvas...");
                var canvas = FindFirstObjectByType<Canvas>();
                if (canvas != null)
                {
                    raycaster = canvas.GetComponent<GraphicRaycaster>();
                    if (raycaster == null)
                    {
                        raycaster = canvas.gameObject.AddComponent<GraphicRaycaster>();
                        Debug.Log("[UIProbe] Added GraphicRaycaster to Canvas");
                    }
                }
            }
        }
        
        void Update()
        {
            // Toggle probe with F1
            if (Input.GetKeyDown(KeyCode.F1))
            {
                enabledProbe = !enabledProbe;
                Debug.Log($"[UIProbe] Probe {(enabledProbe ? "ENABLED" : "DISABLED")}");
            }
            
            // Toggle show all with F2
            if (Input.GetKeyDown(KeyCode.F2))
            {
                showAll = !showAll;
                Debug.Log($"[UIProbe] Show all: {showAll}");
            }
            
            if (!enabledProbe || raycaster == null) return;
            
            // Only log every 0.5 seconds to reduce spam
            if (Time.time - lastLogTime < 0.5f) return;
            
            if (ped == null)
                ped = new PointerEventData(EventSystem.current);
            
            ped.position = Input.mousePosition;
            hits.Clear();
            
            // Use EventSystem RaycastAll for more complete results
            EventSystem.current.RaycastAll(ped, hits);
            
            if (hits.Count > 0)
            {
                lastLogTime = Time.time;
                
                if (showAll)
                {
                    Debug.Log($"[UIProbe] Found {hits.Count} hits at mouse position:");
                    for (int i = 0; i < Mathf.Min(5, hits.Count); i++)
                    {
                        var hit = hits[i];
                        var img = hit.gameObject.GetComponent<Image>();
                        var slot = hit.gameObject.GetComponent<CardSlot>();
                        var card = hit.gameObject.GetComponent<CardView>();
                        var btn = hit.gameObject.GetComponent<Button>();
                        
                        string type = "Unknown";
                        if (slot != null) type = "SLOT";
                        else if (card != null) type = "CARD";
                        else if (btn != null) type = "BUTTON";
                        else if (img != null) type = "IMAGE";
                        
                        Debug.Log($"  [{i}] {hit.gameObject.name} ({type}) - raycast={img?.raycastTarget} - depth={hit.depth}");
                    }
                }
                else
                {
                    // Just show the top hit
                    var top = hits[0];
                    var img = top.gameObject.GetComponent<Image>();
                    var slot = top.gameObject.GetComponent<CardSlot>();
                    var card = top.gameObject.GetComponent<CardView>();
                    
                    string type = "";
                    if (slot != null) type = " [SLOT]";
                    else if (card != null) type = " [CARD]";
                    
                    Debug.Log($"[UIProbe] Top hit: {top.gameObject.name}{type} (raycast={img?.raycastTarget})");
                    
                    // Warn if it's a blocker
                    if (img != null && img.raycastTarget && slot == null && card == null && 
                        top.gameObject.GetComponent<Button>() == null)
                    {
                        Debug.LogWarning($"[UIProbe] WARNING: {top.gameObject.name} is blocking clicks! Set raycastTarget=false");
                    }
                }
            }
        }
        
        void OnGUI()
        {
            if (!enabledProbe) return;
            
            // Show mouse position and hit info on screen
            var mousePos = Input.mousePosition;
            var screenPos = new Vector2(mousePos.x, Screen.height - mousePos.y);
            
            GUI.color = Color.yellow;
            GUI.Label(new Rect(screenPos.x + 20, screenPos.y, 300, 20), 
                      $"Mouse: ({mousePos.x:F0}, {mousePos.y:F0}) Hits: {hits.Count}");
            
            if (hits.Count > 0)
            {
                var top = hits[0];
                GUI.color = Color.red;
                GUI.Label(new Rect(screenPos.x + 20, screenPos.y + 20, 300, 20), 
                          $"Blocking: {top.gameObject.name}");
            }
        }
    }
}
