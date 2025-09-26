// Version: v5-improved
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sproject
{
    public class RandomStoryGenerator
    {
        // Used story IDs to prevent immediate repetition
        private static HashSet<string> recentlyUsedIds = new HashSet<string>();
        private static Queue<string> recentQueue = new Queue<string>();
        private const int RECENT_MEMORY = 5;
        // Story templates based on context
        private static readonly List<StoryTemplate> shortTemplates = new List<StoryTemplate>
        {
            // Village stories
            new StoryTemplate 
            { 
                text = "마을의 상인이 당신을 부릅니다. '여행자여, 특별한 물건이 있소!'",
                location = "village",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "상인과 거래한다", stat = "", successExp = 5 },
                    new ChoiceTemplate { text = "귀중품을 훔쳐본다", stat = "DEX", successGold = 50, failInfamy = 5 },
                    new ChoiceTemplate { text = "무시하고 지나간다", stat = "", successExp = 2 }
                }
            },
            new StoryTemplate
            {
                text = "마을 우물가에서 아이들이 놀고 있다. 한 아이가 우물에 빠질 뻔한다!",
                location = "village",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "빠르게 아이를 구한다", stat = "STR", successFame = 5, failHp = -5 },
                    new ChoiceTemplate { text = "주변 사람들에게 도움을 요청한다", stat = "DIV", successFame = 3 },
                    new ChoiceTemplate { text = "모른 척 지나간다", stat = "", successInfamy = 2 }
                }
            },
            
            // Forest stories
            new StoryTemplate
            {
                text = "깊은 숲 속, 수상한 버섯 군락을 발견했다. 환상적인 빛을 내뿜고 있다.",
                location = "forest",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "버섯을 채취한다", stat = "INT", successItem = "magic_mushroom", failHp = -10 },
                    new ChoiceTemplate { text = "버섯을 먹어본다", stat = "CON", successMp = 10, failHp = -15 },
                    new ChoiceTemplate { text = "조심스럽게 피해간다", stat = "", successExp = 3 }
                }
            },
            new StoryTemplate
            {
                text = "숲의 고블린 무리가 길을 막고 있다. 그들은 통행료를 요구한다.",
                location = "forest",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "무력으로 돌파한다", stat = "STR", successExp = 20, failHp = -10 },
                    new ChoiceTemplate { text = "협상을 시도한다", stat = "DIV", successGold = -10, failGold = -30 },
                    new ChoiceTemplate { text = "우회로를 찾는다", stat = "INT", successExp = 10 }
                }
            },
            
            // Cave stories
            new StoryTemplate
            {
                text = "동굴 깊은 곳에서 빛나는 보석을 발견했다. 하지만 함정의 낌새가 느껴진다.",
                location = "cave",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "조심스럽게 보석을 가져간다", stat = "DEX", successGold = 100, failHp = -20 },
                    new ChoiceTemplate { text = "함정을 먼저 해체한다", stat = "INT", successGold = 50 },
                    new ChoiceTemplate { text = "포기하고 돌아간다", stat = "", successExp = 5 }
                }
            },
            
            // Combat encounters
            new StoryTemplate
            {
                text = "갑자기 도적이 나타났다! '목숨이 아까우면 돈을 내놔!'",
                location = "combat",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "전투를 시작한다", stat = "STR", successGold = 30, failHp = -15 },
                    new ChoiceTemplate { text = "도망친다", stat = "DEX", successExp = 5, failGold = -20 },
                    new ChoiceTemplate { text = "설득한다", stat = "DIV", successFame = 3 }
                }
            },
            
            // Additional stories for variety
            new StoryTemplate
            {
                text = "늙은 여행자가 길가에 쓰러져 있다. 숨을 거칠게 쉬며 도움을 요청한다.",
                location = "road",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "물약을 나눠준다", stat = "", successFame = 10, failGold = -5 },
                    new ChoiceTemplate { text = "주머니를 뒤진다", stat = "DEX", successGold = 80, failInfamy = 10 },
                    new ChoiceTemplate { text = "의사를 찾아온다", stat = "INT", successFame = 5, failHp = -3 }
                }
            },
            new StoryTemplate
            {
                text = "신비한 빛이 하늘에서 내려온다. 정령의 목소리가 들린다.",
                location = "mystical",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "정령과 대화한다", stat = "DIV", successMp = 5, failMp = -3 },
                    new ChoiceTemplate { text = "힘을 요구한다", stat = "MNT", successExp = 30, failHp = -10 },
                    new ChoiceTemplate { text = "물러선다", stat = "", successExp = 5 }
                }
            },
            new StoryTemplate
            {
                text = "폐허가 된 성당을 발견했다. 안에서 이상한 소리가 들린다.",
                location = "ruins",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "조사한다", stat = "INT", successGold = 70, failHp = -8 },
                    new ChoiceTemplate { text = "기도한다", stat = "DIV", successFame = 8, failMp = -2 },
                    new ChoiceTemplate { text = "떠난다", stat = "", successExp = 3 }
                }
            },
            new StoryTemplate
            {
                text = "술집에서 모험가들이 보물 지도에 대해 속삭인다.",
                location = "tavern",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "엿듣는다", stat = "DEX", successExp = 15, failInfamy = 3 },
                    new ChoiceTemplate { text = "합류를 제안한다", stat = "DIV", successGold = 25, failHp = -5 },
                    new ChoiceTemplate { text = "술을 산다", stat = "", successFame = 3, failGold = -10 }
                }
            },
            new StoryTemplate
            {
                text = "호수가에서 인어가 노래하고 있다. 매혹적인 목소리가 당신을 부른다.",
                location = "lake",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "다가간다", stat = "MNT", successMp = 8, failHp = -12 },
                    new ChoiceTemplate { text = "노래로 화답한다", stat = "DIV", successFame = 7, failMp = -3 },
                    new ChoiceTemplate { text = "귀를 막고 떠난다", stat = "", successExp = 8 }
                }
            },
            new StoryTemplate
            {
                text = "밤하늘에 유성이 떨어진다. 떨어진 곳에서 연기가 피어오른다.",
                location = "field",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "운석을 찾으러 간다", stat = "STR", successGold = 120, failHp = -15 },
                    new ChoiceTemplate { text = "소원을 빈다", stat = "DIV", successMp = 10, failExp = 5 },
                    new ChoiceTemplate { text = "관찰만 한다", stat = "", successExp = 10 }
                }
            },
            new StoryTemplate
            {
                text = "고대 서적을 발견했다. 금지된 마법이 적혀있는 것 같다.",
                location = "library",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "주문을 읽는다", stat = "INT", successMp = 15, failHp = -20 },
                    new ChoiceTemplate { text = "책을 팔아버린다", stat = "", successGold = 100, failInfamy = 5 },
                    new ChoiceTemplate { text = "봉인한다", stat = "DIV", successFame = 15, failMp = -5 }
                }
            },
            new StoryTemplate
            {
                text = "늑대 무리가 당신을 둘러싸고 있다. 리더가 당신을 응시한다.",
                location = "wilderness",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "전투 태세를 취한다", stat = "STR", successExp = 25, failHp = -18 },
                    new ChoiceTemplate { text = "먹이를 던진다", stat = "INT", successExp = 15, failGold = -15 },
                    new ChoiceTemplate { text = "늑대와 교감한다", stat = "DIV", successFame = 12, failHp = -10 }
                }
            },
            new StoryTemplate
            {
                text = "마녀가 당신에게 거래를 제안한다. '네 행운과 내 물약을 바꾸지 않겠니?'",
                location = "mystical",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "거래한다", stat = "", successItem = "witch_potion", failInfamy = 8 },
                    new ChoiceTemplate { text = "거절한다", stat = "MNT", successExp = 12, failMp = -4 },
                    new ChoiceTemplate { text = "역으로 속인다", stat = "INT", successGold = 60, failHp = -12 }
                }
            },
            new StoryTemplate
            {
                text = "왕국 기사단이 당신을 불법 마법 사용 혐의로 체포하려 한다.",
                location = "town",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "순순히 따른다", stat = "", successFame = 5, failGold = -50 },
                    new ChoiceTemplate { text = "도망친다", stat = "DEX", successExp = 20, failHp = -10 },
                    new ChoiceTemplate { text = "변론한다", stat = "DIV", successFame = 10, failInfamy = 5 }
                }
            },
            new StoryTemplate
            {
                text = "지하 감옥에서 비명소리가 들린다. 누군가 갇혀 있는 것 같다.",
                location = "dungeon",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "구출한다", stat = "STR", successFame = 20, failHp = -15 },
                    new ChoiceTemplate { text = "간수를 찾는다", stat = "INT", successExp = 18, failGold = -30 },
                    new ChoiceTemplate { text = "무시한다", stat = "", successInfamy = 5 }
                }
            },
            new StoryTemplate
            {
                text = "시장에서 소매치기가 당신의 지갑을 훔쳐 달아난다!",
                location = "market",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "추격한다", stat = "DEX", successGold = 50, failHp = -5 },
                    new ChoiceTemplate { text = "경비를 부른다", stat = "DIV", successFame = 3, failGold = -20 },
                    new ChoiceTemplate { text = "포기한다", stat = "", failGold = -30 }
                }
            },
            new StoryTemplate
            {
                text = "불타는 집에서 아이의 울음소리가 들린다!",
                location = "emergency",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "뛰어든다", stat = "CON", successFame = 25, failHp = -20 },
                    new ChoiceTemplate { text = "물을 찾는다", stat = "INT", successFame = 15, failHp = -5 },
                    new ChoiceTemplate { text = "도움을 요청한다", stat = "DIV", successFame = 10 }
                }
            },
            new StoryTemplate
            {
                text = "상처입은 드래곤이 당신에게 도움을 요청한다.",
                location = "legendary",
                choices = new List<ChoiceTemplate>
                {
                    new ChoiceTemplate { text = "치료한다", stat = "MNT", successItem = "dragon_scale", failMp = -10 },
                    new ChoiceTemplate { text = "계약을 맺는다", stat = "DIV", successFame = 30, failHp = -15 },
                    new ChoiceTemplate { text = "도망친다", stat = "DEX", successExp = 25, failInfamy = 10 }
                }
            }
        };
        
        // Generate random story based on player state
        public static Story GenerateRandomStory(PlayerState player, StoryType type = StoryType.Short)
        {
            // 진행도에 따른 템플릿 필터링
            var validTemplates = shortTemplates.Where(t => 
            {
                // 진행도 체크
                if (player.progress < 10 && t.location == "cave") return false; // 초반에는 동굴 제외
                if (player.progress < 20 && t.location == "combat") return false; // 초반에는 전투 제외
                
                // HP 체크
                if (player.HP < 10 && t.location == "combat") return false;
                if (player.HP < 5 && t.location != "village") return false;
                
                // 골드 체크 (너무 비싼 선택지 제외)
                if (player.gold < 10 && t.choices.Any(c => c.successGold < -50)) return false;
                
                return true;
            }).ToList();
            
            if (validTemplates.Count == 0)
                validTemplates = shortTemplates;
            
            // 중복 방지
            var unusedTemplates = validTemplates.Where(t => 
                !recentlyUsedIds.Contains(t.text.GetHashCode().ToString())).ToList();
            
            if (unusedTemplates.Count == 0)
                unusedTemplates = validTemplates;
            
            // Pick random template
            var template = unusedTemplates[Random.Range(0, unusedTemplates.Count)];
            
            // Create story from template
            var story = new Story
            {
                id = $"random_{System.Guid.NewGuid().ToString().Substring(0, 8)}",
                text = template.text,
                type = type,
                progressGain = type == StoryType.Short ? 2 : 5,
                imageKey = template.location, // Use location as image key
                rewards = new List<Reward>(),
                choices = new List<Choice>()
            };
            
            // Convert template choices to actual choices
            foreach(var tc in template.choices)
            {
                var choice = new Choice
                {
                    text = tc.text,
                    stat = tc.stat,
                    baseChance = string.IsNullOrEmpty(tc.stat) ? 100 : 50,
                    successRewards = new List<Reward>(),
                    failPenalties = new List<Reward>()
                };
                
                // Add success rewards
                if (tc.successExp > 0)
                    choice.successRewards.Add(new Reward { type = "exp", value = tc.successExp });
                if (tc.successGold > 0)
                    choice.successRewards.Add(new Reward { type = "gold", value = tc.successGold });
                if (tc.successHp != 0)
                    choice.successRewards.Add(new Reward { type = "hp", value = tc.successHp });
                if (tc.successMp != 0)
                    choice.successRewards.Add(new Reward { type = "mp", value = tc.successMp });
                if (tc.successFame > 0)
                    choice.successRewards.Add(new Reward { type = "fame", value = tc.successFame });
                if (tc.successInfamy > 0)
                    choice.successRewards.Add(new Reward { type = "infamy", value = tc.successInfamy });
                if (!string.IsNullOrEmpty(tc.successItem))
                    choice.successRewards.Add(new Reward { type = "item", key = tc.successItem, value = 1 });
                
                // Add fail penalties
                if (tc.failHp < 0)
                    choice.failPenalties.Add(new Reward { type = "hp", value = tc.failHp });
                if (tc.failGold < 0)
                    choice.failPenalties.Add(new Reward { type = "gold", value = tc.failGold });
                if (tc.failInfamy > 0)
                    choice.failPenalties.Add(new Reward { type = "infamy", value = tc.failInfamy });
                if (tc.failMp < 0)
                    choice.failPenalties.Add(new Reward { type = "mp", value = tc.failMp });
                if (tc.failExp > 0)
                    choice.failPenalties.Add(new Reward { type = "exp", value = -tc.failExp });
                
                story.choices.Add(choice);
            }
            
            // Add equipment-based choices if player has special items
            if (player.equips.weapon == "sword_basic")
            {
                story.choices.Add(new Choice
                {
                    text = "[검] 무기를 휘두르며 위협한다",
                    stat = "STR",
                    baseChance = 70,
                    successRewards = new List<Reward> { new Reward { type = "exp", value = 15 } },
                    failPenalties = new List<Reward> { new Reward { type = "hp", value = -5 } }
                });
            }
            
            return story;
        }
        
        class StoryTemplate
        {
            public string text;
            public string location;
            public List<ChoiceTemplate> choices;
        }
        
        class ChoiceTemplate
        {
            public string text;
            public string stat;
            public int successExp;
            public int successGold;
            public int successHp;
            public int successMp;
            public int successFame;
            public int successInfamy;
            public string successItem;
            public int failHp;
            public int failGold;
            public int failInfamy;
            public int failMp;
            public int failExp;
        }
    }
}