// Version: v245 - Combat Quick Fixes
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    /// <summary>
    /// ?ÑÌà¨ ??Í∏¥Í∏â Î≤ÑÍ∑∏ ?òÏ†ï
    /// ChatGPT ?ºÎìúÎ∞?Î∞òÏòÅ
    /// </summary>
    public class CombatQuickFix : MonoBehaviour
    {
        private static CombatQuickFix instance;
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OnSceneLoaded()
        {
            if (SceneManager.GetActiveScene().name == "CombatScene")
            {
                Debug.Log("[QuickFix] Applying combat scene fixes");
                
                // ?∏Ïä§?¥Ïä§ ?ùÏÑ±
                if (!instance)
                {
                    var go = new GameObject("_CombatQuickFix");
                    instance = go.AddComponent<CombatQuickFix>();
                }
            }
        }
        
        void Start()
        {
            StartCoroutine(ApplyFixes());
        }
        
        IEnumerator ApplyFixes()
        {
            Debug.Log("[QuickFix] Starting fixes...");
            
            // 1. ?òÏù¥?úÏù∏ ?®Í≥ºÎ°?Îπ??îÎ©¥ ?¥Í≤∞
            CreateLoadingOverlay();
            
            yield return new WaitForSeconds(0.2f);
            
            // 2. HUD ?çÏä§??Í≤πÏπ® ?òÏ†ï
            FixOverlappingHUD();
            
            // 3. Î≥¥ÏÉÅ ?çÏä§???ÑÏñ¥?∞Í∏∞ ?òÏ†ï
            FixRewardTextSpacing();
            
            // 4. Î≤ÑÌäº Í∞Ä?ÖÏÑ± Í∞úÏÑ†
            ImproveButtonContrast();
            
            // 5. ?ÑÌà¨ Í∑úÏπô ?àÎÇ¥ Ï∂îÍ?
            ShowCombatRules();
            
            // ?òÏù¥?úÏïÑ??            yield return FadeOutOverlay();
            
            Debug.Log("[QuickFix] All fixes applied!");
        }
        
        void CreateLoadingOverlay()
        {
            var canvas = GameObject.Find("CombatUICanvas") ?? GameObject.Find("Canvas");
            if (!canvas) return;
            
            var overlay = new GameObject("LoadingOverlay");
            overlay.transform.SetParent(canvas.transform, false);
            
            var rect = overlay.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var img = overlay.AddComponent<Image>();
            img.color = new Color(0.1f, 0.1f, 0.15f, 1f); // ?¥Îëê??Î∞∞Í≤Ω
            
            // Î°úÎî© ?çÏä§??            var textObj = new GameObject("LoadingText");
            textObj.transform.SetParent(overlay.transform, false);
            
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.5f, 0.5f);
            textRect.anchorMax = new Vector2(0.5f, 0.5f);
            textRect.sizeDelta = new Vector2(400, 100);
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = "?ÑÌà¨ Ï§ÄÎπÑÏ§ë...";
            text.fontSize = 32;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            
            overlay.name = "LoadingOverlay"; // ?òÏ§ë??Ï∞æÍ∏∞ ?ÑÌï¥
        }
        
        IEnumerator FadeOutOverlay()
        {
            var overlay = GameObject.Find("LoadingOverlay");
            if (!overlay) yield break;
            
            var img = overlay.GetComponent<Image>();
            if (!img) yield break;
            
            float duration = 0.5f;
            float elapsed = 0;
            Color color = img.color;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1, 0, elapsed / duration);
                color.a = alpha;
                img.color = color;
                
                // ?çÏä§?∏ÎèÑ ?òÏù¥??                var text = overlay.GetComponentInChildren<Text>();
                if (text)
                {
                    var textColor = text.color;
                    textColor.a = alpha;
                    text.color = textColor;
                }
                
                yield return null;
            }
            
            Destroy(overlay);
        }
        
        void FixOverlappingHUD()
        {
            // TopBar???çÏä§??Í∞ÑÍ≤© Ï°∞Ï†ï
            var topBar = GameObject.Find("TopBar");
            if (!topBar) return;
            
            var texts = topBar.GetComponentsInChildren<Text>();
            foreach (var text in texts)
            {
                // ?∞Ìä∏ ?¨Í∏∞ Ï°∞Ï†ï
                if (text.text.Contains("HP"))
                {
                    text.fontSize = Mathf.Min(text.fontSize, 20);
                    
                    // ?ÑÏπò Ï°∞Ï†ï
                    var rect = text.GetComponent<RectTransform>();
                    if (text.text.Contains("Player"))
                    {
                        rect.anchorMin = new Vector2(0.05f, 0.3f);
                        rect.anchorMax = new Vector2(0.3f, 0.7f);
                    }
                    else if (text.text.Contains("HP:"))
                    {
                        rect.anchorMin = new Vector2(0.7f, 0.3f);
                        rect.anchorMax = new Vector2(0.95f, 0.7f);
                    }
                }
            }
        }
        
        void FixRewardTextSpacing()
        {
            // Î™®Îì† ?çÏä§?∏Ïóê??Î∂ôÏñ¥?àÎäî ?ÑÏù¥???¥Î¶Ñ ?òÏ†ï
            var texts = FindObjectsByType<Text>(FindObjectsSortMode.None);
            foreach (var text in texts)
            {
                if (text.text.Contains("+") && !text.text.Contains(" + "))
                {
                    text.text = text.text.Replace("+", " + ");
                }
                
                // PotiRope ??Potion, Rope
                if (text.text.Contains("Poti"))
                {
                    text.text = text.text.Replace("PotiRope", "Potion, Rope");
                }
            }
        }
        
        void ImproveButtonContrast()
        {
            // Î™®Îì† Î≤ÑÌäº Ï∞æÍ∏∞
            var buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);
            foreach (var button in buttons)
            {
                var img = button.GetComponent<Image>();
                if (img)
                {
                    // Î≤ÑÌäº Î∞∞Í≤Ω????Î∞ùÍ≤å
                    var color = img.color;
                    color.r = Mathf.Max(color.r, 0.3f);
                    color.g = Mathf.Max(color.g, 0.3f);
                    color.b = Mathf.Max(color.b, 0.4f);
                    img.color = color;
                    
                    // ?∏Î≤Ñ ?®Í≥º Í∞ïÌôî
                    var colors = button.colors;
                    colors.highlightedColor = new Color(0.5f, 0.5f, 0.6f, 1f);
                    colors.pressedColor = new Color(0.6f, 0.6f, 0.7f, 1f);
                    colors.selectedColor = new Color(0.4f, 0.4f, 0.5f, 1f);
                    button.colors = colors;
                }
                
                // ?çÏä§??Í∞Ä?ÖÏÑ± Í∞úÏÑ†
                var buttonText = button.GetComponentInChildren<Text>();
                if (buttonText)
                {
                    buttonText.color = Color.white;
                    buttonText.fontSize = Mathf.Max(buttonText.fontSize, 16);
                    
                    // ?∏Í≥Ω??Ï∂îÍ?
                    var outline = buttonText.gameObject.GetComponent<Outline>() ?? 
                                 buttonText.gameObject.AddComponent<Outline>();
                    outline.effectColor = Color.black;
                    outline.effectDistance = new Vector2(1, -1);
                }
                
                // ?ïÎ•† ?çÏä§???ÑÏπò ?òÏ†ï
                if (button.name.Contains("Choice") || button.transform.parent.name.Contains("Choice"))
                {
                    var percentTexts = button.GetComponentsInChildren<Text>();
                    foreach (var pText in percentTexts)
                    {
                        if (pText.text.Contains("%"))
                        {
                            // Î≤ÑÌäº ?¥Î?Î°??¥Îèô
                            var pRect = pText.GetComponent<RectTransform>();
                            pRect.anchorMin = new Vector2(0.7f, 0.3f);
                            pRect.anchorMax = new Vector2(0.95f, 0.7f);
                            pRect.anchoredPosition = Vector2.zero;
                        }
                    }
                }
            }
        }
        
        void ShowCombatRules()
        {
            var canvas = GameObject.Find("CombatUICanvas") ?? GameObject.Find("Canvas");
            if (!canvas) return;
            
            // ?ÑÌà¨ Í∑úÏπô ?®ÎÑê ?ùÏÑ±
            var rulePanel = new GameObject("CombatRulePanel");
            rulePanel.transform.SetParent(canvas.transform, false);
            
            var rect = rulePanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.7f, 0.65f);
            rect.anchorMax = new Vector2(0.98f, 0.85f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var bg = rulePanel.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);
            
            // ?åÎëêÎ¶?            var border = new GameObject("Border");
            border.transform.SetParent(rulePanel.transform, false);
            var borderImg = border.AddComponent<Image>();
            borderImg.color = new Color(0.8f, 0.7f, 0.2f, 1f); // ?©Í∏à??            
            var borderRect = border.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.sizeDelta = new Vector2(4, 4);
            borderRect.anchoredPosition = Vector2.zero;
            
            var borderOutline = border.AddComponent<Outline>();
            borderOutline.effectColor = Color.black;
            borderOutline.effectDistance = new Vector2(2, -2);
            
            border.transform.SetAsFirstSibling();
            
            // Í∑úÏπô ?çÏä§??            var textObj = new GameObject("RuleText");
            textObj.transform.SetParent(rulePanel.transform, false);
            
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.05f, 0.05f);
            textRect.anchorMax = new Vector2(0.95f, 0.95f);
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = "?îÔ∏è ?ÑÌà¨ Í∑úÏπô\n" +
                       "??Ïπ¥Îìú 3?•ÏùÑ ?¨Î°Ø??Î∞∞Ïπò\n" +
                       "?????¨Î¶¨?∞Ïª¨ Ï°? 2Î∞??∞Î?ÏßÄ\n" +
                       "???´Ïûê??1,2,3?ºÎ°ú Îπ†Î•∏ Î∞∞Ïπò";
            text.fontSize = 14;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;
            
            // 5Ï¥????êÎèô ?¨ÎùºÏß?            StartCoroutine(FadeOutPanel(rulePanel, 5f));
        }
        
        IEnumerator FadeOutPanel(GameObject panel, float delay)
        {
            yield return new WaitForSeconds(delay);
            
            var img = panel.GetComponent<Image>();
            var texts = panel.GetComponentsInChildren<Text>();
            
            float duration = 1f;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1, 0, elapsed / duration);
                
                if (img)
                {
                    var color = img.color;
                    color.a = alpha * 0.9f;
                    img.color = color;
                }
                
                foreach (var text in texts)
                {
                    if (text)
                    {
                        var color = text.color;
                        color.a = alpha;
                        text.color = color;
                    }
                }
                
                yield return null;
            }
            
            Destroy(panel);
        }
        
        void Update()
        {
            // ESCÎ°??ÑÏ?Îß??§Ïãú Î≥¥Í∏∞
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                var existing = GameObject.Find("CombatRulePanel");
                if (!existing)
                {
                    ShowCombatRules();
                }
            }
        }
    }
}