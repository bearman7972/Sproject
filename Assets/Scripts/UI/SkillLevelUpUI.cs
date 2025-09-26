// Version: v82 - Enhanced Skill UI with Level Display
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Sproject
{
    public class SkillLevelUpUI : MonoBehaviour
    {
        [Header("UI References")]
        public GameObject levelUpPanel;
        public Text levelUpTitle;
        public Transform skillButtonContainer;
        public GameObject skillButtonPrefab;
        public Button confirmButton;
        
        private SkillSystem skillSystem;
        private PlayerState playerState;
        private Skill selectedSkill;
        private System.Action<string> onSkillSelected;
        
        public void Initialize(SkillSystem system, PlayerState player)
        {
            skillSystem = system;
            playerState = player;
        }
        
        public void ShowLevelUpChoice(System.Action<string> callback)
        {
            onSkillSelected = callback;
            levelUpPanel.SetActive(true);
            
            // Clear existing buttons
            foreach (Transform child in skillButtonContainer)
            {
                Destroy(child.gameObject);
            }
            
            // Get available skills
            var availableSkills = skillSystem.GetRandomLevelUpSkills(3);
            
            // Create skill buttons
            foreach (var skill in availableSkills)
            {
                CreateSkillButton(skill);
            }
            
            // Disable confirm until selection
            confirmButton.interactable = false;
            confirmButton.onClick.RemoveAllListeners();
            confirmButton.onClick.AddListener(ConfirmSelection);
        }
        
        void CreateSkillButton(Skill skill)
        {
            GameObject buttonObj = Instantiate(skillButtonPrefab, skillButtonContainer);
            
            // Setup button appearance
            var button = buttonObj.GetComponent<Button>();
            var texts = buttonObj.GetComponentsInChildren<Text>();
            
            // Get current level
            int currentLevel = skillSystem.GetSkillLevel(skill.id);
            int maxLevel = skill.maxLevel > 0 ? skill.maxLevel : 10;
            float expPercent = skillSystem.GetSkillExperiencePercent(skill.id);
            
            // Main text
            if (texts.Length > 0)
            {
                string levelText = currentLevel == 0 ? "NEW!" : $"Lv.{currentLevel}→{currentLevel + 1}";
                texts[0].text = $"{skill.name}\n<size=10>{levelText}</size>";
                texts[0].fontStyle = FontStyle.Bold;
            }
            
            // Description text
            if (texts.Length > 1)
            {
                string description = skill.description;
                
                // Add level-based bonus info
                if (currentLevel > 0)
                {
                    float currentBonus = 1f + (currentLevel - 1) * 0.2f;
                    float nextBonus = 1f + currentLevel * 0.2f;
                    description += $"\n<color=yellow>효과: {currentBonus:F1}x → {nextBonus:F1}x</color>";
                }
                else
                {
                    description += "\n<color=green>새로운 스킬!</color>";
                }
                
                texts[1].text = description;
                texts[1].fontSize = 11;
            }
            
            // Tag indicator
            GameObject tagObj = new GameObject("Tag");
            tagObj.transform.SetParent(buttonObj.transform, false);
            
            var tagRect = tagObj.AddComponent<RectTransform>();
            tagRect.anchorMin = new Vector2(0.85f, 0.85f);
            tagRect.anchorMax = new Vector2(1f, 1f);
            tagRect.offsetMin = Vector2.zero;
            tagRect.offsetMax = Vector2.zero;
            
            var tagText = tagObj.AddComponent<Text>();
            tagText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tagText.fontSize = 12;
            tagText.alignment = TextAnchor.MiddleCenter;
            
            // Set tag color and text
            switch (skill.tag)
            {
                case "combat":
                    tagText.text = "⚔️";
                    tagText.color = Color.red;
                    break;
                case "magic":
                    tagText.text = "✨";
                    tagText.color = new Color(0.5f, 0, 1);
                    break;
                case "positive":
                    tagText.text = "✅";
                    tagText.color = Color.green;
                    break;
                case "negative":
                    tagText.text = "❌";
                    tagText.color = Color.red;
                    break;
                default:
                    tagText.text = "●";
                    tagText.color = Color.gray;
                    break;
            }
            
            // Experience bar
            if (currentLevel > 0 && currentLevel < maxLevel)
            {
                GameObject expBar = new GameObject("ExpBar");
                expBar.transform.SetParent(buttonObj.transform, false);
                
                var expRect = expBar.AddComponent<RectTransform>();
                expRect.anchorMin = new Vector2(0.1f, 0.05f);
                expRect.anchorMax = new Vector2(0.9f, 0.1f);
                expRect.offsetMin = Vector2.zero;
                expRect.offsetMax = Vector2.zero;
                
                // Background
                var bgImage = expBar.AddComponent<Image>();
                bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
                
                // Fill
                GameObject fill = new GameObject("Fill");
                fill.transform.SetParent(expBar.transform, false);
                
                var fillRect = fill.AddComponent<RectTransform>();
                fillRect.anchorMin = Vector2.zero;
                fillRect.anchorMax = new Vector2(expPercent / 100f, 1);
                fillRect.offsetMin = Vector2.zero;
                fillRect.offsetMax = Vector2.zero;
                
                var fillImage = fill.AddComponent<Image>();
                fillImage.color = new Color(0, 1, 0, 0.6f);
            }
            
            // Button click handler
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => SelectSkill(skill));
            
            // Hover effect
            var trigger = buttonObj.AddComponent<UnityEngine.EventSystems.EventTrigger>();
            
            var enterEntry = new UnityEngine.EventSystems.EventTrigger.Entry();
            enterEntry.eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter;
            enterEntry.callback.AddListener((data) => {
                buttonObj.transform.localScale = Vector3.one * 1.05f;
            });
            trigger.triggers.Add(enterEntry);
            
            var exitEntry = new UnityEngine.EventSystems.EventTrigger.Entry();
            exitEntry.eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit;
            exitEntry.callback.AddListener((data) => {
                buttonObj.transform.localScale = Vector3.one;
            });
            trigger.triggers.Add(exitEntry);
        }
        
        void SelectSkill(Skill skill)
        {
            selectedSkill = skill;
            confirmButton.interactable = true;
            
            // Highlight selected button
            foreach (Transform child in skillButtonContainer)
            {
                var image = child.GetComponent<Image>();
                if (image != null)
                {
                    image.color = Color.white;
                }
            }
            
            // Highlight current selection
            var selectedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            if (selectedButton != null)
            {
                var image = selectedButton.GetComponent<Image>();
                if (image != null)
                {
                    image.color = new Color(1, 1, 0.8f);
                }
            }
        }
        
        void ConfirmSelection()
        {
            if (selectedSkill != null && onSkillSelected != null)
            {
                onSkillSelected(selectedSkill.id);
                
                // Add experience to the skill
                skillSystem.AddSkillExperience(selectedSkill.id, 50f);
                
                // Show level up effect
                ShowLevelUpEffect(selectedSkill);
            }
            
            levelUpPanel.SetActive(false);
        }
        
        void ShowLevelUpEffect(Skill skill)
        {
            GameObject effectObj = new GameObject("LevelUpEffect");
            effectObj.transform.SetParent(transform, false);
            
            var rect = effectObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.4f, 0.5f);
            rect.anchorMax = new Vector2(0.6f, 0.6f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var text = effectObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = $"{skill.name} LEVEL UP!";
            text.fontSize = 24;
            text.color = Color.yellow;
            text.alignment = TextAnchor.MiddleCenter;
            
            var outline = effectObj.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(2, 2);
            
            // Animate
            StartCoroutine(AnimateLevelUpEffect(effectObj));
        }
        
        System.Collections.IEnumerator AnimateLevelUpEffect(GameObject effect)
        {
            float duration = 2f;
            float elapsed = 0;
            Vector3 startPos = effect.transform.localPosition;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Move up
                effect.transform.localPosition = startPos + Vector3.up * t * 100;
                
                // Fade out
                var text = effect.GetComponent<Text>();
                if (text != null)
                {
                    Color c = text.color;
                    c.a = 1 - t;
                    text.color = c;
                }
                
                yield return null;
            }
            
            Destroy(effect);
        }
    }
}