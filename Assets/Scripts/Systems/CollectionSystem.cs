// Version: v10-collection
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace Sproject
{
    [System.Serializable]
    public class CollectionData
    {
        public HashSet<string> discoveredEndings = new HashSet<string>();
        public HashSet<string> discoveredMonsters = new HashSet<string>();
        public HashSet<string> discoveredItems = new HashSet<string>();
        public Dictionary<string, int> monsterKillCount = new Dictionary<string, int>();
        public Dictionary<string, int> itemAcquiredCount = new Dictionary<string, int>();
    }
    
    public class CollectionSystem
    {
        private CollectionData data;
        private EndingSystem endingSystem;
        
        // 델리게이트
        public delegate void CollectionUpdate(string category, string id);
        public event CollectionUpdate OnCollectionUpdate;
        
        public CollectionSystem(EndingSystem endingSys)
        {
            endingSystem = endingSys;
            data = new CollectionData();
            LoadCollection();
        }
        
        public void RegisterEnding(string endingId)
        {
            if (!data.discoveredEndings.Contains(endingId))
            {
                data.discoveredEndings.Add(endingId);
                SaveCollection();
                OnCollectionUpdate?.Invoke("ending", endingId);
                Debug.Log($"[Collection] New ending discovered: {endingId}");
            }
        }
        
        public void RegisterMonster(string monsterId, bool killed = false)
        {
            if (!data.discoveredMonsters.Contains(monsterId))
            {
                data.discoveredMonsters.Add(monsterId);
                Debug.Log($"[Collection] New monster discovered: {monsterId}");
            }
            
            if (killed)
            {
                if (!data.monsterKillCount.ContainsKey(monsterId))
                    data.monsterKillCount[monsterId] = 0;
                data.monsterKillCount[monsterId]++;
            }
            
            SaveCollection();
            OnCollectionUpdate?.Invoke("monster", monsterId);
        }
        
        public void RegisterItem(string itemId)
        {
            if (!data.discoveredItems.Contains(itemId))
            {
                data.discoveredItems.Add(itemId);
                Debug.Log($"[Collection] New item discovered: {itemId}");
            }
            
            if (!data.itemAcquiredCount.ContainsKey(itemId))
                data.itemAcquiredCount[itemId] = 0;
            data.itemAcquiredCount[itemId]++;
            
            SaveCollection();
            OnCollectionUpdate?.Invoke("item", itemId);
        }
        
        public float GetCompletionRate(string category)
        {
            switch(category)
            {
                case "ending":
                    var totalEndings = endingSystem?.GetAllEndings()?.Count ?? 10;
                    if (totalEndings == 0) return 0;
                    return (float)data.discoveredEndings.Count / totalEndings * 100f;
                    
                case "monster":
                    // 전체 몬스터 수는 Resources에서 확인
                    var monsterFiles = Resources.LoadAll<TextAsset>("Json/Monsters");
                    int totalMonsters = 0;
                    foreach(var file in monsterFiles)
                    {
                        try
                        {
                            if (file.text.TrimStart().StartsWith("["))
                            {
                                var monsters = JsonHelper.FromJson<Monster>(file.text);
                                if (monsters != null) totalMonsters += monsters.Length;
                            }
                        }
                        catch { }
                    }
                    if (totalMonsters == 0) return 0;
                    return (float)data.discoveredMonsters.Count / totalMonsters * 100f;
                    
                case "item":
                    // 전체 아이템 수는 Resources에서 확인
                    var itemFiles = Resources.LoadAll<TextAsset>("Json/Items");
                    int totalItems = 0;
                    foreach(var file in itemFiles)
                    {
                        try
                        {
                            if (file.text.TrimStart().StartsWith("["))
                            {
                                var items = JsonHelper.FromJson<Item>(file.text);
                                if (items != null) totalItems += items.Length;
                            }
                        }
                        catch { }
                    }
                    if (totalItems == 0) return 0;
                    return (float)data.discoveredItems.Count / totalItems * 100f;
                    
                default:
                    return 0;
            }
        }
        
        public CollectionData GetData()
        {
            return data;
        }
        
        public int GetMonsterKillCount(string monsterId)
        {
            return data.monsterKillCount.ContainsKey(monsterId) ? data.monsterKillCount[monsterId] : 0;
        }
        
        public int GetItemAcquiredCount(string itemId)
        {
            return data.itemAcquiredCount.ContainsKey(itemId) ? data.itemAcquiredCount[itemId] : 0;
        }
        
        void SaveCollection()
        {
            string json = JsonUtility.ToJson(data, true);
            PlayerPrefs.SetString("CollectionData", json);
            PlayerPrefs.Save();
        }
        
        void LoadCollection()
        {
            if (PlayerPrefs.HasKey("CollectionData"))
            {
                string json = PlayerPrefs.GetString("CollectionData");
                data = JsonUtility.FromJson<CollectionData>(json);
                if (data == null)
                    data = new CollectionData();
                
                Debug.Log($"[Collection] Loaded - Endings: {data.discoveredEndings.Count}, Monsters: {data.discoveredMonsters.Count}, Items: {data.discoveredItems.Count}");
            }
            else
            {
                data = new CollectionData();
                Debug.Log("[Collection] No saved collection data found, starting fresh");
            }
        }
        
        public void ResetCollection()
        {
            data = new CollectionData();
            SaveCollection();
            Debug.Log("[Collection] Collection reset!");
        }
    }
}