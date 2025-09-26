// Version: v29 - Fixed ItemDrop.chance
using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

namespace Sproject
{
    public static class ResourceLoader
    {
        private static readonly string RESOURCE_PATH = "Assets/Resources/Json/";
        
        public static Dictionary<string, Item> LoadItems()
        {
            var items = new Dictionary<string, Item>();
            
            // Try loading from Resources folder first
            var textAsset = Resources.Load<TextAsset>("Data/items");
            if (textAsset != null)
            {
                try
                {
                    // Parse JSON manually for now
                    Debug.Log($"[ResourceLoader] Found items JSON, but using default items for stability");
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Failed to parse items JSON: {e.Message}");
                }
            }
            
            // Always use default items for now (stable)
            Debug.Log("[ResourceLoader] Using default items");
            return GetDefaultItems();
        }
        
        public static Dictionary<string, Monster> LoadMonsters()
        {
            var monsters = new Dictionary<string, Monster>();
            string path = Path.Combine(RESOURCE_PATH, "Monsters");
            
            if (!Directory.Exists(path))
            {
                Debug.LogWarning($"Monsters directory not found: {path}");
                return GetDefaultMonsters();
            }
            
            var files = Directory.GetFiles(path, "*.json");
            foreach (var file in files)
            {
                try
                {
                    string json = File.ReadAllText(file);
                    var monsterList = JsonUtility.FromJson<MonsterList>(json);
                    if (monsterList != null && monsterList.monsters != null)
                    {
                        foreach (var monster in monsterList.monsters)
                        {
                            if (!string.IsNullOrEmpty(monster.id))
                                monsters[monster.id] = monster;
                        }
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Failed to load monster file {file}: {e.Message}");
                }
            }
            
            if (monsters.Count == 0)
                return GetDefaultMonsters();
                
            return monsters;
        }
        
        private static Dictionary<string, Item> GetDefaultItems()
        {
            var items = new Dictionary<string, Item>();
            
            // Weapons
            items["sword_basic"] = new Item
            {
                id = "sword_basic",
                name = "Iron Sword",
                description = "A simple iron sword.",
                icon = IconSystem.Icons.Sword,
                tag = "weapon",
                power = 5,
                price = 100,
                stats = new Dictionary<string, int> { ["STR"] = 2 }
            };
            
            items["staff_magic"] = new Item
            {
                id = "staff_magic",
                name = "Magic Staff",
                description = "A staff imbued with magical power.",
                icon = "🪄",
                tag = "weapon",
                power = 3,
                price = 150,
                stats = new Dictionary<string, int> { ["INT"] = 3, ["DIV"] = 1 },
                spiritAffinity = "forest"
            };
            
            // Armor
            items["armor_leather"] = new Item
            {
                id = "armor_leather",
                name = "Leather Armor",
                description = "Basic leather protection.",
                icon = "🛡️",
                tag = "clothes",
                power = 3,
                price = 80,
                stats = new Dictionary<string, int> { ["CON"] = 3 }
            };
            
            // Accessories
            items["ring_gold"] = new Item
            {
                id = "ring_gold",
                name = "Gold Ring",
                description = "A shiny gold ring.",
                icon = IconSystem.Icons.Ring,
                tag = "accessory",
                power = 2,
                price = 200,
                stats = new Dictionary<string, int> { ["DEX"] = 1, ["DIV"] = 1 }
            };
            
            items["amulet_protection"] = new Item
            {
                id = "amulet_protection",
                name = "Protection Amulet",
                description = "Grants divine protection.",
                icon = "📿",
                tag = "amulet",
                power = 3,
                price = 250,
                stats = new Dictionary<string, int> { ["DIV"] = 3 },
                spiritAffinity = "cursed"
            };
            
            // Consumables
            items["potion_health"] = new Item
            {
                id = "potion_health",
                name = "Health Potion",
                description = "Restores 20 HP",
                icon = IconSystem.Icons.Potion,
                tag = "consumable",
                price = 30
            };
            
            items["potion_mana"] = new Item
            {
                id = "potion_mana",
                name = "Mana Potion",
                description = "Restores 10 MP",
                icon = "🧪",
                tag = "consumable",
                price = 40
            };
            
            items["scroll_teleport"] = new Item
            {
                id = "scroll_teleport",
                name = "Teleport Scroll",
                description = "Returns to the last safe location.",
                icon = IconSystem.Icons.Scroll,
                tag = "consumable",
                price = 100
            };
            
            // Quest/Misc items
            items["rope"] = new Item
            {
                id = "rope",
                name = "Rope",
                description = "A sturdy rope. Useful for climbing.",
                icon = "🪢",
                tag = "etc",
                price = 10
            };
            
            items["key_iron"] = new Item
            {
                id = "key_iron",
                name = "Iron Key",
                description = "An old iron key.",
                icon = "🗝️",
                tag = "quest",
                price = 0
            };
            
            items["gem_ruby"] = new Item
            {
                id = "gem_ruby",
                name = "Ruby",
                description = "A precious red gem.",
                icon = "💎",
                tag = "etc",
                price = 500
            };
            
            // v253 - Missing items from stories
            items["camping_gear"] = new Item
            {
                id = "camping_gear",
                name = "Camping Gear",
                description = "Essential supplies for outdoor camping.",
                icon = "🏕️",
                tag = "etc",
                price = 50
            };
            
            items["ancient_bark"] = new Item
            {
                id = "ancient_bark",
                name = "Ancient Bark",
                description = "Bark from an ancient tree. Has mystical properties.",
                icon = "🌳",
                tag = "etc",
                price = 100
            };
            
            items["sword_iron"] = new Item
            {
                id = "sword_iron",
                name = "Iron Sword",
                description = "A sturdy iron sword.",
                icon = "⚔️",
                tag = "weapon",
                power = 7,
                price = 150,
                stats = new Dictionary<string, int> { ["STR"] = 3 }
            };
            
            items["sword"] = new Item  // Fallback alias
            {
                id = "sword",
                name = "Sword",
                description = "A basic sword.",
                icon = "🗡️",
                tag = "weapon",
                power = 4,
                price = 75,
                stats = new Dictionary<string, int> { ["STR"] = 1 }
            };
            
            items["magic_scroll"] = new Item
            {
                id = "magic_scroll",
                name = "Magic Scroll",
                description = "A scroll containing ancient magic.",
                icon = "📜",
                tag = "consumable",
                price = 80
            };
            
            items["herb"] = new Item
            {
                id = "herb",
                name = "Medicinal Herb",
                description = "A healing herb from the forest.",
                icon = "🌿",
                tag = "consumable",
                price = 20
            };
            
            items["mushroom"] = new Item
            {
                id = "mushroom",
                name = "Strange Mushroom",
                description = "A peculiar mushroom with unknown effects.",
                icon = "🍄",
                tag = "consumable",
                price = 25
            };
            
            items["crystal"] = new Item
            {
                id = "crystal",
                name = "Crystal",
                description = "A glowing crystal shard.",
                icon = "💠",
                tag = "etc",
                price = 200
            };
            
            return items;
        }
        
        private static Dictionary<string, Monster> GetDefaultMonsters()
        {
            var monsters = new Dictionary<string, Monster>();
            
            monsters["goblin_weak"] = new Monster
            {
                id = "goblin_weak",
                name = "Weak Goblin",
                cp = 10,
                hp = 30,
                currentHP = 30,
                attack = 5,
                defense = 2,
                attackSpeed = 1.2f,
                talkRequireDIV = 5,
                exp = 10,
                gold = 5,
                aiProfile = "aggressive",
                drops = new List<ItemDrop>
                {
                    new ItemDrop { itemId = "potion_health", chance = 0.30f },
                    new ItemDrop { itemId = "rope", chance = 0.10f }
                }
            };
            
            monsters["wolf_forest"] = new Monster
            {
                id = "wolf_forest",
                name = "Forest Wolf",
                cp = 20,
                hp = 50,
                currentHP = 50,
                attack = 8,
                defense = 4,
                attackSpeed = 1.5f,
                talkRequireDIV = 8,
                exp = 20,
                gold = 10,
                aiProfile = "balanced",
                drops = new List<ItemDrop>
                {
                    new ItemDrop { itemId = "potion_health", chance = 0.20f },
                    new ItemDrop { itemId = "armor_leather", chance = 0.05f }
                }
            };
            
            monsters["bandit_leader"] = new Monster
            {
                id = "bandit_leader",
                name = "Bandit Leader",
                cp = 35,
                hp = 80,
                currentHP = 80,
                attack = 12,
                defense = 6,
                attackSpeed = 1.0f,
                talkRequireDIV = 12,
                exp = 35,
                gold = 50,
                aiProfile = "defensive",
                drops = new List<ItemDrop>
                {
                    new ItemDrop { itemId = "sword_basic", chance = 0.15f },
                    new ItemDrop { itemId = "ring_gold", chance = 0.10f },
                    new ItemDrop { itemId = "gem_ruby", chance = 0.05f }
                }
            };
            
            return monsters;
        }
    }
    
    [System.Serializable]
    public class ItemList
    {
        public List<Item> items;
    }
    
    [System.Serializable]
    public class MonsterList
    {
        public List<Monster> monsters;
    }
}