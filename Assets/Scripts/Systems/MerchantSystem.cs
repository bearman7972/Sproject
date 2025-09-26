using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace Sproject
{
    public class MerchantSystem
    {
        private PlayerState player;
        private List<Item> allItems = new List<Item>();
        private List<Item> currentStock = new List<Item>();
        private const int STOCK_SIZE = 6;
        private const float SELL_RATIO = 0.3f;
        
        public System.Action OnStockRefreshed;
        public System.Action<string> OnTransaction;
        
        public MerchantSystem(PlayerState playerState)
        {
            player = playerState;
            LoadItems();
            RefreshStock();
        }
        
        void LoadItems()
        {
            // Load from Resources
            var jsonFiles = Resources.LoadAll<TextAsset>("Json/Items");
            foreach(var file in jsonFiles)
            {
                try
                {
                    var itemList = JsonUtility.FromJson<ItemList>("{\"items\":" + file.text + "}");
                    allItems.AddRange(itemList.items);
                }
                catch
                {
                    Debug.LogWarning($"Failed to load item file: {file.name}");
                }
            }
            
            // Add default items if none loaded
            if (allItems.Count == 0)
            {
                allItems.Add(new Item
                {
                    id = "potion_hp",
                    name = "체력 물약",
                    tag = "consumable",
                    power = 10,
                    price = 50,
                    description = "HP를 10 회복합니다"
                });
                
                allItems.Add(new Item
                {
                    id = "sword_basic",
                    name = "기본 검",
                    tag = "weapon",
                    power = 5,
                    price = 200,
                    description = "평범한 철검"
                });
            }
        }
        
        public void RefreshStock(bool useGem = false)
        {
            if (useGem && player.gems > 0)
            {
                player.gems--;
            }
            else if (useGem)
            {
                OnTransaction?.Invoke("Gem이 부족합니다!");
                return;
            }
            
            currentStock.Clear();
            
            // Select random items for stock
            var available = new List<Item>(allItems);
            for(int i = 0; i < STOCK_SIZE && available.Count > 0; i++)
            {
                int index = Random.Range(0, available.Count);
                currentStock.Add(available[index]);
                available.RemoveAt(index);
            }
            
            OnStockRefreshed?.Invoke();
            
            if (useGem)
                OnTransaction?.Invoke("상점 재입고 완료! (Gem -1)");
        }
        
        public bool TryBuy(Item item)
        {
            // Apply discounts based on fame/title
            float discount = 1.0f;
            if (player.fame > 50)
                discount = 0.9f;  // 10% discount for high fame
            else if (player.infamy > 50)
                discount = 1.1f;  // 10% penalty for high infamy
            
            int finalPrice = Mathf.CeilToInt(item.price * discount);
            
            if (player.gold < finalPrice)
            {
                OnTransaction?.Invoke($"골드가 부족합니다! (필요: {finalPrice})");
                return false;
            }
            
            // Check inventory space
            int maxSlots = 10 + (player.STR / 3);
            if (player.inventory.Count >= maxSlots)
            {
                OnTransaction?.Invoke("인벤토리가 가득 찼습니다!");
                return false;
            }
            
            // Process purchase
            player.gold -= finalPrice;
            player.inventory.Add(item.id);
            currentStock.Remove(item);
            
            OnTransaction?.Invoke($"{item.name} 구매 완료! (-{finalPrice} Gold)");
            
            // Apply item effects if equipment
            if (item.tag == "weapon" || item.tag == "clothes" || 
                item.tag == "accessory" || item.tag == "amulet")
            {
                EquipItem(item);
            }
            
            return true;
        }
        
        public bool TrySell(string itemId)
        {
            if (!player.inventory.Contains(itemId))
            {
                OnTransaction?.Invoke("해당 아이템을 보유하고 있지 않습니다!");
                return false;
            }
            
            var item = allItems.FirstOrDefault(i => i.id == itemId);
            if (item == null)
            {
                OnTransaction?.Invoke("알 수 없는 아이템입니다!");
                return false;
            }
            
            int sellPrice = Mathf.CeilToInt(item.price * SELL_RATIO);
            
            // Remove from inventory
            player.inventory.Remove(itemId);
            player.gold += sellPrice;
            
            OnTransaction?.Invoke($"{item.name} 판매 완료! (+{sellPrice} Gold)");
            
            // Unequip if currently equipped
            UnequipItem(item);
            
            return true;
        }
        
        void EquipItem(Item item)
        {
            switch(item.tag)
            {
                case "weapon":
                    player.equips.weapon = item.id;
                    break;
                case "clothes":
                    player.equips.clothes = item.id;
                    break;
                case "accessory":
                    player.equips.accessory = item.id;
                    break;
                case "amulet":
                    player.equips.amulet = item.id;
                    break;
            }
            
            // Apply stat bonuses
            foreach(var stat in item.stats)
            {
                ApplyStatBonus(stat.Key, stat.Value);
            }
            
            // Apply spirit affinity bonuses
            if (!string.IsNullOrEmpty(item.spiritAffinity) && 
                item.spiritAffinity == player.spirit)
            {
                ApplyStatBonus("ASPD", item.power / 10f);
            }
        }
        
        void UnequipItem(Item item)
        {
            // Remove from equipped slots
            if (player.equips.weapon == item.id)
                player.equips.weapon = "";
            if (player.equips.clothes == item.id)
                player.equips.clothes = "";
            if (player.equips.accessory == item.id)
                player.equips.accessory = "";
            if (player.equips.amulet == item.id)
                player.equips.amulet = "";
            
            // Remove stat bonuses
            foreach(var stat in item.stats)
            {
                ApplyStatBonus(stat.Key, -stat.Value);
            }
        }
        
        void ApplyStatBonus(string stat, float value)
        {
            switch(stat.ToUpper())
            {
                case "STR": player.STR += (int)value; break;
                case "DEX": player.DEX += (int)value; break;
                case "INT": player.INT += (int)value; break;
                case "DIV": player.DIV += (int)value; break;
                case "CON": player.CON += (int)value; break;
                case "MNT": player.MNT += (int)value; break;
                case "HP": player.HP += (int)value; break;
                case "MP": player.MP += (int)value; break;
                case "ATK": player.ATK += (int)value; break;
                case "DEF": player.DEF += (int)value; break;
                case "ACC": player.ACC += (int)value; break;
                case "EVA": player.EVA += (int)value; break;
                case "CRIT": player.CRIT += (int)value; break;
                case "ASPD": player.ASPD += value; break;
            }
        }
        
        public List<Item> GetCurrentStock()
        {
            return new List<Item>(currentStock);
        }
        
        public Item GetItem(string id)
        {
            return allItems.FirstOrDefault(i => i.id == id);
        }
        
        [System.Serializable]
        class ItemList
        {
            public List<Item> items = new List<Item>();
        }
    }
}