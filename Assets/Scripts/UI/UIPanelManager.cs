// Version: v83 - UI Panel Manager
using UnityEngine;
using System.Collections.Generic;

namespace Sproject
{
    public class UIPanelManager : MonoBehaviour
    {
        private static UIPanelManager instance;
        public static UIPanelManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<UIPanelManager>();
                }
                return instance;
            }
        }
        
        [Header("UI Panels")]
        public GameObject mainMenuPanel;
        public GameObject characterCreationPanel;
        public GameObject storyPanel;
        public GameObject combatPanel;
        public GameObject merchantPanel;
        public GameObject endingPanel;
        public GameObject collectionPanel;
        public GameObject achievementPanel;
        public GameObject rankingPanel;
        public GameObject settingsPanel;
        
        private GameObject currentPanel;
        private Stack<GameObject> panelHistory = new Stack<GameObject>();
        
        void Awake()
        {
            instance = this;
            
            // Auto-find panels if not assigned
            if (mainMenuPanel == null)
                mainMenuPanel = GameObject.Find("MainMenuPanel");
            if (characterCreationPanel == null)
                characterCreationPanel = GameObject.Find("CharacterCreationPanel");
            if (storyPanel == null)
                storyPanel = GameObject.Find("StoryPanel");
            if (combatPanel == null)
                combatPanel = GameObject.Find("CombatPanel");
        }
        
        void Start()
        {
            // Start with main menu
            ShowPanel(mainMenuPanel);
        }
        
        public void ShowPanel(GameObject panel)
        {
            if (panel == null)
            {
                Debug.LogWarning("[UIPanelManager] Panel is null");
                return;
            }
            
            // Hide current panel
            if (currentPanel != null && currentPanel != panel)
            {
                currentPanel.SetActive(false);
            }
            
            // Show new panel
            panel.SetActive(true);
            currentPanel = panel;
            
            // Add to history
            if (panelHistory.Count == 0 || panelHistory.Peek() != panel)
            {
                panelHistory.Push(panel);
            }
            
            Debug.Log($"[UIPanelManager] Showing panel: {panel.name}");
        }
        
        public void ShowMainMenu()
        {
            ShowPanel(mainMenuPanel);
        }
        
        public void ShowCharacterCreation()
        {
            ShowPanel(characterCreationPanel);
        }
        
        public void ShowStory()
        {
            ShowPanel(storyPanel);
        }
        
        public void ShowCombat()
        {
            ShowPanel(combatPanel);
        }
        
        public void ShowMerchant()
        {
            ShowPanel(merchantPanel);
        }
        
        public void ShowEnding()
        {
            ShowPanel(endingPanel);
        }
        
        public void GoBack()
        {
            if (panelHistory.Count > 1)
            {
                panelHistory.Pop(); // Remove current
                GameObject previousPanel = panelHistory.Pop(); // Get previous
                ShowPanel(previousPanel);
            }
        }
        
        public void HideAllPanels()
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (characterCreationPanel != null) characterCreationPanel.SetActive(false);
            if (storyPanel != null) storyPanel.SetActive(false);
            if (combatPanel != null) combatPanel.SetActive(false);
            if (merchantPanel != null) merchantPanel.SetActive(false);
            if (endingPanel != null) endingPanel.SetActive(false);
            if (collectionPanel != null) collectionPanel.SetActive(false);
            if (achievementPanel != null) achievementPanel.SetActive(false);
            if (rankingPanel != null) rankingPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
        }
        
        public bool IsPanelActive(GameObject panel)
        {
            return panel != null && panel.activeSelf;
        }
    }
}