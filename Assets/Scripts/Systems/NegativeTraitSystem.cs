// Version: v84
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sproject
{
    public static class NegativeTraitSystem
    {
        // Negative trait definitions
        public enum NegativeTrait
        {
            None = 0,
            Cursed = 1,      // Cursed: All success rates -10%
            Sick = 2,        // Sick: HP -20%, Healing -30%
            Coward = 3,      // Coward: Attack -20%, Double damage on flee fail
            Greedy = 4,      // Greedy: Gold +30%, Shop price +50%
            Unlucky = 5,     // Unlucky: Crit -50%, Evasion -20%
            Betrayer = 6     // Betrayer: Fame -30, Talk success -30%
        }

        // Get player negative traits
        public static List<NegativeTrait> GetPlayerTraits(PlayerState player)
        {
            var traits = new List<NegativeTrait>();
            
            // Cursed: cursed spirit + low DIV
            if (player.spirit == "cursed" && player.DIV < 5)
                traits.Add(NegativeTrait.Cursed);
            
            // Sick: low CON
            if (player.CON < 3)
                traits.Add(NegativeTrait.Sick);
            
            // Coward: timid personality + many defeats
            if (player.personality == "timid" && player.battlesLost > 5)
                traits.Add(NegativeTrait.Coward);
            
            // Greedy: gold over 1000
            if (player.gold > 1000)
                traits.Add(NegativeTrait.Greedy);
            
            // Unlucky: taken more damage than dealt
            if (player.totalDamageTaken > player.totalDamageDealt * 2)
                traits.Add(NegativeTrait.Unlucky);
            
            // Betrayer: Infamy > Fame
            if (player.infamy > player.fame && player.infamy > 30)
                traits.Add(NegativeTrait.Betrayer);
            
            return traits;
        }

        // Get monster negative traits
        public static List<NegativeTrait> GetMonsterTraits(Monster monster)
        {
            var traits = new List<NegativeTrait>();
            
            // Monster specific traits
            if (monster.traits != null)
            {
                if (monster.traits.Contains("cursed")) traits.Add(NegativeTrait.Cursed);
                if (monster.traits.Contains("sick")) traits.Add(NegativeTrait.Sick);
                if (monster.traits.Contains("coward")) traits.Add(NegativeTrait.Coward);
                if (monster.traits.Contains("greedy")) traits.Add(NegativeTrait.Greedy);
                if (monster.traits.Contains("unlucky")) traits.Add(NegativeTrait.Unlucky);
                if (monster.traits.Contains("betrayer")) traits.Add(NegativeTrait.Betrayer);
            }
            
            // CP based auto assignment
            if (monster.cp < 30) traits.Add(NegativeTrait.Coward);
            if (monster.cp > 150 && !traits.Contains(NegativeTrait.Cursed)) 
                traits.Add(NegativeTrait.Cursed);
            
            return traits;
        }

        // Apply trait effects
        public static void ApplyTraitEffects(NegativeTrait trait, ref float successRate, ref int damage, ref int healing)
        {
            switch (trait)
            {
                case NegativeTrait.Cursed:
                    successRate *= 0.9f; // -10%
                    break;
                case NegativeTrait.Sick:
                    healing = Mathf.RoundToInt(healing * 0.7f); // -30%
                    break;
                case NegativeTrait.Coward:
                    damage = Mathf.RoundToInt(damage * 0.8f); // -20%
                    break;
                case NegativeTrait.Unlucky:
                    successRate *= 0.8f; // -20% evasion
                    break;
                case NegativeTrait.Betrayer:
                    successRate *= 0.7f; // -30% talk
                    break;
            }
        }

        // Get trait name
        public static string GetTraitName(NegativeTrait trait)
        {
            switch (trait)
            {
                case NegativeTrait.Cursed: return "Cursed";
                case NegativeTrait.Sick: return "Sick";
                case NegativeTrait.Coward: return "Coward";
                case NegativeTrait.Greedy: return "Greedy";
                case NegativeTrait.Unlucky: return "Unlucky";
                case NegativeTrait.Betrayer: return "Betrayer";
                default: return "";
            }
        }

        // Get trait description
        public static string GetTraitDescription(NegativeTrait trait)
        {
            switch (trait)
            {
                case NegativeTrait.Cursed: return "All success rates -10%";
                case NegativeTrait.Sick: return "HP -20%, Healing -30%";
                case NegativeTrait.Coward: return "Attack -20%, Double damage on flee fail";
                case NegativeTrait.Greedy: return "Gold +30%, Shop price +50%";
                case NegativeTrait.Unlucky: return "Critical -50%, Evasion -20%";
                case NegativeTrait.Betrayer: return "Fame -30, Talk success -30%";
                default: return "";
            }
        }

        // Get card reveal hint
        public static string GetRevealHint(NegativeTrait trait)
        {
            switch (trait)
            {
                case NegativeTrait.Cursed: return "Dark aura surrounds...";
                case NegativeTrait.Sick: return "Weak breathing heard...";
                case NegativeTrait.Coward: return "Trembling with fear...";
                case NegativeTrait.Greedy: return "Obsessed with gold...";
                case NegativeTrait.Unlucky: return "Bad feeling about this...";
                case NegativeTrait.Betrayer: return "Untrustworthy eyes...";
                default: return "";
            }
        }
    }
}