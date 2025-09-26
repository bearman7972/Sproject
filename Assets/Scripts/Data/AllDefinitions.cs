// Version: v83 - Missing Definitions Only
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sproject
{
    // Enums only - 중복되지 않는 것만
    public enum NegativeTraitV84
    {
        None = 0,
        TransparentHand = 1,
        LoudAttacker = 2,
        ObviousDefender = 3,
        ShowStrongest = 4,
        PredictableNext = 5
    }
    
    public enum CardRevealType
    {
        None = 0,
        Slot1 = 1,
        Attack = 2,
        Defense = 3,
        Strongest = 4,
        NextTurn = 5
    }
    
    public enum TraitType
    {
        Physical = 0,
        Mental = 1,
        Social = 2,
        Combat = 3,
        Negative = 4
    }
    
    // Basic classes that are missing
    [Serializable]
    public class ConditionEntry
    {
        public string kind;
        public string key;
        public string op = ">=";
        public int value;
        
        public bool Check(PlayerState player)
        {
            return true;
        }
    }
    
    [Serializable]
    public class Paragraph
    {
        public string textKey;
        public string text;
    }
    
    [Serializable]
    public class AIBehavior  
    {
        public string profile = "balanced";
        public float attackThreshold = 0.3f;
        public float healThreshold = 0.3f;
        public float specialThreshold = 0.2f;
        public float defenseThreshold = 0.2f;
    }
    
    // Negative Traits System
    public static class NegativeTraits
    {
        public static List<NegativeTraitV84> GetRandomNegativeTraits(int count)
        {
            var allTraits = new List<NegativeTraitV84>
            {
                NegativeTraitV84.TransparentHand,
                NegativeTraitV84.LoudAttacker,
                NegativeTraitV84.ObviousDefender,
                NegativeTraitV84.ShowStrongest,
                NegativeTraitV84.PredictableNext
            };
            
            var result = new List<NegativeTraitV84>();
            for (int i = 0; i < count && allTraits.Count > 0; i++)
            {
                int index = UnityEngine.Random.Range(0, allTraits.Count);
                result.Add(allTraits[index]);
                allTraits.RemoveAt(index);
            }
            return result;
        }
        
        public static NegativeTraitInfo GetTraitInfo(NegativeTraitV84 trait)
        {
            return new NegativeTraitInfo
            {
                trait = trait,
                name = trait.ToString(),
                effect = GetTraitEffect(trait)
            };
        }
        
        public static string GetTraitEffect(NegativeTraitV84 trait)
        {
            switch (trait)
            {
                case NegativeTraitV84.TransparentHand:
                    return "첫 번째 카드가 항상 공개됨";
                case NegativeTraitV84.LoudAttacker:
                    return "공격 카드가 공개됨";
                case NegativeTraitV84.ObviousDefender:
                    return "방어 카드가 공개됨";
                case NegativeTraitV84.ShowStrongest:
                    return "가장 강한 카드가 공개됨";
                case NegativeTraitV84.PredictableNext:
                    return "다음 턴 카드가 미리 공개됨";
                default:
                    return "";
            }
        }
    }
    
    public class NegativeTraitInfo
    {
        public NegativeTraitV84 trait;
        public string name;
        public string effect;
    }
    
    // Monster Templates
    public static class MonsterTemplates
    {
        public static Monster GetTemplate(string templateId)
        {
            var monster = new Monster();
            monster.id = templateId;
            monster.name = "Test Monster";
            monster.hp = 100;
            monster.currentHP = 100;
            monster.attack = 10;
            monster.defense = 5;
            monster.cp = 10;
            return monster;
        }
    }
}