// Version: v89 - Fixed missing types
using System;
using System.Collections.Generic;

namespace Sproject
{
    // Story Type enum
    public enum StoryType
    {
        Short = 0,
        Sub = 1,
        Main = 2
    }
    
    // Story Condition for story appearance requirements
    [Serializable]
    public class StoryCondition
    {
        public string type;  // progress, level, stat, gold, fame, infamy, item, skill
        public string key;   // stat name or item/skill id
        public int value;
        public int minValue; // 최소값
        public int maxValue; // 최대값 (0이면 무제한)
        public string comparison = ">=" ; // >=, <=, ==, !=
    }
    [Serializable]
    public class Story
    {
        public string id;
        public string text;
        public StoryType type = StoryType.Short;  // Default to Short
        public int typeNum = 0;  // For JSON parsing (0=Short, 1=Sub, 2=Main)
        public List<Choice> choices = new List<Choice>();
        public List<Reward> rewards = new List<Reward>();
        public int progressGain = 2;
        public string imageKey;  // Image resource key (e.g., "forest", "village", "cave")
        public string videoUrl;  // Optional video URL
        public List<StoryCondition> conditions = new List<StoryCondition>(); // 출현 조건 추가
        
        // JSON 파싱 후 type 변환용
        public void ConvertType()
        {
            type = (StoryType)typeNum;
        }
    }
    
    [Serializable]
    public class Choice
    {
        public string id;  // Choice identifier for special handling
        public string text;
        public string stat = "";  // STR, DEX, INT, DIV etc
        public int baseChance = 50;  // Base success chance
        public string successId;  // Next story ID if success
        public string failId;  // Next story ID if fail
        public List<Reward> successRewards = new List<Reward>();
        public List<Reward> failPenalties = new List<Reward>();
        
        public int GetSuccessChance(PlayerState player)
        {
            if (string.IsNullOrEmpty(stat)) return 100;  // Continue choice
            int statValue = player.GetStat(stat);
            return Math.Min(98, baseChance + (statValue * 3));  // 3% per stat point
        }
    }
    
    [Serializable]
    public class Reward
    {
        public string type;  // exp, gold, hp, mp, item, skill, fame, infamy
        public string key;
        public int value;
    }
}