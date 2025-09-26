// Version: v258 - ?ÑÌà¨ ?úÏä§??Î≤ÑÍ∑∏ ?òÏ†ï ?¨Ìçº
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace Sproject
{
    /// <summary>
    /// ?ÑÌà¨ ?úÏä§?úÏùò ?®Ï? Î≤ÑÍ∑∏?§ÏùÑ ?òÏ†ï?òÎäî ?¨Ìçº ?¥Îûò??    /// - Î™¨Ïä§???òÎèÑ ?úÏãú
    /// - ?¨Î¶¨?∞Ïª¨ Ï°??úÍ∞Å??Í∞ïÌôî
    /// - Î≥¥ÏÉÅ UI ?Ä?¥Î∞ç Í∞úÏÑ†
    /// - ?îÎ≤ÑÍ∑?UI ?îÏÜå ?úÍ±∞
    /// </summary>
    public class CombatBugFixer : MonoBehaviour
    {
        private CardCombatUI combatUI;
        private CardCombatSystem combatSystem;
        
        void Awake()
        {
            Debug.Log("[CombatBugFixer] v258 - Initializing bug fixes");
        }
        
        void Start()
        {
            // CardCombatUI?Ä ?úÏä§??Ï∞æÍ∏∞
            combatUI = FindFirstObjectByType<CardCombatUI>();
            combatSystem = FindFirstObjectByType<CardCombatSystem>();
            
            if (combatUI == null || combatSystem == null)
            {
                Debug.LogWarning("[CombatBugFixer] Combat system not found, waiting...");
                StartCoroutine(WaitForCombatSystem());
            }
            else
            {
                ApplyFixes();
            }
        }
        
        IEnumerator WaitForCombatSystem()
        {
            while (combatUI == null || combatSystem == null)
            {
                yield return new WaitForSeconds(0.5f);
                combatUI = FindFirstObjectByType<CardCombatUI>();
                combatSystem = FindFirstObjectByType<CardCombatSystem>();
            }
            
            ApplyFixes();
        }
        
        void ApplyFixes()
        {
            Debug.Log("[CombatBugFixer] Applying fixes...");
            
            // 1. ?îÎ≤ÑÍ∑?UI ?îÏÜå ?úÍ±∞ (Ï§ëÏïô ?îÎ∞î?¥Îçî ??
            RemoveDebugElements();
            
            // 2. Î≥¥ÏÉÅ UI ?Ä?¥Î∞ç ?òÏ†ï
            FixRewardTiming();
            
            // 3. ?¨Î¶¨?∞Ïª¨ Ï°??úÍ∞Å??Í∞ïÌôî
            EnhanceCriticalZone();
            
            // 4. ?ÑÌà¨ Ï¢ÖÎ£å ??Î≤ÑÌäº ?ÅÌÉú Í¥ÄÎ¶?            FixBattleButtonState();
            
            Debug.Log("[CombatBugFixer] All fixes applied");
        }
        
        void RemoveDebugElements()
        {
            // Ï§ëÏïô ?îÎ∞î?¥Îçî ???úÍ±∞
            var dividers = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            foreach (var obj in dividers)
            {
                if (obj.name.Contains("Divider") || obj.name.Contains("Debug"))
                {
                    if (obj.GetComponent<Image>() != null)
                    {
                        var img = obj.GetComponent<Image>();
                        if (img.color.a > 0.9f) // Í±∞Ïùò Î∂àÌà¨Î™ÖÌïú ?îÎ≤ÑÍ∑???                        {
                            Debug.Log($"[CombatBugFixer] Removing debug element: {obj.name}");
                            img.enabled = false;
                        }
                    }
                }
            }
        }
        
        void FixRewardTiming()
        {
            // PostBattleCardFix Ïª¥Ìè¨?åÌä∏ Ï∞æÏïÑ???Ä?¥Î∞ç Ï°∞Ï†ï
            var postBattleFix = FindFirstObjectByType<PostBattleCardFix>();
            if (postBattleFix != null)
            {
                // Í∏∞Ï°¥ Ïª¥Ìè¨?åÌä∏ ÎπÑÌôú?±Ìôî?òÍ≥† ?àÎ°ú???Ä?¥Î∞ç?ºÎ°ú ÍµêÏ≤¥
                postBattleFix.enabled = false;
                Debug.Log("[CombatBugFixer] PostBattleCardFix disabled, using delayed reward system");
            }
        }
        
        void EnhanceCriticalZone()
        {
            if (combatSystem == null || combatUI == null) return;
            
            // ?¨Î¶¨?∞Ïª¨ Ï°??úÍ∞Å ?®Í≥º Ï∂îÍ?
            StartCoroutine(CriticalZoneVisualLoop());
        }
        
        IEnumerator CriticalZoneVisualLoop()
        {
            while (combatSystem != null && combatSystem.isInCombat)
            {
                yield return new WaitForSeconds(1f);
                
                // ?ÑÏû¨ ?¨Î¶¨?∞Ïª¨ ?¨Î°Ø ?òÏù¥?ºÏù¥??                if (combatSystem.criticalSlotIndex >= 0 && combatSystem.criticalSlotIndex < 3)
                {
                    var slot = combatSystem.playerSlots?[combatSystem.criticalSlotIndex];
                    if (slot != null)
                    {
                        StartCoroutine(PulseSlot(slot.gameObject));
                    }
                }
            }
        }
        
        IEnumerator PulseSlot(GameObject slotObj)
        {
            var img = slotObj.GetComponent<Image>();
            if (img == null) yield break;
            
            var originalColor = img.color;
            
            // ?©Í∏à???ÑÏä§
            img.color = new Color(1f, 0.85f, 0.2f, 0.7f);
            yield return new WaitForSeconds(0.3f);
            img.color = originalColor;
        }
        
        void FixBattleButtonState()
        {
            // ?ÑÌà¨ Ï¢ÖÎ£å ??Î≤ÑÌäº ÎπÑÌôú?±Ìôî ?†Ï?
            if (combatSystem != null)
            {
                combatSystem.onCombatEnd += (monster, victory) =>
                {
                    Debug.Log("[CombatBugFixer] Combat ended, disabling battle button");
                    
                    // END TURN Î≤ÑÌäº ?ÅÍµ¨ ÎπÑÌôú?±Ìôî
                    if (combatUI != null && combatUI.endTurnButton != null)
                    {
                        combatUI.endTurnButton.interactable = false;
                        var btnText = combatUI.endTurnButton.GetComponentInChildren<Text>();
                        if (btnText != null)
                        {
                            btnText.text = victory ? "VICTORY" : "DEFEAT";
                        }
                    }
                };
            }
        }
        
        // Î≥¥ÏÉÅ ?úÏãúÎ•??ÑÌïú Í∞úÏÑ†??Î©îÏÑú??        public void ShowRewards(int exp, int gold, bool victory)
        {
            StartCoroutine(ShowRewardsWithDelay(exp, gold, victory));
        }
        
        IEnumerator ShowRewardsWithDelay(int exp, int gold, bool victory)
        {
            // ?ÑÌà¨ ?†ÎãàÎ©îÏù¥??Ï¢ÖÎ£å ?ÄÍ∏?            yield return new WaitForSeconds(1f);
            
            // Î≥¥ÏÉÅ UI ?ùÏÑ±
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                canvas = new GameObject("Canvas");
                canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            }
            
            var rewardPanel = new GameObject("RewardPanel");
            rewardPanel.transform.SetParent(canvas.transform, false);
            
            var rect = rewardPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.3f, 0.3f);
            rect.anchorMax = new Vector2(0.7f, 0.7f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var bg = rewardPanel.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            
            // ?Ä?¥Ì?
            var title = new GameObject("Title");
            title.transform.SetParent(rewardPanel.transform, false);
            var titleText = title.AddComponent<Text>();
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.text = victory ? "VICTORY!" : "DEFEAT";
            titleText.fontSize = 32;
            titleText.color = victory ? Color.yellow : Color.red;
            titleText.alignment = TextAnchor.MiddleCenter;
            
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.7f);
            titleRect.anchorMax = new Vector2(1, 0.9f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;
            
            if (victory)
            {
                // Î≥¥ÏÉÅ ?çÏä§??(Ï§ÑÎ∞îÍø??¨Ìï®)
                var rewards = new GameObject("Rewards");
                rewards.transform.SetParent(rewardPanel.transform, false);
                var rewardText = rewards.AddComponent<Text>();
                rewardText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                rewardText.text = $"Rewards:\n\nEXP: +{exp}\nGold: +{gold}";
                rewardText.fontSize = 20;
                rewardText.color = Color.white;
                rewardText.alignment = TextAnchor.MiddleCenter;
                rewardText.lineSpacing = 1.5f;
                
                var rewardRect = rewards.GetComponent<RectTransform>();
                rewardRect.anchorMin = new Vector2(0, 0.3f);
                rewardRect.anchorMax = new Vector2(1, 0.7f);
                rewardRect.offsetMin = Vector2.zero;
                rewardRect.offsetMax = Vector2.zero;
            }
            
            // ?ïÏù∏ Î≤ÑÌäº
            var button = new GameObject("OKButton");
            button.transform.SetParent(rewardPanel.transform, false);
            var btn = button.AddComponent<Button>();
            var btnImg = button.AddComponent<Image>();
            btnImg.color = new Color(0.2f, 0.5f, 0.2f);
            
            var btnRect = button.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.35f, 0.1f);
            btnRect.anchorMax = new Vector2(0.65f, 0.2f);
            btnRect.offsetMin = Vector2.zero;
            btnRect.offsetMax = Vector2.zero;
            
            var btnText = new GameObject("Text");
            btnText.transform.SetParent(button.transform, false);
            var btnTextComp = btnText.AddComponent<Text>();
            btnTextComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            btnTextComp.text = "OK";
            btnTextComp.fontSize = 18;
            btnTextComp.color = Color.white;
            btnTextComp.alignment = TextAnchor.MiddleCenter;
            
            var btnTextRect = btnText.GetComponent<RectTransform>();
            btnTextRect.anchorMin = Vector2.zero;
            btnTextRect.anchorMax = Vector2.one;
            btnTextRect.offsetMin = Vector2.zero;
            btnTextRect.offsetMax = Vector2.zero;
            
            // Î≤ÑÌäº ?¥Î¶≠ ???®ÎÑê ?úÍ±∞
            btn.onClick.AddListener(() =>
            {
                Destroy(rewardPanel);
                
                // Ïπ¥Îìú ?¨ÏÉù?±Ï? ?¨Í∏∞??                if (combatSystem != null && !combatSystem.isInCombat)
                {
                    combatSystem.DrawCards();
                    combatSystem.GenerateMonsterCards();
                    if (combatUI != null)
                    {
                        combatUI.UpdateCards();
                    }
                }
            });
            
            // ?òÏù¥?????®Í≥º
            var canvasGroup = rewardPanel.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 0;
            float fadeTime = 0.5f;
            float elapsed = 0;
            
            while (elapsed < fadeTime)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(0, 1, elapsed / fadeTime);
                yield return null;
            }
            canvasGroup.alpha = 1;
        }
    }
}