using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace Sproject
{
    public class InventorySystem
    {
        private List<Item> items = new List<Item>();
        private int maxSlots = 20;
        private Dictionary<string, Item> itemDatabase = new Dictionary<string, Item>();
        
        public event Action<Item> OnItemAdded;
        public event Action<Item> OnItemRemoved;
        public event Action OnInventoryChanged;
        
        public InventorySystem()
        {
            LoadItemDatabase();
        }
        
        void LoadItemDatabase()
        {
            // Load items from JSON or use defaults
            itemDatabase = ResourceLoader.LoadItems();
            Debug.Log($"[InventorySystem] Loaded {itemDatabase.Count} items");
        }
        
        public bool AddItem(string itemId, int quantity = 1)
        {
            if (!itemDatabase.ContainsKey(itemId))
            {
                Debug.LogWarning($"Item {itemId} not found in database");
                return false;
            }
            
            if (items.Count >= maxSlots)
            {
                Debug.Log("Inventory is full!");
                return false;
            }
            
            // Check if item already exists (stackable)
            var existingItem = items.Find(i => i.id == itemId);
            if (existingItem != null && existingItem.tag == "consumable")
            {
                existingItem.quantity += quantity;
                OnItemAdded?.Invoke(existingItem);
                OnInventoryChanged?.Invoke();
                
                // v249 - 아이템 획듍 표시 개선
                ShowItemAcquiredFeedback(existingItem.name, quantity);
                return true;
            }
            
            // Add new item
            var newItem = itemDatabase[itemId].Clone();
            newItem.quantity = quantity;
            items.Add(newItem);
            
            // Register in collection
            if (Game.Instance?.collectionSystem != null)
            {
                Game.Instance.collectionSystem.RegisterItem(itemId);
            }
            
            OnItemAdded?.Invoke(newItem);
            OnInventoryChanged?.Invoke();
            
            // v249 - 아이템 획듍 표시 개선
            ShowItemAcquiredFeedback(newItem.name, quantity);
            return true;
        }
        
        // v249 - 안전한 아이템 획듍 표시
        void ShowItemAcquiredFeedback(string itemName, int quantity)
        {
            // 전투 중인지 확인 (CombatScene에 있는 경우)
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "CombatScene")
            {
                Debug.Log($"[v249] Item acquired during combat: {itemName} x{quantity}");
                return;
            }
            
            // GameRoot가 활성화되어 있을 때만 표시
            if (Game.Instance != null && Game.Instance.gameObject.activeInHierarchy)
            {
                var feedbackSystem = FeedbackSystem.Instance;
                if (feedbackSystem != null && feedbackSystem.gameObject.activeInHierarchy)
                {
                    // 깨끗한 텍스트 생성
                    string cleanName = itemName.Replace("_", " ").Replace("potion", "Potion").Replace("health", "Health");
                    string message = quantity > 1 ? 
                        $"+ {cleanName} x{quantity}" : 
                        $"+ {cleanName}";
                    
                    feedbackSystem.ShowFloatingText(message, Vector3.zero, 
                        new Color(1f, 0.8f, 0.3f), 22);
                }
                else
                {
                    Debug.Log($"[v249] Item acquired: {itemName} x{quantity} (FeedbackSystem not ready)");
                }
            }
            else
            {
                Debug.Log($"[v249] Item acquired: {itemName} x{quantity} (GameRoot not active)");
            }
        }
        
        public bool RemoveItem(string itemId, int quantity = 1)
        {
            var item = items.Find(i => i.id == itemId);
            if (item == null) return false;
            
            if (item.quantity > quantity)
            {
                item.quantity -= quantity;
            }
            else
            {
                items.Remove(item);
            }
            
            OnItemRemoved?.Invoke(item);
            OnInventoryChanged?.Invoke();
            return true;
        }
        
        public bool HasItem(string itemId)
        {
            return items.Exists(i => i.id == itemId);
        }
        
        public int GetItemCount(string itemId)
        {
            var item = items.Find(i => i.id == itemId);
            return item?.quantity ?? 0;
        }
        
        public List<Item> GetItems()
        {
            return new List<Item>(items);
        }
        
        public bool UseItem(string itemId)
        {
            var item = items.Find(i => i.id == itemId);
            if (item == null || (item.tag != "consumable" && item.tag != "cons")) return false;
            
            // Apply item effects
            var player = Game.Instance.player;
            int maxHP = 20 + (player.CON/3);
            int maxMP = 10 + (player.MNT/3);
            
            switch(itemId)
            {
                case "potion_health":
                    int healAmount = 20;
                    player.HP = Mathf.Min(player.HP + healAmount, maxHP);
                    FeedbackSystem.Instance?.ShowFloatingText($"+{healAmount} HP", Vector3.zero, Color.green, 24);
                    break;
                    
                case "potion_mana":
                    int manaAmount = 10;
                    player.MP = Mathf.Min(player.MP + manaAmount, maxMP);
                    FeedbackSystem.Instance?.ShowFloatingText($"+{manaAmount} MP", Vector3.zero, Color.blue, 24);
                    break;
                    
                case "magic_scroll":
                    player.MP = Mathf.Min(player.MP + 10, maxMP);
                    FeedbackSystem.Instance?.ShowFloatingText("+10 MP", Vector3.zero, Color.cyan, 24);
                    break;
                    
                case "scroll_teleport":
                    // TODO: Implement teleport to last checkpoint
                    FeedbackSystem.Instance?.ShowFloatingText("Teleported to safety!", Vector3.zero, Color.magenta, 24);
                    break;
                    
                default:
                    // Generic consumable
                    FeedbackSystem.Instance?.ShowFloatingText($"Used {item.name}", Vector3.zero, Color.white, 20);
                    break;
            }
            
            RemoveItem(itemId, 1);
            return true;
        }
        
        public bool EquipItem(string itemId)
        {
            var item = items.Find(i => i.id == itemId);
            if (item == null) return false;
            
            var player = Game.Instance.player;
            
            // Unequip current item in same slot
            switch(item.tag)
            {
                case "weapon":
                    if (!string.IsNullOrEmpty(player.equips.weapon))
                        UnequipItem(player.equips.weapon);
                    player.equips.weapon = itemId;
                    break;
                case "clothes":
                    if (!string.IsNullOrEmpty(player.equips.clothes))
                        UnequipItem(player.equips.clothes);
                    player.equips.clothes = itemId;
                    break;
                case "accessory":
                    if (!string.IsNullOrEmpty(player.equips.accessory))
                        UnequipItem(player.equips.accessory);
                    player.equips.accessory = itemId;
                    break;
                case "amulet":
                    if (!string.IsNullOrEmpty(player.equips.amulet))
                        UnequipItem(player.equips.amulet);
                    player.equips.amulet = itemId;
                    break;
                default:
                    return false;
            }
            
            // Apply stats
            ApplyItemStats(item, true);
            OnInventoryChanged?.Invoke();
            return true;
        }
        
        public bool UnequipItem(string itemId)
        {
            var item = items.Find(i => i.id == itemId);
            if (item == null) return false;
            
            var player = Game.Instance.player;
            
            // Remove from equipment slots
            switch(item.tag)
            {
                case "weapon":
                    if (player.equips.weapon == itemId)
                        player.equips.weapon = "";
                    break;
                case "clothes":
                    if (player.equips.clothes == itemId)
                        player.equips.clothes = "";
                    break;
                case "accessory":
                    if (player.equips.accessory == itemId)
                        player.equips.accessory = "";
                    break;
                case "amulet":
                    if (player.equips.amulet == itemId)
                        player.equips.amulet = "";
                    break;
            }
            
            // Remove stats
            ApplyItemStats(item, false);
            OnInventoryChanged?.Invoke();
            return true;
        }
        
        void ApplyItemStats(Item item, bool equip)
        {
            if (item.stats == null) return;
            
            var player = Game.Instance.player;
            int multiplier = equip ? 1 : -1;
            
            foreach(var stat in item.stats)
            {
                switch(stat.Key.ToUpper())
                {
                    case "STR": player.STR += stat.Value * multiplier; break;
                    case "DEX": player.DEX += stat.Value * multiplier; break;
                    case "INT": player.INT += stat.Value * multiplier; break;
                    case "DIV": player.DIV += stat.Value * multiplier; break;
                    case "CON": player.CON += stat.Value * multiplier; break;
                    case "MNT": player.MNT += stat.Value * multiplier; break;
                }
            }
            
            // Apply power as main stat boost
            if (item.power > 0)
            {
                switch(item.tag)
                {
                    case "weapon": player.STR += item.power * multiplier; break;
                    case "clothes": player.CON += item.power * multiplier; break;
                    case "accessory": player.DEX += item.power * multiplier; break;
                    case "amulet": player.DIV += item.power * multiplier; break;
                }
            }
        }
        
        public Item GetItem(string itemId)
        {
            // First check inventory
            var item = items.Find(i => i.id == itemId);
            if (item != null) return item;
            
            // Then check database
            if (itemDatabase.ContainsKey(itemId))
                return itemDatabase[itemId];
            
            return null;
        }
        
        public int GetTotalValue()
        {
            int total = 0;
            foreach(var item in items)
            {
                total += item.price * item.quantity;
            }
            return total;
        }
        
        public void Clear()
        {
            items.Clear();
            OnInventoryChanged?.Invoke();
        }
    }
}