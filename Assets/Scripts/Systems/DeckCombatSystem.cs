// Version: v150 - Combat Intro Integration (cleaned)
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sproject
{
    // Combat Card Types
    public enum KoreanCardType
    {
        Attack,
        Defense,
        Evade,
        Crush,
        Magic,
        Curse,
        Trick,
        Heal,
        Drain,
        Poison,
        Stun,
        Berserk,
        Shield,
        PercentDamage
    }
    
    // Combat Card
    [System.Serializable]
    public class CombatCard
    {
        public string id;
        public KoreanCardType type;
        public string name;
        public string icon;
        public int damage;
        public int defense;
        public float successRate;
        public string description;
        public int energyCost = 1;
        public List<CardEffect> effects = new List<CardEffect>();
    }
    
    // Card Effect
    [System.Serializable]
    public class CardEffect
    {
        public string type;
        public float value;
        public int duration;
        public string target;
    }
    
    // Negative Trait Enum
    public enum NegativeTrait
    {
        TransparentHand,
        PredictableNext,
        LoudAttacker,
        ObviousDefender,
        ShowStrongest
    }
    
    // Combat Phase
    public enum CombatPhase
    {
        Preparation,
        Drawing,
        Placement,
        Resolution,
        TurnEnd
    }
    
    // Main Deck Combat System
    public class DeckCombatSystem
    {
        // Core references
        private PlayerState player;
        private Monster currentMonster;
        private MonsterTemplate monsterTemplate;
        
        // Combat State
        private bool isInCombat = false;
        private float combatTime = 0f;
        private int currentTurn = 0;
        private CombatPhase currentPhase = CombatPhase.Preparation;
        private float resolutionTimer = 0f;
        
        // CP System
        private int playerCP;
        private int monsterCP;
        private float winProbability;
        
        // Combat Stats
        private CombatStats playerStats;
        private CombatStats monsterStats;
        
        // HP System
        private int playerMaxHP;
        private int playerCurrentHP;
        private int monsterMaxHP;
        private int monsterCurrentHP;
        
        // Card System
        private List<CombatCard> playerDeck = new List<CombatCard>();
        private List<CombatCard> monsterDeck = new List<CombatCard>();
        private CombatCard[] playerCards = new CombatCard[3];
        private CombatCard[] monsterCards = new CombatCard[3];
        
        // v84 - Add card placement tracking for 3-slot system
        private CombatCard[] playerPlacement = new CombatCard[3];
        private CombatCard[] monsterPlacement = new CombatCard[3];
        
        // Energy System
        private int playerEnergy = 0;
        private int maxEnergy = 4;
        private int monsterEnergy = 0;
        
        // Critical Zone
        private int criticalZone = -1;
        
        // Card Reveal (Negative Traits)
        private List<NegativeTrait> playerNegativeTraits = new List<NegativeTrait>();
        private List<NegativeTrait> monsterNegativeTraits = new List<NegativeTrait>();
        private List<int> revealedPlayerSlots = new List<int>();
        private List<int> revealedMonsterSlots = new List<int>();
        
        // Combat Results
        private List<CombatResult> combatResults = new List<CombatResult>();
        private bool playerWon = false;
        private int totalDamageDealt = 0;
        private int totalDamageTaken = 0;
        
        // Events
        public delegate void CombatStarted();
        public event CombatStarted OnCombatStarted;
        
        public delegate void LogMessage(string message, UnityEngine.Color color);
        public event LogMessage LogUpdate;
        
        public delegate void TurnStarted(int turnNumber);
        public event TurnStarted OnTurnStarted;
        
        public delegate void CardPlayedWithSlot(bool isPlayer, CombatCard card, int slot);
        public event CardPlayedWithSlot OnCardPlayed;
        
        public delegate void CardPlayedSimple(CombatCard card, bool isPlayer);
        public event CardPlayedSimple CardPlayed;
        
        public delegate void DamageDealt(bool toPlayer, int damage);
        public event DamageDealt OnDamageDealt;
        
        public delegate void CombatEndedDetailed(bool victory, int exp, int gold, List<string> drops);
        public event CombatEndedDetailed CombatEnded;
        
        public delegate void CombatEndedSimple(bool playerWon);
        public event CombatEndedSimple OnCombatEnded;
        
        public delegate void PhaseChangedHandler(CombatPhase phase);
        public event PhaseChangedHandler OnPhaseChanged;
        public event PhaseChangedHandler PhaseChanged;
        
        public delegate void EnergyChanged(bool isPlayer, int energy);
        public event EnergyChanged OnEnergyChanged;
        
        // Properties
        public bool IsInCombat => isInCombat;
        public CombatPhase CurrentPhase => currentPhase;
        public int CurrentTurn => currentTurn;
        public Monster CurrentMonster => currentMonster;
        public int PlayerCP => playerCP;
        public int MonsterCP => monsterCP;
        public float WinProbability => winProbability;
        public int PlayerCurrentHP => playerCurrentHP;
        public int PlayerMaxHP => playerMaxHP;
        public int MonsterCurrentHP => monsterCurrentHP;
        public int MonsterMaxHP => monsterMaxHP;
        public int PlayerEnergy => playerEnergy;
        public int MaxEnergy => maxEnergy;
        public int MonsterEnergy => monsterEnergy;
        public CombatCard[] PlayerCards => playerCards;
        public CombatCard[] MonsterCards => monsterCards;
        public List<CombatCard> PlayerDeck => playerDeck;
        public List<CombatCard> MonsterDeck => monsterDeck;
        public int CriticalZone => criticalZone;
        public List<int> RevealedPlayerSlots => revealedPlayerSlots;
        public List<int> RevealedMonsterSlots => revealedMonsterSlots;
        public List<NegativeTrait> PlayerNegativeTraits => playerNegativeTraits;
        public List<NegativeTrait> MonsterNegativeTraits => monsterNegativeTraits;
        
        // Additional properties for UI
        public string MonsterName => currentMonster?.name ?? "Unknown";
        public float TimeRemaining { get; private set; } = 60f;
        public float PlacementTimeRemaining { get; private set; } = 30f;
        public int PlayerHP => playerCurrentHP;
        public int MonsterHP => monsterCurrentHP;
        public List<CombatCard> PlayerHand { get; private set; } = new List<CombatCard>();
        public CombatCard[] MonsterPlacement => monsterPlacement;
        public int CriticalSlot => criticalZone;
        public List<int> ExposedSlots => revealedPlayerSlots;
        
        // Constructor
        public DeckCombatSystem(PlayerState playerState, InventorySystem inventory)
        {
            player = playerState;
            InitializeDecks();
        }
        
        // Overload constructor for compatibility
        public DeckCombatSystem(PlayerState playerState)
        {
            player = playerState;
            InitializeDecks();
        }
        
        void InitializeDecks()
        {
            // Initialize player deck with basic cards
            playerDeck.Clear();
            
            // Attack cards
            for (int i = 0; i < 3; i++)
            {
                playerDeck.Add(new CombatCard
                {
                    id = "attack_" + i,
                    type = KoreanCardType.Attack,
                    name = "공격",
                    icon = "⚔️",
                    damage = 10,
                    defense = 0,
                    successRate = 0.7f,
                    description = "기본 공격"
                });
            }
            
            // Defense cards
            for (int i = 0; i < 3; i++)
            {
                playerDeck.Add(new CombatCard
                {
                    id = "defense_" + i,
                    type = KoreanCardType.Defense,
                    name = "방어",
                    icon = "🛡️",
                    damage = 0,
                    defense = 8,
                    successRate = 0.8f,
                    description = "기본 방어"
                });
            }
            
            // Special cards
            playerDeck.Add(new CombatCard
            {
                id = "evade_1",
                type = KoreanCardType.Evade,
                name = "회피",
                icon = "💨",
                damage = 0,
                defense = 0,
                successRate = 0.5f,
                description = "모든 피해 회피"
            });
        }
        
        public void StartCombat(Monster monster, MonsterTemplate template = null)
        {
            if (isInCombat) return;
            
            currentMonster = monster;
            monsterTemplate = template;
            isInCombat = true;
            currentTurn = 0;
            combatTime = 0f;
            
            // Calculate CP
            CalculateCombatPower();
            
            // Initialize HP
            playerMaxHP = player.HP;
            playerCurrentHP = player.HP;
            monsterMaxHP = monster.hp;
            monsterCurrentHP = monster.hp;
            
            // Initialize energy
            playerEnergy = 0;
            monsterEnergy = 0;
            
            // Clear cards
            for (int i = 0; i < 3; i++)
            {
                playerCards[i] = null;
                monsterCards[i] = null;
                playerPlacement[i] = null;
                monsterPlacement[i] = null;
            }
            
            // Initialize monster deck
            InitializeMonsterDeck();
            
            // Setup negative traits
            SetupNegativeTraits();
            
            // Clear results
            combatResults.Clear();
            totalDamageDealt = 0;
            totalDamageTaken = 0;
            
            // Initialize timer
            TimeRemaining = 60f;
            PlacementTimeRemaining = 30f;
            
            // Start first turn
            StartNewTurn();
            
            OnCombatStarted?.Invoke();
            
            SendLogMessage("=== 전투 시작! ===", Color.yellow);
            SendLogMessage($"{player.name} vs {monster.name}", Color.white);
            SendLogMessage($"CP: {playerCP} vs {monsterCP}", Color.cyan);
        }
        
        void SendLogMessage(string message, Color color)
        {
            LogUpdate?.Invoke(message, color);
        }
        
        void CalculateCombatPower()
        {
            // Calculate player CP
            playerCP = CalculatePlayerCP();
            
            // Monster CP is predefined
            monsterCP = currentMonster.cp;
            
            // Calculate win probability
            winProbability = (float)playerCP / (playerCP + monsterCP);
            winProbability = Mathf.Clamp(winProbability, 0.1f, 0.9f);
            
            // Convert CP to combat stats
            playerStats = CPToCombatStats(playerCP, true);
            monsterStats = CPToCombatStats(monsterCP, false);
        }
        
        int CalculatePlayerCP()
        {
            int baseCP = 50;
            
            // Add stats
            baseCP += player.STR * 3;
            baseCP += player.DEX * 2;
            baseCP += player.INT * 2;
            
            // Add level bonus
            baseCP += player.level * 5;
            
            return baseCP;
        }
        
        CombatStats CPToCombatStats(int cp, bool isPlayer)
        {
            var stats = new CombatStats();
            
            float cpRatio = cp / 100f;
            
            stats.attack = Mathf.RoundToInt(10 * cpRatio);
            stats.defense = Mathf.RoundToInt(5 * cpRatio);
            stats.accuracy = 0.5f + (cpRatio * 0.3f);
            stats.evade = 0.1f + (cpRatio * 0.1f);
            stats.critical = 0.1f + (cpRatio * 0.1f);
            stats.speed = 10 + Mathf.RoundToInt(5 * cpRatio);
            
            return stats;
        }
        
        void InitializeMonsterDeck()
        {
            monsterDeck.Clear();
            
            // Generate monster cards based on template or default
            for (int i = 0; i < 3; i++)
            {
                monsterDeck.Add(new CombatCard
                {
                    id = "monster_attack_" + i,
                    type = KoreanCardType.Attack,
                    name = "몬스터 공격",
                    icon = "👹",
                    damage = monsterStats.attack,
                    defense = 0,
                    successRate = monsterStats.accuracy,
                    description = "몬스터 공격"
                });
            }
            
            for (int i = 0; i < 2; i++)
            {
                monsterDeck.Add(new CombatCard
                {
                    id = "monster_defense_" + i,
                    type = KoreanCardType.Defense,
                    name = "몬스터 방어",
                    icon = "🛡️",
                    damage = 0,
                    defense = monsterStats.defense,
                    successRate = 0.8f,
                    description = "몬스터 방어"
                });
            }
        }
        
        void SetupNegativeTraits()
        {
            // Setup player negative traits
            playerNegativeTraits.Clear();
            revealedPlayerSlots.Clear();
            
            // Random negative trait for testing
            if (Random.Range(0f, 1f) < 0.3f)
            {
                playerNegativeTraits.Add(NegativeTrait.TransparentHand);
                revealedPlayerSlots.Add(0);
                SendLogMessage("부정특성: 투명한 손 - 첫 번째 슬롯이 공개됩니다!", Color.red);
            }
            
            // Setup monster negative traits
            monsterNegativeTraits.Clear();
            revealedMonsterSlots.Clear();
        }
        
        void StartNewTurn()
        {
            currentTurn++;
            currentPhase = CombatPhase.Drawing;
            
            // Reset placement timer
            PlacementTimeRemaining = 30f;
            
            // Draw new cards
            DrawCards();
            
            // Then move to placement phase
            currentPhase = CombatPhase.Placement;
            
            // Roll critical zone (1 random slot gets 2x effect)
            criticalZone = Random.Range(0, 3);
            SendLogMessage($"⚡ 크리티컬 슬롯: {criticalZone + 1}번 슬롯!", Color.yellow);
            
            // Process card reveals for negative traits
            ProcessCardReveals();
            
            OnTurnStarted?.Invoke(currentTurn);
            OnPhaseChanged?.Invoke(currentPhase);
            PhaseChanged?.Invoke(currentPhase);
            
            SendLogMessage($"=== 턴 {currentTurn} 시작 ===", Color.cyan);
        }
        
        void ProcessCardReveals()
        {
            revealedPlayerSlots.Clear();
            revealedMonsterSlots.Clear();
            
            // Apply player negative traits
            foreach (var trait in playerNegativeTraits)
            {
                switch (trait)
                {
                    case NegativeTrait.TransparentHand:
                        revealedPlayerSlots.Add(0);
                        break;
                }
            }
        }
        
        public bool PlacePlayerCard(CombatCard card, int slot)
        {
            if (slot < 0 || slot >= 3) return false;
            if (playerPlacement[slot] != null) return false;
            if (currentPhase != CombatPhase.Placement) return false;
            
            playerPlacement[slot] = card;
            
            SendLogMessage($"카드 배치: {card.name} → 슬롯 {slot + 1}", Color.green);
            
            OnCardPlayed?.Invoke(true, card, slot);
            CardPlayed?.Invoke(card, true);
            
            return true;
        }
        
        public void ConfirmPlacement()
        {
            if (currentPhase != CombatPhase.Placement) return;
            
            // Check if all slots are filled
            for (int i = 0; i < 3; i++)
            {
                if (playerPlacement[i] == null)
                {
                    SendLogMessage($"슬롯 {i + 1}이 비어있습니다!", Color.red);
                    return;
                }
            }
            
            // Place monster cards
            PlaceMonsterCards();
            
            // Start resolution
            StartResolution();
        }
        
        void PlaceMonsterCards()
        {
            // Simple AI: random placement
            var availableCards = new List<CombatCard>(monsterDeck);
            
            for (int i = 0; i < 3; i++)
            {
                if (availableCards.Count > 0)
                {
                    int randomIndex = Random.Range(0, availableCards.Count);
                    monsterPlacement[i] = availableCards[randomIndex];
                    availableCards.RemoveAt(randomIndex);
                    
                    OnCardPlayed?.Invoke(false, monsterPlacement[i], i);
                    CardPlayed?.Invoke(monsterPlacement[i], false);
                }
            }
        }
        
        void StartResolution()
        {
            currentPhase = CombatPhase.Resolution;
            OnPhaseChanged?.Invoke(currentPhase);
            PhaseChanged?.Invoke(currentPhase);
            
            SendLogMessage("=== 카드 결과 ===", Color.yellow);
            
            // Resolve each slot
            for (int slot = 0; slot < 3; slot++)
            {
                ResolveSlot(slot);
            }
            
            // Check combat end
            if (playerCurrentHP <= 0)
            {
                EndCombat(false);
            }
            else if (monsterCurrentHP <= 0)
            {
                EndCombat(true);
            }
            else
            {
                // Continue to next turn
                EndTurn();
            }
        }
        
        void ResolveSlot(int slot)
        {
            var playerCard = playerPlacement[slot];
            var monsterCard = monsterPlacement[slot];
            
            if (playerCard == null || monsterCard == null) return;
            
            bool isCritical = (slot == criticalZone);
            float critMult = isCritical ? 2f : 1f;
            
            // Calculate damage
            int playerDamage = 0;
            int monsterDamage = 0;
            
            // Player attack vs Monster defense
            if (playerCard.type == KoreanCardType.Attack)
            {
                playerDamage = Mathf.RoundToInt(playerCard.damage * critMult);
                if (monsterCard.type == KoreanCardType.Defense)
                {
                    playerDamage = Mathf.Max(0, playerDamage - monsterCard.defense);
                }
            }
            
            // Monster attack vs Player defense
            if (monsterCard.type == KoreanCardType.Attack)
            {
                monsterDamage = Mathf.RoundToInt(monsterCard.damage * critMult);
                if (playerCard.type == KoreanCardType.Defense)
                {
                    monsterDamage = Mathf.Max(0, monsterDamage - playerCard.defense);
                }
            }
            
            // Apply damage
            if (playerDamage > 0)
            {
                monsterCurrentHP -= playerDamage;
                totalDamageDealt += playerDamage;
                OnDamageDealt?.Invoke(false, playerDamage);
                SendLogMessage($"플레이어 → 몬스터: {playerDamage} 피해!", Color.green);
            }
            
            if (monsterDamage > 0)
            {
                playerCurrentHP -= monsterDamage;
                totalDamageTaken += monsterDamage;
                player.HP = playerCurrentHP;
                OnDamageDealt?.Invoke(true, monsterDamage);
                SendLogMessage($"몬스터 → 플레이어: {monsterDamage} 피해!", Color.red);
            }
            
            if (isCritical)
            {
                SendLogMessage($"⚡ 크리티컬 효과 발동! (슬롯 {slot + 1})", Color.yellow);
            }
        }
        
        void EndTurn()
        {
            currentPhase = CombatPhase.TurnEnd;
            OnPhaseChanged?.Invoke(currentPhase);
            
            // Clear placements
            for (int i = 0; i < 3; i++)
            {
                playerPlacement[i] = null;
                monsterPlacement[i] = null;
            }
            
            // Start new turn
            StartNewTurn();
        }
        
        public void EndCombat(bool victory)
        {
            isInCombat = false;
            playerWon = victory;
            
            if (victory)
            {
                player.exp += currentMonster.exp;
                player.gold += currentMonster.gold;
                SendLogMessage("🎉 전투 승리!", Color.green);
            }
            else
            {
                SendLogMessage("💀 전투 패배...", Color.red);
            }
            
            int exp = victory ? currentMonster.exp : 0;
            int gold = victory ? currentMonster.gold : 0;
            List<string> drops = new List<string>();
            
            OnCombatEnded?.Invoke(victory);
            CombatEnded?.Invoke(victory, exp, gold, drops);
        }
        
        void DrawCards()
        {
            // Refill hand to max size
            int maxHandSize = CalculateHandSize(playerCP);
            
            PlayerHand.Clear();
            for (int i = 0; i < maxHandSize && i < playerDeck.Count; i++)
            {
                PlayerHand.Add(playerDeck[i]);
            }
        }
        
        int CalculateHandSize(int cp)
        {
            if (cp < 50) return 3;
            if (cp < 100) return 4;
            if (cp < 150) return 5;
            if (cp < 200) return 6;
            return 7;
        }
        
        public void QuickBattle()
        {
            if (!isInCombat) return;
            
            bool quickWin = Random.Range(0f, 1f) < winProbability;
            EndCombat(quickWin);
        }
    }
    
    // Supporting Classes
    [System.Serializable]
    public class CombatStats
    {
        public int attack;
        public int defense;
        public float accuracy;
        public float evade;
        public float critical;
        public int speed;
    }
    
    [System.Serializable]
    public class CombatResult
    {
        public int slot;
        public CombatCard playerCard;
        public CombatCard monsterCard;
        public bool playerSuccess;
        public bool monsterSuccess;
        public int playerDamage;
        public int playerDefense;
        public int monsterDamage;
        public int monsterDefense;
        public bool isCritical;
    }
}