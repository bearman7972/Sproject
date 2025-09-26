// Version: v208 - MonsterConfig ScriptableObject
using UnityEngine;

namespace Sproject
{
    [CreateAssetMenu(fileName = "MonsterConfig", menuName = "Sproject/MonsterConfig")]
    public class MonsterConfig : ScriptableObject
    {
        [Header("기본 정보")]
        public string monsterName = "고블린";
        public string monsterId = "goblin_01";
        
        [Header("전투 스탯")]
        public int maxHP = 30;
        public int attack = 5;
        public int defense = 2;
        public int speed = 10;
        public int cp = 10; // Combat Power
        
        [Header("보상")]
        public int exp = 50;
        public int gold = 30;
        
        [Header("시각 정보")]
        public Sprite sprite;
        public Color tintColor = Color.white;
        
        [Header("AI 패턴")]
        public string[] attackPatterns; // 공격 패턴 ID 목록
        public float aggressiveness = 0.5f; // 0~1, 공격성
    }
}