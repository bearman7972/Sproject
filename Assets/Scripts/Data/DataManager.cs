// Version: v83 - Simple Data Manager
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Sproject
{
    // Simple data classes
    [System.Serializable]
    public class MonsterData
    {
        public string monsterId = "monster_";
        public string monsterName = "New Monster";
        public int cp = 10;
        public int talkReqDiv = 10;
        public string aiProfile = "aggressive";
        public int hp = 100;
        public int atk = 10;
        public int def = 5;
        public float crit = 0.1f;
        public float eva = 0.1f;
        public List<string> skills = new List<string>();
        public List<string> drops = new List<string>();
    }
    
    [System.Serializable]
    public class StoryData
    {
        public string storyId = "story_";
        public string storyTitle = "New Story";
        public string storyType = "Short";
        public int weight = 1;
        public int progressGain = 2;
        public int minProgress = 0;
        public int maxProgress = 999;
        public string storyText = "";
        public List<string> choices = new List<string>();
        public int expReward = 0;
        public int goldReward = 0;
    }
    
    [System.Serializable]
    public class ItemData
    {
        public string itemId = "item_";
        public string itemName = "New Item";
        public string itemType = "Weapon";
        public int power = 10;
        public int price = 100;
        public string description = "";
    }
    
    [System.Serializable]
    public class SkillData
    {
        public string skillId = "skill_";
        public string skillName = "New Skill";
        public string skillType = "Positive";
        public int level = 1;
        public string description = "";
    }
    
    [System.Serializable]
    public class CardData
    {
        public string cardId = "card_";
        public string cardName = "New Card";
        public string rarity = "Common";
        public int energyCost = 1;
        public string cardType = "Attack";
        public int damage = 0;
        public int heal = 0;
    }
    
    [System.Serializable]
    public class EndingData
    {
        public string endingId = "ending_";
        public string endingName = "New Ending";
        public string endingType = "Main";
        public string epilogueText = "";
        public int scoreBonus = 100;
    }
    
    public class DataManager : MonoBehaviour
    {
        private static DataManager instance;
        public static DataManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<DataManager>();
                    if (instance == null)
                    {
                        var go = new GameObject("DataManager");
                        instance = go.AddComponent<DataManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return instance;
            }
        }
        
        [Header("Content Data")]
        public List<MonsterData> monsters = new List<MonsterData>();
        public List<StoryData> stories = new List<StoryData>();
        public List<ItemData> items = new List<ItemData>();
        public List<SkillData> skills = new List<SkillData>();
        public List<CardData> cards = new List<CardData>();
        public List<EndingData> endings = new List<EndingData>();
        
        private Dictionary<string, MonsterData> monsterDict = new Dictionary<string, MonsterData>();
        private Dictionary<string, StoryData> storyDict = new Dictionary<string, StoryData>();
        private Dictionary<string, ItemData> itemDict = new Dictionary<string, ItemData>();
        private Dictionary<string, SkillData> skillDict = new Dictionary<string, SkillData>();
        private Dictionary<string, CardData> cardDict = new Dictionary<string, CardData>();
        private Dictionary<string, EndingData> endingDict = new Dictionary<string, EndingData>();
        
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            LoadAllData();
        }
        
        public void LoadAllData()
        {
            // Initialize with sample data
            CreateSampleData();
            
            // Build dictionaries for fast lookup
            RebuildDictionaries();
            
            Debug.Log($"[DataManager] Loaded: {monsters.Count} monsters, {stories.Count} stories, " +
                     $"{items.Count} items, {skills.Count} skills, {cards.Count} cards, {endings.Count} endings");
        }
        
        void CreateSampleData()
        {
            // Sample monster
            if (monsters.Count == 0)
            {
                monsters.Add(new MonsterData
                {
                    monsterId = "goblin",
                    monsterName = "Goblin",
                    cp = 10,
                    hp = 50,
                    atk = 8,
                    def = 3
                });
            }
            
            // Sample story
            if (stories.Count == 0)
            {
                stories.Add(new StoryData
                {
                    storyId = "intro",
                    storyTitle = "The Beginning",
                    storyText = "You wake up in a mysterious forest...",
                    progressGain = 2
                });
            }
            
            // Sample item
            if (items.Count == 0)
            {
                items.Add(new ItemData
                {
                    itemId = "sword_basic",
                    itemName = "Basic Sword",
                    itemType = "Weapon",
                    power = 5,
                    price = 50
                });
            }
            
            // Sample skill
            if (skills.Count == 0)
            {
                skills.Add(new SkillData
                {
                    skillId = "slash",
                    skillName = "Slash",
                    skillType = "Combat",
                    level = 1
                });
            }
            
            // Sample card
            if (cards.Count == 0)
            {
                cards.Add(new CardData
                {
                    cardId = "strike",
                    cardName = "Strike",
                    cardType = "Attack",
                    damage = 10,
                    energyCost = 1
                });
            }
            
            // Sample ending
            if (endings.Count == 0)
            {
                endings.Add(new EndingData
                {
                    endingId = "victory",
                    endingName = "Victory",
                    endingType = "Main",
                    epilogueText = "You have saved the kingdom!",
                    scoreBonus = 1000
                });
            }
        }
        
        void RebuildDictionaries()
        {
            monsterDict.Clear();
            foreach (var monster in monsters)
            {
                if (!string.IsNullOrEmpty(monster.monsterId))
                    monsterDict[monster.monsterId] = monster;
            }
            
            storyDict.Clear();
            foreach (var story in stories)
            {
                if (!string.IsNullOrEmpty(story.storyId))
                    storyDict[story.storyId] = story;
            }
            
            itemDict.Clear();
            foreach (var item in items)
            {
                if (!string.IsNullOrEmpty(item.itemId))
                    itemDict[item.itemId] = item;
            }
            
            skillDict.Clear();
            foreach (var skill in skills)
            {
                if (!string.IsNullOrEmpty(skill.skillId))
                    skillDict[skill.skillId] = skill;
            }
            
            cardDict.Clear();
            foreach (var card in cards)
            {
                if (!string.IsNullOrEmpty(card.cardId))
                    cardDict[card.cardId] = card;
            }
            
            endingDict.Clear();
            foreach (var ending in endings)
            {
                if (!string.IsNullOrEmpty(ending.endingId))
                    endingDict[ending.endingId] = ending;
            }
        }
        
        // Get methods
        public MonsterData GetMonster(string id)
        {
            return monsterDict.ContainsKey(id) ? monsterDict[id] : null;
        }
        
        public StoryData GetStory(string id)
        {
            return storyDict.ContainsKey(id) ? storyDict[id] : null;
        }
        
        public ItemData GetItem(string id)
        {
            return itemDict.ContainsKey(id) ? itemDict[id] : null;
        }
        
        public SkillData GetSkill(string id)
        {
            return skillDict.ContainsKey(id) ? skillDict[id] : null;
        }
        
        public CardData GetCard(string id)
        {
            return cardDict.ContainsKey(id) ? cardDict[id] : null;
        }
        
        public EndingData GetEnding(string id)
        {
            return endingDict.ContainsKey(id) ? endingDict[id] : null;
        }
        
        // Random selection methods
        public MonsterData GetRandomMonster(int minCP = 0, int maxCP = 999)
        {
            var filtered = monsters.Where(m => m.cp >= minCP && m.cp <= maxCP).ToList();
            if (filtered.Count == 0) return null;
            return filtered[Random.Range(0, filtered.Count)];
        }
        
        public StoryData GetRandomStory(int progress)
        {
            var filtered = stories.Where(s => 
                progress >= s.minProgress && 
                progress <= s.maxProgress).ToList();
                
            if (filtered.Count == 0) return null;
            
            // Weighted random selection
            int totalWeight = filtered.Sum(s => s.weight);
            int randomWeight = Random.Range(0, totalWeight);
            int currentWeight = 0;
            
            foreach (var story in filtered)
            {
                currentWeight += story.weight;
                if (randomWeight < currentWeight)
                    return story;
            }
            
            return filtered[0];
        }
        
        public List<ItemData> GetItemsByType(string type)
        {
            return items.Where(i => i.itemType == type).ToList();
        }
        
        public List<SkillData> GetSkillsByType(string type)
        {
            return skills.Where(s => s.skillType == type).ToList();
        }
    }
}