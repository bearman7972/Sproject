// Version: v11-bugfix
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace Sproject
{
    public class EndingSystem
    {
        private PlayerState player;
        private Dictionary<string, Ending> endings = new Dictionary<string, Ending>();
        private List<string> unlockedEndings = new List<string>();
        private Ending currentEnding;
        
        public EndingSystem(PlayerState playerState)
        {
            player = playerState;
            LoadEndings();
        }
        
        void LoadEndings()
        {
            // Load from Resources
            var jsonFiles = Resources.LoadAll<TextAsset>("Json/Endings");
            foreach(var file in jsonFiles)
            {
                try
                {
                    var endingList = JsonUtility.FromJson<EndingList>("{\"endings\":" + file.text + "}");
                    foreach(var ending in endingList.endings)
                    {
                        endings[ending.id] = ending;
                    }
                }
                catch
                {
                    Debug.LogWarning($"Failed to load ending file: {file.name}");
                }
            }
            
            // Create default endings
            if (endings.Count == 0)
            {
                CreateDefaultEndings();
            }
        }
        
        void CreateDefaultEndings()
        {
            // 사망 엔딩
            endings["death_hp"] = new Ending
            {
                id = "death_hp",
                type = EndingType.Death,
                title = "영웅의 최후",
                epilogue = "당신은 전투에서 쓰러졌습니다. 하지만 당신의 용기는 영원히 기억될 것입니다.",
                conditions = new List<EndingCondition> { new EndingCondition { type = "hp", value = 0 } }
            };
            
            endings["death_mp"] = new Ending
            {
                id = "death_mp",
                type = EndingType.Death,
                title = "정신력 고갈",
                epilogue = "마력을 모두 소진한 당신은 의식을 잃었습니다. 어둠 속으로 사라져갑니다.",
                conditions = new List<EndingCondition> { new EndingCondition { type = "mp", value = 0 } }
            };
            
            // 메인 엔딩
            endings["main_hero"] = new Ending
            {
                id = "main_hero",
                type = EndingType.Main,
                title = "진정한 영웅",
                epilogue = "당신은 세계를 구했습니다! 모든 이들이 당신을 영웅으로 기억할 것입니다.",
                conditions = new List<EndingCondition> 
                { 
                    new EndingCondition { type = "progress", value = 150 },
                    new EndingCondition { type = "fame", value = 50 }
                },
                scoreBonus = 500
            };
            
            endings["main_villain"] = new Ending
            {
                id = "main_villain",
                type = EndingType.Main,
                title = "어둠의 지배자",
                epilogue = "당신은 마왕이 되었습니다. 세계는 당신의 어둠 아래 떨고 있습니다.",
                conditions = new List<EndingCondition> 
                { 
                    new EndingCondition { type = "progress", value = 150 },
                    new EndingCondition { type = "infamy", value = 50 }
                },
                scoreBonus = 400
            };
            
            // 서브 엔딩
            endings["sub_merchant"] = new Ending
            {
                id = "sub_merchant",
                type = EndingType.Sub,
                title = "부유한 상인",
                epilogue = "모험을 그만두고 상인이 된 당신은 큰 부를 쌓았습니다.",
                conditions = new List<EndingCondition> 
                { 
                    new EndingCondition { type = "gold", value = 5000 }
                },
                scoreBonus = 200
            };
            
            endings["sub_scholar"] = new Ending
            {
                id = "sub_scholar",
                type = EndingType.Sub,
                title = "위대한 학자",
                epilogue = "지식을 추구한 당신은 역사에 이름을 남긴 학자가 되었습니다.",
                conditions = new List<EndingCondition> 
                { 
                    new EndingCondition { type = "int", value = 20 }
                },
                scoreBonus = 250
            };
        }
        
        public Ending CheckEnding()
        {
            // 우선순위: 사망 → 메인 → 서브
            
            // 1. 사망 체크
            if (player.HP <= 0)
            {
                return endings.Values.FirstOrDefault(e => e.type == EndingType.Death && e.conditions.Any(c => c.type == "hp"));
            }
            if (player.MP <= 0)
            {
                return endings.Values.FirstOrDefault(e => e.type == EndingType.Death && e.conditions.Any(c => c.type == "mp"));
            }
            
            // 2. 메인 엔딩 체크
            if (player.progress >= 150)
            {
                foreach(var ending in endings.Values.Where(e => e.type == EndingType.Main))
                {
                    if (CheckConditions(ending.conditions))
                    {
                        return ending;
                    }
                }
            }
            
            // 3. 서브 엔딩 체크
            foreach(var ending in endings.Values.Where(e => e.type == EndingType.Sub))
            {
                if (CheckConditions(ending.conditions))
                {
                    return ending;
                }
            }
            
            return null;
        }
        
        bool CheckConditions(List<EndingCondition> conditions)
        {
            foreach(var condition in conditions)
            {
                switch(condition.type)
                {
                    case "hp":
                        if (player.HP > condition.value) return false;
                        break;
                    case "mp":
                        if (player.MP > condition.value) return false;
                        break;
                    case "progress":
                        if (player.progress < condition.value) return false;
                        break;
                    case "level":
                        if (player.level < condition.value) return false;
                        break;
                    case "gold":
                        if (player.gold < condition.value) return false;
                        break;
                    case "fame":
                        if (player.fame < condition.value) return false;
                        break;
                    case "infamy":
                        if (player.infamy < condition.value) return false;
                        break;
                    case "int":
                        if (player.INT < condition.value) return false;
                        break;
                    case "str":
                        if (player.STR < condition.value) return false;
                        break;
                    case "skill":
                        if (!player.skills.Contains(condition.key)) return false;
                        break;
                    case "item":
                        if (!player.inventory.Contains(condition.key)) return false;
                        break;
                }
            }
            return true;
        }
        
        public EndingScore CalculateScore(PlayerState playerState)
        {
            return CalculateScore(currentEnding);
        }
        
        public EndingScore CalculateScore(Ending ending)
        {
            var score = new EndingScore();
            
            // 경험치 점수
            score.expScore = player.exp * 11;
            
            // 재산 점수 (골드 + 아이템 가치)
            int itemValue = 0;
            foreach(var itemId in player.inventory)
            {
                var item = Game.Instance?.inventorySystem?.GetItem(itemId);
                if (item != null)
                {
                    itemValue += item.price / 2;
                }
            }
            score.propertyScore = ((player.gold + itemValue) / 30) * 7.7f + 11;
            
            // 명성 점수
            score.reputationScore = player.fame * 7.7f + player.infamy * 4.4f + 41;
            
            // 전투 점수
            int victories = PlayerPrefs.GetInt("BattleWins", 0);
            int defeats = PlayerPrefs.GetInt("BattleLosses", 0);
            score.battleScore = (victories - defeats) * 77 + 37;
            
            // 스킬 점수
            int positiveSkills = player.skills.Count(s => !s.Contains("curse") && !s.Contains("dark"));
            int negativeSkills = player.skills.Count(s => s.Contains("curse") || s.Contains("dark"));
            int combatSkills = player.skills.Count(s => s.Contains("attack") || s.Contains("defense"));
            score.skillScore = Mathf.Abs((positiveSkills + combatSkills - negativeSkills)) * 11 + 21;
            
            // 엔딩 보너스
            if (ending != null)
            {
                score.endingBonus = ending.scoreBonus;
                
                // 메인 완주 보너스
                if (ending.type == EndingType.Main)
                {
                    score.expScore += 59;
                    score.propertyScore += 59;
                    score.reputationScore += 59;
                    score.battleScore += 59;
                    score.skillScore += 59;
                }
            }
            
            // 총점 계산
            score.totalScore = Mathf.RoundToInt(
                score.expScore + 
                score.propertyScore + 
                score.reputationScore + 
                score.battleScore + 
                score.skillScore + 
                score.endingBonus
            );
            
            return score;
        }
        
        public void UnlockEnding(string endingId)
        {
            if (!unlockedEndings.Contains(endingId))
            {
                unlockedEndings.Add(endingId);
                SaveUnlockedEndings();
            }
        }
        
        public bool IsEndingUnlocked(string endingId)
        {
            return unlockedEndings.Contains(endingId);
        }
        
        public List<Ending> GetAllEndings()
        {
            return endings.Values.ToList();
        }
        
        public List<Ending> GetUnlockedEndings()
        {
            return endings.Values.Where(e => unlockedEndings.Contains(e.id)).ToList();
        }
        
        void SaveUnlockedEndings()
        {
            PlayerPrefs.SetString("UnlockedEndings", string.Join(",", unlockedEndings));
            PlayerPrefs.Save();
        }
        
        void LoadUnlockedEndings()
        {
            string saved = PlayerPrefs.GetString("UnlockedEndings", "");
            if (!string.IsNullOrEmpty(saved))
            {
                unlockedEndings = saved.Split(',').ToList();
            }
        }
        
        public void ProcessEnding(EndingType type, int progress)
        {
            // Check for appropriate ending based on type
            if (type == EndingType.Death)
            {
                if (player.HP <= 0)
                    currentEnding = endings.Values.FirstOrDefault(e => e.type == EndingType.Death && e.conditions.Any(c => c.type == "hp"));
                else if (player.MP <= 0)
                    currentEnding = endings.Values.FirstOrDefault(e => e.type == EndingType.Death && e.conditions.Any(c => c.type == "mp"));
            }
            else if (type == EndingType.Main)
            {
                foreach(var ending in endings.Values.Where(e => e.type == EndingType.Main))
                {
                    if (CheckConditions(ending.conditions))
                    {
                        currentEnding = ending;
                        break;
                    }
                }
            }
            else if (type == EndingType.Sub)
            {
                foreach(var ending in endings.Values.Where(e => e.type == EndingType.Sub))
                {
                    if (CheckConditions(ending.conditions))
                    {
                        currentEnding = ending;
                        break;
                    }
                }
            }
            
            // If no ending found, create a default one
            if (currentEnding == null)
            {
                currentEnding = new Ending
                {
                    id = "default_" + type.ToString().ToLower(),
                    type = type,
                    title = type == EndingType.Death ? "게임 오버" : "엔딩",
                    epilogue = "당신의 모험이 끝났습니다.",
                    conditions = new List<EndingCondition>(),
                    scoreBonus = 0
                };
            }
            
            // Unlock the ending
            UnlockEnding(currentEnding.id);
        }
        
        public string GetCurrentEndingId()
        {
            return currentEnding?.id;
        }
        
        [System.Serializable]
        class EndingList
        {
            public List<Ending> endings = new List<Ending>();
        }
    }
    
    [System.Serializable]
    public class Ending
    {
        public string id;
        public EndingType type;
        public string title;
        public string epilogue;
        public List<EndingCondition> conditions;
        public int scoreBonus;
        
        // Aliases for compatibility
        public string name => title;
        public string description => epilogue;
    }
    
    [System.Serializable]
    public class EndingCondition
    {
        public string type; // hp, mp, progress, level, gold, fame, infamy, stat, skill, item
        public string key;  // for skill/item/stat
        public int value;
    }
    
    public enum EndingType
    {
        Main,
        Sub,
        Death
    }
    
    public class EndingScore
    {
        public float expScore;
        public float propertyScore;
        public float reputationScore;
        public float battleScore;
        public float skillScore;
        public float endingBonus;
        public int totalScore;
        
        // Aliases for compatibility
        public float exp => expScore;
        public float property => propertyScore;
        public float reputation => reputationScore;
        public float battle => battleScore;
        public float skill => skillScore;
        public int total => totalScore;
    }
}