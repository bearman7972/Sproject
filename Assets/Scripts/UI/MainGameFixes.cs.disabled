// Version: v245 - Main Game Text Fixes
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace Sproject
{
    /// <summary>
    /// Î©îÏù∏ Í≤åÏûÑ ?çÏä§??Î∞?UI Î¨∏Ï†ú ?òÏ†ï
    /// </summary>
    public class MainGameFixes : MonoBehaviour
    {
        private static MainGameFixes instance;
        
        void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }
        
        void Start()
        {
            InvokeRepeating(nameof(FixTextIssues), 0.5f, 1f);
        }
        
        void FixTextIssues()
        {
            // 1. Î≥¥ÏÉÅ ?çÏä§???ÑÏñ¥?∞Í∏∞ ?òÏ†ï
            FixRewardTextFormat();
            
            // 2. ?†ÌÉùÏßÄ ?ïÎ•† ?çÏä§???ÑÏπò ?òÏ†ï
            FixChoicePercentagePosition();
            
            // 3. HUD ?çÏä§??Í≤πÏπ® Î∞©Ï?
            FixHUDOverlap();
            
            // 4. ?ÑÏù¥???¥Î¶Ñ ?úÏ???            StandardizeItemNames();
        }
        
        void FixRewardTextFormat()
        {
            // StoryPanel??Î™®Îì† ?çÏä§???ïÏù∏
            var storyPanel = GameObject.Find("StoryPanel");
            if (!storyPanel) return;
            
            var texts = storyPanel.GetComponentsInChildren<Text>();
            foreach (var text in texts)
            {
                // Î∂ôÏñ¥?àÎäî ?ÑÏù¥???òÏ†ï
                if (text.text.Contains("PotiRope"))
                {
                    text.text = text.text.Replace("PotiRope", "Potion, Rope");
                }
                
                if (text.text.Contains("Sword+"))
                {
                    text.text = text.text.Replace("Sword+", "Sword + ");
                }
                
                // + Í∏∞Ìò∏ ?ÑÏñ¥?∞Í∏∞
                if (text.text.Contains("+") && !text.text.Contains(" + "))
                {
                    // ?´Ïûê+?´Ïûê???úÏô∏
                    var fixedText = System.Text.RegularExpressions.Regex.Replace(
                        text.text, 
                        @"([a-zA-ZÍ∞Ä-??)(\+)([a-zA-ZÍ∞Ä-??)", 
                        "$1 + $3"
                    );
                    text.text = fixedText;
                }
                
                // ?ÑÏù¥??Î¶¨Ïä§??Íµ¨Î∂Ñ??Ï∂îÍ?
                if (text.text.Contains("?çÎìù:"))
                {
                    var items = text.text.Split('+');
                    if (items.Length > 1)
                    {
                        text.text = "?çÎìù: " + string.Join(", ", items).Replace("?çÎìù: ", "");
                    }
                }
            }
        }
        
        void FixChoicePercentagePosition()
        {
            var choicePanel = GameObject.Find("ChoicePanel");
            if (!choicePanel) return;
            
            var choices = choicePanel.GetComponentsInChildren<Button>();
            foreach (var button in choices)
            {
                // ?ïÎ•† ?çÏä§??Ï∞æÍ∏∞
                var texts = button.GetComponentsInChildren<Text>();
                foreach (var text in texts)
                {
                    if (text.text.Contains("%"))
                    {
                        // Î≤ÑÌäº ?¥Î?Î°??¥Îèô
                        var rect = text.GetComponent<RectTransform>();
                        
                        // Î∂ÄÎ™®Í? Î≤ÑÌäº?∏Ï? ?ïÏù∏
                        if (text.transform.parent != button.transform)
                        {
                            text.transform.SetParent(button.transform, false);
                        }
                        
                        // ?ÑÏπò Ï°∞Ï†ï (?∞Ï∏° ?ïÎ†¨)
                        rect.anchorMin = new Vector2(0.75f, 0.2f);
                        rect.anchorMax = new Vector2(0.95f, 0.8f);
                        rect.anchoredPosition = Vector2.zero;
                        rect.sizeDelta = Vector2.zero;
                        
                        // ?§Ì???Ï°∞Ï†ï
                        text.alignment = TextAnchor.MiddleRight;
                        text.fontSize = 16;
                        text.color = new Color(0.8f, 1f, 0.8f, 1f); // ?∞Ìïú ?πÏÉâ
                        
                        // Í∑∏Î¶º???®Í≥º
                        var shadow = text.gameObject.GetComponent<Shadow>() ?? 
                                    text.gameObject.AddComponent<Shadow>();
                        shadow.effectColor = Color.black;
                        shadow.effectDistance = new Vector2(1, -1);
                    }
                    else if (!text.text.Contains("Choice"))
                    {
                        // Î©îÏù∏ ?çÏä§?∏Îäî ?ºÏ™Ω ?ïÎ†¨
                        var rect = text.GetComponent<RectTransform>();
                        rect.anchorMin = new Vector2(0.05f, 0.2f);
                        rect.anchorMax = new Vector2(0.7f, 0.8f);
                        text.alignment = TextAnchor.MiddleLeft;
                    }
                }
            }
        }
        
        void FixHUDOverlap()
        {
            // TopBar Ï∞æÍ∏∞
            var topBar = GameObject.Find("TopBar");
            if (!topBar) return;
            
            // ?àÏù¥?ÑÏõÉ Í∑∏Î£π Ï∂îÍ? (?êÎèô ?ïÎ†¨)
            var layoutGroup = topBar.GetComponent<HorizontalLayoutGroup>();
            if (!layoutGroup)
            {
                layoutGroup = topBar.AddComponent<HorizontalLayoutGroup>();
                layoutGroup.spacing = 20f;
                layoutGroup.padding = new RectOffset(20, 20, 10, 10);
                layoutGroup.childAlignment = TextAnchor.MiddleCenter;
                layoutGroup.childControlWidth = true;
                layoutGroup.childControlHeight = false;
                layoutGroup.childForceExpandWidth = false;
                layoutGroup.childForceExpandHeight = false;
            }
            
            // Í∞??îÏÜåÎ≥ÑÎ°ú ÏµúÏÜå ?àÎπÑ ?§Ï†ï
            var children = topBar.GetComponentsInChildren<Text>();
            foreach (var text in children)
            {
                var layoutElement = text.gameObject.GetComponent<LayoutElement>();
                if (!layoutElement)
                {
                    layoutElement = text.gameObject.AddComponent<LayoutElement>();
                    layoutElement.minWidth = 80f;
                    layoutElement.preferredWidth = 120f;
                }
            }
        }
        
        void StandardizeItemNames()
        {
            var allTexts = FindObjectsByType<Text>(FindObjectsSortMode.None);
            
            foreach (var text in allTexts)
            {
                // ?ÑÏù¥???¥Î¶Ñ ?úÏ???                text.text = text.text
                    .Replace("health potion", "Health Potion")
                    .Replace("Health potion", "Health Potion")
                    .Replace("iron sword", "Iron Sword")
                    .Replace("Iron sword", "Iron Sword")
                    .Replace("rope", "Rope")
                    .Replace("PotiRope", "Potion, Rope")
                    .Replace("Poti", "Potion")
                    .Replace("...", "??); // ÎßêÏ§Ñ?ÑÌëú ?µÏùº
                    
                // ?òÎ¶∞ ?çÏä§??Î≥µÍµ¨
                if (text.text.EndsWith("Poti"))
                {
                    text.text = text.text.Replace("Poti", "Potion");
                }
            }
        }
        
        public void ShowItemAcquired(string itemName, int amount = 1)
        {
            // ?ÑÏù¥???çÎìù ???úÏ? ?¨Îß∑?ºÎ°ú ?úÏãú
            var formattedText = amount > 1 
                ? $"+ {itemName} x{amount}" 
                : $"+ {itemName}";
                
            // FeedbackSystem ?∞Îèô
            var feedback = FeedbackSystem.Instance;
            if (feedback)
            {
                feedback.ShowFloatingText(formattedText, Vector3.zero, Color.yellow, 24);
            }
            else
            {
                Debug.Log($"[Item] {formattedText}");
            }
        }
    }
}