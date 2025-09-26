// Version: v3-no-overlap
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    public class FeedbackSystem : MonoBehaviour
    {
        public static FeedbackSystem Instance { get; private set; }
        
        // Screen effects
        private Image screenFlash;
        private Image screenFade;
        private Text floatingTextPrefab;
        
        // Track active floating texts to prevent overlap
        private List<Vector2> activeTextPositions = new List<Vector2>();
        private int floatingTextCount = 0;
        
        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            SetupScreenEffects();
        }
        
        void SetupScreenEffects()
        {
            var canvas = GameObject.Find("Canvas");
            if (canvas == null) return;
            
            // Screen flash overlay
            var flashGO = new GameObject("ScreenFlash", typeof(RectTransform));
            flashGO.transform.SetParent(canvas.transform, false);
            screenFlash = flashGO.AddComponent<Image>();
            screenFlash.color = Color.clear;
            var flashRect = flashGO.GetComponent<RectTransform>();
            flashRect.anchorMin = Vector2.zero;
            flashRect.anchorMax = Vector2.one;
            flashRect.offsetMin = Vector2.zero;
            flashRect.offsetMax = Vector2.zero;
            flashGO.SetActive(true);
            
            // Screen fade overlay
            var fadeGO = new GameObject("ScreenFade", typeof(RectTransform));
            fadeGO.transform.SetParent(canvas.transform, false);
            screenFade = fadeGO.AddComponent<Image>();
            screenFade.color = Color.clear;
            var fadeRect = fadeGO.GetComponent<RectTransform>();
            fadeRect.anchorMin = Vector2.zero;
            fadeRect.anchorMax = Vector2.one;
            fadeRect.offsetMin = Vector2.zero;
            fadeRect.offsetMax = Vector2.zero;
            fadeGO.SetActive(true);
        }
        
        // Screen flash for damage/success
        public void FlashScreen(Color color, float duration = 0.2f)
        {
            StartCoroutine(FlashCoroutine(color, duration));
        }
        
        IEnumerator FlashCoroutine(Color color, float duration)
        {
            if (screenFlash == null) yield break;
            
            screenFlash.color = color;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(0.5f, 0, elapsed / duration);
                color.a = alpha;
                screenFlash.color = color;
                yield return null;
            }
            
            screenFlash.color = Color.clear;
        }
        
        // Screen shake for impact
        public void ShakeScreen(float intensity = 5f, float duration = 0.3f)
        {
            StartCoroutine(ShakeCoroutine(intensity, duration));
        }
        
        IEnumerator ShakeCoroutine(float intensity, float duration)
        {
            var canvas = GameObject.Find("Canvas");
            if (canvas == null) yield break;
            
            Vector3 originalPos = canvas.transform.position;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float strength = Mathf.Lerp(intensity, 0, elapsed / duration);
                canvas.transform.position = originalPos + (Vector3)Random.insideUnitCircle * strength;
                yield return null;
            }
            
            canvas.transform.position = originalPos;
        }
        
        // Floating text for damage/rewards with no overlap
        public void ShowFloatingText(string text, Vector3 worldPos, Color color, float size = 24)
        {
            if (!gameObject.activeInHierarchy)
            {
                Debug.LogWarning($"[FeedbackSystem] Cannot show floating text - GameObject inactive: {text}");
                return;
            }
            StartCoroutine(FloatingTextCoroutine(text, worldPos, color, size));
        }
        
        IEnumerator FloatingTextCoroutine(string text, Vector3 worldPos, Color color, float size)
        {
            var canvas = GameObject.Find("Canvas");
            if (canvas == null) yield break;
            
            // v249 - 텍스트 정리
            text = text.Trim();
            
            var textGO = new GameObject("FloatingText", typeof(RectTransform));
            textGO.transform.SetParent(canvas.transform, false);
            var txt = textGO.AddComponent<Text>();
            txt.text = text;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = (int)size;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.supportRichText = true;
            
            // Add outline for better visibility
            var outline = textGO.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(2, -2);
            
            var rect = textGO.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(400, 60);
            
            // v249 - 더 나은 위치 계산
            Vector2 screenPos;
            if (worldPos == Vector3.zero)
            {
                // Center of screen with better offset
                float screenCenterX = Screen.width / 2f;
                float screenCenterY = Screen.height / 2f + 100; // 상단으로 이동
                
                // 랜덤 오프셋으로 겹침 방지
                float randomX = UnityEngine.Random.Range(-150f, 150f);
                float randomY = UnityEngine.Random.Range(-50f, 50f);
                
                screenPos = new Vector2(screenCenterX + randomX, screenCenterY + randomY);
            }
            else
            {
                screenPos = Camera.main.WorldToScreenPoint(worldPos);
            }
            
            rect.position = screenPos;
            
            // v249 - 더 빠른 애니메이션
            float duration = 1.2f;  // 줄임
            float elapsed = 0;
            Vector2 startPos = rect.position;
            
            while (elapsed < duration && textGO != null)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / duration;
                
                // 안전 체크
                if (rect == null || txt == null)
                {
                    if (textGO != null) Destroy(textGO);
                    yield break;
                }
                
                // 더 빠른 상승
                float moveY = Mathf.Lerp(0, 120, progress);
                rect.position = startPos + Vector2.up * moveY;
                
                // 더 빠른 페이드
                if (progress > 0.5f)  // 50% 지점부터 페이드
                {
                    float fadeProgress = (progress - 0.5f) * 2f;
                    color.a = Mathf.Lerp(1f, 0f, fadeProgress);
                    txt.color = color;
                }
                
                // 스케일 애니메이션 제거 (성능)
                
                yield return null;
            }
            
            // 확실한 제거
            if (textGO != null)
            {
                Destroy(textGO);
            }
        }
        
        // Success feedback
        public void ShowSuccess(string message = "Success!")
        {
            FlashScreen(Color.green, 0.3f);
            ShowFloatingText(message, Vector3.zero, Color.green, 30);
            // Play success sound
        }
        
        // Failure feedback
        public void ShowFailure(string message = "Failed!")
        {
            FlashScreen(Color.red, 0.3f);
            ShakeScreen(3f, 0.2f);
            ShowFloatingText(message, Vector3.zero, Color.red, 30);
            // Play failure sound
        }
        
        // Damage feedback
        public void ShowDamage(int amount)
        {
            FlashScreen(Color.red, 0.2f);
            ShakeScreen(5f, 0.3f);
            ShowFloatingText($"-{amount} HP", Vector3.zero, Color.red, 28);
        }
        
        // Reward feedback - Staggered display
        public void ShowReward(string rewardType, int amount)
        {
            Color color = Color.yellow;
            string icon = "";
            string text = "";
            
            switch(rewardType.ToLower())
            {
                case "gold":
                    color = Color.yellow;
                    icon = "💰";
                    text = $"{icon} +{amount} Gold";
                    break;
                case "exp":
                    color = Color.cyan;
                    icon = "⭐";
                    text = $"{icon} +{amount} EXP";
                    break;
                case "hp":
                    color = Color.green;
                    icon = "❤️";
                    text = $"{icon} +{amount} HP";
                    break;
                case "mp":
                    color = new Color(0.5f, 0.5f, 1f);
                    icon = "💙";
                    text = $"{icon} +{amount} MP";
                    break;
                case "fame":
                    color = Color.white;
                    icon = "👑";
                    text = $"{icon} +{amount} Fame";
                    break;
                case "infamy":
                    color = Color.magenta;
                    icon = "💀";
                    text = $"{icon} +{amount} Infamy";
                    break;
                case "item":
                    color = new Color(1f, 0.5f, 0f);  // Orange
                    icon = "📦";
                    text = $"{icon} Item Acquired!";
                    break;
            }
            
            if (!string.IsNullOrEmpty(text))
            {
                // Add small delay between multiple rewards
                StartCoroutine(DelayedRewardDisplay(text, color, 24));
            }
        }
        
        IEnumerator DelayedRewardDisplay(string text, Color color, float size)
        {
            // Small random delay to stagger multiple rewards
            yield return new WaitForSeconds(Random.Range(0f, 0.2f));
            ShowFloatingText(text, Vector3.zero, color, size);
        }
        
        // Scene transition
        public void FadeToBlack(float duration = 1f)
        {
            if (!gameObject.activeInHierarchy)
            {
                Debug.LogWarning("[FeedbackSystem] Cannot fade - GameObject inactive");
                return;
            }
            StartCoroutine(FadeCoroutine(Color.black, duration, true));
        }
        
        public void FadeFromBlack(float duration = 1f)
        {
            if (!gameObject.activeInHierarchy)
            {
                Debug.LogWarning("[FeedbackSystem] Cannot fade - GameObject inactive");
                return;
            }
            StartCoroutine(FadeCoroutine(Color.black, duration, false));
        }
        
        IEnumerator FadeCoroutine(Color color, float duration, bool fadeIn)
        {
            if (screenFade == null) yield break;
            
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / duration;
                
                // Check if screenFade still exists
                if (screenFade == null) yield break;
                
                if (fadeIn)
                    color.a = progress;
                else
                    color.a = 1 - progress;
                
                screenFade.color = color;
                yield return null;
            }
            
            if (!fadeIn && screenFade != null)
                screenFade.color = Color.clear;
        }
        
        // Achievement popup
        public void ShowAchievement(string title, string description)
        {
            StartCoroutine(AchievementPopupCoroutine(title, description));
        }
        
        IEnumerator AchievementPopupCoroutine(string title, string description)
        {
            var canvas = GameObject.Find("Canvas");
            if (canvas == null) yield break;
            
            // Create achievement panel
            var achievementGO = new GameObject("AchievementPopup", typeof(RectTransform));
            achievementGO.transform.SetParent(canvas.transform, false);
            var panel = achievementGO.AddComponent<Image>();
            panel.color = new Color(0.1f, 0.1f, 0.2f, 0.95f);
            
            // Add border
            var border = new GameObject("Border", typeof(RectTransform));
            border.transform.SetParent(achievementGO.transform, false);
            var borderImg = border.AddComponent<Image>();
            borderImg.color = Color.yellow;
            var borderRect = border.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = new Vector2(-2, -2);
            borderRect.offsetMax = new Vector2(2, 2);
            border.transform.SetAsFirstSibling();
            
            var rect = achievementGO.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.7f, 0.85f);
            rect.anchorMax = new Vector2(1f, 0.95f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // Title
            var titleGO = new GameObject("Title", typeof(RectTransform));
            titleGO.transform.SetParent(achievementGO.transform, false);
            var titleText = titleGO.AddComponent<Text>();
            titleText.text = "🏆 " + title;
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 20;
            titleText.color = Color.yellow;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.fontStyle = FontStyle.Bold;
            
            var titleRect = titleGO.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.5f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;
            
            // Description
            var descGO = new GameObject("Description", typeof(RectTransform));
            descGO.transform.SetParent(achievementGO.transform, false);
            var descText = descGO.AddComponent<Text>();
            descText.text = description;
            descText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            descText.fontSize = 14;
            descText.color = Color.white;
            descText.alignment = TextAnchor.MiddleCenter;
            
            var descRect = descGO.GetComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0, 0);
            descRect.anchorMax = new Vector2(1, 0.5f);
            descRect.offsetMin = Vector2.zero;
            descRect.offsetMax = Vector2.zero;
            
            // Slide in animation
            Vector2 startPos = rect.anchoredPosition + new Vector2(400, 0);
            Vector2 endPos = rect.anchoredPosition;
            float slideDuration = 0.5f;
            float elapsed = 0;
            
            while (elapsed < slideDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / slideDuration;
                float easedT = 1f - Mathf.Pow(1f - t, 3f);  // Ease out cubic
                rect.anchoredPosition = Vector2.Lerp(startPos, endPos, easedT);
                yield return null;
            }
            
            // Wait
            yield return new WaitForSeconds(3f);
            
            // Slide out
            elapsed = 0;
            while (elapsed < slideDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / slideDuration;
                float easedT = Mathf.Pow(t, 3f);  // Ease in cubic
                rect.anchoredPosition = Vector2.Lerp(endPos, startPos, easedT);
                yield return null;
            }
            
            Destroy(achievementGO);
        }
    }
}