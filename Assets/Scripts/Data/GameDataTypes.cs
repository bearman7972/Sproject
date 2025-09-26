// Version: v93 - ScriptableObject Data System
using UnityEngine;
using System.Collections.Generic;

namespace Sproject.Data
{
    // ===== MONSTER DATA =====
    [CreateAssetMenu(fileName = "NewMonster", menuName = "Sproject/Monster", order = 1)]
    public class MonsterData : ScriptableObject
    {
        [Header("기본 정보")]
        public string monsterId;
        public string monsterName;
        [TextArea(3, 5)]
        public string description;
        public Sprite sprite;
        
        [Header("전투 스탯")]
        public int hp = 50;
        public int attack = 10;
        public int defense = 5;
        public float attackSpeed = 1.0f;
        public int cp = 10;  // Combat Power
        
        [Header("대화 조건")]
        public int talkRequireDIV = 5;
        [TextArea(2, 4)]
        public string talkSuccessText = "몬스터가 당신의 말을 들어줍니다.";
        [TextArea(2, 4)]
        public string talkFailText = "몬스터가 화를 냅니다!";
        
        [Header("보상")]
        public int expReward = 50;
        public int goldReward = 30;
        public float itemDropChance = 0.3f;
        public List<string> possibleDrops = new List<string>();
        
        [Header("카드/스킬")]
        public List<CardData> monsterCards = new List<CardData>();
        public List<string> skills = new List<string>();
        
        [Header("AI 행동")]
        public MonsterAIType aiType = MonsterAIType.Aggressive;
        [Range(0, 1f)]
        public float defensiveThreshold = 0.3f;  // HP % to become defensive
        
        [Header("특수 속성")]
        public List<string> weaknesses = new List<string>();  // 약점
        public List<string> resistances = new List<string>();  // 저항
        public bool isBoss = false;
        
        public Monster ToMonster()
        {
            return new Monster
            {
                id = monsterId,
                name = monsterName,
                hp = hp,
                currentHP = hp,
                attack = attack,
                defense = defense,
                attackSpeed = attackSpeed,
                cp = cp,
                talkRequireDIV = talkRequireDIV,
                exp = expReward,
                gold = goldReward
            };
        }
    }
    
    public enum MonsterAIType
    {
        Aggressive,   // 공격 위주
        Defensive,    // 방어 위주
        Balanced,     // 균형
        Cunning,      // 교활함 (버프/디버프 위주)
        Berserker     // 광폭화 (낮은 HP에서 강해짐)
    }
    
    // ===== STORY DATA =====
    [CreateAssetMenu(fileName = "NewStory", menuName = "Sproject/Story", order = 2)]
    public class StoryData : ScriptableObject
    {
        [Header("스토리 정보")]
        public string storyId;
        public StoryType storyType = StoryType.Short;
        [TextArea(5, 10)]
        public string storyText;
        public Sprite backgroundImage;
        public AudioClip bgm;
        
        [Header("출현 조건")]
        public int minProgress = 0;
        public int maxProgress = 150;
        public int weight = 100;  // 출현 가중치
        public List<StoryCondition> conditions = new List<StoryCondition>();
        
        [Header("선택지")]
        public List<ChoiceData> choices = new List<ChoiceData>();
        
        [Header("보상/페널티")]
        public List<RewardData> baseRewards = new List<RewardData>();
        public List<RewardData> basePenalties = new List<RewardData>();
        
        [Header("특수 이벤트")]
        public bool triggersCombat = false;
        public MonsterData combatMonster;
        public bool triggersMerchant = false;
        public bool isEndingTrigger = false;
        public string endingId;
    }
    
    [System.Serializable]
    public class StoryCondition
    {
        public ConditionType type;
        public string key;
        public int value;
        public ComparisonOp op = ComparisonOp.GreaterEqual;
    }
    
    public enum ConditionType
    {
        Stat, Level, Item, Skill, Title, Progress, Flag, Gold, Fame, Infamy
    }
    
    public enum ComparisonOp
    {
        Equal, NotEqual, Greater, Less, GreaterEqual, LessEqual
    }
    
    [System.Serializable]
    public class ChoiceData
    {
        public string choiceText;
        public string iconEmoji = "▶";
        
        [Header("판정")]
        public ChoiceType type = ChoiceType.Continue;
        public string statKey;  // STR, DEX, INT, DIV
        public int baseSuccessRate = 50;
        public string requiredSkill;
        public string requiredItem;
        
        [Header("결과")]
        public string successStoryId;  // 성공 시 다음 스토리
        public string failStoryId;     // 실패 시 다음 스토리
        [TextArea(2, 4)]
        public string successText = "성공!";
        [TextArea(2, 4)]
        public string failText = "실패...";
        
        [Header("보상/페널티")]
        public List<RewardData> successRewards = new List<RewardData>();
        public List<RewardData> failPenalties = new List<RewardData>();
    }
    
    public enum ChoiceType
    {
        Continue,    // 단순 진행
        StatCheck,   // 스탯 판정
        SkillGate,   // 스킬 필요
        ItemGate,    // 아이템 필요
        Combat,      // 전투 시작
        Merchant,    // 상점 열기
        Special      // 특수 이벤트
    }
    
    [System.Serializable]
    public class RewardData
    {
        public RewardType type;
        public int amount;
        public string itemId;  // For item rewards
        public string skillId; // For skill rewards
    }
    
    public enum RewardType
    {
        Exp, Gold, HP, MP, Item, Skill, Fame, Infamy, Stat, Progress
    }
}