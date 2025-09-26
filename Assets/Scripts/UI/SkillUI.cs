// Version: v13-skill-system
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sproject
{
    public class SkillUI : MonoBehaviour
    {
        private GameObject skillPanel;
        public GameObject GetPanel() => skillPanel;
        private Transform skillListContent;
        private GameObject skillItemPrefab;
        private Text skillPointsText;
        private SkillSystem skillSystem;
        private PlayerState playerState;
        
        void Start()
        {
            CreateUI();
        }
        
        void CreateUI()
        {
            // 스킬 패널 생성
            skillPanel = new GameObject("SkillPanel");
            skillPanel.transform.SetParent(transform);
            
            var canvas = skillPanel.AddComponent<CanvasGroup>();
            canvas.alpha = 0;
            canvas.blocksRaycasts = false;
            
            var rect = skillPanel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // 배경
            var bg = new GameObject("Background");
            bg.transform.SetParent(skillPanel.transform);
            var bgImg = bg.AddComponent<Image>();
            bgImg.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);
            var bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0.2f, 0.1f);
            bgRect.anchorMax = new Vector2(0.8f, 0.9f);
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            
            // 타이틀
            var title = new GameObject("Title");
            title.transform.SetParent(bg.transform);
            var titleText = title.AddComponent<Text>();
            titleText.text = "스킬";
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 24;
            titleText.color = Color.white;
            titleText.alignment = TextAnchor.MiddleCenter;
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.9f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;
            
            // 스킬 포인트 표시
            var pointsObj = new GameObject("SkillPoints");
            pointsObj.transform.SetParent(bg.transform);
            skillPointsText = pointsObj.AddComponent<Text>();
            skillPointsText.text = "스킬 포인트: 0";
            skillPointsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            skillPointsText.fontSize = 18;
            skillPointsText.color = Color.yellow;
            skillPointsText.alignment = TextAnchor.MiddleRight;
            var pointsRect = pointsObj.GetComponent<RectTransform>();
            pointsRect.anchorMin = new Vector2(0.5f, 0.85f);
            pointsRect.anchorMax = new Vector2(0.95f, 0.9f);
            pointsRect.offsetMin = Vector2.zero;
            pointsRect.offsetMax = Vector2.zero;
            
            // 스크롤 뷰
            var scrollView = new GameObject("ScrollView");
            scrollView.transform.SetParent(bg.transform);
            var scrollRect = scrollView.AddComponent<ScrollRect>();
            var scrollRectTrans = scrollView.GetComponent<RectTransform>();
            scrollRectTrans.anchorMin = new Vector2(0.05f, 0.1f);
            scrollRectTrans.anchorMax = new Vector2(0.95f, 0.85f);
            scrollRectTrans.offsetMin = Vector2.zero;
            scrollRectTrans.offsetMax = Vector2.zero;
            
            // 뷰포트
            var viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollView.transform);
            var viewportRect = viewport.AddComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.offsetMin = Vector2.zero;
            viewportRect.offsetMax = Vector2.zero;
            viewport.AddComponent<Mask>();
            viewport.AddComponent<Image>().color = new Color(0, 0, 0, 0.1f);
            
            // 컨텐츠
            var content = new GameObject("Content");
            content.transform.SetParent(viewport.transform);
            skillListContent = content.transform;
            var contentRect = content.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 0);
            
            var layout = content.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 5;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            
            content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            
            scrollRect.content = contentRect;
            scrollRect.viewport = viewportRect;
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            
            // 닫기 버튼
            var closeBtn = new GameObject("CloseButton");
            closeBtn.transform.SetParent(bg.transform);
            var closeBtnImg = closeBtn.AddComponent<Image>();
            closeBtnImg.color = new Color(0.8f, 0.2f, 0.2f);
            var closeBtnRect = closeBtn.GetComponent<RectTransform>();
            closeBtnRect.anchorMin = new Vector2(0.35f, 0.02f);
            closeBtnRect.anchorMax = new Vector2(0.65f, 0.08f);
            closeBtnRect.offsetMin = Vector2.zero;
            closeBtnRect.offsetMax = Vector2.zero;
            
            var closeBtnText = new GameObject("Text");
            closeBtnText.transform.SetParent(closeBtn.transform);
            var closeText = closeBtnText.AddComponent<Text>();
            closeText.text = "닫기";
            closeText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            closeText.fontSize = 16;
            closeText.color = Color.white;
            closeText.alignment = TextAnchor.MiddleCenter;
            var closeTextRect = closeBtnText.GetComponent<RectTransform>();
            closeTextRect.anchorMin = Vector2.zero;
            closeTextRect.anchorMax = Vector2.one;
            closeTextRect.offsetMin = Vector2.zero;
            closeTextRect.offsetMax = Vector2.zero;
            
            var closeBtnComp = closeBtn.AddComponent<Button>();
            closeBtnComp.targetGraphic = closeBtnImg;
            closeBtnComp.onClick.AddListener(Hide);
            
            // 스킬 아이템 프리팹 생성
            CreateSkillItemPrefab();
        }
        
        void CreateSkillItemPrefab()
        {
            skillItemPrefab = new GameObject("SkillItemPrefab");
            skillItemPrefab.SetActive(false);
            
            var rect = skillItemPrefab.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(0, 80);
            
            var bg = skillItemPrefab.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            // 스킬 이름
            var nameObj = new GameObject("Name");
            nameObj.transform.SetParent(skillItemPrefab.transform);
            var nameText = nameObj.AddComponent<Text>();
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameText.fontSize = 16;
            nameText.color = Color.white;
            nameText.alignment = TextAnchor.MiddleLeft;
            var nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0.05f, 0.5f);
            nameRect.anchorMax = new Vector2(0.4f, 0.9f);
            nameRect.offsetMin = Vector2.zero;
            nameRect.offsetMax = Vector2.zero;
            
            // 스킬 레벨
            var levelObj = new GameObject("Level");
            levelObj.transform.SetParent(skillItemPrefab.transform);
            var levelText = levelObj.AddComponent<Text>();
            levelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            levelText.fontSize = 14;
            levelText.color = Color.yellow;
            levelText.alignment = TextAnchor.MiddleCenter;
            var levelRect = levelObj.GetComponent<RectTransform>();
            levelRect.anchorMin = new Vector2(0.4f, 0.5f);
            levelRect.anchorMax = new Vector2(0.5f, 0.9f);
            levelRect.offsetMin = Vector2.zero;
            levelRect.offsetMax = Vector2.zero;
            
            // 스킬 설명
            var descObj = new GameObject("Description");
            descObj.transform.SetParent(skillItemPrefab.transform);
            var descText = descObj.AddComponent<Text>();
            descText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            descText.fontSize = 12;
            descText.color = new Color(0.7f, 0.7f, 0.7f);
            descText.alignment = TextAnchor.MiddleLeft;
            var descRect = descObj.GetComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0.05f, 0.1f);
            descRect.anchorMax = new Vector2(0.95f, 0.5f);
            descRect.offsetMin = Vector2.zero;
            descRect.offsetMax = Vector2.zero;
            
            // 태그 (positive/negative/combat)
            var tagObj = new GameObject("Tag");
            tagObj.transform.SetParent(skillItemPrefab.transform);
            var tagText = tagObj.AddComponent<Text>();
            tagText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tagText.fontSize = 12;
            tagText.alignment = TextAnchor.MiddleRight;
            var tagRect = tagObj.GetComponent<RectTransform>();
            tagRect.anchorMin = new Vector2(0.7f, 0.5f);
            tagRect.anchorMax = new Vector2(0.95f, 0.9f);
            tagRect.offsetMin = Vector2.zero;
            tagRect.offsetMax = Vector2.zero;
        }
        
        public void Initialize(SkillSystem system, PlayerState state)
        {
            skillSystem = system;
            playerState = state;
        }
        
        public void Show()
        {
            if(skillPanel == null) return;
            
            var canvas = skillPanel.GetComponent<CanvasGroup>();
            canvas.alpha = 1;
            canvas.blocksRaycasts = true;
            
            RefreshSkillList();
        }
        
        public void Close()
        {
            Hide();
        }
        
        public void Hide()
        {
            if(skillPanel == null) return;
            
            var canvas = skillPanel.GetComponent<CanvasGroup>();
            canvas.alpha = 0;
            canvas.blocksRaycasts = false;
        }
        
        public void Toggle()
        {
            if(skillPanel == null) 
            {
                CreateUI();
                Initialize(null, null);
            }
            
            if(skillPanel != null)
            {
                var canvas = skillPanel.GetComponent<CanvasGroup>();
                if(canvas != null)
                {
                    if(canvas.alpha > 0)
                        Hide();
                    else
                        Show();
                }
            }
        }
        
        void RefreshSkillList()
        {
            // null 체크 추가
            if(skillListContent == null || skillItemPrefab == null) return;
            
            // 기존 아이템 제거 (안전한 방식)
            for(int i = skillListContent.childCount - 1; i >= 0; i--)
            {
                var child = skillListContent.GetChild(i);
                if(child != null && child.gameObject != skillItemPrefab)
                    Destroy(child.gameObject);
            }
            
            // 플레이어 스킬 표시
            var skills = skillSystem.GetPlayerSkills();
            foreach(var skill in skills)
            {
                CreateSkillItem(skill);
            }
            
            // 스킬 포인트 업데이트
            UpdateSkillPoints();
        }
        
        void CreateSkillItem(Skill skill)
        {
            var item = Instantiate(skillItemPrefab, skillListContent);
            item.SetActive(true);
            
            var nameText = item.transform.Find("Name")?.GetComponent<Text>();
            if(nameText) nameText.text = skill.name;
            
            var levelText = item.transform.Find("Level")?.GetComponent<Text>();
            if(levelText) levelText.text = $"Lv.{skill.level}";
            
            var descText = item.transform.Find("Description")?.GetComponent<Text>();
            if(descText) descText.text = skill.description;
            
            var tagText = item.transform.Find("Tag")?.GetComponent<Text>();
            if(tagText)
            {
                tagText.text = skill.tag;
                switch(skill.tag)
                {
                    case "positive":
                        tagText.color = Color.green;
                        break;
                    case "negative":
                        tagText.color = Color.red;
                        break;
                    case "combat":
                        tagText.color = new Color(1f, 0.5f, 0f); // Orange
                        break;
                }
            }
        }
        
        void UpdateSkillPoints()
        {
            // 스킬 포인트는 레벨업 시 획득 (추후 구현)
            if(skillPointsText)
            {
                int points = 0; // TODO: 실제 스킬 포인트 시스템 구현
                skillPointsText.text = $"스킬 포인트: {points}";
            }
        }
        
        // 레벨업 시 스킬 선택 UI
        public void ShowLevelUpSkillSelection(List<Skill> skills)
        {
            if(skills == null || skills.Count == 0) return;
            
            // 레벨업 스킬 선택 팝업
            var canvas = UIHelper.GetCanvas();
            var popup = UIHelper.CreatePanel(canvas, "LevelUpSkills");
            var bg = popup.GetComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.98f);
            
            // 타이틀
            var title = UIHelper.CreateText(popup.transform, "Title", "🌟 레벨 업! 스킬을 선택하세요 🌟", 24,
                                          new Vector2(0.5f, 0.85f), Color.yellow);
            title.fontStyle = FontStyle.Bold;
            title.alignment = TextAnchor.MiddleCenter;
            
            // 스킬 선택 버튼들
            float yPos = 0.6f;
            foreach(var skill in skills)
            {
                var skillBtn = UIHelper.CreateButton(popup.transform, skill.id, "", 
                                                   new Vector2(0.5f, yPos), () => 
                {
                    if(skillSystem != null)
                    {
                        skillSystem.LearnSkill(skill.id);
                        if(skillPanel != null && skillPanel.activeInHierarchy)
                            RefreshSkillList();
                    }
                    Destroy(popup);
                });
                
                var btnRect = skillBtn.GetComponent<RectTransform>();
                btnRect.sizeDelta = new Vector2(350, 80);
                
                // 스킬 정보 표시
                var btnText = skillBtn.GetComponentInChildren<Text>();
                string tagColor = skill.tag == "positive" ? "green" : 
                                skill.tag == "negative" ? "red" : "orange";
                btnText.text = $"<b>{skill.name}</b>\n<color={tagColor}>[{skill.tag}]</color> {skill.description}";
                btnText.fontSize = 14;
                
                yPos -= 0.2f;
            }
            
            // 랜덤 선택 버튼
            var randomBtn = UIHelper.CreateButton(popup.transform, "Random", "🎲 랜덤 선택",
                                                new Vector2(0.5f, 0.1f), () =>
            {
                if(skills.Count > 0 && skillSystem != null)
                {
                    var randomSkill = skills[Random.Range(0, skills.Count)];
                    skillSystem.LearnSkill(randomSkill.id);
                    if(skillPanel != null && skillPanel.activeInHierarchy)
                        RefreshSkillList();
                }
                Destroy(popup);
            });
            
            var randomRect = randomBtn.GetComponent<RectTransform>();
            randomRect.sizeDelta = new Vector2(200, 40);
        }
    }
}