// Version: v84 - Monster class unified - Force recompile 2
using System.Collections.Generic;
using UnityEngine;

namespace Sproject
{
    [System.Serializable]
    public class Monster
    {
        public string id;
        public string name;
        public string description;
        public string icon;
        public int cp;  // Combat Power
        public int hp;
        public int currentHP;
        public int attack;
        public int defense;
        public int speed = 10;
        public float attackSpeed = 1.0f;
        public int talkRequireDIV;
        public int exp;
        public int gold;
        
        // Resistances
        public int magicResist;
        public int critResist;
        public float blockChance;
        public float evadeChance;
        
        // AI
        public string aiProfile = "aggressive";  // aggressive, defensive, balanced
        // public AIBehavior aiBehavior;  // v89 - Temporarily disabled
        
        // Traits
        public List<string> traits = new List<string>();
        public List<string> skills = new List<string>();
        public List<string> negativeTraits = new List<string>();
        
        // Drops
        public List<ItemDrop> itemDrops = new List<ItemDrop>();
        public float cardDropChance = 0.3f;
        public float itemDropChance = 0.2f;
        
        // v86 - Fixed missing fields for CardBattleSystem compatibility
        public int maxHp => hp;  // Property alias
        public int expReward => exp;  // Property alias
        public int goldReward => gold;  // Property alias
        
        // v86 - Fixed property to be settable
        private List<ItemDrop> _drops;
        public List<ItemDrop> drops 
        { 
            get => _drops ?? itemDrops;
            set 
            {
                _drops = value;
                itemDrops = value;
            }
        }
        
        // Constructor
        public Monster() { }
        
        public Monster(string monsterId)
        {
            id = monsterId;
            name = "Monster";
            hp = 100;
            currentHP = hp;
            attack = 10;
            defense = 5;
            cp = 10;
        }
        
        // Apply damage
        public void TakeDamage(int damage)
        {
            currentHP = Mathf.Max(0, currentHP - damage);
        }
        
        // Heal
        public void Heal(int amount)
        {
            currentHP = Mathf.Min(hp, currentHP + amount);
        }
        
        // Check if dead
        public bool IsDead()
        {
            return currentHP <= 0;
        }
        
        // Get HP percentage
        public float GetHPPercentage()
        {
            return hp > 0 ? (float)currentHP / hp : 0f;
        }
    }
    
    [System.Serializable]
    public class Collection
    {
        public Dictionary<string, bool> mainEndings = new Dictionary<string, bool>();
        public Dictionary<string, bool> subEndings = new Dictionary<string, bool>();
        public Dictionary<string, MonsterInfo> monsters = new Dictionary<string, MonsterInfo>();
        public Dictionary<string, bool> items = new Dictionary<string, bool>();
    }
    
    [System.Serializable]
    public class MonsterInfo
    {
        public bool encountered;
        public bool defeated;
        public bool talkedWith;
    }
    
    [System.Serializable]
    public class ItemDrop
    {
        public string itemId;
        public float chance;  // 0-1 (0% to 100%)
    }
    
    [System.Serializable]
    public class Item
    {
        public string id;
        public string name;
        public string tag;  // weapon, clothes, accessory, amulet, consumable, etc
        public string icon;  // UI icon
        public int power;
        public int price;
        public int quantity = 1;  // Stack count
        public Dictionary<string, int> stats = new Dictionary<string, int>();
        public string spiritAffinity;  // normal, cursed, forest
        public string description;
        
        public Item Clone()
        {
            return new Item
            {
                id = this.id,
                name = this.name,
                tag = this.tag,
                icon = this.icon,
                power = this.power,
                price = this.price,
                quantity = this.quantity,
                stats = new Dictionary<string, int>(this.stats),
                spiritAffinity = this.spiritAffinity,
                description = this.description
            };
        }
    }
    
    // Basic Skill classes for compatibility
    [System.Serializable]
    public class Skill
    {
        public string id;
        public string name;
        public string tag;  // positive, negative, combat
        public int level = 1;
        public int maxLevel = 10;  // v82 compatibility
        public string description;
        public List<SkillTrigger> triggers = new List<SkillTrigger>();
        public List<SkillEffect> effects = new List<SkillEffect>();
    }
    
    [System.Serializable]
    public class SkillTrigger
    {
        public string type;  // onAttack, onHit, onDamaged, hpBelow, etc
        public float value;
        public float chance;  // 0-100
    }
    
    [System.Serializable]
    public class SkillEffect
    {
        public string type;  // damage, heal, buff, debuff
        public string target;  // self, enemy, all
        public float value;
        public float duration;
    }
    
    // Ending and Achievement classes moved to their respective systems
    // EndingSystem.cs and AchievementSystem.cs
    
    // Condition class moved to MissingClasses.cs to avoid duplication
}