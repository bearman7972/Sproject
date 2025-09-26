// Version: v10-collection
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace Sproject
{
    public class CollectionUI : MonoBehaviour
    {
        private CollectionSystem collectionSystem;
        private GameObject collectionPanel;
        public GameObject GetPanel() => collectionPanel;
        private Transform contentContainer;
        private Text titleText;
        private Text completionText;
        
        private string currentCategory = "ending";
        private Dictionary<string, GameObject> categoryButtons = new Dictionary<string, GameObject>();
        
        public void Initialize(CollectionSystem collection)
        {
            collectionSystem = collection;
            CreateCollectionUI();
            
            collectionSystem.OnCollectionUpdate += OnCollectionUpdated;
        }
        
        void CreateCollectionUI()
        {
            var canvas = UIHelper.GetCanvas();
            if (canvas == null)
            {
                Debug.LogError("[CollectionUI] Canvas not found!");
                return;
            }
            
            // Main panel
            collectionPanel = UIHelper.CreatePanel(canvas, "CollectionPanel");
            collectionPanel.SetActive(false);
            
            var panelRect = collectionPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.1f, 0.1f);
            panelRect.anchorMax = new Vector2(0.9f, 0.9f);
            
            var bg = collectionPanel.GetComponent<Image>();
            bg.color = new Color(0.05f, 0.05f, 0.1f, 0.95f);
            
            // Title
            titleText = UIHelper.CreateText(collectionPanel.transform, "Title", "📚 도감", 28,
                                          new Vector2(0.5f, 0.95f), Color.white);
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.fontStyle = FontStyle.Bold;
            
            // Completion rate
            completionText = UIHelper.CreateText(collectionPanel.transform, "Completion", "완성도: 0%", 18,
                                               new Vector2(0.5f, 0.88f), new Color(0.8f, 0.8f, 0.2f, 1f));
            completionText.alignment = TextAnchor.MiddleCenter;
            
            // Category buttons
            CreateCategoryButton("ending", "엔딩", new Vector2(0.2f, 0.8f), "🏆");
            CreateCategoryButton("monster", "몬스터", new Vector2(0.5f, 0.8f), "👾");
            CreateCategoryButton("item", "아이템", new Vector2(0.8f, 0.8f), "📦");
            
            // Content area
            var scrollView = new GameObject("ScrollView", typeof(RectTransform));
            scrollView.transform.SetParent(collectionPanel.transform, false);
            var scrollRect = scrollView.AddComponent<ScrollRect>();
            scrollView.AddComponent<Image>().color = new Color(0, 0, 0, 0.3f);
            
            var scrollRectTrans = scrollView.GetComponent<RectTransform>();
            scrollRectTrans.anchorMin = new Vector2(0.05f, 0.1f);
            scrollRectTrans.anchorMax = new Vector2(0.95f, 0.72f);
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
            
            // Content
            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            contentContainer = content.transform;
            
            var contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 100);
            
            // Grid layout
            var grid = content.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(150, 180);
            grid.spacing = new Vector2(15, 15);
            grid.padding = new RectOffset(15, 15, 15, 15);
            grid.childAlignment = TextAnchor.UpperCenter;
            
            // Content size fitter
            var fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            
            // Setup scroll rect
            scrollRect.viewport = viewportRect;
            scrollRect.content = contentRect;
            scrollRect.vertical = true;
            scrollRect.horizontal = false;
            
            // Close button
            var closeBtn = UIHelper.CreateButton(collectionPanel.transform, "CloseButton", "✖",
                                               new Vector2(0.95f, 0.95f), () => CloseCollection());
            var closeBtnRect = closeBtn.GetComponent<RectTransform>();
            closeBtnRect.sizeDelta = new Vector2(40, 40);
            closeBtn.GetComponent<Image>().color = new Color(0.5f, 0.1f, 0.1f, 0.8f);
            
            // Default to ending category
            SelectCategory("ending");
        }
        
        void CreateCategoryButton(string category, string label, Vector2 anchorPos, string icon)
        {
            var btn = UIHelper.CreateButton(collectionPanel.transform, $"Category_{category}", 
                                          $"{icon} {label}", anchorPos, () => SelectCategory(category));
            var btnRect = btn.GetComponent<RectTransform>();
            btnRect.sizeDelta = new Vector2(120, 40);
            
            var btnText = btn.GetComponentInChildren<Text>();
            btnText.fontSize = 16;
            
            categoryButtons[category] = btn.gameObject;
        }
        
        void SelectCategory(string category)
        {
            currentCategory = category;
            
            // Update button colors
            foreach(var kvp in categoryButtons)
            {
                var img = kvp.Value.GetComponent<Image>();
                img.color = kvp.Key == category ? 
                    new Color(0.2f, 0.4f, 0.6f, 1f) : 
                    new Color(0.1f, 0.1f, 0.2f, 0.8f);
            }
            
            // Update title
            switch(category)
            {
                case "ending":
                    titleText.text = "🏆 엔딩 도감";
                    break;
                case "monster":
                    titleText.text = "👾 몬스터 도감";
                    break;
                case "item":
                    titleText.text = "📦 아이템 도감";
                    break;
            }
            
            // Update completion
            float completion = collectionSystem.GetCompletionRate(category);
            completionText.text = $"완성도: {completion:F1}%";
            completionText.color = completion >= 100 ? Color.green : 
                                  completion >= 50 ? Color.yellow : 
                                  new Color(0.8f, 0.8f, 0.2f, 1f);
            
            RefreshDisplay();
        }
        
        void RefreshDisplay()
        {
            // Clear old content
            foreach(Transform child in contentContainer)
            {
                Destroy(child.gameObject);
            }
            
            var data = collectionSystem.GetData();
            
            switch(currentCategory)
            {
                case "ending":
                    DisplayEndings(data);
                    break;
                case "monster":
                    DisplayMonsters(data);
                    break;
                case "item":
                    DisplayItems(data);
                    break;
            }
        }
        
        void DisplayEndings(CollectionData data)
        {
            // Load all endings
            var endingFiles = Resources.LoadAll<TextAsset>("Json/Endings");
            var allEndings = new List<Ending>();
            
            foreach(var file in endingFiles)
            {
                try
                {
                    if (file.text.TrimStart().StartsWith("["))
                    {
                        var endings = JsonHelper.FromJson<Ending>(file.text);
                        if (endings != null) allEndings.AddRange(endings);
                    }
                }
                catch { }
            }
            
            // Display each ending
            foreach(var ending in allEndings)
            {
                bool discovered = data.discoveredEndings.Contains(ending.id);
                CreateCollectionCard(
                    ending.id,
                    discovered ? ending.name : "???",
                    discovered ? ending.description : "아직 발견하지 못한 엔딩입니다.",
                    discovered,
                    "🏆"
                );
            }
        }
        
        void DisplayMonsters(CollectionData data)
        {
            // Load all monsters
            var monsterFiles = Resources.LoadAll<TextAsset>("Json/Monsters");
            var allMonsters = new List<Monster>();
            
            foreach(var file in monsterFiles)
            {
                try
                {
                    if (file.text.TrimStart().StartsWith("["))
                    {
                        var monsters = JsonHelper.FromJson<Monster>(file.text);
                        if (monsters != null) allMonsters.AddRange(monsters);
                    }
                }
                catch { }
            }
            
            // Display each monster
            foreach(var monster in allMonsters)
            {
                bool discovered = data.discoveredMonsters.Contains(monster.id);
                int killCount = collectionSystem.GetMonsterKillCount(monster.id);
                
                CreateCollectionCard(
                    monster.id,
                    discovered ? monster.name : "???",
                    discovered ? $"CP: {monster.cp}\n처치: {killCount}회" : "아직 조우하지 못한 몬스터입니다.",
                    discovered,
                    "👾"
                );
            }
        }
        
        void DisplayItems(CollectionData data)
        {
            // Load all items
            var itemFiles = Resources.LoadAll<TextAsset>("Json/Items");
            var allItems = new List<Item>();
            
            foreach(var file in itemFiles)
            {
                try
                {
                    if (file.text.TrimStart().StartsWith("["))
                    {
                        var items = JsonHelper.FromJson<Item>(file.text);
                        if (items != null) allItems.AddRange(items);
                    }
                }
                catch { }
            }
            
            // Display each item
            foreach(var item in allItems)
            {
                bool discovered = data.discoveredItems.Contains(item.id);
                int acquiredCount = collectionSystem.GetItemAcquiredCount(item.id);
                
                CreateCollectionCard(
                    item.id,
                    discovered ? item.name : "???",
                    discovered ? $"{item.description}\n획득: {acquiredCount}회" : "아직 발견하지 못한 아이템입니다.",
                    discovered,
                    GetItemIcon(item.tag)
                );
            }
        }
        
        void CreateCollectionCard(string id, string name, string desc, bool discovered, string icon)
        {
            var card = new GameObject($"Card_{id}", typeof(RectTransform));
            card.transform.SetParent(contentContainer, false);
            
            var cardImg = card.AddComponent<Image>();
            cardImg.color = discovered ? 
                new Color(0.15f, 0.15f, 0.2f, 0.9f) : 
                new Color(0.05f, 0.05f, 0.05f, 0.5f);
            
            // Icon
            var iconText = UIHelper.CreateText(card.transform, "Icon", icon, 32,
                                             new Vector2(0.5f, 0.8f), discovered ? Color.white : Color.gray);
            iconText.alignment = TextAnchor.MiddleCenter;
            
            // Name
            var nameText = UIHelper.CreateText(card.transform, "Name", name, 14,
                                             new Vector2(0.5f, 0.55f), discovered ? Color.white : Color.gray);
            nameText.alignment = TextAnchor.MiddleCenter;
            nameText.fontStyle = discovered ? FontStyle.Bold : FontStyle.Normal;
            
            // Description
            var descText = UIHelper.CreateText(card.transform, "Desc", desc, 11,
                                             new Vector2(0.5f, 0.25f), 
                                             discovered ? new Color(0.8f, 0.8f, 0.8f, 1f) : Color.gray);
            descText.alignment = TextAnchor.MiddleCenter;
            
            // Set text bounds
            var nameRect = nameText.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0.05f, 0.45f);
            nameRect.anchorMax = new Vector2(0.95f, 0.65f);
            
            var descRect = descText.GetComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0.05f, 0.05f);
            descRect.anchorMax = new Vector2(0.95f, 0.45f);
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
        
        public void OpenCollection()
        {
            if (collectionPanel != null)
            {
                collectionPanel.SetActive(true);
                SelectCategory(currentCategory); // Refresh on open
            }
        }
        
        public void CloseCollection()
        {
            if (collectionPanel != null)
            {
                collectionPanel.SetActive(false);
            }
        }
        
        void OnCollectionUpdated(string category, string id)
        {
            // Refresh if viewing that category
            if (collectionPanel != null && collectionPanel.activeSelf && currentCategory == category)
            {
                RefreshDisplay();
            }
        }
        
        void OnDestroy()
        {
            if (collectionSystem != null)
            {
                collectionSystem.OnCollectionUpdate -= OnCollectionUpdated;
            }
        }
    }
}