// Version: v17-ranking-ui
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace Sproject
{
    public class RankingUI : MonoBehaviour
    {
        private GameObject rankingPanel;
        private Transform rankingContent;
        private GameObject entryPrefab;
        private Text titleText;
        private Dropdown categoryDropdown;
        private Button closeButton;
        private Button clearButton;
        
        // Tab buttons
        private Button totalTabButton;
        private Button expTabButton;
        private Button goldTabButton;
        private Button fameTabButton;
        private Button battleTabButton;
        private Button skillTabButton;
        
        private string currentCategory = "total";
        
        public void Initialize()
        {
            CreateRankingUI();
        }
        
        void CreateRankingUI()
        {
            var canvas = UIHelper.GetCanvas();
            
            // Main panel
            rankingPanel = UIHelper.CreatePanel(canvas, "RankingPanel");
            var bg = rankingPanel.GetComponent<Image>();
            if (bg != null)
                bg.color = new Color(0.1f, 0.1f, 0.15f, 0.98f);
            
            var rect = rankingPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.15f, 0.1f);
            rect.anchorMax = new Vector2(0.85f, 0.9f);
            
            // Title
            titleText = UIHelper.CreateText(rankingPanel.transform, "Title", "🏆 명예의 전당 🏆", 32,
                new Vector2(0.5f, 0.95f), Color.yellow);
            
            // Category tabs
            CreateCategoryTabs();
            
            // Ranking list container
            CreateRankingList();
            
            // Entry prefab
            CreateEntryPrefab();
            
            // Buttons
            CreateButtons();
            
            rankingPanel.SetActive(false);
        }
        
        void CreateCategoryTabs()
        {
            var tabContainer = new GameObject("TabContainer", typeof(RectTransform));
            tabContainer.transform.SetParent(rankingPanel.transform, false);
            
            var tabRect = tabContainer.GetComponent<RectTransform>();
            tabRect.anchorMin = new Vector2(0.05f, 0.85f);
            tabRect.anchorMax = new Vector2(0.95f, 0.92f);
            
            var gridLayout = tabContainer.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(120, 40);
            gridLayout.spacing = new Vector2(5, 0);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            gridLayout.constraintCount = 1;
            gridLayout.childAlignment = TextAnchor.MiddleCenter;
            
            // Create tab buttons
            totalTabButton = CreateTabButton(tabContainer.transform, "전체", "total");
            expTabButton = CreateTabButton(tabContainer.transform, "경험치", "exp");
            goldTabButton = CreateTabButton(tabContainer.transform, "재산", "property");
            fameTabButton = CreateTabButton(tabContainer.transform, "명성", "reputation");
            battleTabButton = CreateTabButton(tabContainer.transform, "전투", "battle");
            skillTabButton = CreateTabButton(tabContainer.transform, "스킬", "skill");
            
            // Set default active tab
            SetActiveTab("total");
        }
        
        Button CreateTabButton(Transform parent, string text, string category)
        {
            var btnObj = new GameObject(category + "Tab", typeof(RectTransform));
            btnObj.transform.SetParent(parent, false);
            
            var btn = btnObj.AddComponent<Button>();
            var img = btnObj.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.25f, 1f);
            
            var btnText = new GameObject("Text", typeof(RectTransform));
            btnText.transform.SetParent(btnObj.transform, false);
            var txt = btnText.AddComponent<Text>();
            txt.text = text;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 14;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            
            var txtRect = btnText.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            
            btn.onClick.AddListener(() => {
                SetActiveTab(category);
                RefreshRankingList();
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayButtonClick();
            });
            
            return btn;
        }
        
        void SetActiveTab(string category)
        {
            currentCategory = category;
            
            // Update tab colors
            UpdateTabColor(totalTabButton, category == "total");
            UpdateTabColor(expTabButton, category == "exp");
            UpdateTabColor(goldTabButton, category == "property");
            UpdateTabColor(fameTabButton, category == "reputation");
            UpdateTabColor(battleTabButton, category == "battle");
            UpdateTabColor(skillTabButton, category == "skill");
        }
        
        void UpdateTabColor(Button tab, bool isActive)
        {
            if (tab != null)
            {
                var img = tab.GetComponent<Image>();
                if (img != null)
                {
                    img.color = isActive ? 
                        new Color(0.3f, 0.5f, 0.7f, 1f) : 
                        new Color(0.2f, 0.2f, 0.25f, 1f);
                }
            }
        }
        
        void CreateRankingList()
        {
            // ScrollView
            var scrollView = new GameObject("ScrollView", typeof(RectTransform));
            scrollView.transform.SetParent(rankingPanel.transform, false);
            
            var scrollRect = scrollView.AddComponent<ScrollRect>();
            var scrollRectTrans = scrollView.GetComponent<RectTransform>();
            scrollRectTrans.anchorMin = new Vector2(0.05f, 0.15f);
            scrollRectTrans.anchorMax = new Vector2(0.95f, 0.83f);
            
            // Viewport
            var viewport = new GameObject("Viewport", typeof(RectTransform));
            viewport.transform.SetParent(scrollView.transform, false);
            viewport.AddComponent<RectMask2D>();
            viewport.AddComponent<Image>().color = new Color(0, 0, 0, 0.3f);
            
            var viewportRect = viewport.GetComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            
            // Content
            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            rankingContent = content.transform;
            
            var contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 100);
            
            // Vertical layout
            var layout = content.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.spacing = 5;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            
            // Content size fitter
            var fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            
            // Setup scroll
            scrollRect.viewport = viewportRect;
            scrollRect.content = contentRect;
            scrollRect.vertical = true;
            scrollRect.horizontal = false;
        }
        
        void CreateEntryPrefab()
        {
            entryPrefab = new GameObject("RankingEntryPrefab", typeof(RectTransform));
            entryPrefab.transform.SetParent(transform, false);
            
            var rect = entryPrefab.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(0, 60);
            
            // Background
            var bg = entryPrefab.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.2f, 0.8f);
            
            // Rank
            var rank = UIHelper.CreateText(entryPrefab.transform, "Rank", "1", 24,
                new Vector2(0.08f, 0.5f), Color.yellow);
            rank.alignment = TextAnchor.MiddleCenter;
            
            // Name
            var name = UIHelper.CreateText(entryPrefab.transform, "Name", "Player", 18,
                new Vector2(0.25f, 0.5f), Color.white);
            name.alignment = TextAnchor.MiddleLeft;
            
            // Score
            var score = UIHelper.CreateText(entryPrefab.transform, "Score", "0", 20,
                new Vector2(0.5f, 0.5f), Color.cyan);
            score.alignment = TextAnchor.MiddleCenter;
            
            // Ending
            var ending = UIHelper.CreateText(entryPrefab.transform, "Ending", "Main", 14,
                new Vector2(0.7f, 0.5f), Color.gray);
            ending.alignment = TextAnchor.MiddleCenter;
            
            // Date
            var date = UIHelper.CreateText(entryPrefab.transform, "Date", "2025-08-31", 12,
                new Vector2(0.85f, 0.5f), Color.gray);
            date.alignment = TextAnchor.MiddleCenter;
            
            entryPrefab.SetActive(false);
        }
        
        void CreateButtons()
        {
            // Close button
            var closeBtnObj = UIHelper.CreateButton(rankingPanel.transform, "CloseBtn", "✖ 닫기",
                new Vector2(0.5f, 0.08f), () => Close());
            closeButton = closeBtnObj.GetComponent<Button>();
            
            var closeRect = closeBtnObj.GetComponent<RectTransform>();
            closeRect.sizeDelta = new Vector2(150, 40);
            
            // Clear button (admin only)
            if (Application.isEditor)
            {
                var clearBtnObj = UIHelper.CreateButton(rankingPanel.transform, "ClearBtn", "🗑 초기화",
                    new Vector2(0.9f, 0.08f), () => ClearRankings());
                clearButton = clearBtnObj.GetComponent<Button>();
                
                var clearRect = clearBtnObj.GetComponent<RectTransform>();
                clearRect.sizeDelta = new Vector2(100, 30);
                
                var clearImg = clearBtnObj.GetComponent<Image>();
                clearImg.color = new Color(0.5f, 0.2f, 0.2f, 1f);
            }
        }
        
        public void Open()
        {
            if (rankingPanel != null)
            {
                rankingPanel.SetActive(true);
                RefreshRankingList();
                
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayUISound("open_menu");
            }
        }
        
        public void Close()
        {
            if (rankingPanel != null)
            {
                rankingPanel.SetActive(false);
                
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayUISound("close_menu");
            }
        }
        
        void RefreshRankingList()
        {
            // Clear existing entries
            foreach (Transform child in rankingContent)
            {
                if (child.gameObject != entryPrefab)
                    Destroy(child.gameObject);
            }
            
            // Get rankings
            var rankings = currentCategory == "total" ?
                RankingSystem.Instance.GetTopRankings(10) :
                RankingSystem.Instance.GetCategoryRankings(currentCategory, 10);
            
            // Create entry UI for each ranking
            for (int i = 0; i < rankings.Count; i++)
            {
                CreateRankingEntry(i + 1, rankings[i]);
            }
            
            // Show empty message if no rankings
            if (rankings.Count == 0)
            {
                var emptyMsg = UIHelper.CreateText(rankingContent, "EmptyMsg",
                    "아직 등록된 기록이 없습니다.\n게임을 완료하여 첫 번째 기록을 남겨보세요!",
                    18, new Vector2(0.5f, 0.5f), Color.gray);
                emptyMsg.alignment = TextAnchor.MiddleCenter;
                
                var msgRect = emptyMsg.GetComponent<RectTransform>();
                msgRect.sizeDelta = new Vector2(0, 100);
            }
        }
        
        void CreateRankingEntry(int rank, RankingEntry entry)
        {
            var entryObj = Instantiate(entryPrefab, rankingContent);
            entryObj.SetActive(true);
            entryObj.name = $"Rank_{rank}";
            
            // Set rank medal for top 3
            var rankText = entryObj.transform.Find("Rank").GetComponent<Text>();
            if (rank == 1)
            {
                rankText.text = "🥇";
                rankText.fontSize = 28;
            }
            else if (rank == 2)
            {
                rankText.text = "🥈";
                rankText.fontSize = 26;
            }
            else if (rank == 3)
            {
                rankText.text = "🥉";
                rankText.fontSize = 24;
            }
            else
            {
                rankText.text = rank.ToString();
            }
            
            // Set name
            var nameText = entryObj.transform.Find("Name").GetComponent<Text>();
            nameText.text = entry.playerName;
            
            // Set score based on category
            var scoreText = entryObj.transform.Find("Score").GetComponent<Text>();
            int displayScore = currentCategory switch
            {
                "exp" => entry.expScore,
                "property" => entry.propertyScore,
                "reputation" => entry.reputationScore,
                "battle" => entry.battleScore,
                "skill" => entry.skillScore,
                _ => entry.totalScore
            };
            scoreText.text = displayScore.ToString("N0");
            
            // Set ending type
            var endingText = entryObj.transform.Find("Ending").GetComponent<Text>();
            endingText.text = GetEndingDisplayName(entry.endingType);
            endingText.color = GetEndingColor(entry.endingType);
            
            // Set date
            var dateText = entryObj.transform.Find("Date").GetComponent<Text>();
            dateText.text = entry.timestamp.ToString("MM/dd");
            
            // Highlight if recent (within 24 hours)
            if ((System.DateTime.Now - entry.timestamp).TotalHours < 24)
            {
                var bg = entryObj.GetComponent<Image>();
                bg.color = new Color(0.2f, 0.25f, 0.3f, 0.9f);
            }
        }
        
        string GetEndingDisplayName(string endingType)
        {
            if (endingType.Contains("Main")) return "메인 엔딩";
            if (endingType.Contains("Sub")) return "서브 엔딩";
            if (endingType.Contains("Death")) return "사망";
            return "엔딩";
        }
        
        Color GetEndingColor(string endingType)
        {
            if (endingType.Contains("Main")) return new Color(1f, 0.8f, 0.2f); // Gold
            if (endingType.Contains("Sub")) return new Color(0.7f, 0.7f, 1f); // Light blue
            if (endingType.Contains("Death")) return new Color(1f, 0.5f, 0.5f); // Light red
            return Color.gray;
        }
        
        void ClearRankings()
        {
            if (RankingSystem.Instance != null)
            {
                RankingSystem.Instance.ClearAllRankings();
                RefreshRankingList();
                
                if (FeedbackSystem.Instance != null)
                {
                    FeedbackSystem.Instance.ShowFloatingText("랭킹 초기화됨", Vector3.zero, Color.yellow, 20);
                }
            }
        }
    }
}