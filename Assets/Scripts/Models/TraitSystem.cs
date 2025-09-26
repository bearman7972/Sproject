// Version: v91 - Integrated Traits System with Test Compatibility
using System.Collections.Generic;
using UnityEngine;

namespace Sproject
{
    // Card Reveal Type enum - v90
    public enum CardRevealTypeV90
    {
        None,
        FixedSlot,
        ByType,
        Random,
        PlayerCard,
        All
    }
    
    // TraitEffectV84 class
    [System.Serializable]
    public class TraitEffectV84
    {
        public CardRevealTypeV90 cardRevealType = CardRevealTypeV90.None;
        public int[] revealSlots;
        public string[] revealCardTypes;
        public bool showNextAction = false;
        public System.Collections.Generic.Dictionary<string, float> statModifiers = new System.Collections.Generic.Dictionary<string, float>();
        public float penaltyMultiplier = 1.0f;
        public float damageMultiplier = 1.0f;
        public float defenseMultiplier = 1.0f;
        public System.Collections.Generic.Dictionary<string, object> specialEffects = new System.Collections.Generic.Dictionary<string, object>();
    }
    
    // MonsterTrait for v86 compatibility
    [System.Serializable]
    public class MonsterTrait
    {
        public string id;
        public string name;
        public string description;
    }
    
    [System.Serializable]
    public class Trait
    {
        public string id;
        public string name;
        public string icon;
        public TraitRarity rarity;
        public string description;
        public string lore;
        public List<TraitEffectV84> effects = new List<TraitEffectV84>();
        public int cooldown = 0;
        public int cooldownRemaining = 0;
        
        // Korean traditional monster specific traits
        public bool isMonsterTrait = false;
        public string monsterType; // dokkaebi, gumiho, etc
    }
    
    public enum TraitRarity
    {
        Common,    // 일반
        Rare,      // 희귀
        Epic,      // 영웅
        Legendary  // 전설
    }
    
    // TraitEffect moved to MonsterData.cs as TraitEffectV84
    
    // Korean Traditional Monster Types
    public static class KoreanMonsters
    {
        public static Dictionary<string, MonsterTemplate> Templates = new Dictionary<string, MonsterTemplate>
        {
            ["dokkaebi"] = new MonsterTemplate
            {
                id = "dokkaebi",
                name = "도깨비",
                cpRange = new Vector2Int(30, 80),
                description = "장난을 좋아하는 한국의 전통 요괴",
                traitId = "dokkaebi_bangmangi",
                cardPreference = new Dictionary<string, float>
                {
                    ["attack"] = 0.4f,
                    ["trick"] = 0.3f,
                    ["defense"] = 0.2f,
                    ["magic"] = 0.1f
                }
            },
            
            ["gumiho"] = new MonsterTemplate
            {
                id = "gumiho",
                name = "구미호",
                cpRange = new Vector2Int(80, 150),
                description = "구 개의 꼬리를 가진 여우 요괴",
                traitId = "charm",
                cardPreference = new Dictionary<string, float>
                {
                    ["evade"] = 0.4f,
                    ["magic"] = 0.3f,
                    ["attack"] = 0.2f,
                    ["trick"] = 0.1f
                }
            },
            
            ["maiden_ghost"] = new MonsterTemplate
            {
                id = "maiden_ghost",
                name = "처녀귀신",
                cpRange = new Vector2Int(50, 100),
                description = "한 맺힌 처녀의 원혼",
                traitId = "grudge",
                cardPreference = new Dictionary<string, float>
                {
                    ["curse"] = 0.5f,
                    ["evade"] = 0.3f,
                    ["attack"] = 0.2f
                }
            },
            
            ["bulgasari"] = new MonsterTemplate
            {
                id = "bulgasari",
                name = "불가사리",
                cpRange = new Vector2Int(100, 200),
                description = "쇠를 먹고 자라는 전설의 괴물",
                traitId = "iron_eater",
                cardPreference = new Dictionary<string, float>
                {
                    ["defense"] = 0.6f,
                    ["attack"] = 0.2f,
                    ["crush"] = 0.2f
                }
            },
            
            ["jangsan_tiger"] = new MonsterTemplate
            {
                id = "jangsan_tiger",
                name = "장산범",
                cpRange = new Vector2Int(120, 180),
                description = "사람의 목소리를 흉내내는 호랑이",
                traitId = "mimic",
                cardPreference = new Dictionary<string, float>
                {
                    ["attack"] = 0.3f,
                    ["evade"] = 0.3f,
                    ["magic"] = 0.2f,
                    ["defense"] = 0.2f
                }
            },
            
            ["grim_reaper"] = new MonsterTemplate
            {
                id = "grim_reaper",
                name = "저승사자",
                cpRange = new Vector2Int(150, 250),
                description = "죽음을 관장하는 존재",
                traitId = "death_mark",
                cardPreference = new Dictionary<string, float>
                {
                    ["curse"] = 0.4f,
                    ["magic"] = 0.4f,
                    ["defense"] = 0.2f
                }
            },
            
            ["water_ghost"] = new MonsterTemplate
            {
                id = "water_ghost",
                name = "물귀신",
                cpRange = new Vector2Int(60, 120),
                description = "물에 빠져 죽은 원혼",
                traitId = "drowning",
                cardPreference = new Dictionary<string, float>
                {
                    ["curse"] = 0.3f,
                    ["grab"] = 0.3f,
                    ["evade"] = 0.2f,
                    ["magic"] = 0.2f
                }
            }
        };
        
        // Monster Traits
        public static Dictionary<string, Trait> MonsterTraits = new Dictionary<string, Trait>
        {
            ["dokkaebi_bangmangi"] = new Trait
            {
                id = "dokkaebi_bangmangi",
                name = "도깨비방망이",
                icon = "🔨",
                rarity = TraitRarity.Rare,
                description = "3턴마다 무작위 강화 효과 발동",
                lore = "도깨비의 신비한 방망이가 예측불가한 힘을 발휘한다",
                isMonsterTrait = true,
                monsterType = "dokkaebi",
                cooldown = 3,
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { specialEffects = new Dictionary<string, object> { ["random_buff"] = "every3Turns" } }
                }
            },
            
            ["charm"] = new Trait
            {
                id = "charm",
                name = "매혹",
                icon = "💗",
                rarity = TraitRarity.Epic,
                description = "플레이어 카드 1장을 봉인",
                lore = "구미호의 매혹에 빠진 자는 제대로 싸울 수 없다",
                isMonsterTrait = true,
                monsterType = "gumiho",
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { specialEffects = new Dictionary<string, object> { ["seal_card"] = 1 } }
                }
            },
            
            ["grudge"] = new Trait
            {
                id = "grudge",
                name = "원한",
                icon = "👻",
                rarity = TraitRarity.Rare,
                description = "HP 30% 이하 시 공격력 2배",
                lore = "깊은 한을 품은 원혼은 더욱 강력해진다",
                isMonsterTrait = true,
                monsterType = "maiden_ghost",
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { statModifiers = new Dictionary<string, float> { ["ATK"] = 2f }, specialEffects = new Dictionary<string, object> { ["condition"] = "hpBelow30" } }
                }
            },
            
            ["iron_eater"] = new Trait
            {
                id = "iron_eater",
                name = "철식",
                icon = "🛡️",
                rarity = TraitRarity.Epic,
                description = "방어 성공 시 공격력 +10",
                lore = "쇠를 먹으며 점점 강해지는 불가사리",
                isMonsterTrait = true,
                monsterType = "bulgasari",
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { statModifiers = new Dictionary<string, float> { ["ATK"] = 10 }, specialEffects = new Dictionary<string, object> { ["condition"] = "onDefenseSuccess" } }
                }
            },
            
            ["mimic"] = new Trait
            {
                id = "mimic",
                name = "모방",
                icon = "🎭",
                rarity = TraitRarity.Epic,
                description = "플레이어 마지막 카드 복사",
                lore = "장산범은 상대의 행동을 그대로 따라한다",
                isMonsterTrait = true,
                monsterType = "jangsan_tiger",
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { specialEffects = new Dictionary<string, object> { ["copy_last_card"] = true } }
                }
            },
            
            ["death_mark"] = new Trait
            {
                id = "death_mark",
                name = "죽음의 표식",
                icon = "💀",
                rarity = TraitRarity.Legendary,
                description = "5턴 후 즉사 (해제 가능)",
                lore = "저승사자의 표식을 받은 자는 죽음을 피할 수 없다",
                isMonsterTrait = true,
                monsterType = "grim_reaper",
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { specialEffects = new Dictionary<string, object> { ["death_timer"] = 5 } }
                }
            }
        };
        
        // Player Traits
        public static Dictionary<string, Trait> PlayerTraits = new Dictionary<string, Trait>
        {
            ["warrior_soul"] = new Trait
            {
                id = "warrior_soul",
                name = "무사의 혼",
                icon = "⚔️",
                rarity = TraitRarity.Epic,
                description = "강타 데미지 +25, 방어 시 30% 반격",
                lore = "고대 무사의 혼이 깃든 자",
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { statModifiers = new Dictionary<string, float> { ["crush_damage"] = 25 } },
                    new TraitEffectV84 { specialEffects = new Dictionary<string, object> { ["counter_on_defense"] = 30 } }
                }
            },
            
            ["fox_tail"] = new Trait
            {
                id = "fox_tail",
                name = "여우의 꼬리",
                icon = "🦊",
                rarity = TraitRarity.Rare,
                description = "회피 성공률 +15%, 회피 후 치명타 100%",
                lore = "구미호의 축복을 받은 자",
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { statModifiers = new Dictionary<string, float> { ["EVA"] = 0.15f } },
                    new TraitEffectV84 { specialEffects = new Dictionary<string, object> { ["crit_after_evade"] = 100 } }
                }
            },
            
            ["dokkaebi_friend"] = new Trait
            {
                id = "dokkaebi_friend",
                name = "도깨비 친구",
                icon = "👺",
                rarity = TraitRarity.Common,
                description = "골드 획득 +20%, 도깨비 호감도 +50",
                lore = "도깨비와 친구가 되었다",
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { statModifiers = new Dictionary<string, float> { ["gold_gain"] = 0.2f } },
                    new TraitEffectV84 { specialEffects = new Dictionary<string, object> { ["dokkaebi_favor"] = 50 } }
                }
            },
            
            ["fire_spirit"] = new Trait
            {
                id = "fire_spirit",
                name = "불꽃 정령",
                icon = "🔥",
                rarity = TraitRarity.Legendary,
                description = "화염 카드 데미지 +30%, 물 속성 피해 -50%",
                lore = "영원히 타오르는 불꽃의 정령과 계약을 맺었다",
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { statModifiers = new Dictionary<string, float> { ["fire_damage"] = 0.3f, ["water_resist"] = 0.5f } }
                }
            },
            
            ["ghost_sight"] = new Trait
            {
                id = "ghost_sight",
                name = "귀신 보기",
                icon = "👻",
                rarity = TraitRarity.Rare,
                description = "적 카드 1장 미리보기, 저주 저항 +30%",
                lore = "귀신을 볼 수 있는 특별한 눈",
                effects = new List<TraitEffectV84>
                {
                    new TraitEffectV84 { cardRevealType = CardRevealTypeV90.PlayerCard, revealSlots = new int[] { 0 }, statModifiers = new Dictionary<string, float> { ["curse_resist"] = 0.3f } }
                }
            }
        };
    }
    
    [System.Serializable]
    public class MonsterTemplate
    {
        public string id;
        public string name;
        public Vector2Int cpRange;
        public string description;
        public string traitId;
        public Dictionary<string, float> cardPreference;
        public List<MonsterTrait> traits = new List<MonsterTrait>();  // v86 - Added for DeckCombatSystem
        public int cp = 100;  // v86 - Added
        public int hp = 50;   // v86 - Added
        public int attack = 10;  // v86 - Added
        public int defense = 5;  // v86 - Added
        public string aiProfile = "balanced";  // v86 - Added
        public List<string> negativeTraits = new List<string>();  // v91 - For test compatibility
    }
}