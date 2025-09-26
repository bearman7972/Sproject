// Version: v82 - Player Trait System
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sproject
{
    [Serializable]
    public class PlayerTraitV82
    {
        public string id;
        public string name;
        public string description;
        public string icon;
        public TraitRarityV82 rarity;
        public List<TraitCondition> conditions;
        public Dictionary<string, float> combatModifiers;
        public Dictionary<string, int> statBonuses;
        
        public PlayerTraitV82()
        {
            conditions = new List<TraitCondition>();
            combatModifiers = new Dictionary<string, float>();
            statBonuses = new Dictionary<string, int>();
        }
    }
    
    [Serializable]
    public class TraitCondition
    {
        public string type; // "battles_won", "gold", "level", "battles_run"
        public int value;
        public string comparison; // ">=", ">", "==", "<", "<="
        
        public bool IsMet(PlayerState player)
        {
            int checkValue = GetValueFromPlayer(player);
            
            switch(comparison)
            {
                case ">=": return checkValue >= value;
                case ">": return checkValue > value;
                case "==": return checkValue == value;
                case "<": return checkValue < value;
                case "<=": return checkValue <= value;
                default: return false;
            }
        }
        
        private int GetValueFromPlayer(PlayerState player)
        {
            switch(type)
            {
                case "battles_won": return player.battlesWon;
                case "battles_lost": return player.battlesLost;
                case "battles_run": return player.battlesRun;
                case "gold": return player.gold;
                case "level": return player.level;
                case "monsters_killed": return player.monstersKilled;
                case "perfect_wins": return player.perfectWins;
                default: return 0;
            }
        }
    }
    
    public enum TraitRarityV82
    {
        Common,
        Rare,
        Epic,
        Legendary
    }
    
    public static class TraitDatabase
    {
        private static List<PlayerTraitV82> allTraits;
        
        static TraitDatabase()
        {
            InitializeTraits();
        }
        
        private static void InitializeTraits()
        {
            allTraits = new List<PlayerTraitV82>();
            
            // 오만함 - 승리 10회 이상
            var arrogant = new PlayerTraitV82
            {
                id = "arrogant",
                name = "오만함",
                description = "승리로 자만심이 가득차다\nHP +10, 크리티컬 +5%, 공격 카드 확률 +10%",
                icon = "👑",
                rarity = TraitRarityV82.Rare
            };
            arrogant.conditions.Add(new TraitCondition { type = "battles_won", value = 10, comparison = ">=" });
            arrogant.statBonuses["HP"] = 10;
            arrogant.statBonuses["CRIT"] = 5;
            arrogant.combatModifiers["attack_card_chance"] = 1.1f;
            arrogant.combatModifiers["damage_bonus"] = 1.1f;
            allTraits.Add(arrogant);
            
            // 겁쟁이 - 도망 5회 이상
            var coward = new PlayerTraitV82
            {
                id = "coward",
                name = "겁쟁이",
                description = "전투를 피하는 것이 익숙해졌다\n회피 +10%, 공격 -10%, 방어 카드 확률 +20%",
                icon = "😰",
                rarity = TraitRarityV82.Common
            };
            coward.conditions.Add(new TraitCondition { type = "battles_run", value = 5, comparison = ">=" });
            coward.statBonuses["EVA"] = 10;
            coward.combatModifiers["attack_penalty"] = 0.9f;
            coward.combatModifiers["defense_card_chance"] = 1.2f;
            allTraits.Add(coward);
            
            // 베테랑 - 레벨 10 이상
            var veteran = new PlayerTraitV82
            {
                id = "veteran",
                name = "베테랑",
                description = "오랜 경험이 쌓였다\n모든 카드 성공률 +5%, 특수 카드 확률 +10%",
                icon = "⭐",
                rarity = TraitRarityV82.Epic
            };
            veteran.conditions.Add(new TraitCondition { type = "level", value = 10, comparison = ">=" });
            veteran.combatModifiers["success_rate_bonus"] = 1.05f;
            veteran.combatModifiers["special_card_chance"] = 1.1f;
            allTraits.Add(veteran);
            
            // 부자 - 골드 1000 이상
            var wealthy = new PlayerTraitV82
            {
                id = "wealthy",
                name = "부자",
                description = "돈이 곧 힘이다\n방어 +5, 상점 할인 10%",
                icon = "💰",
                rarity = TraitRarityV82.Rare
            };
            wealthy.conditions.Add(new TraitCondition { type = "gold", value = 1000, comparison = ">=" });
            wealthy.statBonuses["DEF"] = 5;
            wealthy.combatModifiers["shop_discount"] = 0.9f;
            allTraits.Add(wealthy);
            
            // 학살자 - 몬스터 50마리 처치
            var slayer = new PlayerTraitV82
            {
                id = "slayer",
                name = "학살자",
                description = "피에 물든 손\n공격력 +15%, 크리티컬 데미지 +50%",
                icon = "🗡️",
                rarity = TraitRarityV82.Legendary
            };
            slayer.conditions.Add(new TraitCondition { type = "monsters_killed", value = 50, comparison = ">=" });
            slayer.combatModifiers["damage_bonus"] = 1.15f;
            slayer.combatModifiers["crit_damage_bonus"] = 1.5f;
            allTraits.Add(slayer);
            
            // 무패 - 완벽한 승리 5회
            var unbeaten = new PlayerTraitV82
            {
                id = "unbeaten",
                name = "무패",
                description = "상처 하나 없는 완벽한 전투\n방어 +10, HP 재생 +2/턴",
                icon = "🛡️",
                rarity = TraitRarityV82.Epic
            };
            unbeaten.conditions.Add(new TraitCondition { type = "perfect_wins", value = 5, comparison = ">=" });
            unbeaten.statBonuses["DEF"] = 10;
            unbeaten.combatModifiers["hp_regen"] = 2f;
            allTraits.Add(unbeaten);
        }
        
        public static List<PlayerTraitV82> GetActiveTraits(PlayerState player)
        {
            var activeTraits = new List<PlayerTraitV82>();
            
            foreach(var trait in allTraits)
            {
                bool allConditionsMet = true;
                foreach(var condition in trait.conditions)
                {
                    if(!condition.IsMet(player))
                    {
                        allConditionsMet = false;
                        break;
                    }
                }
                
                if(allConditionsMet)
                {
                    activeTraits.Add(trait);
                }
            }
            
            return activeTraits;
        }
        
        public static PlayerTraitV82 GetTrait(string id)
        {
            return allTraits.Find(t => t.id == id);
        }
    }
}
