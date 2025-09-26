// Version: v205 - CardCombat Core Data Structure (Heal type added)
using System;
using UnityEngine;

namespace Sproject
{
    [Serializable]
    public enum CombatCardType
    {
        Attack,   // 공격 - 빨간색
        Defense,  // 방어 - 파란색  
        Evade,    // 회피 - 초록색
        Special,  // 특수 - 노란색
        Heal      // 회복 - 흰색 (v205 added)
    }

    [Serializable]
    public class CombatCardData
    {
        public string cardId;
        public string cardName;
        public CombatCardType cardType;
        public string description;
        public Sprite cardImage;  // 카드 이미지
        public int baseDamage;    // 기본 데미지 (공격 카드)
        public int baseDefense;   // 기본 방어력 (방어 카드)
        public int baseHeal;      // 기본 회복량 (회복 카드) - v205 added
        public float evadeChance; // 회피 확률 (회피 카드)
        public string specialEffect; // 특수 효과 ID
        
        // UI 표시용
        public Color GetCardColor()
        {
            switch (cardType)
            {
                case CombatCardType.Attack: return new Color(0.8f, 0.2f, 0.2f); // 빨간색
                case CombatCardType.Defense: return new Color(0.2f, 0.4f, 0.8f); // 파란색
                case CombatCardType.Evade: return new Color(0.2f, 0.8f, 0.3f); // 초록색
                case CombatCardType.Special: return new Color(0.8f, 0.7f, 0.2f); // 노란색
                case CombatCardType.Heal: return new Color(0.9f, 0.9f, 0.9f); // 흰색
                default: return Color.white;
            }
        }
        
        // 카드 위력 표시
        public string GetPowerText()
        {
            switch (cardType)
            {
                case CombatCardType.Attack:
                    if (baseDamage >= 15) return "(위력: 강)";
                    else if (baseDamage >= 10) return "(위력: 중)";
                    else return "(위력: 약)";
                case CombatCardType.Defense:
                    if (baseDefense >= 12) return "(방어: 강)";
                    else if (baseDefense >= 8) return "(방어: 중)";
                    else return "(방어: 약)";
                case CombatCardType.Evade:
                    if (evadeChance >= 0.8f) return "(회피: 높음)";
                    else if (evadeChance >= 0.6f) return "(회피: 보통)";
                    else return "(회피: 낮음)";
                case CombatCardType.Heal:
                    if (baseHeal >= 10) return "(회복: 강)";
                    else if (baseHeal >= 5) return "(회복: 중)";
                    else return "(회복: 약)";
                case CombatCardType.Special:
                    return "(특수)";
                default:
                    return "";
            }
        }
        
        public string GetCardIcon()
        {
            switch (cardType)
            {
                case CombatCardType.Attack: return "⚔️";
                case CombatCardType.Defense: return "🛡️";
                case CombatCardType.Evade: return "💨";
                case CombatCardType.Special: return "✨";
                case CombatCardType.Heal: return "❤️";
                default: return "❓";
            }
        }
        
        // 카드 위력 숫자만 표시 (몬스터 카드용)
        public string GetPowerValue()
        {
            switch (cardType)
            {
                case CombatCardType.Attack:
                    return baseDamage.ToString();
                case CombatCardType.Defense:
                    return baseDefense.ToString();
                case CombatCardType.Evade:
                    return $"{(int)(evadeChance * 100)}%";
                case CombatCardType.Heal:
                    return baseHeal.ToString();
                case CombatCardType.Special:
                    return "SP";
                default:
                    return "?";
            }
        }
    }
    
    // 카드 인스턴스 (실제 사용되는 카드)
    [Serializable]
    public class CardInstance
    {
        public CombatCardData cardData;
        public int currentSlotIndex = -1; // 현재 배치된 슬롯 (-1은 미배치)
        public bool isHighlighted = false;
        public bool isExpanded = false;
        public GameObject cardObject; // UI 오브젝트 참조
        public string instanceId; // 고유 ID 추가
        
        public CardInstance(CombatCardData data)
        {
            cardData = data;
            // 고유 ID 생성 (시간 + 랜덤)
            instanceId = System.DateTime.Now.Ticks.ToString() + UnityEngine.Random.Range(1000, 9999).ToString();
        }
        
        public bool IsPlaced => currentSlotIndex >= 0;
        
        // Equals와 GetHashCode 오버라이드 (instanceId 기반)
        public override bool Equals(object obj)
        {
            if (obj is CardInstance other)
            {
                return instanceId == other.instanceId;
            }
            return false;
        }
        
        public override int GetHashCode()
        {
            return instanceId?.GetHashCode() ?? 0;
        }
    }
}