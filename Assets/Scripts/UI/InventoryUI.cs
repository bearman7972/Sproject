using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

// Version: v18 - Fixed UIHelper Button conversion
namespace Sproject
{
    public class InventoryUI : MonoBehaviour
    {
        private GameObject inventoryPanel;
        public GameObject GetPanel() => inventoryPanel;
        private Transform itemContainer;
        private GameObject itemSlotPrefab;
        private InventorySystem inventory;
        private List<GameObject> itemSlots = new List<GameObject>();
        
        // Equipment slots
        private Dictionary<string, GameObject> equipmentSlots = new Dictionary<string, GameObject>();
        private GameObject equipmentPanel;
        
        // Item popup
        private GameObject itemPopup;
        private Text popupTitle;
        private Text popupDescription;
        private Button popupActionButton;
        private Button popupCloseButton;
        
        private bool isOpen = false;
        
        public void Initialize(InventorySystem inventorySystem)
        {
            inventory = inventorySystem;
            CreateInventoryUI();
            
            // Subscribe to inventory events with null check
            inventory.OnInventoryChanged += OnInventoryChangedHandler;
            inventory.OnItemAdded += OnItemAdded;
        }
        
        void OnInventoryChangedHandler()
        {
            if (inventoryPanel != null && inventoryPanel.activeSelf)
                RefreshInventory();
        }
        
        void CreateInventoryUI()
        {
            var canvas = GameObject.Find("Canvas");
            if (canvas == null) return;
            
            // Main Inventory Panel - smaller size on right side
            inventoryPanel = new GameObject("InventoryPanel", typeof(RectTransform));
            inventoryPanel.transform.SetParent(canvas.transform, false);
            var panelImg = inventoryPanel.AddComponent<Image>();
            panelImg.color = new Color(0.1f, 0.08f, 0.06f, 0.98f);  // Dark brown leather-like
            
            var panelRect = inventoryPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.55f, 0.1f);  // Adjusted size
            panelRect.anchorMax = new Vector2(0.95f, 0.9f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            
            // Add border
            var border = new GameObject("Border", typeof(RectTransform));
            border.transform.SetParent(inventoryPanel.transform, false);
            var borderImg = border.AddComponent<Image>();
            borderImg.color = new Color(0.6f, 0.5f, 0.3f, 0.8f);
            var borderRect = border.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = new Vector2(-2, -2);
            borderRect.offsetMax = new Vector2(2, 2);
            border.transform.SetAsFirstSibling();
            
            // Title Bar
            var titleBar = new GameObject("TitleBar", typeof(RectTransform));
            titleBar.transform.SetParent(inventoryPanel.transform, false);
            var titleBarImg = titleBar.AddComponent<Image>();
            titleBarImg.color = new Color(0.15f, 0.12f, 0.1f, 1f);
            
            var titleBarRect = titleBar.GetComponent<RectTransform>();
            titleBarRect.anchorMin = new Vector2(0, 0.92f);
            titleBarRect.anchorMax = new Vector2(1, 1);
            titleBarRect.offsetMin = Vector2.zero;
            titleBarRect.offsetMax = Vector2.zero;
            
            // Title Text
            var title = new GameObject("Title", typeof(RectTransform));
            title.transform.SetParent(titleBar.transform, false);
            var titleText = title.AddComponent<Text>();
            titleText.text = $"{IconSystem.Icons.Bag} INVENTORY";
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 24;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(1f, 0.9f, 0.6f);
            titleText.alignment = TextAnchor.MiddleCenter;
            
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = Vector2.zero;
            titleRect.anchorMax = Vector2.one;
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;
            
            // Close button
            var closeBtn = new GameObject("CloseButton", typeof(RectTransform));
            closeBtn.transform.SetParent(titleBar.transform, false);
            var btn = closeBtn.AddComponent<Button>();
            var btnImg = closeBtn.AddComponent<Image>();
            btnImg.color = new Color(0.6f, 0.1f, 0.1f, 0.9f);
            
            var closeBtnText = new GameObject("Text", typeof(RectTransform));
            closeBtnText.transform.SetParent(closeBtn.transform, false);
            var cbText = closeBtnText.AddComponent<Text>();
            cbText.text = "✖";
            cbText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            cbText.fontSize = 20;
            cbText.color = Color.white;
            cbText.alignment = TextAnchor.MiddleCenter;
            
            var cbTextRect = closeBtnText.GetComponent<RectTransform>();
            cbTextRect.anchorMin = Vector2.zero;
            cbTextRect.anchorMax = Vector2.one;
            
            var closeBtnRect = closeBtn.GetComponent<RectTransform>();
            closeBtnRect.anchorMin = new Vector2(0.92f, 0.1f);
            closeBtnRect.anchorMax = new Vector2(0.98f, 0.9f);
            closeBtnRect.offsetMin = Vector2.zero;
            closeBtnRect.offsetMax = Vector2.zero;
            
            btn.onClick.AddListener(() => ToggleInventory());
            
            // Create Equipment Panel
            CreateEquipmentPanel();
            
            // Inventory Tabs
            CreateInventoryTabs();
            
            // Scroll view for items (bottom area)
            var scrollView = new GameObject("ScrollView", typeof(RectTransform));
            scrollView.transform.SetParent(inventoryPanel.transform, false);
            var scrollRect = scrollView.AddComponent<ScrollRect>();
            scrollView.AddComponent<Image>().color = new Color(0.05f, 0.05f, 0.05f, 0.5f);
            
            var scrollViewRect = scrollView.GetComponent<RectTransform>();
            scrollViewRect.anchorMin = new Vector2(0.05f, 0.1f);
            scrollViewRect.anchorMax = new Vector2(0.95f, 0.55f);  // Smaller height
            scrollViewRect.offsetMin = Vector2.zero;
            scrollViewRect.offsetMax = Vector2.zero;
            
            // Viewport
            var viewport = new GameObject("Viewport", typeof(RectTransform));
            viewport.transform.SetParent(scrollView.transform, false);
            viewport.AddComponent<RectMask2D>();
            viewport.AddComponent<Image>().color = Color.clear;
            
            var viewportRect = viewport.GetComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.offsetMin = Vector2.zero;
            viewportRect.offsetMax = Vector2.zero;
            
            // Content
            itemContainer = new GameObject("Content", typeof(RectTransform)).transform;
            itemContainer.SetParent(viewport.transform, false);
            var gridLayout = itemContainer.gameObject.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(50, 50);  // Smaller cells
            gridLayout.spacing = new Vector2(5, 5);
            gridLayout.padding = new RectOffset(5, 5, 5, 5);
            gridLayout.childAlignment = TextAnchor.UpperLeft;
            
            var contentRect = itemContainer.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0, 1);
            contentRect.sizeDelta = new Vector2(0, 500);
            
            scrollRect.viewport = viewportRect;
            scrollRect.content = contentRect;
            scrollRect.vertical = true;
            scrollRect.horizontal = false;
            
            // Create item slot prefab AFTER itemContainer is created
            CreateItemSlotPrefab();
            
            // Create item popup
            CreateItemPopup();
            
            // IMPORTANT: Ensure panel starts closed
            inventoryPanel.SetActive(false);
            isOpen = false;
        }
        
        void CreateEquipmentPanel()
        {
            equipmentPanel = new GameObject("EquipmentPanel", typeof(RectTransform));
            equipmentPanel.transform.SetParent(inventoryPanel.transform, false);
            var eqBg = equipmentPanel.AddComponent<Image>();
            eqBg.color = new Color(0.08f, 0.08f, 0.08f, 0.6f);
            
            var eqRect = equipmentPanel.GetComponent<RectTransform>();
            eqRect.anchorMin = new Vector2(0.05f, 0.55f);  // Adjusted position
            eqRect.anchorMax = new Vector2(0.95f, 0.85f);
            eqRect.offsetMin = Vector2.zero;
            eqRect.offsetMax = Vector2.zero;
            
            // Character silhouette
            var charBg = new GameObject("CharacterBG", typeof(RectTransform));
            charBg.transform.SetParent(equipmentPanel.transform, false);
            var charText = charBg.AddComponent<Text>();
            charText.text = "👤";
            charText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            charText.fontSize = 80;  // Smaller size
            charText.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            charText.alignment = TextAnchor.MiddleCenter;
            
            var charRect = charBg.GetComponent<RectTransform>();
            charRect.anchorMin = new Vector2(0.4f, 0.3f);
            charRect.anchorMax = new Vector2(0.6f, 0.7f);
            
            // Equipment slots - repositioned for horizontal layout
            CreateEquipmentSlot("Helmet", "🎩", new Vector2(0.5f, 0.85f), "helmet");
            CreateEquipmentSlot("Weapon", IconSystem.Icons.Sword, new Vector2(0.2f, 0.5f), "weapon");
            CreateEquipmentSlot("Armor", "🛡️", new Vector2(0.5f, 0.5f), "clothes");
            CreateEquipmentSlot("Gloves", "🧤", new Vector2(0.8f, 0.5f), "gloves");
            CreateEquipmentSlot("Boots", "👢", new Vector2(0.5f, 0.15f), "boots");
            CreateEquipmentSlot("Accessory", IconSystem.Icons.Ring, new Vector2(0.2f, 0.15f), "accessory");
            CreateEquipmentSlot("Amulet", "📿", new Vector2(0.8f, 0.15f), "amulet");
        }
        
        void CreateEquipmentSlot(string name, string icon, Vector2 anchorPos, string slotType)
        {
            var slot = new GameObject($"Slot_{name}", typeof(RectTransform));
            slot.transform.SetParent(equipmentPanel.transform, false);
            
            var slotBtn = slot.AddComponent<Button>();
            var slotImg = slot.AddComponent<Image>();
            slotImg.color = new Color(0.15f, 0.15f, 0.15f, 0.8f);
            
            var slotRect = slot.GetComponent<RectTransform>();
            slotRect.anchorMin = anchorPos;
            slotRect.anchorMax = anchorPos;
            slotRect.anchoredPosition = Vector2.zero;
            slotRect.sizeDelta = new Vector2(45, 45);  // Smaller slots
            
            // Slot icon (empty state)
            var iconObj = new GameObject("Icon", typeof(RectTransform));
            iconObj.transform.SetParent(slot.transform, false);
            var iconText = iconObj.AddComponent<Text>();
            iconText.text = icon;
            iconText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            iconText.fontSize = 30;
            iconText.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            iconText.alignment = TextAnchor.MiddleCenter;
            
            var iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = Vector2.zero;
            iconRect.anchorMax = Vector2.one;
            
            equipmentSlots[slotType] = slot;
            
            // Click handler
            slotBtn.onClick.AddListener(() => OnEquipmentSlotClick(slotType));
        }
        
        void CreateInventoryTabs()
        {
            var tabContainer = new GameObject("TabContainer", typeof(RectTransform));
            tabContainer.transform.SetParent(inventoryPanel.transform, false);
            
            var tabRect = tabContainer.GetComponent<RectTransform>();
            tabRect.anchorMin = new Vector2(0.05f, 0.85f);  // Full width for tabs
            tabRect.anchorMax = new Vector2(0.95f, 0.92f);
            
            var hlg = tabContainer.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 5;
            hlg.padding = new RectOffset(5, 5, 0, 0);
            hlg.childControlHeight = true;
            hlg.childControlWidth = true;
            hlg.childForceExpandHeight = true;
            hlg.childForceExpandWidth = true;
            
            CreateTab("All", tabContainer.transform, true);
            CreateTab("Weapon", tabContainer.transform, false);
            CreateTab("Armor", tabContainer.transform, false);
            CreateTab("Consumable", tabContainer.transform, false);
            CreateTab("Misc", tabContainer.transform, false);
        }
        
        void CreateTab(string name, Transform parent, bool isActive)
        {
            var tab = new GameObject($"Tab_{name}", typeof(RectTransform));
            tab.transform.SetParent(parent, false);
            
            var tabBtn = tab.AddComponent<Button>();
            var tabImg = tab.AddComponent<Image>();
            tabImg.color = isActive ? new Color(0.3f, 0.25f, 0.2f, 1f) : new Color(0.15f, 0.15f, 0.15f, 0.8f);
            
            var tabText = new GameObject("Text", typeof(RectTransform));
            tabText.transform.SetParent(tab.transform, false);
            var txt = tabText.AddComponent<Text>();
            txt.text = name;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 14;
            txt.color = isActive ? Color.yellow : Color.gray;
            txt.alignment = TextAnchor.MiddleCenter;
            
            var txtRect = tabText.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            
            tabBtn.onClick.AddListener(() => OnTabClick(name, tab));
        }
        
        void OnTabClick(string tabName, GameObject tabObj)
        {
            // Update tab visuals
            foreach(Transform tab in tabObj.transform.parent)
            {
                var img = tab.GetComponent<Image>();
                var txt = tab.GetComponentInChildren<Text>();
                bool isActive = tab.gameObject == tabObj;
                img.color = isActive ? new Color(0.3f, 0.25f, 0.2f, 1f) : new Color(0.15f, 0.15f, 0.15f, 0.8f);
                txt.color = isActive ? Color.yellow : Color.gray;
            }
            
            // Filter items
            RefreshInventory(tabName.ToLower());
        }
        
        void CreateItemSlotPrefab()
        {
            if (itemContainer == null)
            {
                Debug.LogError("[InventoryUI] itemContainer is null in CreateItemSlotPrefab");
                return;
            }
            
            itemSlotPrefab = new GameObject("ItemSlotPrefab", typeof(RectTransform));
            itemSlotPrefab.transform.SetParent(itemContainer, false);
            
            var slotImg = itemSlotPrefab.AddComponent<Image>();
            slotImg.color = new Color(0.2f, 0.18f, 0.15f, 0.9f);
            
            var slotBtn = itemSlotPrefab.AddComponent<Button>();
            
            // Item icon
            var icon = new GameObject("Icon", typeof(RectTransform));
            icon.transform.SetParent(itemSlotPrefab.transform, false);
            var iconText = icon.AddComponent<Text>();
            iconText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            iconText.fontSize = 36;
            iconText.alignment = TextAnchor.MiddleCenter;
            
            var iconRect = icon.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.1f, 0.2f);
            iconRect.anchorMax = new Vector2(0.9f, 0.9f);
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;
            
            // Quantity background
            var quantity = new GameObject("Quantity", typeof(RectTransform));
            quantity.transform.SetParent(itemSlotPrefab.transform, false);
            var qtyBg = quantity.AddComponent<Image>();
            qtyBg.color = new Color(0, 0, 0, 0.7f);
            
            // Quantity text (as child of background)
            var qtyTextObj = new GameObject("QtyText", typeof(RectTransform));
            qtyTextObj.transform.SetParent(quantity.transform, false);
            var qtyText = qtyTextObj.AddComponent<Text>();
            qtyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            qtyText.fontSize = 12;
            qtyText.fontStyle = FontStyle.Bold;
            qtyText.color = Color.white;
            qtyText.alignment = TextAnchor.MiddleCenter;
            
            var qtyTextRect = qtyTextObj.GetComponent<RectTransform>();
            qtyTextRect.anchorMin = Vector2.zero;
            qtyTextRect.anchorMax = Vector2.one;
            qtyTextRect.offsetMin = Vector2.zero;
            qtyTextRect.offsetMax = Vector2.zero;
            
            var qtyRect = quantity.GetComponent<RectTransform>();
            qtyRect.anchorMin = new Vector2(0.5f, 0);
            qtyRect.anchorMax = new Vector2(0.95f, 0.3f);
            qtyRect.offsetMin = Vector2.zero;
            qtyRect.offsetMax = Vector2.zero;
            
            itemSlotPrefab.SetActive(false);
        }
        
        void CreateItemPopup()
        {
            var canvas = GameObject.Find("Canvas");
            
            itemPopup = new GameObject("ItemPopup", typeof(RectTransform));
            itemPopup.transform.SetParent(canvas.transform, false);
            
            // Background overlay
            var overlay = itemPopup.AddComponent<Image>();
            overlay.color = new Color(0, 0, 0, 0.5f);
            var overlayRect = itemPopup.GetComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            
            // Popup panel
            var popupPanel = new GameObject("PopupPanel", typeof(RectTransform));
            popupPanel.transform.SetParent(itemPopup.transform, false);
            var panelImg = popupPanel.AddComponent<Image>();
            panelImg.color = new Color(0.15f, 0.12f, 0.1f, 0.98f);
            
            var panelRect = popupPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.35f, 0.35f);
            panelRect.anchorMax = new Vector2(0.65f, 0.65f);
            
            // Border
            var border = new GameObject("Border", typeof(RectTransform));
            border.transform.SetParent(popupPanel.transform, false);
            var borderImg = border.AddComponent<Image>();
            borderImg.color = new Color(0.7f, 0.6f, 0.4f, 1f);
            var borderRect = border.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = new Vector2(-3, -3);
            borderRect.offsetMax = new Vector2(3, 3);
            border.transform.SetAsFirstSibling();
            
            // Title
            popupTitle = UIHelper.CreateText(popupPanel.transform, "Title", "", 24,
                                           new Vector2(0.5f, 0.85f), Color.yellow);
            popupTitle.fontStyle = FontStyle.Bold;
            popupTitle.alignment = TextAnchor.MiddleCenter;
            
            // Description
            popupDescription = UIHelper.CreateText(popupPanel.transform, "Description", "", 18,
                                                  new Vector2(0.5f, 0.5f), Color.white);
            var descRect = popupDescription.GetComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0.1f, 0.3f);
            descRect.anchorMax = new Vector2(0.9f, 0.7f);
            popupDescription.alignment = TextAnchor.UpperCenter;
            
            // Action button
            var actionBtnObj = UIHelper.CreateButton(popupPanel.transform, "ActionBtn", "Use",
                                                     new Vector2(0.35f, 0.15f), null);
            popupActionButton = actionBtnObj.GetComponent<Button>();
            var actionRect = actionBtnObj.GetComponent<RectTransform>();
            actionRect.sizeDelta = new Vector2(120, 40);
            
            // Close button
            var closeBtnObj = UIHelper.CreateButton(popupPanel.transform, "CloseBtn", "Close",
                                                    new Vector2(0.65f, 0.15f), () => CloseItemPopup());
            popupCloseButton = closeBtnObj.GetComponent<Button>();
            var closeRect = closeBtnObj.GetComponent<RectTransform>();
            closeRect.sizeDelta = new Vector2(120, 40);
            
            // X button in corner
            var xBtn = UIHelper.CreateButton(popupPanel.transform, "XBtn", "✖",
                                           new Vector2(0.93f, 0.93f), () => CloseItemPopup());
            xBtn.GetComponent<Image>().color = new Color(0.6f, 0.1f, 0.1f, 0.9f);
            xBtn.GetComponentInChildren<Text>().fontSize = 20;
            var xRect = xBtn.GetComponent<RectTransform>();
            xRect.sizeDelta = new Vector2(30, 30);
            
            itemPopup.SetActive(false);
        }
        
        public void CloseInventory()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(false);
                isOpen = false;
            }
        }
        
        public void ToggleInventory()
        {
            if (inventoryPanel == null) 
            {
                Debug.LogWarning("[InventoryUI] inventoryPanel is null!");
                return;
            }
            
            isOpen = !isOpen;
            inventoryPanel.SetActive(isOpen);
            Debug.Log($"[InventoryUI] Toggled inventory: isOpen = {isOpen}");
            
            if (isOpen)
            {
                RefreshInventory();
            }
        }
        
        void RefreshInventory(string filter = "all")
        {
            if (inventoryPanel == null || !inventoryPanel.activeSelf) return;  // Don't refresh if not visible
            
            // Clear existing slots
            foreach(var slot in itemSlots)
            {
                if (slot != null && slot != itemSlotPrefab)
                    Destroy(slot);
            }
            itemSlots.Clear();
            
            // Update equipment slots
            UpdateEquipmentSlots();
            
            // Filter and create slots for items
            var items = inventory.GetItems();
            foreach(var item in items)
            {
                bool shouldShow = filter == "all";
                
                if (!shouldShow)
                {
                    switch(filter)
                    {
                        case "weapon":
                            shouldShow = item.tag == "weapon";
                            break;
                        case "armor":
                            shouldShow = item.tag == "clothes" || item.tag == "helmet" || 
                                       item.tag == "gloves" || item.tag == "boots";
                            break;
                        case "consumable":
                            shouldShow = item.tag == "consumable" || item.tag == "cons";
                            break;
                        case "misc":
                            shouldShow = item.tag == "etc" || item.tag == "quest" || 
                                       item.tag == "accessory" || item.tag == "amulet";
                            break;
                    }
                }
                
                if (shouldShow)
                    CreateItemSlot(item);
            }
        }
        
        void UpdateEquipmentSlots()
        {
            var player = Game.Instance.player;
            if (player == null || player.equips == null) return;
            
            // Update each equipment slot
            UpdateEquipmentSlotVisual("weapon", player.equips.weapon);
            UpdateEquipmentSlotVisual("clothes", player.equips.clothes);
            UpdateEquipmentSlotVisual("accessory", player.equips.accessory);
            UpdateEquipmentSlotVisual("amulet", player.equips.amulet);
            // Add more slots as needed
        }
        
        void UpdateEquipmentSlotVisual(string slotType, string equippedItemId)
        {
            if (!equipmentSlots.ContainsKey(slotType)) return;
            
            var slot = equipmentSlots[slotType];
            var iconText = slot.GetComponentInChildren<Text>();
            
            if (!string.IsNullOrEmpty(equippedItemId))
            {
                var item = inventory.GetItem(equippedItemId);
                if (item != null)
                {
                    iconText.text = item.icon;
                    iconText.color = Color.white;
                    iconText.fontSize = 36;
                }
            }
            else
            {
                // Reset to empty state
                iconText.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
                iconText.fontSize = 30;
            }
        }
        
        void CreateItemSlot(Item item)
        {
            var slot = Instantiate(itemSlotPrefab, itemContainer);
            slot.SetActive(true);
            slot.name = "ItemSlot_" + item.id;
            
            // Set icon
            var iconText = slot.transform.Find("Icon").GetComponent<Text>();
            iconText.text = item.icon;
            
            // Set quantity
            var qtyObj = slot.transform.Find("Quantity");
            var qtyText = qtyObj ? qtyObj.Find("QtyText")?.GetComponent<Text>() : null;
            if (qtyText == null)
            {
                Debug.LogWarning($"[InventoryUI] Quantity text not found for {item.id}");
                return;
            }
            if (item.quantity > 1)
                qtyText.text = item.quantity.ToString();
            else
                qtyText.text = "";
            
            // Set click handler
            var btn = slot.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnItemClick(item));
            
            itemSlots.Add(slot);
        }
        
        void OnItemClick(Item item)
        {
            ShowItemPopup(item);
        }
        
        void OnEquipmentSlotClick(string slotType)
        {
            var player = Game.Instance.player;
            if (player == null || player.equips == null) return;
            
            string equippedId = "";
            switch(slotType)
            {
                case "weapon": equippedId = player.equips.weapon; break;
                case "clothes": equippedId = player.equips.clothes; break;
                case "accessory": equippedId = player.equips.accessory; break;
                case "amulet": equippedId = player.equips.amulet; break;
            }
            
            if (!string.IsNullOrEmpty(equippedId))
            {
                var item = inventory.GetItem(equippedId);
                if (item != null)
                    ShowItemPopup(item);
            }
        }
        
        void ShowItemPopup(Item item)
        {
            if (itemPopup == null) return;
            
            itemPopup.SetActive(true);
            
            // Set title
            popupTitle.text = $"{item.icon} {item.name}";
            
            // Set description
            string desc = item.description + "\n\n";
            
            // Add stats if any
            if (item.stats != null && item.stats.Count > 0)
            {
                desc += "<color=yellow>Stats:</color>\n";
                foreach(var stat in item.stats)
                {
                    desc += $"{stat.Key}: +{stat.Value}\n";
                }
            }
            
            // Add value
            desc += $"\n<color=yellow>Value: {item.price}G</color>";
            
            // Add quantity if > 1
            if (item.quantity > 1)
                desc += $"\n<color=cyan>Quantity: {item.quantity}</color>";
            
            popupDescription.text = desc;
            
            // Setup action button
            popupActionButton.onClick.RemoveAllListeners();
            var player = Game.Instance.player;
            
            if (item.tag == "consumable" || item.tag == "cons")
            {
                popupActionButton.GetComponentInChildren<Text>().text = "Use";
                popupActionButton.onClick.AddListener(() => 
                {
                    if (inventory.UseItem(item.id))
                    {
                        FeedbackSystem.Instance?.ShowFloatingText($"Used {item.name}", Vector3.zero, Color.green, 20);
                        RefreshInventory();
                        CloseItemPopup();
                    }
                });
            }
            else if (item.tag == "weapon" || item.tag == "clothes" || 
                    item.tag == "accessory" || item.tag == "amulet")
            {
                bool isEquipped = false;
                
                // Check if equipped
                switch(item.tag)
                {
                    case "weapon": isEquipped = player.equips.weapon == item.id; break;
                    case "clothes": isEquipped = player.equips.clothes == item.id; break;
                    case "accessory": isEquipped = player.equips.accessory == item.id; break;
                    case "amulet": isEquipped = player.equips.amulet == item.id; break;
                }
                
                popupActionButton.GetComponentInChildren<Text>().text = isEquipped ? "Unequip" : "Equip";
                popupActionButton.onClick.AddListener(() => 
                {
                    if (isEquipped)
                        inventory.UnequipItem(item.id);
                    else
                        inventory.EquipItem(item.id);
                    
                    RefreshInventory();
                    CloseItemPopup();
                });
            }
            else
            {
                popupActionButton.GetComponentInChildren<Text>().text = "Drop";
                popupActionButton.onClick.AddListener(() => 
                {
                    if (inventory.RemoveItem(item.id, 1))
                    {
                        FeedbackSystem.Instance?.ShowFloatingText($"Dropped {item.name}", Vector3.zero, Color.red, 20);
                        RefreshInventory();
                        CloseItemPopup();
                    }
                });
            }
        }
        
        void CloseItemPopup()
        {
            if (itemPopup != null)
                itemPopup.SetActive(false);
        }
        
        void OnItemAdded(Item item)
        {
            FeedbackSystem.Instance?.ShowFloatingText($"+{item.icon} {item.name}", Vector3.zero, Color.yellow, 22);
        }
        
        void Update()
        {
            // Toggle with Tab key
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                ToggleInventory();
            }
        }
        
        void OnDestroy()
        {
            if (inventory != null)
            {
                inventory.OnInventoryChanged -= OnInventoryChangedHandler;
                inventory.OnItemAdded -= OnItemAdded;
            }
        }
    }
}