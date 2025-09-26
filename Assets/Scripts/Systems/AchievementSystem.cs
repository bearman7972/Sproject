// Version: v7
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace Sproject
{
    public class AchievementSystem
    {
        private List<Achievement> achievements = new List<Achievement>();
        private Dictionary<string, int> progress = new Dictionary<string, int>();
        private List<string> unlockedAchievements = new List<string>();
        
        public System.Action<Achievement> OnAchievementUnlocked;
        
        public AchievementSystem()
        {
            LoadAchievements();
            LoadProgress();
        }
        
        void LoadAchievements()
        {
            // 기본 업적들
            achievements.Add(new Achievement
            {
                id = "first_victory",
                name = "첫 승리",
                description = "첫 전투에서 승리하기",
                category = AchievementCategory.Battle,
                requiredValue = 1,
                rewardGem = 5,
                icon = "⚔️"
            });
            
            achievements.Add(new Achievement
            {
                id = "gold_collector",
                name = "황금 수집가",
                description = "1000 골드 모으기",
                category = AchievementCategory.Wealth,
                requiredValue = 1000,
                rewardGem = 10,
                icon = "💰"
            });
            
            achievements.Add(new Achievement
            {
                id = "level_10",
                name = "레벨 10",
                description = "레벨 10 달성",
                category = AchievementCategory.Progress,
                requiredValue = 10,
                rewardGem = 15,
                icon = "⭐"
            });
            
            achievements.Add(new Achievement
            {
                id = "fame_hero",
                name = "명성의 영웅",
                description = "명성 50 달성",
                category = AchievementCategory.Reputation,
                requiredValue = 50,
                rewardGem = 20,
                icon = "👑"
            });
            
            achievements.Add(new Achievement
            {
                id = "infamy_villain",
                name = "악명높은 악당",
                description = "악명 50 달성",
                category = AchievementCategory.Reputation,
                requiredValue = 50,
                rewardGem = 20,
                icon = "💀"
            });
            
            achievements.Add(new Achievement
            {
                id = "item_collector",
                name = "아이템 수집가",
                description = "아이템 30종 수집",
                category = AchievementCategory.Collection,
                requiredValue = 30,
                rewardGem = 25,
                icon = "🎒"
            });
            
            achievements.Add(new Achievement
            {
                id = "ending_collector",
                name = "엔딩 수집가",
                description = "엔딩 5개 달성",
                category = AchievementCategory.Collection,
                requiredValue = 5,
                rewardGem = 50,
                icon = "📖"
            });
            
            achievements.Add(new Achievement
            {
                id = "dragon_slayer",
                name = "드래곤 슬레이어",
                description = "드래곤 처치",
                category = AchievementCategory.Battle,
                requiredValue = 1,
                rewardGem = 100,
                icon = "🐉"
            });
        }
        
        public void UpdateProgress(string achievementId, int value)
        {
            if (unlockedAchievements.Contains(achievementId))
                return;
            
            var achievement = achievements.FirstOrDefault(a => a.id == achievementId);
            if (achievement == null)
                return;
            
            if (!progress.ContainsKey(achievementId))
                progress[achievementId] = 0;
            
            progress[achievementId] = value;
            
            if (progress[achievementId] >= achievement.requiredValue)
            {
                UnlockAchievement(achievement);
            }
            
            SaveProgress();
        }
        
        public void IncrementProgress(string achievementId, int amount = 1)
        {
            if (!progress.ContainsKey(achievementId))
                progress[achievementId] = 0;
            
            UpdateProgress(achievementId, progress[achievementId] + amount);
        }
        
        void UnlockAchievement(Achievement achievement)
        {
            if (unlockedAchievements.Contains(achievement.id))
                return;
            
            unlockedAchievements.Add(achievement.id);
            
            // 보상 지급
            var player = Game.Instance?.player;
            if (player != null)
            {
                player.gems += achievement.rewardGem;
            }
            
            OnAchievementUnlocked?.Invoke(achievement);
            
            SaveProgress();
            
            // UI 알림
            if (FeedbackSystem.Instance != null)
            {
                FeedbackSystem.Instance.ShowAchievement(achievement.name, achievement.description);
            }
        }
        
        public float GetAchievementProgress(string achievementId)
        {
            var achievement = achievements.FirstOrDefault(a => a.id == achievementId);
            if (achievement == null)
                return 0;
            
            if (unlockedAchievements.Contains(achievementId))
                return 1f;
            
            if (!progress.ContainsKey(achievementId))
                return 0;
            
            return (float)progress[achievementId] / achievement.requiredValue;
        }
        
        public List<Achievement> GetAllAchievements()
        {
            return achievements;
        }
        
        public List<Achievement> GetUnlockedAchievements()
        {
            return achievements.Where(a => unlockedAchievements.Contains(a.id)).ToList();
        }
        
        public List<Achievement> GetAchievementsByCategory(AchievementCategory category)
        {
            return achievements.Where(a => a.category == category).ToList();
        }
        
        public int GetTotalGems()
        {
            return unlockedAchievements.Sum(id => 
            {
                var achievement = achievements.FirstOrDefault(a => a.id == id);
                return achievement?.rewardGem ?? 0;
            });
        }
        
        void SaveProgress()
        {
            // 진행도 저장
            foreach(var kvp in progress)
            {
                PlayerPrefs.SetInt($"Achievement_{kvp.Key}", kvp.Value);
            }
            
            // 해금 목록 저장
            PlayerPrefs.SetString("UnlockedAchievements", string.Join(",", unlockedAchievements));
            PlayerPrefs.Save();
        }
        
        void LoadProgress()
        {
            // 진행도 로드
            foreach(var achievement in achievements)
            {
                if (PlayerPrefs.HasKey($"Achievement_{achievement.id}"))
                {
                    progress[achievement.id] = PlayerPrefs.GetInt($"Achievement_{achievement.id}");
                }
            }
            
            // 해금 목록 로드
            string unlocked = PlayerPrefs.GetString("UnlockedAchievements", "");
            if (!string.IsNullOrEmpty(unlocked))
            {
                unlockedAchievements = unlocked.Split(',').ToList();
            }
        }
        
        public void ResetProgress()
        {
            progress.Clear();
            unlockedAchievements.Clear();
            
            foreach(var achievement in achievements)
            {
                PlayerPrefs.DeleteKey($"Achievement_{achievement.id}");
            }
            PlayerPrefs.DeleteKey("UnlockedAchievements");
            PlayerPrefs.Save();
        }
    }
    
    [System.Serializable]
    public class Achievement
    {
        public string id;
        public string name;
        public string description;
        public AchievementCategory category;
        public int requiredValue;
        public int rewardGem;
        public string icon;
    }
    
    public enum AchievementCategory
    {
        Battle,      // 전투 관련
        Progress,    // 진행도 관련
        Wealth,      // 재산 관련
        Reputation,  // 명성/악명 관련
        Collection,  // 수집 관련
        Special      // 특별 업적
    }
}