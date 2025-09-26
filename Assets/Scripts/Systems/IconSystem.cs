using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Sproject
{
    public static class IconSystem
    {
        // Unicode icons for game
        public static class Icons
        {
            // Stats
            public const string Health = "❤️";
            public const string Mana = "💙";
            public const string Strength = "⚔️";
            public const string Dexterity = "🏹";
            public const string Intelligence = "📖";
            public const string Divine = "✨";
            public const string Gold = "💰";
            public const string Level = "⭐";
            
            // Items
            public const string Sword = "🗡️";
            public const string Shield = "🛡️";
            public const string Potion = "🧪";
            public const string Scroll = "📜";
            public const string Key = "🗝️";
            public const string Gem = "💎";
            public const string Bag = "👝";
            public const string Ring = "💍";
            
            // Locations
            public const string Village = "🏘️";
            public const string Forest = "🌲";
            public const string Mountain = "⛰️";
            public const string Cave = "🕳️";
            public const string Castle = "🏰";
            public const string Shop = "🏪";
            public const string Inn = "🏨";
            public const string Temple = "⛪";
            
            // Characters
            public const string Player = "🧙";
            public const string Merchant = "🧑‍💼";
            public const string Enemy = "👹";
            public const string Boss = "🐉";
            public const string NPC = "👤";
            public const string Quest = "❗";
            public const string Complete = "✅";
            public const string Failed = "❌";
            
            // Actions
            public const string Attack = "⚔️";
            public const string Defend = "🛡️";
            public const string Run = "🏃";
            public const string Talk = "💬";
            public const string Search = "🔍";
            public const string Sleep = "😴";
            public const string Eat = "🍖";
            public const string Drink = "🍺";
            
            // UI
            public const string Menu = "☰";
            public const string Settings = "⚙️";
            public const string Save = "💾";
            public const string Load = "📂";
            public const string Exit = "🚪";
            public const string Back = "↩️";
            public const string Next = "➡️";
            public const string Warning = "⚠️";
            public const string Info = "ℹ️";
            public const string Lock = "🔒";
            public const string Unlock = "🔓";
            
            // Weather/Time
            public const string Sun = "☀️";
            public const string Moon = "🌙";
            public const string Rain = "🌧️";
            public const string Snow = "❄️";
            public const string Fire = "🔥";
            public const string Water = "💧";
            public const string Wind = "🌪️";
            public const string Thunder = "⚡";
            
            // Status
            public const string Fame = "👑";
            public const string Infamy = "💀";
            public const string Poison = "☠️";
            public const string Blessing = "🙏";
            public const string Curse = "👁️";
            public const string Death = "💀";
            public const string Victory = "🏆";
            public const string Defeat = "😵";
        }
        
        public static string GetStatIcon(string statName)
        {
            switch(statName.ToUpper())
            {
                case "STR": return Icons.Strength;
                case "DEX": return Icons.Dexterity;
                case "INT": return Icons.Intelligence;
                case "DIV": return Icons.Divine;
                case "HP": return Icons.Health;
                case "MP": return Icons.Mana;
                default: return "";
            }
        }
        
        public static string GetLocationIcon(string text)
        {
            if (text.Contains("숲")) return Icons.Forest;
            if (text.Contains("마을")) return Icons.Village;
            if (text.Contains("동굴")) return Icons.Cave;
            if (text.Contains("산")) return Icons.Mountain;
            if (text.Contains("성") || text.Contains("왕")) return Icons.Castle;
            if (text.Contains("상점") || text.Contains("상인")) return Icons.Shop;
            if (text.Contains("여관")) return Icons.Inn;
            if (text.Contains("신전") || text.Contains("사원")) return Icons.Temple;
            return "";
        }
        
        public static string FormatWithIcon(string type, object value)
        {
            switch(type.ToLower())
            {
                case "gold": return $"{Icons.Gold} {value}";
                case "hp": return $"{Icons.Health} {value}";
                case "mp": return $"{Icons.Mana} {value}";
                case "exp": return $"{Icons.Level} EXP {value}";
                case "fame": return $"{Icons.Fame} {value}";
                case "infamy": return $"{Icons.Infamy} {value}";
                default: return value.ToString();
            }
        }
    }
}