// Version: v44
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    public class StoryUI : MonoBehaviour
    {
        // UI References
        public Text storyText;
        public Transform choiceContainer;
        public GameObject choiceButtonPrefab;
        
        // Story system reference
        private StoryEngine storyEngine;
        private PlayerState player;
        
        void Awake()
        {
            Debug.Log("[StoryUI] Awake called");
        }
        
        public void Initialize(StoryEngine engine, PlayerState playerState)
        {
            Debug.Log("[StoryUI] Initialize called");
            storyEngine = engine;
            player = playerState;
            
            // Check if UI elements exist in Game.cs
            var game = Game.Instance;
            if (game != null)
            {
                if (storyText == null) storyText = game.storyText;
                if (choiceContainer == null) choiceContainer = game.choiceContainer;
                if (choiceButtonPrefab == null) choiceButtonPrefab = game.choiceButtonPrefab;
            }
        }
        
        public void DisplayStory(Story story)
        {
            if (story == null)
            {
                Debug.LogWarning("[StoryUI] DisplayStory called with null story");
                return;
            }
            
            Debug.Log($"[StoryUI] Displaying story: {story.id} with {story.choices?.Count ?? 0} choices");
            
            // Display story text
            if (storyText != null)
            {
                storyText.text = story.text;
            }
            
            // Display choices
            DisplayChoices(story.choices);
        }
        
        void DisplayChoices(List<Choice> choices)
        {
            // Clear old choices
            if (choiceContainer != null)
            {
                foreach (Transform child in choiceContainer)
                {
                    if (child.gameObject != choiceButtonPrefab)
                        Destroy(child.gameObject);
                }
            }
            
            if (choices == null || choices.Count == 0)
            {
                Debug.LogWarning("[StoryUI] No choices to display, creating default continue choice");
                // Create a default continue choice
                choices = new List<Choice>
                {
                    new Choice 
                    { 
                        text = "계속하기", 
                        stat = "", 
                        baseChance = 100,
                        successRewards = new List<Reward>(),
                        failPenalties = new List<Reward>()
                    }
                };
            }
            
            // Create choice buttons
            for (int i = 0; i < choices.Count; i++)
            {
                CreateChoiceButton(choices[i], i);
            }
        }
        
        void CreateChoiceButton(Choice choice, int index)
        {
            if (choiceButtonPrefab == null || choiceContainer == null) 
            {
                Debug.LogError("[StoryUI] Cannot create choice button - prefab or container is null");
                return;
            }
            
            var btnGO = Instantiate(choiceButtonPrefab, choiceContainer);
            btnGO.SetActive(true);
            
            // Setup button text
            var btnText = btnGO.transform.Find("Text")?.GetComponent<Text>();
            if (btnText != null)
            {
                string icon = GetChoiceIcon(choice);
                btnText.text = $"{icon} {choice.text}";
            }
            
            // Setup success rate text
            var rateText = btnGO.transform.Find("RateText")?.GetComponent<Text>();
            if (rateText != null && !string.IsNullOrEmpty(choice.stat))
            {
                int chance = choice.GetSuccessChance(player);
                string color = chance >= 70 ? "#90EE90" : chance >= 40 ? "#FFFF99" : "#FFB6C1";
                rateText.text = $"<color={color}>{chance}%</color>";
            }
            
            // Setup button click handler
            var button = btnGO.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => OnChoiceSelected(index));
            }
        }
        
        void OnChoiceSelected(int index)
        {
            Debug.Log($"[StoryUI] Choice {index} selected");
            
            // Process choice through story engine
            if (storyEngine != null)
            {
                bool success = storyEngine.ProcessChoice(index);
                
                // Show feedback
                if (FeedbackSystem.Instance != null)
                {
                    if (success)
                        FeedbackSystem.Instance.ShowSuccess("성공!");
                    else
                        FeedbackSystem.Instance.ShowFailure("실패...");
                }
            }
            
            // Update display with next story
            if (Game.Instance != null)
            {
                Game.Instance.UpdateDisplay();
            }
        }
        
        string GetChoiceIcon(Choice choice)
        {
            if (!string.IsNullOrEmpty(choice.stat))
            {
                switch(choice.stat.ToUpper())
                {
                    case "STR": return "💪";
                    case "DEX": return "🏃";
                    case "INT": return "🧠";
                    case "DIV": return "✨";
                    case "CON": return "❤️";
                    case "MNT": return "🔮";
                    default: return "⚡";
                }
            }
            
            // Check text content for special choices
            if (choice.text.Contains("상인") || choice.text.Contains("거래"))
                return "🏪";
            if (choice.text.Contains("전투") || choice.text.Contains("싸"))
                return "⚔️";
            if (choice.text.Contains("도망") || choice.text.Contains("피"))
                return "🏃";
            if (choice.text.Contains("대화") || choice.text.Contains("말"))
                return "💬";
            
            return "▶";
        }
    }
}
