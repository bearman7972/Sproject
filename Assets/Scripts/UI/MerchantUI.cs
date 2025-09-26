// Version: v9-bugfix
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Sproject
{
    public class MerchantUI : MonoBehaviour
    {
        private MerchantSystem merchantSystem;
        private InventorySystem inventorySystem;
        private PlayerState player;
        
        private GameObject merchantPanel;
        public GameObject GetPanel() => merchantPanel;
        private Transform merchantItemContainer;
        private Transform playerItemContainer;
        private Text goldText;
        private Text merchantNameText;
        private GameObject itemButtonPrefab;
        private GameObject itemPopup;
        
        private Dictionary<string, Sprite> itemIcons = new Dictionary<string, Sprite>();
        
        public void Initialize(MerchantSystem merchant, InventorySystem inventory)
        {
            merchantSystem = merchant;
            inventorySystem = inventory;
            player = Game.Instance.player;
            
            CreateMerchantUI();
            
            merchantSystem.OnStockRefreshed += RefreshDisplay;
            merchantSystem.OnTransaction += ShowTransaction;
        }
        
        void CreateMerchantUI()
        {
            var canvas = UIHelper.GetCanvas();
            if (canvas == null)
            {
                Debug.LogError("[MerchantUI] Canvas not found!");
                return;
            }
            
            // Main merchant panel
            merchantPanel = UIHelper.CreatePanel(canvas, "MerchantPanel");
            merchantPanel.SetActive(false);
            
            // Dark overlay background - GetComponent instead of AddComponent
            var overlay = merchantPanel.GetComponent<Image>();
            if (overlay != null)
                overlay.color = new Color(0, 0, 0, 0.85f);
            
            // Shop window container
            var shopWindow = new GameObject("ShopWindow", typeof(RectTransform));
            shopWindow.transform.SetParent(merchantPanel.transform, false);
            var shopBg = shopWindow.AddComponent<Image>();
            shopBg.color = new Color(0.15f, 0.1f, 0.05f, 1f); // Brown wooden feel
            
            var shopRect = shopWindow.GetComponent<RectTransform>();
            shopRect.anchorMin = new Vector2(0.1f, 0.1f);
            shopRect.anchorMax = new Vector2(0.9f, 0.9f);
            shopRect.offsetMin = Vector2.zero;
            shopRect.offsetMax = Vector2.zero;
            
            // Shop border
            CreateBorder(shopWindow, new Color(0.4f, 0.3f, 0.2f, 1f), 3);
            
            // Title bar
            var titleBar = new GameObject("TitleBar", typeof(RectTransform));
            titleBar.transform.SetParent(shopWindow.transform, false);
            var titleBg = titleBar.AddComponent<Image>();
            titleBg.color = new Color(0.2f, 0.15f, 0.1f, 1f);
            
            var titleRect = titleBar.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.9f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;
            
            // Merchant name
            merchantNameText = UIHelper.CreateText(titleBar.transform, "MerchantName", "🏪 여행 상인의 가게", 24,
                                                  new Vector2(0.5f, 0.5f), new Color(1f, 0.9f, 0.7f, 1f));
            merchantNameText.alignment = TextAnchor.MiddleCenter;
            merchantNameText.fontStyle = FontStyle.Bold;
            
            // Close button
            var closeBtn = UIHelper.CreateButton(titleBar.transform, "CloseButton", "✖", 
                                               new Vector2(0.95f, 0.5f), () => CloseMerchant());
            var closeBtnRect = closeBtn.GetComponent<RectTransform>();
            closeBtnRect.sizeDelta = new Vector2(40, 40);
            var closeBtnText = closeBtn.GetComponentInChildren<Text>();
            closeBtnText.fontSize = 24;
            closeBtnText.color = new Color(1f, 0.8f, 0.8f, 1f);
            
            var closeBtnImg = closeBtn.GetComponent<Image>();
            closeBtnImg.color = new Color(0.5f, 0.1f, 0.1f, 0.8f);
            
            // Gold display
            var goldPanel = new GameObject("GoldPanel", typeof(RectTransform));
            goldPanel.transform.SetParent(shopWindow.transform, false);
            var goldBg = goldPanel.AddComponent<Image>();
            goldBg.color = new Color(0.3f, 0.25f, 0.1f, 0.8f);
            
            var goldPanelRect = goldPanel.GetComponent<RectTransform>();
            goldPanelRect.anchorMin = new Vector2(0.35f, 0.82f);
            goldPanelRect.anchorMax = new Vector2(0.65f, 0.88f);
            goldPanelRect.offsetMin = Vector2.zero;
            goldPanelRect.offsetMax = Vector2.zero;
            
            goldText = UIHelper.CreateText(goldPanel.transform, "GoldText", "💰 Gold: 0", 20,
                                         new Vector2(0.5f, 0.5f), Color.yellow);
            goldText.alignment = TextAnchor.MiddleCenter;
            goldText.fontStyle = FontStyle.Bold;
            
            // Merchant items section
            var merchantSection = CreateItemSection(shopWindow.transform, "MerchantSection", 
                                                   "상인의 물품", new Vector2(0.02f, 0.45f), new Vector2(0.48f, 0.8f));
            merchantItemContainer = merchantSection.transform.Find("ScrollView/Viewport/ItemContainer");
            
            // Player items section  
            var playerSection = CreateItemSection(shopWindow.transform, "PlayerSection",
                                                 "내 물품", new Vector2(0.52f, 0.45f), new Vector2(0.98f, 0.8f));
            playerItemContainer = playerSection.transform.Find("ScrollView/Viewport/ItemContainer");
            
            // Refresh button
            var refreshBtn = UIHelper.CreateButton(shopWindow.transform, "RefreshButton", "🔄 재입고 (Gem 1)",
                                                 new Vector2(0.25f, 0.42f), () => 
                                                 {
                                                     merchantSystem.RefreshStock(true);
                                                     RefreshDisplay();
                                                 });
            var refreshBtnRect = refreshBtn.GetComponent<RectTransform>();
            refreshBtnRect.sizeDelta = new Vector2(150, 35);
            var refreshBtnText = refreshBtn.GetComponentInChildren<Text>();
            refreshBtnText.fontSize = 14;
            var refreshImg = refreshBtn.GetComponent<Image>();
            refreshImg.color = new Color(0.1f, 0.3f, 0.5f, 0.9f);
            
            // Instructions
            var instructText = UIHelper.CreateText(shopWindow.transform, "Instructions",
                                                 "💡 아이템을 클릭하여 구매/판매 (판매가: 30%)",
                                                 14, new Vector2(0.5f, 0.05f), new Color(0.8f, 0.8f, 0.7f, 1f));
            instructText.alignment = TextAnchor.MiddleCenter;
            
            // Create item popup first (doesn't depend on containers)
            CreateItemPopup();
            
            // Create item button prefab after containers are created
            CreateItemButtonPrefab();
            
            // Ensure prefab was created successfully
            if (itemButtonPrefab == null)
            {
                Debug.LogError("[MerchantUI] Failed to create itemButtonPrefab!");
            }
        }
        
        GameObject CreateItemSection(Transform parent, string name, string title, Vector2 anchorMin, Vector2 anchorMax)
        {
            var section = new GameObject(name, typeof(RectTransform));
            section.transform.SetParent(parent, false);
            
            var sectionRect = section.GetComponent<RectTransform>();
            sectionRect.anchorMin = anchorMin;
            sectionRect.anchorMax = anchorMax;
            sectionRect.offsetMin = Vector2.zero;
            sectionRect.offsetMax = Vector2.zero;
            
            // Section background
            var bg = section.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.05f, 0.05f, 0.5f);
            
            // Section border
            CreateBorder(section, new Color(0.3f, 0.25f, 0.2f, 0.5f), 2);
            
            // Title
            var titleObj = UIHelper.CreateText(section.transform, "Title", title, 18,
                                             new Vector2(0.5f, 0.95f), new Color(1f, 0.95f, 0.8f, 1f));
            titleObj.alignment = TextAnchor.MiddleCenter;
            titleObj.fontStyle = FontStyle.Bold;
            
            // ScrollView for items
            var scrollView = new GameObject("ScrollView", typeof(RectTransform));
            scrollView.transform.SetParent(section.transform, false);
            var scrollRect = scrollView.AddComponent<ScrollRect>();
            scrollView.AddComponent<Image>().color = Color.clear;
            
            var scrollRectTrans = scrollView.GetComponent<RectTransform>();
            scrollRectTrans.anchorMin = new Vector2(0.05f, 0.05f);
            scrollRectTrans.anchorMax = new Vector2(0.95f, 0.88f);
            scrollRectTrans.offsetMin = Vector2.zero;
            scrollRectTrans.offsetMax = Vector2.zero;
            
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
            
            // Content container
            var content = new GameObject("ItemContainer", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            
            var contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 100);
            
            // Grid layout
            var grid = content.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(80, 100);
            grid.spacing = new Vector2(10, 10);
            grid.padding = new RectOffset(10, 10, 10, 10);
            grid.childAlignment = TextAnchor.UpperCenter;
            
            // Content size fitter
            var fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            
            // Setup scroll rect
            scrollRect.viewport = viewportRect;
            scrollRect.content = contentRect;
            scrollRect.vertical = true;
            scrollRect.horizontal = false;
            
            return section;
        }
        
        void CreateItemButtonPrefab()
        {
            // Create prefab without parent first
            itemButtonPrefab = new GameObject("ItemButtonPrefab", typeof(RectTransform));
            itemButtonPrefab.transform.SetParent(transform, false); // Attach to MerchantUI temporarily
            
            var btn = itemButtonPrefab.AddComponent<Button>();
            var btnImg = itemButtonPrefab.AddComponent<Image>();
            btnImg.color = new Color(0.2f, 0.15f, 0.1f, 0.9f);
            
            // Item icon
            var iconObj = new GameObject("Icon", typeof(RectTransform));
            iconObj.transform.SetParent(itemButtonPrefab.transform, false);
            var icon = iconObj.AddComponent<Image>();
            icon.color = Color.white;
            
            var iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.1f, 0.3f);
            iconRect.anchorMax = new Vector2(0.9f, 0.9f);
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;
            
            // Item name
            var nameObj = new GameObject("Name", typeof(RectTransform));
            nameObj.transform.SetParent(itemButtonPrefab.transform, false);
            var nameText = nameObj.AddComponent<Text>();
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameText.fontSize = 12;
            nameText.color = Color.white;
            nameText.alignment = TextAnchor.MiddleCenter;
            
            var nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0);
            nameRect.anchorMax = new Vector2(1, 0.3f);
            nameRect.offsetMin = Vector2.zero;
            nameRect.offsetMax = Vector2.zero;
            
            // Price tag
            var priceObj = new GameObject("Price", typeof(RectTransform));
            priceObj.transform.SetParent(itemButtonPrefab.transform, false);
            var priceText = priceObj.AddComponent<Text>();
            priceText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            priceText.fontSize = 11;
            priceText.color = Color.yellow;
            priceText.alignment = TextAnchor.UpperRight;
            priceText.text = "100G";
            
            var priceRect = priceObj.GetComponent<RectTransform>();
            priceRect.anchorMin = new Vector2(0.5f, 0.7f);
            priceRect.anchorMax = new Vector2(0.95f, 0.95f);
            priceRect.offsetMin = Vector2.zero;
            priceRect.offsetMax = Vector2.zero;
            
            // Hover effect
            var colors = btn.colors;
            colors.normalColor = new Color(0.2f, 0.15f, 0.1f, 0.9f);
            colors.highlightedColor = new Color(0.3f, 0.25f, 0.15f, 1f);
            colors.pressedColor = new Color(0.1f, 0.08f, 0.05f, 1f);
            btn.colors = colors;
            
            itemButtonPrefab.SetActive(false);
        }
        
        void CreateItemPopup()
        {
            var canvas = UIHelper.GetCanvas();
            if (canvas == null)
            {
                Debug.LogError("[MerchantUI] Canvas is null in CreateItemPopup");
                return;
            }
            
            itemPopup = UIHelper.CreatePanel(canvas, "ItemPopup");
            itemPopup.SetActive(false);
            
            var popupRect = itemPopup.GetComponent<RectTransform>();
            popupRect.anchorMin = new Vector2(0.35f, 0.35f);
            popupRect.anchorMax = new Vector2(0.65f, 0.65f);
            
            var bg = itemPopup.GetComponent<Image>();
            bg.color = new Color(0.1f, 0.08f, 0.05f, 0.98f);
            
            CreateBorder(itemPopup, new Color(0.5f, 0.4f, 0.3f, 1f), 2);
            
            // Item info display
            var titleText = UIHelper.CreateText(itemPopup.transform, "ItemName", "Item Name", 20,
                                              new Vector2(0.5f, 0.85f), Color.white);
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.fontStyle = FontStyle.Bold;
            
            var descText = UIHelper.CreateText(itemPopup.transform, "ItemDesc", "Description", 16,
                                             new Vector2(0.5f, 0.6f), new Color(0.9f, 0.9f, 0.9f, 1f));
            descText.alignment = TextAnchor.MiddleCenter;
            
            var priceText = UIHelper.CreateText(itemPopup.transform, "ItemPrice", "Price: 100G", 18,
                                              new Vector2(0.5f, 0.4f), Color.yellow);
            priceText.alignment = TextAnchor.MiddleCenter;
            
            // Buttons
            var buyBtn = UIHelper.CreateButton(itemPopup.transform, "BuyButton", "구매", 
                                             new Vector2(0.3f, 0.2f), null);
            buyBtn.GetComponentInChildren<Text>().fontSize = 18;
            buyBtn.GetComponent<Image>().color = new Color(0.1f, 0.4f, 0.1f, 0.9f);
            
            var sellBtn = UIHelper.CreateButton(itemPopup.transform, "SellButton", "판매",
                                              new Vector2(0.5f, 0.2f), null);
            sellBtn.GetComponentInChildren<Text>().fontSize = 18;
            sellBtn.GetComponent<Image>().color = new Color(0.4f, 0.3f, 0.1f, 0.9f);
            
            var cancelBtn = UIHelper.CreateButton(itemPopup.transform, "CancelButton", "취소",
                                                new Vector2(0.7f, 0.2f), () => itemPopup.SetActive(false));
            cancelBtn.GetComponentInChildren<Text>().fontSize = 18;
            cancelBtn.GetComponent<Image>().color = new Color(0.3f, 0.1f, 0.1f, 0.9f);
        }
        
        void CreateBorder(GameObject parent, Color color, float width)
        {
            var border = new GameObject("Border", typeof(RectTransform));
            border.transform.SetParent(parent.transform, false);
            var borderImg = border.AddComponent<Image>();
            borderImg.color = color;
            borderImg.raycastTarget = false;
            
            var borderRect = border.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = new Vector2(-width, -width);
            borderRect.offsetMax = new Vector2(width, width);
            
            border.transform.SetAsFirstSibling();
        }
        
        public void OpenMerchant(string merchantName)
        {
            if (merchantPanel == null) return;
            
            merchantNameText.text = $"🏪 {merchantName}의 가게";
            merchantPanel.SetActive(true);
            RefreshDisplay();
            
            // Fade in animation
            var canvasGroup = merchantPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = merchantPanel.AddComponent<CanvasGroup>();
            
            canvasGroup.alpha = 0;
            StartCoroutine(FadeIn(canvasGroup));
        }
        
        System.Collections.IEnumerator FadeIn(CanvasGroup group)
        {
            float duration = 0.3f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                group.alpha = Mathf.Lerp(0, 1, elapsed / duration);
                yield return null;
            }
            
            group.alpha = 1;
        }
        
        void RefreshDisplay()
        {
            if (merchantPanel == null || !merchantPanel.activeSelf) return;
            
            // Update gold
            goldText.text = $"💰 Gold: {player.gold}";
            
            // Clear old items
            foreach (Transform child in merchantItemContainer)
            {
                if (child.gameObject != itemButtonPrefab)
                    Destroy(child.gameObject);
            }
            
            foreach (Transform child in playerItemContainer)
            {
                if (child.gameObject != itemButtonPrefab)
                    Destroy(child.gameObject);
            }
            
            // Display merchant items
            var stock = merchantSystem.GetCurrentStock();
            foreach (var item in stock)
            {
                CreateItemButton(item, merchantItemContainer, true);
            }
            
            // Display player items
            foreach (string itemId in player.inventory)
            {
                var item = merchantSystem.GetItem(itemId);
                if (item != null)
                {
                    CreateItemButton(item, playerItemContainer, false);
                }
            }
        }
        
        void CreateItemButton(Item item, Transform container, bool isMerchantItem)
        {
            // Check if prefab exists
            if (itemButtonPrefab == null)
            {
                Debug.LogWarning("[MerchantUI] itemButtonPrefab is null, creating now...");
                CreateItemButtonPrefab();
                if (itemButtonPrefab == null)
                {
                    Debug.LogError("[MerchantUI] Failed to create itemButtonPrefab!");
                    return;
                }
            }
            
            if (container == null)
            {
                Debug.LogError("[MerchantUI] container is null in CreateItemButton!");
                return;
            }
            
            var btnGO = Instantiate(itemButtonPrefab, container);
            btnGO.SetActive(true);
            btnGO.name = "Item_" + item.id;
            
            // Set item info
            var nameText = btnGO.transform.Find("Name").GetComponent<Text>();
            nameText.text = item.name;
            
            var priceText = btnGO.transform.Find("Price").GetComponent<Text>();
            if (isMerchantItem)
            {
                priceText.text = $"{item.price}G";
                priceText.color = player.gold >= item.price ? Color.yellow : Color.red;
            }
            else
            {
                int sellPrice = Mathf.CeilToInt(item.price * 0.3f);
                priceText.text = $"{sellPrice}G";
                priceText.color = new Color(0.7f, 1f, 0.7f, 1f);
            }
            
            // Set icon based on item type
            var icon = btnGO.transform.Find("Icon").GetComponent<Image>();
            // Create text for icon
            var iconText = new GameObject("IconText", typeof(RectTransform));
            iconText.transform.SetParent(icon.transform, false);
            var iconTxt = iconText.AddComponent<Text>();
            iconTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            iconTxt.text = GetItemIcon(item.tag);
            iconTxt.fontSize = 32;
            iconTxt.alignment = TextAnchor.MiddleCenter;
            var iconTxtRect = iconText.GetComponent<RectTransform>();
            iconTxtRect.anchorMin = Vector2.zero;
            iconTxtRect.anchorMax = Vector2.one;
            iconTxtRect.offsetMin = Vector2.zero;
            iconTxtRect.offsetMax = Vector2.zero;
            
            // Add click handler
            var btn = btnGO.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => ShowItemPopup(item, isMerchantItem));
        }
        
        string GetItemIcon(string itemType)
        {
            switch (itemType)
            {
                case "weapon": return "⚔️";
                case "clothes": return "👕";
                case "armor": return "🛡️";
                case "helmet": return "⛑️";
                case "boots": return "👢";
                case "gloves": return "🧤";
                case "accessory": return "💍";
                case "amulet": return "🔮";
                case "consumable": return "🧪";
                default: return "📦";
            }
        }
        
        void ShowItemPopup(Item item, bool isMerchantItem)
        {
            if (itemPopup == null) 
            {
                Debug.LogWarning("[MerchantUI] itemPopup is null, creating now...");
                CreateItemPopup();
                if (itemPopup == null) return;
            }
            
            itemPopup.SetActive(true);
            
            // Update popup info with null checks
            var nameTextTransform = itemPopup.transform.Find("ItemName");
            if (nameTextTransform != null)
            {
                var nameText = nameTextTransform.GetComponent<Text>();
                if (nameText != null)
                    nameText.text = $"{GetItemIcon(item.tag)} {item.name}";
            }
            
            var descTextTransform = itemPopup.transform.Find("ItemDesc");
            if (descTextTransform != null)
            {
                var descText = descTextTransform.GetComponent<Text>();
                if (descText != null)
                    descText.text = item.description + $"\n\n위력: {item.power}";
            }
            
            var priceTextTransform = itemPopup.transform.Find("ItemPrice");
            if (priceTextTransform == null) return;
            var priceText = priceTextTransform.GetComponent<Text>();
            if (priceText == null) return;
            if (isMerchantItem)
            {
                priceText.text = $"구매가: {item.price}G";
            }
            else
            {
                int sellPrice = Mathf.CeilToInt(item.price * 0.3f);
                priceText.text = $"판매가: {sellPrice}G (원가의 30%)";
            }
            
            // Setup buttons with null checks
            var buyBtnTransform = itemPopup.transform.Find("BuyButton");
            var sellBtnTransform = itemPopup.transform.Find("SellButton");
            
            if (buyBtnTransform == null || sellBtnTransform == null)
            {
                Debug.LogError("[MerchantUI] Buy or Sell button not found in popup!");
                return;
            }
            
            var buyBtn = buyBtnTransform.GetComponent<Button>();
            var sellBtn = sellBtnTransform.GetComponent<Button>();
            
            if (buyBtn == null || sellBtn == null)
            {
                Debug.LogError("[MerchantUI] Button component missing!");
                return;
            }
            
            buyBtn.gameObject.SetActive(isMerchantItem);
            sellBtn.gameObject.SetActive(!isMerchantItem);
            
            buyBtn.onClick.RemoveAllListeners();
            sellBtn.onClick.RemoveAllListeners();
            
            if (isMerchantItem)
            {
                buyBtn.onClick.AddListener(() =>
                {
                    if (merchantSystem.TryBuy(item))
                    {
                        RefreshDisplay();
                    }
                    itemPopup.SetActive(false);
                });
            }
            else
            {
                sellBtn.onClick.AddListener(() =>
                {
                    if (merchantSystem.TrySell(item.id))
                    {
                        RefreshDisplay();
                    }
                    itemPopup.SetActive(false);
                });
            }
        }
        
        void ShowTransaction(string message)
        {
            // Show floating text feedback
            if (Game.Instance != null)
            {
                var feedbackSystem = Game.Instance.GetComponent<FeedbackSystem>();
                if (feedbackSystem != null)
                {
                    var color = message.Contains("완료") ? Color.green : Color.red;
                    feedbackSystem.ShowFloatingText(message, Vector3.zero, color, 20);
                }
            }
        }
        
        public void CloseMerchant()
        {
            if (merchantPanel != null)
            {
                merchantPanel.SetActive(false);
                
                // Continue story after closing merchant
                if (Game.Instance != null)
                {
                    Game.Instance.ContinueStoryAfterMerchant();
                }
            }
        }
        
        void OnDestroy()
        {
            if (merchantSystem != null)
            {
                merchantSystem.OnStockRefreshed -= RefreshDisplay;
                merchantSystem.OnTransaction -= ShowTransaction;
            }
        }
    }
}