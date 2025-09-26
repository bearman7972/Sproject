// Version: v204 - Card Extensions for visual helpers (fixed Heal type)
using UnityEngine;

namespace Sproject
{
    public static class CardExtensions
    {
        public static Color GetCardColor(this CombatCardData cardData)
        {
            switch (cardData.cardType)
            {
                case CombatCardType.Attack:
                    return new Color(0.8f, 0.2f, 0.2f); // Red
                case CombatCardType.Defense:
                    return new Color(0.2f, 0.4f, 0.8f); // Blue
                case CombatCardType.Heal:
                    return new Color(0.2f, 0.8f, 0.2f); // Green
                case CombatCardType.Special:
                    return new Color(0.8f, 0.6f, 0.2f); // Orange
                case CombatCardType.Evade:
                    return new Color(0.6f, 0.4f, 0.8f); // Purple
                default:
                    return new Color(0.5f, 0.5f, 0.5f); // Gray
            }
        }
        
        public static string GetCardIcon(this CombatCardData cardData)
        {
            switch (cardData.cardType)
            {
                case CombatCardType.Attack:
                    return "⚔️";
                case CombatCardType.Defense:
                    return "🛡️";
                case CombatCardType.Heal:
                    return "❤️";
                case CombatCardType.Special:
                    return "✨";
                case CombatCardType.Evade:
                    return "💨";
                default:
                    return "❓";
            }
        }
        
        public static string GetCardTypeKorean(this CombatCardType type)
        {
            switch (type)
            {
                case CombatCardType.Attack:
                    return "공격";
                case CombatCardType.Defense:
                    return "방어";
                case CombatCardType.Heal:
                    return "회복";
                case CombatCardType.Special:
                    return "특수";
                case CombatCardType.Evade:
                    return "회피";
                default:
                    return "기타";
            }
        }
        
        public static float GetTypeAdvantage(CombatCardType playerType, CombatCardType monsterType)
        {
            // Rock-paper-scissors style advantages
            if (playerType == CombatCardType.Attack && monsterType == CombatCardType.Special)
                return 1.5f; // Attack beats Special
            if (playerType == CombatCardType.Defense && monsterType == CombatCardType.Attack)
                return 1.5f; // Defense beats Attack
            if (playerType == CombatCardType.Evade && monsterType == CombatCardType.Defense)
                return 1.5f; // Evade beats Defense
            if (playerType == CombatCardType.Special && monsterType == CombatCardType.Evade)
                return 1.5f; // Special beats Evade
            if (playerType == CombatCardType.Heal && monsterType == CombatCardType.Attack)
                return 0.7f; // Heal is weak to Attack
            
            // Disadvantages
            if (playerType == CombatCardType.Attack && monsterType == CombatCardType.Defense)
                return 0.5f;
            if (playerType == CombatCardType.Defense && monsterType == CombatCardType.Evade)
                return 0.5f;
            if (playerType == CombatCardType.Evade && monsterType == CombatCardType.Special)
                return 0.5f;
            if (playerType == CombatCardType.Special && monsterType == CombatCardType.Attack)
                return 0.5f;
            
            // Heal special cases
            if (playerType == CombatCardType.Heal)
            {
                if (monsterType == CombatCardType.Attack)
                    return 0.5f; // Vulnerable to attacks
                return 1.0f; // Neutral otherwise
            }
            
            return 1.0f; // Neutral
        }
    }
}