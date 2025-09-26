// Version: v8-fixed - Save/Load System
using System;
using System.IO;
using UnityEngine;
using System.Collections.Generic;

namespace Sproject
{
    public class SaveLoadSystem
    {
        private const string SAVE_FOLDER = "Saves";
        private const string SAVE_EXTENSION = ".sav";
        private const string AUTO_SAVE_NAME = "autosave";
        
        private string saveDirectory;
        
        public SaveLoadSystem()
        {
            saveDirectory = Path.Combine(Application.persistentDataPath, SAVE_FOLDER);
            
            if (!Directory.Exists(saveDirectory))
            {
                Directory.CreateDirectory(saveDirectory);
            }
        }
        
        public bool SaveGame(SaveData data, string saveName = null)
        {
            try
            {
                if (string.IsNullOrEmpty(saveName))
                {
                    saveName = AUTO_SAVE_NAME;
                }
                
                data.saveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                data.version = "v8";
                
                string json = JsonUtility.ToJson(data, true);
                string filePath = Path.Combine(saveDirectory, saveName + SAVE_EXTENSION);
                
                File.WriteAllText(filePath, json);
                
                Debug.Log($"게임 저장 완료: {filePath}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"저장 실패: {e.Message}");
                return false;
            }
        }
        
        public SaveData LoadGame(string saveName = null)
        {
            try
            {
                if (string.IsNullOrEmpty(saveName))
                {
                    saveName = AUTO_SAVE_NAME;
                }
                
                string filePath = Path.Combine(saveDirectory, saveName + SAVE_EXTENSION);
                
                if (!File.Exists(filePath))
                {
                    Debug.LogWarning($"세이브 파일 없음: {filePath}");
                    return null;
                }
                
                string json = File.ReadAllText(filePath);
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                
                Debug.Log($"게임 로드 완료: {filePath}");
                return data;
            }
            catch (Exception e)
            {
                Debug.LogError($"로드 실패: {e.Message}");
                return null;
            }
        }
        
        public List<SaveInfo> GetSaveList()
        {
            var saveList = new List<SaveInfo>();
            
            try
            {
                string[] files = Directory.GetFiles(saveDirectory, "*" + SAVE_EXTENSION);
                
                foreach (string file in files)
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        SaveData data = JsonUtility.FromJson<SaveData>(json);
                        
                        saveList.Add(new SaveInfo
                        {
                            fileName = Path.GetFileNameWithoutExtension(file),
                            playerName = data.playerState?.name ?? "Unknown",
                            level = data.playerState?.level ?? 0,
                            saveTime = data.saveTime,
                            playTime = data.playTime
                        });
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"세이브 목록 조회 실패: {e.Message}");
            }
            
            return saveList;
        }
        
        public bool DeleteSave(string saveName)
        {
            try
            {
                string filePath = Path.Combine(saveDirectory, saveName + SAVE_EXTENSION);
                
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    Debug.Log($"세이브 삭제: {saveName}");
                    return true;
                }
                
                return false;
            }
            catch (Exception e)
            {
                Debug.LogError($"세이브 삭제 실패: {e.Message}");
                return false;
            }
        }
        
        public void AutoSave(SaveData data)
        {
            SaveGame(data, AUTO_SAVE_NAME);
        }
        
        public void QuickSave(SaveData data)
        {
            string quickSaveName = $"quicksave_{DateTime.Now:yyyyMMdd_HHmmss}";
            SaveGame(data, quickSaveName);
        }
    }
    
    [System.Serializable]
    public class SaveData
    {
        public string version;
        public string saveTime;
        public float playTime;
        
        public PlayerState playerState;
        
        public int currentStoryId;
        public int progress;
        public List<string> completedStories;
        public List<string> flags;
        
        public List<string> inventory;
        public EquipmentSlots equips;  // PlayerState에 정의된 타입 사용
        
        public List<string> unlockedAchievements;
        public List<string> collectedMonsters;
        public List<string> collectedItems;
        public List<string> unlockedEndings;
        
        public List<string> cardDeck;
        
        public GameStatistics statistics;
    }
    
    [System.Serializable]
    public class SaveInfo
    {
        public string fileName;
        public string playerName;
        public int level;
        public string saveTime;
        public float playTime;
    }
    
    [System.Serializable]
    public class GameStatistics
    {
        public int totalBattles;
        public int battlesWon;
        public int battlesLost;
        public int totalGoldEarned;
        public int totalExpEarned;
        public int itemsCollected;
        public int cardsCollected;
        public float totalPlayTime;
    }
}