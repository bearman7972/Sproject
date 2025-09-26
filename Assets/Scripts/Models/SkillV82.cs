// Version: v82 - Skill Levelup System
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sproject
{
    [Serializable]
    public class SkillV82
    {
        public string id;
        public string name;
        public string description;
        public string icon;
        public SkillTagV82 tag;
        public int level = 1;
        public int experience = 0;
        public int maxLevel = 10;
        public int expPerLevel = 100;
        
        // 레벨별 효과 증가율
        public float effectMultiplier = 1.0f;
        public float effectPerLevel = 0.2f; // 레벨당 20% 증가
        
        // 기본 효과값
        public Dictionary<string, float> baseEffects;
        
        // 트리거 조건
        public List<SkillTriggerV82> triggers;
        
        // 효과 적용
        public List<SkillEffectV82> effects;
        
        public SkillV82()
        {
            baseEffects = new Dictionary<string, float>();
            triggers = new List<SkillTriggerV82>();
            effects = new List<SkillEffectV82>();
        }
        
        // 레벨업 시 효과 계산
        public float GetEffectValue(string effectKey)
        {
            if(!baseEffects.ContainsKey(effectKey)) return 0;
            return baseEffects[effectKey] * (1.0f + (level - 1) * effectPerLevel);
        }
        
        // 경험치 획득
        public bool AddExperience(int exp)
        {
            if(level >= maxLevel) return false;
            
            experience += exp;
            bool leveledUp = false;
            
            while(experience >= expPerLevel && level < maxLevel)
            {
                experience -= expPerLevel;
                level++;
                leveledUp = true;
                effectMultiplier = 1.0f + (level - 1) * effectPerLevel;
                Debug.Log($"{name} 레벨업! Lv.{level} (효과 {effectMultiplier:F1}x)");
            }
            
            if(level >= maxLevel)
            {
                experience = 0; // 최대 레벨 도달
            }
            
            return leveledUp;
        }
        
        // 레벨업 미리보기
        public string GetLevelUpPreview()
        {
            if(level >= maxLevel) return "최대 레벨";
            
            float currentMultiplier = 1.0f + (level - 1) * effectPerLevel;
            float nextMultiplier = 1.0f + level * effectPerLevel;
            
            return $"Lv.{level} ({currentMultiplier:F1}x) → Lv.{level+1} ({nextMultiplier:F1}x)";
        }
        
        // 레벨별 보너스 스탯
        public Dictionary<string, int> GetLevelBonusStats()
        {
            var bonusStats = new Dictionary<string, int>();
            
            switch(tag)
            {
                case SkillTagV82.Combat:
                    bonusStats["ATK"] = level * 2;
                    break;
                    
                case SkillTagV82.Magic:
                    bonusStats["INT"] = level * 2;
                    bonusStats["MP"] = level * 5;
                    break;
                    
                case SkillTagV82.Defense:
                    bonusStats["DEF"] = level * 3;
                    bonusStats["HP"] = level * 10;
                    break;
                    
                case SkillTagV82.Positive:
                    bonusStats["fame"] = level * 5;
                    break;
                    
                case SkillTagV82.Negative:
                    bonusStats["infamy"] = level * 3;
                    break;
            }
            
            return bonusStats;
        }
    }
    
    [Serializable]
    public class SkillTriggerV82
    {
        public string type; // "on_attack", "on_defend", "on_turn_start", "on_hp_below"
        public float value; // HP 퍼센트, 확률 등
        public float chance = 1.0f; // 트리거 확률
        
        public bool Check(string eventType, float eventValue = 0)
        {
            if(type != eventType) return false;
            
            // 확률 체크
            if(UnityEngine.Random.value > chance) return false;
            
            // 조건 체크
            switch(type)
            {
                case "on_hp_below":
                    return eventValue <= value;
                    
                case "on_attack":
                case "on_defend":
                case "on_turn_start":
                case "on_turn_end":
                    return true;
                    
                default:
                    return false;
            }
        }
    }
    
    [Serializable]
    public class SkillEffectV82
    {
        public string type; // "damage", "heal", "buff", "debuff", "draw"
        public string target; // "self", "enemy", "all_enemies"
        public string buffType; // buff/debuff 종류
        public float value;
        public int duration;
        
        public void Apply(PlayerState player, Monster monster, SkillV82 skill)
        {
            float effectValue = value * skill.effectMultiplier;
            
            switch(type)
            {
                case "damage":
                    if(target == "enemy" && monster != null)
                    {
                        monster.currentHP -= (int)effectValue;
                        Debug.Log($"{skill.name} 효과: {effectValue} 피해!");
                    }
                    break;
                    
                case "heal":
                    if(target == "self")
                    {
                        player.HP = Mathf.Min(player.HP + (int)effectValue, 20 + player.CON / 3);
                        Debug.Log($"{skill.name} 효과: {effectValue} HP 회복!");
                    }
                    break;
                    
                case "buff":
                    // 버프 적용 로직은 CardBattleSystem에서 처리
                    Debug.Log($"{skill.name} 효과: {buffType} +{effectValue} ({duration}턴)");
                    break;
            }
        }
    }
    
    public enum SkillTagV82
    {
        Combat,     // 전투
        Magic,      // 마법
        Defense,    // 방어
        Positive,   // 긍정
        Negative,   // 부정
        Special     // 특수
    }
    
    public static class SkillDatabase
    {
        private static Dictionary<string, SkillV82> allSkills;
        
        static SkillDatabase()
        {
            InitializeSkills();
        }
        
        private static void InitializeSkills()
        {
            allSkills = new Dictionary<string, SkillV82>();
            
            // 이중 타격
            var doubleStrike = new SkillV82
            {
                id = "double_strike",
                name = "이중 타격",
                description = "공격 시 25% 확률로 2회 공격",
                icon = "⚡",
                tag = SkillTagV82.Combat,
                maxLevel = 10
            };
            doubleStrike.baseEffects["damage"] = 4f;
            doubleStrike.triggers.Add(new SkillTriggerV82 { type = "on_attack", chance = 0.25f });
            doubleStrike.effects.Add(new SkillEffectV82 { type = "damage", target = "enemy", value = 4f });
            allSkills[doubleStrike.id] = doubleStrike;
            
            // 흡혈
            var vampirism = new SkillV82
            {
                id = "vampirism",
                name = "흡혈",
                description = "피해량의 30% HP 회복",
                icon = "🩸",
                tag = SkillTagV82.Magic,
                maxLevel = 5
            };
            vampirism.baseEffects["lifesteal"] = 0.3f;
            vampirism.triggers.Add(new SkillTriggerV82 { type = "on_attack", chance = 1.0f });
            vampirism.effects.Add(new SkillEffectV82 { type = "heal", target = "self", value = 0.3f });
            allSkills[vampirism.id] = vampirism;
            
            // 명상
            var meditation = new SkillV82
            {
                id = "meditation",
                name = "명상",
                description = "턴 시작 시 에너지 +1",
                icon = "🧘",
                tag = SkillTagV82.Magic,
                maxLevel = 5
            };
            meditation.baseEffects["energy"] = 1f;
            meditation.triggers.Add(new SkillTriggerV82 { type = "on_turn_start", chance = 0.5f });
            allSkills[meditation.id] = meditation;
            
            // 철벽
            var ironwall = new SkillV82
            {
                id = "iron_wall",
                name = "철벽",
                description = "방어 시 추가 방어력 +3",
                icon = "🛡️",
                tag = SkillTagV82.Defense,
                maxLevel = 10
            };
            ironwall.baseEffects["block"] = 3f;
            ironwall.triggers.Add(new SkillTriggerV82 { type = "on_defend", chance = 1.0f });
            allSkills[ironwall.id] = ironwall;
            
            // 광전사
            var berserker = new SkillV82
            {
                id = "berserker",
                name = "광전사",
                description = "HP 30% 이하일 때 공격력 +50%",
                icon = "💢",
                tag = SkillTagV82.Combat,
                maxLevel = 5
            };
            berserker.baseEffects["damage_bonus"] = 0.5f;
            berserker.triggers.Add(new SkillTriggerV82 { type = "on_hp_below", value = 0.3f });
            allSkills[berserker.id] = berserker;
            
            // 도박사
            var gambler = new SkillV82
            {
                id = "gambler",
                name = "도박사",
                description = "50% 확률로 에너지 2배 또는 0",
                icon = "🎰",
                tag = SkillTagV82.Special,
                maxLevel = 3
            };
            gambler.baseEffects["energy_multiplier"] = 2f;
            gambler.triggers.Add(new SkillTriggerV82 { type = "on_turn_start", chance = 0.5f });
            allSkills[gambler.id] = gambler;
        }
        
        public static SkillV82 GetSkill(string id)
        {
            if(allSkills.ContainsKey(id))
            {
                // 깊은 복사로 반환
                var original = allSkills[id];
                var copy = new SkillV82
                {
                    id = original.id,
                    name = original.name,
                    description = original.description,
                    icon = original.icon,
                    tag = original.tag,
                    level = 1,
                    experience = 0,
                    maxLevel = original.maxLevel,
                    expPerLevel = original.expPerLevel,
                    effectPerLevel = original.effectPerLevel
                };
                
                copy.baseEffects = new Dictionary<string, float>(original.baseEffects);
                copy.triggers = new List<SkillTriggerV82>(original.triggers);
                copy.effects = new List<SkillEffectV82>(original.effects);
                
                return copy;
            }
            return null;
        }
        
        public static List<SkillV82> GetRandomSkills(int count, List<string> excludeIds = null)
        {
            var result = new List<SkillV82>();
            var availableKeys = new List<string>(allSkills.Keys);
            
            if(excludeIds != null)
            {
                availableKeys.RemoveAll(k => excludeIds.Contains(k));
            }
            
            for(int i = 0; i < count && availableKeys.Count > 0; i++)
            {
                int index = UnityEngine.Random.Range(0, availableKeys.Count);
                result.Add(GetSkill(availableKeys[index]));
                availableKeys.RemoveAt(index);
            }
            
            return result;
        }
    }
    
    // PlayerState 확장 메서드
    public static class PlayerSkillExtensions
    {
        private static Dictionary<string, SkillV82> playerSkillInstances = new Dictionary<string, SkillV82>();
        
        public static SkillV82 GetSkillInstance(this PlayerState player, string skillId)
        {
            if(!player.skills.Contains(skillId)) return null;
            
            if(!playerSkillInstances.ContainsKey(skillId))
            {
                playerSkillInstances[skillId] = SkillDatabase.GetSkill(skillId);
            }
            
            return playerSkillInstances[skillId];
        }
        
        public static void AddSkill(this PlayerState player, string skillId)
        {
            if(!player.skills.Contains(skillId))
            {
                player.skills.Add(skillId);
                playerSkillInstances[skillId] = SkillDatabase.GetSkill(skillId);
            }
        }
        
        public static bool LevelUpSkill(this PlayerState player, string skillId, int exp = 50)
        {
            var skill = player.GetSkillInstance(skillId);
            if(skill != null)
            {
                return skill.AddExperience(exp);
            }
            return false;
        }
        
        public static List<SkillV82> GetAllSkillInstances(this PlayerState player)
        {
            var result = new List<SkillV82>();
            foreach(var skillId in player.skills)
            {
                var skill = player.GetSkillInstance(skillId);
                if(skill != null) result.Add(skill);
            }
            return result;
        }
    }
}
