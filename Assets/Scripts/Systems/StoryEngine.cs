// Version: v8-improved
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace Sproject
{
    public class StoryEngine
    {
        private Dictionary<string, Story> stories = new Dictionary<string, Story>();
        private Dictionary<StoryType, List<Story>> storiesByType = new Dictionary<StoryType, List<Story>>();
        private PlayerState player;
        private string currentStoryId;
        
        // 중복 방지를 위한 본 스토리 기록
        private HashSet<string> viewedStories = new HashSet<string>();
        private Queue<string> recentStories = new Queue<string>();
        private const int RECENT_STORY_MEMORY = 5; // 최근 5개 스토리는 반복 안됨
        
        // 스토리 순환을 위한 인덱스
        private int storyRotationIndex = 0;
        private List<Story> availableStoryPool = new List<Story>();
        
        // Story weighting system
        private int subStoryWeight = 1;  // Initial Sub story weight
        private const int SUB_WEIGHT_INCREMENT = 2;  // Increase per Short story
        private const int BASE_SHORT_WEIGHT = 99;
        private const int BASE_SUB_WEIGHT = 1;
        
        public Story CurrentStory { get; private set; }
        
        public void SetCurrentStory(Story story)
        {
            CurrentStory = story;
            if (story != null)
            {
                currentStoryId = story.id;
                MarkStoryAsViewed(story.id);
            }
        }
        
        public StoryEngine(PlayerState playerState)
        {
            player = playerState;
            
            // Initialize story type lists
            storiesByType[StoryType.Short] = new List<Story>();
            storiesByType[StoryType.Sub] = new List<Story>();
            storiesByType[StoryType.Main] = new List<Story>();
            
            LoadStories();
        }
        
        void LoadStories()
        {
            // Load from Resources
            var jsonFiles = Resources.LoadAll<TextAsset>("Json/Stories");
            int totalLoaded = 0;
            
            foreach(var file in jsonFiles)
            {
                try
                {
                    string jsonText = file.text;
                    
                    // Parse JSON array
                    if (jsonText.TrimStart().StartsWith("["))
                    {
                        // Replace "type": number with "typeNum": number for proper parsing
                        jsonText = System.Text.RegularExpressions.Regex.Replace(
                            jsonText, 
                            "\"type\"\\s*:\\s*(\\d+)", 
                            "\"typeNum\": $1"
                        );
                        
                        var storyArray = JsonHelper.FromJson<Story>(jsonText);
                        if (storyArray != null)
                        {
                            foreach(var story in storyArray)
                            {
                                // Convert numeric type to enum
                                story.type = (StoryType)story.typeNum;
                                
                                // Skip duplicates
                                if (stories.ContainsKey(story.id))
                                    continue;
                                
                                stories[story.id] = story;
                                if (!storiesByType.ContainsKey(story.type))
                                    storiesByType[story.type] = new List<Story>();
                                storiesByType[story.type].Add(story);
                                totalLoaded++;
                            }
                            Debug.Log($"Loaded {storyArray.Length} stories from {file.name}");
                        }
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"Failed to load story file: {file.name} - {e.Message}");
                }
            }
            
            Debug.Log($"[StoryEngine] Total stories loaded: {totalLoaded} (Short: {storiesByType[StoryType.Short].Count}, Sub: {storiesByType[StoryType.Sub]?.Count ?? 0}, Main: {storiesByType[StoryType.Main]?.Count ?? 0})");
            
            if (stories.Count == 0)
            {
                Debug.Log("[StoryEngine] No stories loaded from files, creating default stories");
                CreateDefaultStories();
            }
        }
        
        void CreateDefaultStories()
        {
            // 시작 스토리
            var startStory = new Story
            {
                id = "start",
                text = "당신은 작은 마을에서 눈을 뜹니다. 오늘부터 당신의 모험이 시작됩니다!",
                type = StoryType.Short,
                progressGain = 2,
                conditions = new List<StoryCondition>(), // 조건 없음
                choices = new List<Choice>
                {
                    new Choice 
                    { 
                        text = "마을 탐험하기", 
                        stat = "", 
                        baseChance = 100,
                        successRewards = new List<Reward> { new Reward { type = "gold", value = 10 } },
                        failPenalties = new List<Reward>()
                    },
                    new Choice 
                    { 
                        text = "숲으로 향하기", 
                        stat = "STR", 
                        baseChance = 60,
                        successRewards = new List<Reward> { new Reward { type = "exp", value = 20 } },
                        failPenalties = new List<Reward> { new Reward { type = "hp", value = -2 } }
                    },
                    new Choice 
                    { 
                        text = "상인 만나기", 
                        stat = "", 
                        baseChance = 100,
                        successRewards = new List<Reward>(),
                        failPenalties = new List<Reward>()
                    }
                }
            };
            
            // 전투 스토리 (진행도 10 이상)
            var combatStory = new Story
            {
                id = "goblin_encounter",
                text = "앞에 고블린이 나타났습니다! 녹색 피부의 작은 괴물이 당신을 노려보고 있습니다.",
                type = StoryType.Short,
                progressGain = 3,
                conditions = new List<StoryCondition>
                {
                    new StoryCondition { type = "progress", minValue = 10 }
                },
                choices = new List<Choice>
                {
                    new Choice 
                    { 
                        text = "전투를 시작한다", 
                        stat = "", 
                        baseChance = 100,
                        successRewards = new List<Reward>(),
                        failPenalties = new List<Reward>()
                    },
                    new Choice 
                    { 
                        text = "도망친다", 
                        stat = "DEX", 
                        baseChance = 70,
                        successRewards = new List<Reward>(),
                        failPenalties = new List<Reward> { new Reward { type = "hp", value = -3 } }
                    }
                }
            };
            
            // 서브 스토리 (진행도 30 이상, INT 5 이상)
            var subStory = new Story
            {
                id = "wizard_quest",
                text = "늙은 마법사가 당신에게 다가옵니다. '젊은이, 나를 도와주지 않겠는가? 마법의 보상을 주겠네.'",
                type = StoryType.Sub,
                progressGain = 5,
                conditions = new List<StoryCondition>
                {
                    new StoryCondition { type = "progress", minValue = 30 },
                    new StoryCondition { type = "stat", key = "INT", minValue = 5 }
                },
                choices = new List<Choice>
                {
                    new Choice 
                    { 
                        text = "도와준다", 
                        stat = "INT", 
                        baseChance = 50,
                        successRewards = new List<Reward> 
                        { 
                            new Reward { type = "exp", value = 50 },
                            new Reward { type = "item", key = "magic_scroll", value = 1 }
                        },
                        failPenalties = new List<Reward> { new Reward { type = "mp", value = -5 } }
                    },
                    new Choice 
                    { 
                        text = "거절한다", 
                        stat = "", 
                        baseChance = 100,
                        successRewards = new List<Reward>(),
                        failPenalties = new List<Reward>()
                    }
                }
            };
            
            // 메인 스토리 (진행도 100 이상)
            var mainStory = new Story
            {
                id = "dragon_boss",
                text = "드디어 전설의 드래곤이 있는 곳에 도착했습니다. 거대한 붉은 용이 당신을 내려다봅니다.",
                type = StoryType.Main,
                progressGain = 20,
                conditions = new List<StoryCondition>
                {
                    new StoryCondition { type = "progress", minValue = 100 },
                    new StoryCondition { type = "level", minValue = 10 }
                },
                choices = new List<Choice>
                {
                    new Choice 
                    { 
                        text = "드래곤과 싸운다", 
                        stat = "STR", 
                        baseChance = 30,
                        successRewards = new List<Reward> 
                        { 
                            new Reward { type = "exp", value = 500 },
                            new Reward { type = "gold", value = 1000 },
                            new Reward { type = "fame", value = 50 }
                        },
                        failPenalties = new List<Reward> 
                        { 
                            new Reward { type = "hp", value = -20 }
                        }
                    },
                    new Choice 
                    { 
                        text = "대화를 시도한다", 
                        stat = "DIV", 
                        baseChance = 40,
                        successRewards = new List<Reward> 
                        { 
                            new Reward { type = "exp", value = 300 },
                            new Reward { type = "item", key = "dragon_scale", value = 1 }
                        },
                        failPenalties = new List<Reward> { new Reward { type = "infamy", value = 10 } }
                    }
                }
            };
            
            // 저장
            stories["start"] = startStory;
            stories["goblin_encounter"] = combatStory;
            stories["wizard_quest"] = subStory;
            stories["dragon_boss"] = mainStory;
            
            storiesByType[StoryType.Short].Add(startStory);
            storiesByType[StoryType.Short].Add(combatStory);
            storiesByType[StoryType.Sub].Add(subStory);
            storiesByType[StoryType.Main].Add(mainStory);
        }
        
        public void StartGame()
        {
            Debug.Log("[StoryEngine] StartGame called");
            viewedStories.Clear();
            recentStories.Clear();
            
            // Try to load test story first for easier testing
            if (stories.ContainsKey("test_combat_01"))
            {
                currentStoryId = "test_combat_01";
                CurrentStory = stories[currentStoryId];
                MarkStoryAsViewed(currentStoryId);
                Debug.Log($"[StoryEngine] Starting with TEST story: {currentStoryId}");
            }
            else if (stories.ContainsKey("start"))
            {
                currentStoryId = "start";
                CurrentStory = stories[currentStoryId];
                MarkStoryAsViewed(currentStoryId);
                Debug.Log($"[StoryEngine] Starting with story: {currentStoryId}");
            }
            else
            {
                CurrentStory = GetDefaultStory();
                Debug.Log("[StoryEngine] No start story found, using default");
            }
        }
        
        void MarkStoryAsViewed(string storyId)
        {
            viewedStories.Add(storyId);
            recentStories.Enqueue(storyId);
            
            // 최근 본 스토리 개수 제한
            while (recentStories.Count > RECENT_STORY_MEMORY)
            {
                recentStories.Dequeue();
            }
        }
        
        bool CheckStoryConditions(Story story)
        {
            if (story.conditions == null || story.conditions.Count == 0)
                return true;
            
            foreach (var condition in story.conditions)
            {
                if (!CheckCondition(condition))
                    return false;
            }
            
            return true;
        }
        
        bool CheckCondition(StoryCondition condition)
        {
            switch (condition.type)
            {
                case "progress":
                    return player.progress >= condition.minValue && 
                           (condition.maxValue == 0 || player.progress <= condition.maxValue);
                
                case "level":
                    return player.level >= condition.minValue &&
                           (condition.maxValue == 0 || player.level <= condition.maxValue);
                
                case "stat":
                    int statValue = player.GetStat(condition.key);
                    return statValue >= condition.minValue &&
                           (condition.maxValue == 0 || statValue <= condition.maxValue);
                
                case "gold":
                    return player.gold >= condition.minValue;
                
                case "fame":
                    return player.fame >= condition.minValue;
                
                case "infamy":
                    return player.infamy >= condition.minValue;
                
                case "item":
                    return player.inventory.Contains(condition.key);
                
                case "skill":
                    return player.skills.Contains(condition.key);
                
                default:
                    return true;
            }
        }
        
        public bool ProcessChoice(int choiceIndex)
        {
            if (CurrentStory == null || choiceIndex >= CurrentStory.choices.Count)
                return false;
            
            var choice = CurrentStory.choices[choiceIndex];
            bool success = true;
            
            // 전투 선택지 처리
            if (choice.text.Contains("전투") || choice.text.Contains("싸운다"))
            {
                // 전투는 Game.cs에서 처리하므로 여기서는 성공으로 처리
                success = true;
            }
            // 상인 선택지 처리  
            else if (choice.text.Contains("상인") || choice.text.Contains("거래"))
            {
                // 상인도 Game.cs에서 처리
                success = true;
            }
            // 일반 선택지 처리
            else if (!string.IsNullOrEmpty(choice.stat))
            {
                int chance = choice.GetSuccessChance(player);
                success = Random.Range(0, 100) < chance;
            }
            
            // Apply rewards/penalties
            var rewards = success ? choice.successRewards : choice.failPenalties;
            foreach(var reward in rewards)
            {
                ApplyReward(reward);
            }
            
            // Apply story rewards
            if (success)
            {
                foreach(var reward in CurrentStory.rewards)
                {
                    ApplyReward(reward);
                }
                player.progress += CurrentStory.progressGain;
            }
            
            // Update story weights
            if (CurrentStory.type == StoryType.Short)
            {
                subStoryWeight += SUB_WEIGHT_INCREMENT;
            }
            else if (CurrentStory.type == StoryType.Sub)
            {
                subStoryWeight = BASE_SUB_WEIGHT;
            }
            
            // Move to next story
            string nextId = success ? choice.successId : choice.failId;
            if (!string.IsNullOrEmpty(nextId) && stories.ContainsKey(nextId))
            {
                currentStoryId = nextId;
                CurrentStory = stories[nextId];
                MarkStoryAsViewed(nextId);
            }
            else
            {
                CurrentStory = GetNextStory();
            }
            
            return success;
        }
        
        public Story GetNextStory()
        {
            // 메인 스토리 체크 (진행도 150 이상)
            if (player.progress >= 150)
            {
                var mainStories = GetAvailableStories(StoryType.Main);
                if (mainStories.Count > 0)
                {
                    var selected = mainStories[Random.Range(0, mainStories.Count)];
                    MarkStoryAsViewed(selected.id);
                    return selected;
                }
            }
            
            // 서브 스토리 가중치 체크
            int totalWeight = BASE_SHORT_WEIGHT + subStoryWeight;
            int roll = Random.Range(0, totalWeight);
            
            StoryType selectedType = roll < BASE_SHORT_WEIGHT ? StoryType.Short : StoryType.Sub;
            
            // 조건에 맞고 최근에 보지 않은 스토리 찾기
            var availableStories = GetAvailableStories(selectedType);
            
            if (availableStories.Count == 0)
            {
                // 다른 타입에서 찾기
                selectedType = selectedType == StoryType.Short ? StoryType.Sub : StoryType.Short;
                availableStories = GetAvailableStories(selectedType);
            }
            
            if (availableStories.Count == 0)
            {
                // 조건 무시하고 아무 스토리나 (중복 방지는 유지)
                availableStories = GetAvailableStoriesIgnoreConditions(StoryType.Short);
            }
            
            if (availableStories.Count == 0)
            {
                // 랜덤 생성 또는 기본 스토리
                return RandomStoryGenerator.GenerateRandomStory(player, selectedType);
            }
            
            var story = availableStories[Random.Range(0, availableStories.Count)];
            MarkStoryAsViewed(story.id);
            return story;
        }
        
        List<Story> GetAvailableStories(StoryType type)
        {
            var available = new List<Story>();
            
            if (!storiesByType.ContainsKey(type))
                return available;
            
            foreach (var story in storiesByType[type])
            {
                // 최근에 본 스토리는 제외
                if (recentStories.Contains(story.id))
                    continue;
                
                // 조건 체크
                if (!CheckStoryConditions(story))
                    continue;
                
                available.Add(story);
            }
            
            return available;
        }
        
        List<Story> GetAvailableStoriesIgnoreConditions(StoryType type)
        {
            var available = new List<Story>();
            
            if (!storiesByType.ContainsKey(type))
                return available;
            
            foreach (var story in storiesByType[type])
            {
                // 최근에 본 스토리만 제외 (조건은 무시)
                if (!recentStories.Contains(story.id))
                {
                    available.Add(story);
                }
            }
            
            return available;
        }
        
        Story GetDefaultStory()
        {
            var story = new Story
            {
                id = "default_" + Random.Range(0, 1000),
                text = "당신은 길을 계속 걸어갑니다...",
                type = StoryType.Short,
                choices = new List<Choice>
                {
                    new Choice 
                    { 
                        text = "계속 가기", 
                        stat = "", 
                        baseChance = 100,
                        successRewards = new List<Reward> { new Reward { type = "exp", value = 5 } },
                        failPenalties = new List<Reward>()
                    }
                },
                progressGain = 1,
                rewards = new List<Reward>()
            };
            return story;
        }
        
        void ApplyReward(Reward reward)
        {
            switch(reward.type)
            {
                case "exp": 
                    player.exp += reward.value; 
                    break;
                case "gold": 
                    player.gold = Mathf.Max(0, player.gold + reward.value); // 음수 방지
                    break;
                case "hp": 
                    player.HP = Mathf.Clamp(player.HP + reward.value, 0, 20 + (player.CON / 3)); 
                    break;
                case "mp": 
                    player.MP = Mathf.Clamp(player.MP + reward.value, 0, 10 + (player.MNT / 3)); 
                    break;
                case "fame": 
                    player.fame = Mathf.Clamp(player.fame + reward.value, 0, 99); 
                    break;
                case "infamy": 
                    player.infamy = Mathf.Clamp(player.infamy + reward.value, 0, 99); 
                    break;
                case "item": 
                    if (Game.Instance?.inventorySystem != null)
                    {
                        Game.Instance.inventorySystem.AddItem(reward.key, reward.value > 0 ? reward.value : 1);
                    }
                    break;
                case "skill":
                    if (!player.skills.Contains(reward.key))
                        player.skills.Add(reward.key);
                    break;
            }
        }
        
        [System.Serializable]
        class StoryList
        {
            public List<Story> stories = new List<Story>();
        }
    }
}