// Version: v32 - Tooltip System
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

namespace Sproject
{
    public class TooltipSystem : MonoBehaviour
    {
        private static TooltipSystem instance;
        public static TooltipSystem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<TooltipSystem>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject("TooltipSystem");
                        instance = go.AddComponent<TooltipSystem>();
                    }
                }
                return instance;
            }
        }
        
        [Header("Tooltip Panel")]
        [SerializeField] private GameObject tooltipPanel;
        [SerializeField] private RectTransform tooltipRect;
        
        [Header("Content Elements")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text rarityText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Text loreText;
        [SerializeField] private Image iconImage;
        [SerializeField] private GameObject effectsContainer;
        [SerializeField] private Text effectPrefab;
        
        [Header("Settings")]
        [SerializeField] private float fadeInTime = 0.2f;
        [SerializeField] private float fadeOutTime = 0.1f;
        [SerializeField] private Vector2 offset = new Vector2(10, -10);
        
        private CanvasGroup canvasGroup;
        private Coroutine fadeCoroutine;
        private bool isShowing = false;
        
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            
            InitializeTooltip();
        }
        
        // Generic tooltip methods for compatibility
        public void ShowTooltip(string text, Vector3 position)
        {
            titleText.text = "";
            rarityText.text = "";
            descriptionText.text = text;
            loreText.text = "";
            
            // Clear effects
            foreach (Transform child in effectsContainer.transform)
            {
                Destroy(child.gameObject);
            }
            
            Show((Vector2)position);
        }
        
        public void HideTooltip()
        {
            Hide();
        }
        
        void InitializeTooltip()
        {
            // Create tooltip UI if not exists
            if (tooltipPanel == null)
            {
                Canvas canvas = FindFirstObjectByType<Canvas>();
                if (canvas == null)
                {
                    GameObject canvasGO = new GameObject("TooltipCanvas");
                    canvas = canvasGO.AddComponent<Canvas>();
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    canvas.sortingOrder = 999;
                    canvasGO.AddComponent<CanvasScaler>();
                    canvasGO.AddComponent<GraphicRaycaster>();
                }
                
                // Create tooltip panel
                tooltipPanel = new GameObject("TooltipPanel");
                tooltipPanel.transform.SetParent(canvas.transform, false);
                tooltipRect = tooltipPanel.AddComponent<RectTransform>();
                
                // Setup panel
                tooltipRect.sizeDelta = new Vector2(320, 200);
                tooltipRect.pivot = new Vector2(0, 1);
                
                // Add background
                Image bg = tooltipPanel.AddComponent<Image>();
                bg.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);
                bg.sprite = Resources.Load<Sprite>("UI/panel_bg"); // Optional custom sprite
                
                // Add outline
                Outline outline = tooltipPanel.AddComponent<Outline>();
                outline.effectColor = new Color(0.8f, 0.7f, 0.3f, 1f);
                outline.effectDistance = new Vector2(2, 2);
                
                // Add canvas group for fading
                canvasGroup = tooltipPanel.AddComponent<CanvasGroup>();
                canvasGroup.alpha = 0;
                
                // Create content layout
                GameObject content = new GameObject("Content");
                content.transform.SetParent(tooltipPanel.transform, false);
                RectTransform contentRect = content.AddComponent<RectTransform>();
                contentRect.anchorMin = Vector2.zero;
                contentRect.anchorMax = Vector2.one;
                contentRect.offsetMin = new Vector2(15, 15);
                contentRect.offsetMax = new Vector2(-15, -15);
                
                VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
                layout.spacing = 8;
                layout.childForceExpandWidth = true;
                layout.childForceExpandHeight = false;
                
                // Title with icon
                GameObject titleRow = new GameObject("TitleRow");
                titleRow.transform.SetParent(content.transform, false);
                HorizontalLayoutGroup titleLayout = titleRow.AddComponent<HorizontalLayoutGroup>();
                titleLayout.spacing = 10;
                titleLayout.childForceExpandWidth = false;
                titleLayout.childForceExpandHeight = false;
                
                // Icon
                GameObject iconGO = new GameObject("Icon");
                iconGO.transform.SetParent(titleRow.transform, false);
                iconImage = iconGO.AddComponent<Image>();
                LayoutElement iconLayout = iconGO.AddComponent<LayoutElement>();
                iconLayout.preferredWidth = 32;
                iconLayout.preferredHeight = 32;
                
                // Title text
                GameObject titleGO = new GameObject("Title");
                titleGO.transform.SetParent(titleRow.transform, false);
                titleText = titleGO.AddComponent<Text>();
                titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                titleText.fontSize = 18;
                titleText.fontStyle = FontStyle.Bold;
                titleText.color = Color.white;
                
                // Rarity text
                GameObject rarityGO = new GameObject("Rarity");
                rarityGO.transform.SetParent(content.transform, false);
                rarityText = rarityGO.AddComponent<Text>();
                rarityText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                rarityText.fontSize = 14;
                rarityText.fontStyle = FontStyle.Italic;
                
                // Description
                GameObject descGO = new GameObject("Description");
                descGO.transform.SetParent(content.transform, false);
                descriptionText = descGO.AddComponent<Text>();
                descriptionText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                descriptionText.fontSize = 14;
                descriptionText.color = new Color(0.9f, 0.9f, 0.9f);
                
                // Effects container
                effectsContainer = new GameObject("Effects");
                effectsContainer.transform.SetParent(content.transform, false);
                VerticalLayoutGroup effectsLayout = effectsContainer.AddComponent<VerticalLayoutGroup>();
                effectsLayout.spacing = 4;
                
                // Lore text
                GameObject loreGO = new GameObject("Lore");
                loreGO.transform.SetParent(content.transform, false);
                loreText = loreGO.AddComponent<Text>();
                loreText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                loreText.fontSize = 12;
                loreText.fontStyle = FontStyle.Italic;
                loreText.color = new Color(0.7f, 0.7f, 0.6f);
                
                // Create effect text prefab
                GameObject effectPrefabGO = new GameObject("EffectPrefab");
                effectPrefabGO.transform.SetParent(transform, false);
                effectPrefab = effectPrefabGO.AddComponent<Text>();
                effectPrefab.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                effectPrefab.fontSize = 13;
                effectPrefab.color = new Color(0.3f, 0.8f, 0.3f);
                effectPrefabGO.SetActive(false);
            }
            
            tooltipPanel.SetActive(false);
        }
        
        public void ShowTrait(Trait trait, Vector2 position)
        {
            if (trait == null) return;
            
            // Set content
            titleText.text = $"{trait.icon} {trait.name}";
            
            // Set rarity color
            switch (trait.rarity)
            {
                case TraitRarity.Common:
                    rarityText.text = "일반";
                    rarityText.color = Color.gray;
                    break;
                case TraitRarity.Rare:
                    rarityText.text = "희귀";
                    rarityText.color = new Color(0.3f, 0.6f, 1f);
                    break;
                case TraitRarity.Epic:
                    rarityText.text = "영웅";
                    rarityText.color = new Color(0.7f, 0.3f, 1f);
                    break;
                case TraitRarity.Legendary:
                    rarityText.text = "전설";
                    rarityText.color = new Color(1f, 0.6f, 0.1f);
                    break;
            }
            
            descriptionText.text = trait.description;
            
            // Clear and add effects
            foreach (Transform child in effectsContainer.transform)
            {
                Destroy(child.gameObject);
            }
            
            foreach (var effect in trait.effects)
            {
                // Handle stat modifiers
                if (effect.statModifiers != null)
                {
                    foreach (var stat in effect.statModifiers)
                    {
                        GameObject effectGO = Instantiate(effectPrefab.gameObject, effectsContainer.transform);
                        effectGO.SetActive(true);
                        Text effectText = effectGO.GetComponent<Text>();
                        
                        string sign = stat.Value > 0 ? "+" : "";
                        string suffix = stat.Value < 10 ? "%" : ""; // Assume percentage if < 10
                        effectText.text = $"• {stat.Key} {sign}{stat.Value}{suffix}";
                    }
                }
                
                // Handle special effects
                if (effect.specialEffects != null)
                {
                    foreach (var special in effect.specialEffects)
                    {
                        GameObject effectGO = Instantiate(effectPrefab.gameObject, effectsContainer.transform);
                        effectGO.SetActive(true);
                        Text effectText = effectGO.GetComponent<Text>();
                        
                        float value = special.Value is float ? (float)special.Value : 0f;
                        effectText.text = $"• {GetSpecialEffectDescription(special.Key, value)}";
                    }
                }
            }
            
            loreText.text = $"\"{trait.lore}\"";
            
            // Show tooltip
            Show(position);
        }
        
        public void ShowCard(CombatCard card, Vector2 position)
        {
            if (card == null) return;
            
            // Set content
            titleText.text = $"{card.icon} {card.name}";
            rarityText.text = $"에너지: {card.energyCost}";
            rarityText.color = Color.yellow;
            
            descriptionText.text = card.description;
            
            // Clear and add card stats
            foreach (Transform child in effectsContainer.transform)
            {
                Destroy(child.gameObject);
            }
            
            if (card.damage > 0)
            {
                AddEffectText($"• 데미지: {card.damage}", Color.red);
            }
            
            if (card.defense > 0)
            {
                AddEffectText($"• 방어: {card.defense}", new Color(0.3f, 0.7f, 1f));
            }
            
            AddEffectText($"• 성공률: {(card.successRate * 100):F0}%", Color.white);
            
            foreach (var effect in card.effects)
            {
                string effectDesc = GetCardEffectDescription(effect);
                AddEffectText($"• {effectDesc}", new Color(0.8f, 0.8f, 0.3f));
            }
            
            loreText.text = "";
            
            // Show tooltip
            Show(position);
        }
        
        void AddEffectText(string text, Color color)
        {
            GameObject effectGO = Instantiate(effectPrefab.gameObject, effectsContainer.transform);
            effectGO.SetActive(true);
            Text effectText = effectGO.GetComponent<Text>();
            effectText.text = text;
            effectText.color = color;
        }
        
        string GetSpecialEffectDescription(string special, float value)
        {
            switch (special)
            {
                case "random_buff":
                    return "무작위 강화 효과";
                case "seal_card":
                    return $"적 카드 {value}장 봉인";
                case "copy_last_card":
                    return "마지막 카드 복사";
                case "death_timer":
                    return $"{value}턴 후 즉사 (해제 가능)";
                case "counter_on_defense":
                    return $"{value}% 확률로 반격";
                case "crit_after_evade":
                    return "회피 후 치명타 확정";
                case "dokkaebi_favor":
                    return "도깨비 호감도 증가";
                case "preview_enemy_card":
                    return $"적 카드 {value}장 미리보기";
                default:
                    return special;
            }
        }
        
        string GetCardEffectDescription(CardEffect effect)
        {
            string target = effect.target == "self" ? "자신" : effect.target == "enemy" ? "적" : "모두";
            
            switch (effect.type)
            {
                case "damage":
                    return $"{target}에게 {effect.value} 추가 피해";
                case "heal":
                    return $"{target} {effect.value} 회복";
                case "buff":
                    return $"{target} 강화 ({effect.duration}턴)";
                case "debuff":
                    return $"{target} 약화 ({effect.duration}턴)";
                case "seal":
                    return $"{target} 카드 봉인";
                default:
                    return effect.type;
            }
        }
        
        void Show(Vector2 position)
        {
            tooltipPanel.SetActive(true);
            
            // Position tooltip
            tooltipRect.position = position + offset;
            
            // Keep tooltip on screen
            Canvas.ForceUpdateCanvases();
            Vector2 tooltipSize = tooltipRect.sizeDelta;
            Vector2 screenSize = new Vector2(Screen.width, Screen.height);
            
            Vector2 adjustedPos = tooltipRect.position;
            
            if (adjustedPos.x + tooltipSize.x > screenSize.x)
            {
                adjustedPos.x = screenSize.x - tooltipSize.x - 10;
            }
            
            if (adjustedPos.y - tooltipSize.y < 0)
            {
                adjustedPos.y = tooltipSize.y + 10;
            }
            
            tooltipRect.position = adjustedPos;
            
            // Fade in
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            fadeCoroutine = StartCoroutine(FadeIn());
            isShowing = true;
        }
        
        public void Hide()
        {
            if (!isShowing) return;
            
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            fadeCoroutine = StartCoroutine(FadeOut());
            isShowing = false;
        }
        
        IEnumerator FadeIn()
        {
            float elapsed = 0;
            while (elapsed < fadeInTime)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(0, 1, elapsed / fadeInTime);
                yield return null;
            }
            canvasGroup.alpha = 1;
        }
        
        IEnumerator FadeOut()
        {
            float elapsed = 0;
            while (elapsed < fadeOutTime)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(1, 0, elapsed / fadeOutTime);
                yield return null;
            }
            canvasGroup.alpha = 0;
            tooltipPanel.SetActive(false);
        }
    }
    
    // Tooltip trigger component
    public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private TooltipType type;
        [SerializeField] private Trait trait;
        [SerializeField] private CombatCard card;
        [SerializeField] private float hoverDelay = 0.5f;
        
        private Coroutine hoverCoroutine;
        
        public enum TooltipType
        {
            Trait,
            Card,
            Custom
        }
        
        public void SetTrait(Trait t)
        {
            type = TooltipType.Trait;
            trait = t;
        }
        
        public void SetCard(CombatCard c)
        {
            type = TooltipType.Card;
            card = c;
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (hoverCoroutine != null)
            {
                StopCoroutine(hoverCoroutine);
            }
            hoverCoroutine = StartCoroutine(ShowAfterDelay(eventData.position));
        }
        
        public void OnPointerExit(PointerEventData eventData)
        {
            if (hoverCoroutine != null)
            {
                StopCoroutine(hoverCoroutine);
                hoverCoroutine = null;
            }
            TooltipSystem.Instance.Hide();
        }
        
        IEnumerator ShowAfterDelay(Vector2 position)
        {
            yield return new WaitForSeconds(hoverDelay);
            
            switch (type)
            {
                case TooltipType.Trait:
                    if (trait != null)
                        TooltipSystem.Instance.ShowTrait(trait, position);
                    break;
                case TooltipType.Card:
                    if (card != null)
                        TooltipSystem.Instance.ShowCard(card, position);
                    break;
            }
        }
    }
}