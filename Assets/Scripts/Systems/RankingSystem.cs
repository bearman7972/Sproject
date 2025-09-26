// Version: v17-ranking-system
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Sproject
{
    [System.Serializable]
    public class RankingEntry
    {
        public string playerName;
        public int totalScore;
        public int expScore;
        public int propertyScore;
        public int reputationScore;
        public int battleScore;
        public int skillScore;
        public string endingType;
        public DateTime timestamp;
        public int playTime; // in seconds
        
        public RankingEntry() { }
        
        public RankingEntry(string name, EndingScore score, string ending, int time)
        {
            playerName = name;
            totalScore = score.total;
            expScore = (int)score.exp;
            propertyScore = (int)score.property;
            reputationScore = (int)score.reputation;
            battleScore = (int)score.battle;
            skillScore = (int)score.skill;
            endingType = ending;
            timestamp = DateTime.Now;
            playTime = time;
        }
    }
    
    public class RankingSystem : MonoBehaviour
    {
        private static RankingSystem instance;
        public static RankingSystem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<RankingSystem>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject("RankingSystem");
                        instance = go.AddComponent<RankingSystem>();
                        DontDestroyOnLoad(go);
                    }
                }
                return instance;
            }
        }
        
        private List<RankingEntry> rankings = new List<RankingEntry>();
        private const int MAX_ENTRIES = 100;
        private const int TOP_DISPLAY = 10;
        
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            LoadRankings();
        }
        
        public void AddRankingEntry(string playerName, EndingScore score, string endingType, int playTime)
        {
            var entry = new RankingEntry(playerName, score, endingType, playTime);
            rankings.Add(entry);
            
            // Sort by total score (descending)
            rankings = rankings.OrderByDescending(r => r.totalScore).ToList();
            
            // Keep only top entries
            if (rankings.Count > MAX_ENTRIES)
            {
                rankings = rankings.Take(MAX_ENTRIES).ToList();
            }
            
            SaveRankings();
            
            // Check if made it to top 10
            int rank = GetPlayerRank(entry);
            if (rank > 0 && rank <= 10)
            {
                if (FeedbackSystem.Instance != null)
                {
                    FeedbackSystem.Instance.ShowAchievement("랭킹 진입!", $"전체 {rank}위 달성!");
                }
                
                if (SoundSystem.Instance != null)
                {
                    SoundSystem.Instance.PlaySuccess();
                }
            }
            
            Debug.Log($"[Ranking] Added entry: {playerName} - Score: {score.total} - Rank: {rank}");
        }
        
        public List<RankingEntry> GetTopRankings(int count = 10)
        {
            return rankings.Take(Math.Min(count, rankings.Count)).ToList();
        }
        
        public List<RankingEntry> GetCategoryRankings(string category, int count = 10)
        {
            List<RankingEntry> sorted = null;
            
            switch(category.ToLower())
            {
                case "exp":
                    sorted = rankings.OrderByDescending(r => r.expScore).ToList();
                    break;
                case "property":
                case "gold":
                    sorted = rankings.OrderByDescending(r => r.propertyScore).ToList();
                    break;
                case "reputation":
                case "fame":
                    sorted = rankings.OrderByDescending(r => r.reputationScore).ToList();
                    break;
                case "battle":
                case "combat":
                    sorted = rankings.OrderByDescending(r => r.battleScore).ToList();
                    break;
                case "skill":
                    sorted = rankings.OrderByDescending(r => r.skillScore).ToList();
                    break;
                default:
                    sorted = rankings;
                    break;
            }
            
            return sorted.Take(Math.Min(count, sorted.Count)).ToList();
        }
        
        public int GetPlayerRank(RankingEntry entry)
        {
            for (int i = 0; i < rankings.Count; i++)
            {
                if (rankings[i].timestamp == entry.timestamp && 
                    rankings[i].playerName == entry.playerName)
                {
                    return i + 1;
                }
            }
            return -1;
        }
        
        public RankingEntry GetPlayerBestScore(string playerName)
        {
            return rankings
                .Where(r => r.playerName == playerName)
                .OrderByDescending(r => r.totalScore)
                .FirstOrDefault();
        }
        
        public Dictionary<string, int> GetPlayerStats(string playerName)
        {
            var playerEntries = rankings.Where(r => r.playerName == playerName).ToList();
            
            if (playerEntries.Count == 0)
                return null;
            
            var stats = new Dictionary<string, int>();
            stats["totalGames"] = playerEntries.Count;
            stats["bestScore"] = playerEntries.Max(r => r.totalScore);
            stats["averageScore"] = (int)playerEntries.Average(r => r.totalScore);
            stats["totalPlayTime"] = playerEntries.Sum(r => r.playTime);
            
            // Count endings
            int mainEndings = playerEntries.Count(r => r.endingType.Contains("Main"));
            int subEndings = playerEntries.Count(r => r.endingType.Contains("Sub"));
            int deathEndings = playerEntries.Count(r => r.endingType.Contains("Death"));
            
            stats["mainEndings"] = mainEndings;
            stats["subEndings"] = subEndings;
            stats["deathEndings"] = deathEndings;
            
            return stats;
        }
        
        public float GetPercentileRank(int score)
        {
            if (rankings.Count == 0) return 100f;
            
            int betterScores = rankings.Count(r => r.totalScore > score);
            return (1f - (float)betterScores / rankings.Count) * 100f;
        }
        
        void SaveRankings()
        {
            try
            {
                string json = JsonUtility.ToJson(new SerializableList<RankingEntry>(rankings), true);
                PlayerPrefs.SetString("Rankings", json);
                PlayerPrefs.Save();
                Debug.Log($"[Ranking] Saved {rankings.Count} entries");
            }
            catch (Exception e)
            {
                Debug.LogError($"[Ranking] Failed to save: {e.Message}");
            }
        }
        
        void LoadRankings()
        {
            try
            {
                if (PlayerPrefs.HasKey("Rankings"))
                {
                    string json = PlayerPrefs.GetString("Rankings");
                    var loaded = JsonUtility.FromJson<SerializableList<RankingEntry>>(json);
                    if (loaded != null && loaded.items != null)
                    {
                        rankings = loaded.items;
                        Debug.Log($"[Ranking] Loaded {rankings.Count} entries");
                    }
                }
                else
                {
                    // Create sample data for testing
                    CreateSampleRankings();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[Ranking] Failed to load: {e.Message}");
                rankings = new List<RankingEntry>();
            }
        }
        
        void CreateSampleRankings()
        {
            var sampleNames = new string[] { "김철수", "이영희", "박민수", "최지우", "정하늘" };
            var random = new System.Random();
            
            for (int i = 0; i < 5; i++)
            {
                var score = new EndingScore();
                score.expScore = random.Next(500, 2000);
                score.propertyScore = random.Next(300, 1500);
                score.reputationScore = random.Next(200, 1000);
                score.battleScore = random.Next(100, 800);
                score.skillScore = random.Next(150, 900);
                score.totalScore = (int)(score.expScore + score.propertyScore + score.reputationScore + score.battleScore + score.skillScore);
                
                var entry = new RankingEntry(
                    sampleNames[i],
                    score,
                    i % 3 == 0 ? "Main" : i % 3 == 1 ? "Sub" : "Death",
                    random.Next(600, 3600)
                );
                
                rankings.Add(entry);
            }
            
            rankings = rankings.OrderByDescending(r => r.totalScore).ToList();
            SaveRankings();
        }
        
        public void ClearAllRankings()
        {
            rankings.Clear();
            PlayerPrefs.DeleteKey("Rankings");
            PlayerPrefs.Save();
            Debug.Log("[Ranking] All rankings cleared");
        }
    }
    
    [System.Serializable]
    public class SerializableList<T>
    {
        public List<T> items;
        
        public SerializableList(List<T> list)
        {
            items = list;
        }
    }
}