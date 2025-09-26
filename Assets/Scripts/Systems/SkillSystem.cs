// Version: v82 - Enhanced Skill Levelup System
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sproject
{
    public class SkillSystem
    {
        private Dictionary<string, Skill> allSkills = new Dictionary<string, Skill>();
        private Dictionary<string, int> playerSkillLevels = new Dictionary<string, int>();
        private PlayerState playerState;
        private StoryEngine storyEngine;
        
        // v82 - Skill experience tracking
        private Dictionary<string, float> skillExperience = new Dictionary<string, float>();
        private const float EXP_PER_LEVEL = 100f;
        
        public void Initialize(PlayerState state, StoryEngine engine)
        {
            playerState = state;
            storyEngine = engine;
            LoadSkillsFromJson();
            
            // 플레이어 스킬 초기화
            foreach(var skillId in playerState.skills)
            {
                if(!playerSkillLevels.ContainsKey(skillId))
                {
                    playerSkillLevels[skillId] = 1;
                    skillExperience[skillId] = 0;
                }
            }
        }
        
        void LoadSkillsFromJson()
        {
            // 기본 스킬들
            var basicSkills = Resources.LoadAll<TextAsset>("Json/Skills/Basic");
            foreach(var asset in basicSkills)
            {
                var skill = JsonUtility.FromJson<Skill>(asset.text);
                if(skill != null && !string.IsNullOrEmpty(skill.id))
                {
                    allSkills[skill.id] = skill;
                }
            }
            
            // 전투 스킬들
            var combatSkills = Resources.LoadAll<TextAsset>("Json/Skills/Combat");
            foreach(var asset in combatSkills)
            {
                var skill = JsonUtility.FromJson<Skill>(asset.text);
                if(skill != null && !string.IsNullOrEmpty(skill.id))
                {
                    allSkills[skill.id] = skill;
                }
            }
            
            // 부정 스킬들
            var negativeSkills = Resources.LoadAll<TextAsset>("Json/Skills/Negative");
            foreach(var asset in negativeSkills)
            {
                var skill = JsonUtility.FromJson<Skill>(asset.text);
                if(skill != null && !string.IsNullOrEmpty(skill.id))
                {
                    allSkills[skill.id] = skill;
                }
            }
            
            Debug.Log($"[SkillSystem] Loaded {allSkills.Count} skills");
        }
        
        public bool LearnSkill(string skillId)
        {
            if(!allSkills.ContainsKey(skillId))
            {
                Debug.LogWarning($"[SkillSystem] Unknown skill: {skillId}");
                return false;
            }
            
            var skill = allSkills[skillId];
            
            if(playerSkillLevels.ContainsKey(skillId))
            {
                // v82 - Enhanced level up with max level check
                int currentLevel = playerSkillLevels[skillId];
                int maxLevel = skill.maxLevel > 0 ? skill.maxLevel : 10;
                
                if(currentLevel >= maxLevel)
                {
                    Debug.Log($"[SkillSystem] Skill {skillId} is already at max level {maxLevel}");
                    return false;
                }
                
                playerSkillLevels[skillId]++;
                skillExperience[skillId] = 0; // Reset experience for new level
                Debug.Log($"[SkillSystem] Skill {skillId} leveled up to {playerSkillLevels[skillId]}");
                
                // Apply enhanced effects
                ApplyLevelUpBonus(skillId, playerSkillLevels[skillId]);
            }
            else
            {
                // 새로운 스킬 습득
                playerSkillLevels[skillId] = 1;
                skillExperience[skillId] = 0;
                playerState.skills.Add(skillId);
                Debug.Log($"[SkillSystem] Learned new skill: {skillId}");
                
                // 스킬 효과 적용
                ApplySkillEffects(skillId);
            }
            
            return true;
        }
        
        // v82 - Add skill experience
        public void AddSkillExperience(string skillId, float exp)
        {
            if(!playerSkillLevels.ContainsKey(skillId)) return;
            
            if(!skillExperience.ContainsKey(skillId))
                skillExperience[skillId] = 0;
            
            skillExperience[skillId] += exp;
            
            // Check for automatic level up
            if(skillExperience[skillId] >= EXP_PER_LEVEL)
            {
                skillExperience[skillId] -= EXP_PER_LEVEL;
                LearnSkill(skillId); // This will level up the skill
            }
        }
        
        // v82 - Apply bonus when skill levels up
        void ApplyLevelUpBonus(string skillId, int newLevel)
        {
            var skill = allSkills[skillId];
            
            // Enhanced effects per level
            float levelMultiplier = 1f + (newLevel - 1) * 0.2f; // 20% increase per level
            
            switch(skill.tag)
            {
                case "combat":
                    playerState.ATK += Mathf.RoundToInt(2 * levelMultiplier);
                    Debug.Log($"[v82] Combat skill bonus: ATK +{Mathf.RoundToInt(2 * levelMultiplier)}");
                    break;
                    
                case "magic":
                    playerState.INT += Mathf.RoundToInt(2 * levelMultiplier);
                    playerState.MP += Mathf.RoundToInt(5 * levelMultiplier);
                    Debug.Log($"[v82] Magic skill bonus: INT +{Mathf.RoundToInt(2 * levelMultiplier)}, MP +{Mathf.RoundToInt(5 * levelMultiplier)}");
                    break;
                    
                case "defense":
                    playerState.DEF += Mathf.RoundToInt(3 * levelMultiplier);
                    playerState.HP += Mathf.RoundToInt(10 * levelMultiplier);
                    Debug.Log($"[v82] Defense skill bonus: DEF +{Mathf.RoundToInt(3 * levelMultiplier)}, HP +{Mathf.RoundToInt(10 * levelMultiplier)}");
                    break;
                    
                case "positive":
                    playerState.fame += Mathf.RoundToInt(5 * levelMultiplier);
                    Debug.Log($"[v82] Positive skill bonus: Fame +{Mathf.RoundToInt(5 * levelMultiplier)}");
                    break;
            }
        }
        
        void ApplySkillEffects(string skillId)
        {
            var skill = allSkills[skillId];
            
            // 부정 스킬 페널티 적용
            if(skill.tag == "negative")
            {
                switch(skillId)
                {
                    case "swindler":
                        playerState.DIV -= 2;
                        break;
                    case "coward":
                        playerState.STR -= 1;
                        playerState.EVA += 5;
                        break;
                    case "greedy":
                        playerState.infamy += 5;
                        break;
                }
            }
            // 긍정 스킬 보너스 적용
            else if(skill.tag == "positive")
            {
                switch(skillId)
                {
                    case "brave":
                        playerState.ATK += 2;
                        playerState.fame += 3;
                        break;
                    case "scholar":
                        playerState.INT += 2;
                        playerState.MP += 5;
                        break;
                    case "merchant":
                        // 상점 할인은 MerchantSystem에서 체크
                        break;
                }
            }
        }
        
        public bool HasSkill(string skillId)
        {
            return playerSkillLevels.ContainsKey(skillId);
        }
        
        public int GetSkillLevel(string skillId)
        {
            return playerSkillLevels.ContainsKey(skillId) ? playerSkillLevels[skillId] : 0;
        }
        
        // v82 - Get skill experience progress
        public float GetSkillExperience(string skillId)
        {
            return skillExperience.ContainsKey(skillId) ? skillExperience[skillId] : 0;
        }
        
        public float GetSkillExperiencePercent(string skillId)
        {
            if(!skillExperience.ContainsKey(skillId)) return 0;
            return (skillExperience[skillId] / EXP_PER_LEVEL) * 100f;
        }
        
        public List<Skill> GetPlayerSkills()
        {
            var result = new List<Skill>();
            foreach(var kvp in playerSkillLevels)
            {
                if(allSkills.ContainsKey(kvp.Key))
                {
                    var skill = allSkills[kvp.Key];
                    skill.level = kvp.Value;
                    result.Add(skill);
                }
            }
            return result;
        }
        
        public List<Skill> GetRandomLevelUpSkills(int count = 3)
        {
            var availableSkills = new List<Skill>();
            
            // v82 - First add skills that can be leveled up
            foreach(var kvp in playerSkillLevels)
            {
                if(allSkills.ContainsKey(kvp.Key))
                {
                    var skill = allSkills[kvp.Key];
                    int maxLevel = skill.maxLevel > 0 ? skill.maxLevel : 10;
                    
                    if(kvp.Value < maxLevel && skill.tag != "negative")
                    {
                        availableSkills.Add(skill);
                    }
                }
            }
            
            // Then add new skills
            var newSkills = allSkills.Values
                .Where(s => s.tag != "negative" && !playerSkillLevels.ContainsKey(s.id))
                .ToList();
            
            availableSkills.AddRange(newSkills);
            
            // Shuffle and select
            var result = new List<Skill>();
            for(int i = 0; i < count && availableSkills.Count > 0; i++)
            {
                var index = Random.Range(0, availableSkills.Count);
                result.Add(availableSkills[index]);
                availableSkills.RemoveAt(index);
            }
            
            return result;
        }
        
        // v82 - Enhanced skill bonus calculation with level scaling
        public float GetSkillBonus(string bonusType)
        {
            float bonus = 0f;
            
            foreach(var kvp in playerSkillLevels)
            {
                if(!allSkills.ContainsKey(kvp.Key)) continue;
                
                var skill = allSkills[kvp.Key];
                var level = kvp.Value;
                
                // v82 - Enhanced bonuses with better scaling
                float levelMultiplier = 1f + (level - 1) * 0.25f; // 25% increase per level
                
                switch(bonusType)
                {
                    case "merchant_discount":
                        if(skill.id == "merchant")
                            bonus += 10f * levelMultiplier;
                        break;
                    case "crit_chance":
                        if(skill.id == "assassin")
                            bonus += 5f * levelMultiplier;
                        break;
                    case "defense":
                        if(skill.id == "guardian")
                            bonus += 2f * levelMultiplier;
                        break;
                    case "attack":
                        if(skill.id == "warrior" || skill.id == "brave")
                            bonus += 3f * levelMultiplier;
                        break;
                    case "magic_power":
                        if(skill.id == "scholar" || skill.id == "mage")
                            bonus += 5f * levelMultiplier;
                        break;
                    case "evasion":
                        if(skill.id == "rogue" || skill.id == "coward")
                            bonus += 3f * levelMultiplier;
                        break;
                }
            }
            
            return bonus;
        }
        
        // 전투 중 스킬 트리거 체크
        public List<SkillEffect> CheckCombatTriggers(string triggerType, float value = 0)
        {
            var effects = new List<SkillEffect>();
            
            foreach(var kvp in playerSkillLevels)
            {
                if(!allSkills.ContainsKey(kvp.Key)) continue;
                
                var skill = allSkills[kvp.Key];
                if(skill.tag != "combat") continue;
                
                // v82 - Level affects trigger chance
                float levelBonus = kvp.Value * 2f; // +2% chance per level
                
                foreach(var trigger in skill.triggers)
                {
                    if(trigger.type == triggerType)
                    {
                        // Enhanced chance check with level bonus
                        if(Random.Range(0f, 100f) <= trigger.chance + levelBonus)
                        {
                            effects.AddRange(skill.effects);
                            
                            // v82 - Add experience when skill triggers
                            AddSkillExperience(kvp.Key, 10f);
                        }
                    }
                }
            }
            
            return effects;
        }
        
        // v82 - Get formatted skill info with level
        public string GetSkillDisplayInfo(string skillId)
        {
            if(!allSkills.ContainsKey(skillId)) return "Unknown Skill";
            
            var skill = allSkills[skillId];
            int level = GetSkillLevel(skillId);
            int maxLevel = skill.maxLevel > 0 ? skill.maxLevel : 10;
            float exp = GetSkillExperience(skillId);
            
            string info = $"{skill.name} ";
            
            if(level == 0)
            {
                info += "(New)";
            }
            else if(level >= maxLevel)
            {
                info += $"Lv.MAX";
            }
            else
            {
                info += $"Lv.{level} [{exp:F0}/{EXP_PER_LEVEL}]";
            }
            
            return info;
        }
        
        public Skill GetSkill(string skillId)
        {
            return allSkills.ContainsKey(skillId) ? allSkills[skillId] : null;
        }
        
        public Dictionary<string, Skill> GetAllSkills()
        {
            return allSkills;
        }
    }
}