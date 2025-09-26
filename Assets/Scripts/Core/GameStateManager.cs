using UnityEngine;
using System;
using System.Collections.Generic;

namespace Sproject
{
    public enum GameState
    {
        MainMenu,
        CharacterCreation,
        Playing,
        Paused,
        Combat,
        Shopping,
        GameOver,
        Victory
    }
    
    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance { get; private set; }
        
        public GameState CurrentState { get; private set; }
        public event Action<GameState, GameState> OnStateChanged;
        
        // Game statistics
        public int totalChoicesMade = 0;
        public int successfulChoices = 0;
        public int failedChoices = 0;
        public float totalPlayTime = 0;
        public int enemiesDefeated = 0;
        public int questsCompleted = 0;
        
        // Achievements
        private HashSet<string> unlockedAchievements = new HashSet<string>();
        
        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        void Update()
        {
            if (CurrentState == GameState.Playing)
            {
                totalPlayTime += Time.deltaTime;
            }
        }
        
        public void ChangeState(GameState newState)
        {
            var oldState = CurrentState;
            CurrentState = newState;
            OnStateChanged?.Invoke(oldState, newState);
            
            // Handle state-specific logic
            switch (newState)
            {
                case GameState.MainMenu:
                    Time.timeScale = 1f;
                    break;
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
                case GameState.Paused:
                    Time.timeScale = 0f;
                    break;
                case GameState.GameOver:
                    HandleGameOver();
                    break;
                case GameState.Victory:
                    HandleVictory();
                    break;
            }
        }
        
        void HandleGameOver()
        {
            // Calculate final score
            int finalScore = CalculateFinalScore();
            
            // Check for achievements
            CheckAchievements();
            
            // Save high score
            SaveHighScore(finalScore);
        }
        
        void HandleVictory()
        {
            // Similar to game over but with victory bonuses
            int finalScore = CalculateFinalScore() * 2; // Double score for victory
            CheckAchievements();
            UnlockAchievement("first_victory");
            SaveHighScore(finalScore);
        }
        
        int CalculateFinalScore()
        {
            var player = Game.Instance.player;
            int score = 0;
            
            score += player.exp * 10;
            score += player.gold;
            score += player.fame * 50;
            score += successfulChoices * 25;
            score += questsCompleted * 100;
            score += enemiesDefeated * 30;
            
            return score;
        }
        
        public void RecordChoice(bool success)
        {
            totalChoicesMade++;
            if (success)
                successfulChoices++;
            else
                failedChoices++;
            
            // Check for choice-based achievements
            if (totalChoicesMade >= 100)
                UnlockAchievement("centurion");
            if (successfulChoices >= 50)
                UnlockAchievement("lucky");
        }
        
        public void UnlockAchievement(string id)
        {
            if (!unlockedAchievements.Contains(id))
            {
                unlockedAchievements.Add(id);
                ShowAchievementPopup(id);
            }
        }
        
        void ShowAchievementPopup(string id)
        {
            Debug.Log($"Achievement Unlocked: {id}");
            // TODO: Show visual popup
        }
        
        void CheckAchievements()
        {
            var player = Game.Instance.player;
            
            if (player.gold >= 1000)
                UnlockAchievement("wealthy");
            if (player.fame >= 50)
                UnlockAchievement("famous");
            if (player.infamy >= 50)
                UnlockAchievement("notorious");
            if (player.level >= 10)
                UnlockAchievement("veteran");
        }
        
        void SaveHighScore(int score)
        {
            int currentHighScore = PlayerPrefs.GetInt("HighScore", 0);
            if (score > currentHighScore)
            {
                PlayerPrefs.SetInt("HighScore", score);
                PlayerPrefs.Save();
            }
        }
        
        public void SaveGame()
        {
            var saveData = new SaveData
            {
                player = Game.Instance.player,
                currentStoryId = Game.Instance.storyEngine.CurrentStory?.id ?? "start",
                totalPlayTime = totalPlayTime,
                totalChoicesMade = totalChoicesMade,
                successfulChoices = successfulChoices,
                failedChoices = failedChoices,
                unlockedAchievements = new List<string>(unlockedAchievements)
            };
            
            string json = JsonUtility.ToJson(saveData);
            PlayerPrefs.SetString("SaveGame", json);
            PlayerPrefs.Save();
            
            Debug.Log("Game Saved!");
        }
        
        public bool LoadGame()
        {
            if (!PlayerPrefs.HasKey("SaveGame"))
                return false;
            
            string json = PlayerPrefs.GetString("SaveGame");
            var saveData = JsonUtility.FromJson<SaveData>(json);
            
            Game.Instance.player = saveData.player;
            totalPlayTime = saveData.totalPlayTime;
            totalChoicesMade = saveData.totalChoicesMade;
            successfulChoices = saveData.successfulChoices;
            failedChoices = saveData.failedChoices;
            unlockedAchievements = new HashSet<string>(saveData.unlockedAchievements);
            
            Debug.Log("Game Loaded!");
            return true;
        }
        
        [Serializable]
        class SaveData
        {
            public PlayerState player;
            public string currentStoryId;
            public float totalPlayTime;
            public int totalChoicesMade;
            public int successfulChoices;
            public int failedChoices;
            public List<string> unlockedAchievements;
        }
    }
}