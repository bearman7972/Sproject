using System;
using System.Collections.Generic;

namespace Sproject
{
    [Serializable]
    public class PlayerState
    {
        // Character info
        public string name = "Player";
        public string gender = "other";
        public int age = 20;
        public string origin = "farmer";
        public string personality = "normal";
        public string spirit = "normal";
        
        // Progress
        public int level = 1;
        public int exp = 0;
        public int gold = 100;
        public int gems = 0;
        public int fame = 0;
        public int infamy = 0;
        public int progress = 0;
        
        // Main stats
        public int HP = 20;
        public int MP = 10;
        public int CON = 5;
        public int MNT = 5;
        public int STR = 5;
        public int DEX = 5;
        public int INT = 5;
        public int DIV = 5;
        
        // Combat stats (non-visible)
        public int CHP = 20;  // Current HP in combat
        public int ATK = 5;
        public int DEF = 3;
        public int ACC = 60;
        public int BLOCK = 0;
        public int EVA = 10;
        public int CRIT = 5;
        public float ASPD = 1.0f;
        
        // Equipment
        public EquipmentSlots equips = new EquipmentSlots();
        
        // Collections
        public List<string> inventory = new List<string>();
        public List<string> skills = new List<string>();
        public Dictionary<string, bool> flags = new Dictionary<string, bool>();
        
        // v81 - Combat statistics for trait system
        public int battlesWon = 0;
        public int battlesLost = 0;
        public int battlesRun = 0;
        public int monstersKilled = 0;
        public int totalDamageDealt = 0;
        public int totalDamageTaken = 0;
        public int perfectWins = 0;  // Wins without taking damage
        
        public int GetStat(string key)
        {
            switch(key)
            {
                case "HP": return HP;
                case "MP": return MP;
                case "CON": return CON;
                case "MNT": return MNT;
                case "STR": return STR;
                case "DEX": return DEX;
                case "INT": return INT;
                case "DIV": return DIV;
                default: return 5;
            }
        }
    }
    
    [Serializable]
    public class EquipmentSlots
    {
        public string weapon = "";
        public string clothes = "";
        public string accessory = "";
        public string amulet = "";
    }
}