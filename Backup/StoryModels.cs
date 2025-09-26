using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sproject
{
    [Serializable]
    public class Story
    {
        public string id;
        public string text;
        public StoryType type = StoryType.Short;
        public int progressGain = 2;
        public List<Choice> choices = new List<Choice>();
        public List<Reward> rewards = new List<Reward>();
        public List<Condition> conditions = new List<Condition>();
    }
    
    [Serializable]
    public class Choice
    {
        public string text;
        public string stat;
        public int baseChance = 50;
        public string successId;
        public string failId;
        public List<Reward> successRewards = new List<Reward>();
        public List<Reward> failPenalties = new List<Reward>();
        public string requiredSkill;
        public string requiredItem;
        
        public int GetSuccessChance(PlayerState player)
        {
            if (string.IsNullOrEmpty(stat))
                return 100;
            
            int statValue = 0;
            switch(stat)
            {
                case "STR": statValue = player.STR; break;
                case "DEX": statValue = player.DEX; break;
                case "INT": statValue = player.INT; break;
                case "DIV": statValue = player.DIV; break;
                case "CON": statValue = player.CON; break;
                case "MNT": statValue = player.MNT; break;
            }
            
            // Formula: 50 + basePoint + (stat * 21), capped at 98.8%
            int chance = 50 + baseChance + (statValue * 21);
            return Mathf.Min(chance / 10, 98);  // Simplified formula
        }
    }
    
    [Serializable]
    public class Reward
    {
        public string type;  // exp, gold, hp, mp, item, skill, fame, infamy
        public string key;   // For items and skills
        public int value;
    }
    
    [Serializable]
    public class Condition
    {
        public string type;  // stat, skill, item, progress, fame, infamy
        public string key;
        public string op;    // >, <, >=, <=, ==, !=
        public int value;
        
        public bool Check(PlayerState player)
        {
            int checkValue = 0;
            
            switch(type)
            {
                case "stat":
                    switch(key)
                    {
                        case "STR": checkValue = player.STR; break;
                        case "DEX": checkValue = player.DEX; break;
                        case "INT": checkValue = player.INT; break;
                        case "DIV": checkValue = player.DIV; break;
                        case "CON": checkValue = player.CON; break;
                        case "MNT": checkValue = player.MNT; break;
                        case "HP": checkValue = player.HP; break;
                        case "MP": checkValue = player.MP; break;
                    }
                    break;
                case "progress": checkValue = player.progress; break;
                case "fame": checkValue = player.fame; break;
                case "infamy": checkValue = player.infamy; break;
                case "gold": checkValue = player.gold; break;
                case "level": checkValue = player.level; break;
                case "skill": return player.skills.Contains(key);
                case "item": return player.inventory.Contains(key);
            }
            
            switch(op)
            {
                case ">": return checkValue > value;
                case "<": return checkValue < value;
                case ">=": return checkValue >= value;
                case "<=": return checkValue <= value;
                case "==": return checkValue == value;
                case "!=": return checkValue != value;
            }
            
            return false;
        }
    }
}