// Version: v76 - Smart Monster AI
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sproject
{
    public class MonsterAISystem
    {
        // AI Personality Types
        public enum AIPersonality
        {
            Berserker,    // 광전사 - HP 낮을수록 공격적
            Guardian,     // 수호자 - 방어 우선, 카운터
            Assassin,     // 암살자 - 약점 노리기, 치명타
            Trickster,    // 트릭스터 - 예측 불가, 페이크
            Adaptive,     // 적응형 - 플레이어 패턴 학습
            Coward,       // 겁쟁이 - HP 낮으면 방어/회복
            Gambler       // 도박사 - 고위험 고수익
        }
        
        // AI Decision Context
        public class AIContext
        {
            public int playerHP;
            public int playerMaxHP;
            public int monsterHP;
            public int monsterMaxHP;
            public int playerCP;
            public int monsterCP;
            public int currentTurn;
            public List<CombatCard> availableCards;
            public List<CombatCard> playerHistory;  // 플레이어 카드 사용 기록
            public AIPersonality personality;
            public MonsterTemplate template;
            
            public float HPRatio => (float)monsterHP / monsterMaxHP;
            public float PlayerHPRatio => (float)playerHP / playerMaxHP;
            public bool IsLowHP => HPRatio < 0.3f;
            public bool IsHighHP => HPRatio > 0.7f;
            public bool PlayerIsLowHP => PlayerHPRatio < 0.3f;
            public bool IsWinning => HPRatio > PlayerHPRatio;
        }
        
        // Card Value Calculation
        public class CardValue
        {
            public CombatCard card;
            public float score;
            public int preferredSlot;  // 0, 1, 2
            public string reasoning;    // Debug용
        }
        
        private static Dictionary<string, float> playerPatterns = new Dictionary<string, float>();
        
        // Main AI Decision Method
        public static CombatCard[] DecideCardPlacement(AIContext context)
        {
            var placement = new CombatCard[3];
            var cardValues = EvaluateCards(context);
            
            // Sort by score
            cardValues = cardValues.OrderByDescending(cv => cv.score).ToList();
            
            // Personality-based placement strategy
            switch (context.personality)
            {
                case AIPersonality.Berserker:
                    PlaceBerserkerStyle(placement, cardValues, context);
                    break;
                    
                case AIPersonality.Guardian:
                    PlaceGuardianStyle(placement, cardValues, context);
                    break;
                    
                case AIPersonality.Assassin:
                    PlaceAssassinStyle(placement, cardValues, context);
                    break;
                    
                case AIPersonality.Trickster:
                    PlaceTricksterStyle(placement, cardValues, context);
                    break;
                    
                case AIPersonality.Adaptive:
                    PlaceAdaptiveStyle(placement, cardValues, context);
                    break;
                    
                case AIPersonality.Coward:
                    PlaceCowardStyle(placement, cardValues, context);
                    break;
                    
                case AIPersonality.Gambler:
                    PlaceGamblerStyle(placement, cardValues, context);
                    break;
                    
                default:
                    PlaceBalancedStyle(placement, cardValues, context);
                    break;
            }
            
            // Ensure all 3 slots are filled
            FillEmptySlots(placement, context);
            
            return placement;
        }
        
        // Evaluate each card's value in current context
        static List<CardValue> EvaluateCards(AIContext context)
        {
            var cardValues = new List<CardValue>();
            
            foreach (var card in context.availableCards)
            {
                var value = new CardValue { card = card, score = 0 };
                
                // Base score by card type
                switch (card.type)
                {
                    case KoreanCardType.Attack:
                    case KoreanCardType.Crush:
                        value.score = EvaluateAttackCard(card, context);
                        break;
                        
                    case KoreanCardType.Defense:
                    case KoreanCardType.Shield:
                        value.score = EvaluateDefenseCard(card, context);
                        break;
                        
                    case KoreanCardType.Evade:
                        value.score = EvaluateEvadeCard(card, context);
                        break;
                        
                    case KoreanCardType.Heal:
                        value.score = EvaluateHealCard(card, context);
                        break;
                        
                    case KoreanCardType.Drain:
                        value.score = EvaluateDrainCard(card, context);
                        break;
                        
                    case KoreanCardType.Magic:
                    case KoreanCardType.Curse:
                    case KoreanCardType.Poison:
                        value.score = EvaluateSpecialCard(card, context);
                        break;
                        
                    case KoreanCardType.PercentDamage:
                        value.score = EvaluatePercentCard(card, context);
                        break;
                }
                
                // Personality modifiers
                ApplyPersonalityModifier(value, context);
                
                cardValues.Add(value);
            }
            
            return cardValues;
        }
        
        static float EvaluateAttackCard(CombatCard card, AIContext context)
        {
            float score = 50f;
            
            // Damage effectiveness
            score += card.damage * 2f;
            
            // If player is low HP, attack is very valuable
            if (context.PlayerIsLowHP)
                score *= 2f;
            
            // If we're losing, be more aggressive
            if (!context.IsWinning)
                score *= 1.3f;
            
            // Success rate matters
            score *= card.successRate;
            
            return score;
        }
        
        static float EvaluateDefenseCard(CombatCard card, AIContext context)
        {
            float score = 40f;
            
            // Defense value
            score += card.defense * 2.5f;
            
            // If we're low HP, defense is valuable
            if (context.IsLowHP)
                score *= 1.8f;
            
            // If player has high CP, we need defense
            if (context.playerCP > context.monsterCP)
                score *= 1.4f;
            
            // Predict player aggression
            if (PredictPlayerAggression(context) > 0.6f)
                score *= 1.5f;
            
            return score;
        }
        
        static float EvaluateEvadeCard(CombatCard card, AIContext context)
        {
            float score = 35f;
            
            // Evade is better against high damage
            if (context.playerCP > 100)
                score *= 1.5f;
            
            // If we predict attack, evade is good
            if (PredictPlayerAggression(context) > 0.7f)
                score *= 2f;
            
            score *= card.successRate;
            
            return score;
        }
        
        static float EvaluateHealCard(CombatCard card, AIContext context)
        {
            float score = 30f;
            
            // Critical if low HP
            if (context.HPRatio < 0.3f)
                score = 100f;
            else if (context.HPRatio < 0.5f)
                score = 70f;
            
            // Not useful at full HP
            if (context.HPRatio > 0.9f)
                score = 5f;
            
            return score;
        }
        
        static float EvaluateDrainCard(CombatCard card, AIContext context)
        {
            float score = 60f;  // Drain is versatile
            
            // Great when both low HP
            if (context.IsLowHP && context.PlayerIsLowHP)
                score = 90f;
            
            score += card.damage * 1.5f;  // Damage + heal value
            
            return score;
        }
        
        static float EvaluateSpecialCard(CombatCard card, AIContext context)
        {
            float score = 45f;
            
            // Special cards are good mid-game
            if (context.currentTurn > 2 && context.currentTurn < 8)
                score *= 1.3f;
            
            // Magic damage ignores defense
            if (card.type == KoreanCardType.Magic)
                score += card.damage * 1.8f;
            
            // Poison is good early
            if (card.type == KoreanCardType.Poison && context.currentTurn <= 3)
                score *= 1.5f;
            
            return score;
        }
        
        static float EvaluatePercentCard(CombatCard card, AIContext context)
        {
            float score = 40f;
            
            // Very good against high HP enemies
            if (context.playerHP > 50)
                score = 70f;
            
            // Less effective on low HP
            if (context.PlayerIsLowHP)
                score = 20f;
            
            return score;
        }
        
        static void ApplyPersonalityModifier(CardValue value, AIContext context)
        {
            switch (context.personality)
            {
                case AIPersonality.Berserker:
                    // More aggressive at low HP
                    if (value.card.damage > 0)
                        value.score *= (2f - context.HPRatio);  // x2 at 0% HP, x1 at 100%
                    break;
                    
                case AIPersonality.Guardian:
                    // Prefer defense and counter
                    if (value.card.defense > 0)
                        value.score *= 1.5f;
                    break;
                    
                case AIPersonality.Assassin:
                    // Prefer high damage and crits
                    if (value.card.type == KoreanCardType.Crush)
                        value.score *= 1.8f;
                    break;
                    
                case AIPersonality.Coward:
                    // Defensive when hurt
                    if (context.IsLowHP)
                    {
                        if (value.card.type == KoreanCardType.Heal)
                            value.score *= 3f;
                        if (value.card.defense > 0)
                            value.score *= 2f;
                    }
                    break;
                    
                case AIPersonality.Gambler:
                    // Prefer low success, high reward
                    if (value.card.successRate < 0.6f && value.card.damage > 15)
                        value.score *= 2f;
                    break;
            }
        }
        
        // Predict player's next move based on history
        static float PredictPlayerAggression(AIContext context)
        {
            if (context.playerHistory == null || context.playerHistory.Count == 0)
                return 0.5f;  // Default 50%
            
            // Count attack cards in last 5 moves
            int attackCount = 0;
            int checkCount = Mathf.Min(5, context.playerHistory.Count);
            
            for (int i = context.playerHistory.Count - checkCount; i < context.playerHistory.Count; i++)
            {
                if (context.playerHistory[i].damage > 0)
                    attackCount++;
            }
            
            return (float)attackCount / checkCount;
        }
        
        // Personality-based placement strategies
        static void PlaceBerserkerStyle(CombatCard[] placement, List<CardValue> cards, AIContext context)
        {
            // All-out attack, strongest cards in order
            int placed = 0;
            foreach (var cv in cards.Where(c => c.card.damage > 0))
            {
                if (placed >= 3) break;
                placement[placed++] = cv.card;
            }
        }
        
        static void PlaceGuardianStyle(CombatCard[] placement, List<CardValue> cards, AIContext context)
        {
            // Defense first, then counter
            var defenseCards = cards.Where(c => c.card.defense > 0).ToList();
            var attackCards = cards.Where(c => c.card.damage > 0).ToList();
            
            if (defenseCards.Any())
                placement[0] = defenseCards.First().card;
            if (attackCards.Any())
                placement[1] = attackCards.First().card;
            if (defenseCards.Count > 1)
                placement[2] = defenseCards[1].card;
            else if (attackCards.Count > 1)
                placement[2] = attackCards[1].card;
        }
        
        static void PlaceAssassinStyle(CombatCard[] placement, List<CardValue> cards, AIContext context)
        {
            // Look for opening, then strike hard
            var evadeCards = cards.Where(c => c.card.type == KoreanCardType.Evade).ToList();
            var crushCards = cards.Where(c => c.card.type == KoreanCardType.Crush).ToList();
            var attackCards = cards.Where(c => c.card.damage > 10).ToList();
            
            // Evade -> Crush -> Attack pattern
            int slot = 0;
            if (evadeCards.Any() && slot < 3)
                placement[slot++] = evadeCards.First().card;
            if (crushCards.Any() && slot < 3)
                placement[slot++] = crushCards.First().card;
            if (attackCards.Any() && slot < 3)
                placement[slot++] = attackCards.First().card;
        }
        
        static void PlaceTricksterStyle(CombatCard[] placement, List<CardValue> cards, AIContext context)
        {
            // Random placement to be unpredictable
            var availableCards = cards.Take(6).ToList();  // Top 6 cards
            var slots = new List<int> { 0, 1, 2 };
            
            // Shuffle slots
            for (int i = slots.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                var temp = slots[i];
                slots[i] = slots[j];
                slots[j] = temp;
            }
            
            // Place randomly
            for (int i = 0; i < Mathf.Min(3, availableCards.Count); i++)
            {
                placement[slots[i]] = availableCards[i].card;
            }
        }
        
        static void PlaceAdaptiveStyle(CombatCard[] placement, List<CardValue> cards, AIContext context)
        {
            // Counter player's pattern
            float playerAggression = PredictPlayerAggression(context);
            
            if (playerAggression > 0.7f)
            {
                // Player is aggressive, prioritize defense
                PlaceGuardianStyle(placement, cards, context);
            }
            else if (playerAggression < 0.3f)
            {
                // Player is defensive, go aggressive
                PlaceBerserkerStyle(placement, cards, context);
            }
            else
            {
                // Balanced approach
                PlaceBalancedStyle(placement, cards, context);
            }
        }
        
        static void PlaceCowardStyle(CombatCard[] placement, List<CardValue> cards, AIContext context)
        {
            if (context.IsLowHP)
            {
                // Panic mode - heal and defend
                var healCards = cards.Where(c => c.card.type == KoreanCardType.Heal).ToList();
                var defenseCards = cards.Where(c => c.card.defense > 0).ToList();
                var evadeCards = cards.Where(c => c.card.type == KoreanCardType.Evade).ToList();
                
                int slot = 0;
                if (healCards.Any() && slot < 3)
                    placement[slot++] = healCards.First().card;
                foreach (var def in defenseCards.Take(3 - slot))
                    placement[slot++] = def.card;
                foreach (var evd in evadeCards.Take(3 - slot))
                    placement[slot++] = evd.card;
            }
            else
            {
                PlaceBalancedStyle(placement, cards, context);
            }
        }
        
        static void PlaceGamblerStyle(CombatCard[] placement, List<CardValue> cards, AIContext context)
        {
            // High risk, high reward cards
            var riskyCards = cards.Where(c => 
                c.card.successRate < 0.7f || 
                c.card.type == KoreanCardType.Crush ||
                c.card.type == KoreanCardType.PercentDamage).ToList();
            
            int placed = 0;
            foreach (var card in riskyCards.Take(3))
            {
                placement[placed++] = card.card;
            }
        }
        
        static void PlaceBalancedStyle(CombatCard[] placement, List<CardValue> cards, AIContext context)
        {
            // Standard balanced placement
            int placed = 0;
            foreach (var cv in cards.Take(3))
            {
                placement[placed++] = cv.card;
            }
        }
        
        static void FillEmptySlots(CombatCard[] placement, AIContext context)
        {
            // Ensure all 3 slots are filled
            for (int i = 0; i < 3; i++)
            {
                if (placement[i] == null)
                {
                    // Create a default card based on situation
                    if (context.IsLowHP)
                    {
                        placement[i] = new CombatCard
                        {
                            id = $"auto_defense_{i}",
                            type = KoreanCardType.Defense,
                            name = "방어",
                            icon = "🛡️",
                            defense = 5,
                            successRate = 0.8f
                        };
                    }
                    else
                    {
                        placement[i] = new CombatCard
                        {
                            id = $"auto_attack_{i}",
                            type = KoreanCardType.Attack,
                            name = "공격",
                            icon = "⚔️",
                            damage = 8,
                            successRate = 0.7f
                        };
                    }
                }
            }
        }
        
        // Determine AI personality from monster template
        public static AIPersonality DeterminePersonality(MonsterTemplate template, int monsterCP)
        {
            if (template == null)
                return (AIPersonality)Random.Range(0, 7);
            
            // Based on monster name/type
            string name = template.name.ToLower();
            
            if (name.Contains("광전사") || name.Contains("버서커"))
                return AIPersonality.Berserker;
            if (name.Contains("수호") || name.Contains("방패") || name.Contains("가디언"))
                return AIPersonality.Guardian;
            if (name.Contains("암살") || name.Contains("도적"))
                return AIPersonality.Assassin;
            if (name.Contains("트릭") || name.Contains("광대") || name.Contains("조커"))
                return AIPersonality.Trickster;
            if (name.Contains("겁쟁이") || name.Contains("도망"))
                return AIPersonality.Coward;
            if (name.Contains("도박") || name.Contains("행운"))
                return AIPersonality.Gambler;
            
            // Based on CP
            if (monsterCP > 150)
                return AIPersonality.Adaptive;  // Smart monsters adapt
            if (monsterCP < 30)
                return AIPersonality.Coward;    // Weak monsters are cowardly
            
            // Random for variety
            return (AIPersonality)Random.Range(0, 7);
        }
    }
}
