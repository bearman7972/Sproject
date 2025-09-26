// Version: v17-uitools
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Sproject
{
    public static class UIHelper
    {
        // Fantasy Wooden GUI sprites
        private static Sprite woodenButtonSprite;
        private static Sprite woodenButtonPressedSprite;
        private static Sprite woodenPanelSprite;
        private static Sprite woodenPanelLargeSprite;
        
        static UIHelper()
        {
            LoadFantasyWoodenGUI();
        }
        
        private static void LoadFantasyWoodenGUI()
        {
            // Load Fantasy Wooden GUI sprites
            woodenButtonSprite = Resources.Load<Sprite>("Fantasy Wooden GUI  Free/normal_ui_set A/TextBTN_Medium");
            if (woodenButtonSprite == null)
            {
                var tex = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Fantasy Wooden GUI  Free/normal_ui_set A/TextBTN_Medium.png");
                if (tex != null)
                {
                    woodenButtonSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 1, SpriteMeshType.Tight, new Vector4(20, 20, 20, 20));
                }
            }
            
            woodenButtonPressedSprite = Resources.Load<Sprite>("Fantasy Wooden GUI  Free/normal_ui_set A/TextBTN_Medium_Pressed");
            if (woodenButtonPressedSprite == null)
            {
                var tex = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Fantasy Wooden GUI  Free/normal_ui_set A/TextBTN_Medium_Pressed.png");
                if (tex != null)
                {
                    woodenButtonPressedSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 1, SpriteMeshType.Tight, new Vector4(20, 20, 20, 20));
                }
            }
            
            woodenPanelSprite = Resources.Load<Sprite>("Fantasy Wooden GUI  Free/normal_ui_set A/UI board Medium Set");
            if (woodenPanelSprite == null)
            {
                var tex = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Fantasy Wooden GUI  Free/normal_ui_set A/UI board Medium Set.png");
                if (tex != null)
                {
                    woodenPanelSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 1, SpriteMeshType.Tight, new Vector4(40, 40, 40, 40));
                }
            }
            
            woodenPanelLargeSprite = Resources.Load<Sprite>("Fantasy Wooden GUI  Free/normal_ui_set A/UI board Large Set");
            if (woodenPanelLargeSprite == null)
            {
                var tex = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Fantasy Wooden GUI  Free/normal_ui_set A/UI board Large Set.png");
                if (tex != null)
                {
                    woodenPanelLargeSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 1, SpriteMeshType.Tight, new Vector4(50, 50, 50, 50));
                }
            }
        }
        public static GameObject GetCanvas()
        {
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                canvas = new GameObject("Canvas");
                canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.AddComponent<CanvasScaler>();
                canvas.AddComponent<GraphicRaycaster>();
            }
            return canvas;
        }
        
        public static GameObject CreatePanel(GameObject parent, string name)
        {
            var panel = new GameObject(name, typeof(RectTransform));
            panel.transform.SetParent(parent.transform, false);
            
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var panelImage = panel.AddComponent<Image>();
            
            // Apply Fantasy Wooden GUI panel sprite if available
            if (woodenPanelSprite != null)
            {
                panelImage.sprite = woodenPanelSprite;
                panelImage.type = Image.Type.Sliced;
                panelImage.color = new Color(1f, 1f, 1f, 0.95f);
            }
            
            return panel;
        }
        
        public static GameObject CreateButton(Transform parent, string name, string text, Vector2 anchorPos, UnityEngine.Events.UnityAction onClick)
        {
            var buttonGO = new GameObject(name, typeof(RectTransform));
            buttonGO.transform.SetParent(parent, false);
            
            var rect = buttonGO.GetComponent<RectTransform>();
            // Use fixed position instead of anchor-based
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(200, 40);
            // Calculate Y position based on anchor position (0.5 = center, higher = up)
            float yPos = (anchorPos.y - 0.5f) * 600;
            rect.anchoredPosition = new Vector2(0, yPos);
            
            var button = buttonGO.AddComponent<Button>();
            var image = buttonGO.AddComponent<Image>();
            
            // Apply Fantasy Wooden GUI button sprite if available
            if (woodenButtonSprite != null)
            {
                image.sprite = woodenButtonSprite;
                image.type = Image.Type.Sliced;
                image.color = Color.white;
                
                // Set button transition sprites
                button.transition = Selectable.Transition.SpriteSwap;
                var spriteState = new SpriteState();
                if (woodenButtonPressedSprite != null)
                    spriteState.pressedSprite = woodenButtonPressedSprite;
                button.spriteState = spriteState;
            }
            else
            {
                image.color = new Color(0.2f, 0.2f, 0.25f, 0.95f);
            }
            button.targetGraphic = image;
            
            var textGO = new GameObject("Text", typeof(RectTransform));
            textGO.transform.SetParent(buttonGO.transform, false);
            
            var textComp = textGO.AddComponent<Text>();
            textComp.text = text;
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComp.fontSize = 16;
            textComp.color = Color.white;
            textComp.alignment = TextAnchor.MiddleCenter;
            
            var textRect = textGO.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            if (onClick != null)
                button.onClick.AddListener(onClick);
            
            return buttonGO;
        }
        
        public static Text CreateText(Transform parent, string name, string text, int fontSize, Vector2 anchorPos, Color color)
        {
            var textGO = new GameObject(name, typeof(RectTransform));
            textGO.transform.SetParent(parent, false);
            
            var rect = textGO.GetComponent<RectTransform>();
            // Use fixed position instead of anchor-based
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(400, 60);
            // Calculate Y position based on anchor position
            float yPos = (anchorPos.y - 0.5f) * 600;
            rect.anchoredPosition = new Vector2(0, yPos);
            
            var textComp = textGO.AddComponent<Text>();
            textComp.text = text;
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComp.fontSize = fontSize;
            textComp.color = color;
            textComp.alignment = TextAnchor.MiddleCenter;
            textComp.supportRichText = true;
            
            return textComp;
        }
        
        public static InputField CreateInputField(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            var inputGO = new GameObject(name, typeof(RectTransform));
            inputGO.transform.SetParent(parent, false);
            
            var rect = inputGO.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var image = inputGO.AddComponent<Image>();
            image.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            
            var inputField = inputGO.AddComponent<InputField>();
            
            // Create text child
            var textGO = new GameObject("Text", typeof(RectTransform));
            textGO.transform.SetParent(inputGO.transform, false);
            
            var textRect = textGO.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(10, 0);
            textRect.offsetMax = new Vector2(-10, 0);
            
            var text = textGO.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 14;
            text.color = Color.white;
            text.supportRichText = false;
            
            // Create placeholder
            var placeholderGO = new GameObject("Placeholder", typeof(RectTransform));
            placeholderGO.transform.SetParent(inputGO.transform, false);
            
            var placeholderRect = placeholderGO.GetComponent<RectTransform>();
            placeholderRect.anchorMin = Vector2.zero;
            placeholderRect.anchorMax = Vector2.one;
            placeholderRect.offsetMin = new Vector2(10, 0);
            placeholderRect.offsetMax = new Vector2(-10, 0);
            
            var placeholder = placeholderGO.AddComponent<Text>();
            placeholder.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            placeholder.fontSize = 14;
            placeholder.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            placeholder.text = "Enter text...";
            placeholder.supportRichText = false;
            
            inputField.textComponent = text;
            inputField.placeholder = placeholder;
            
            return inputField;
        }
        
        public static Dropdown CreateDropdown(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, List<string> options)
        {
            var dropdownGO = new GameObject(name, typeof(RectTransform));
            dropdownGO.transform.SetParent(parent, false);
            
            var rect = dropdownGO.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var image = dropdownGO.AddComponent<Image>();
            image.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            
            var dropdown = dropdownGO.AddComponent<Dropdown>();
            
            // Label
            var labelGO = new GameObject("Label", typeof(RectTransform));
            labelGO.transform.SetParent(dropdownGO.transform, false);
            
            var labelRect = labelGO.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(10, 0);
            labelRect.offsetMax = new Vector2(-25, 0);
            
            var label = labelGO.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 14;
            label.color = Color.white;
            
            // Arrow
            var arrowGO = new GameObject("Arrow", typeof(RectTransform));
            arrowGO.transform.SetParent(dropdownGO.transform, false);
            
            var arrowRect = arrowGO.GetComponent<RectTransform>();
            arrowRect.anchorMin = new Vector2(1, 0.5f);
            arrowRect.anchorMax = new Vector2(1, 0.5f);
            arrowRect.sizeDelta = new Vector2(20, 20);
            arrowRect.anchoredPosition = new Vector2(-15, 0);
            
            var arrow = arrowGO.AddComponent<Text>();
            arrow.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            arrow.fontSize = 14;
            arrow.color = Color.white;
            arrow.text = "▼";
            arrow.alignment = TextAnchor.MiddleCenter;
            
            // Template
            var templateGO = new GameObject("Template", typeof(RectTransform));
            templateGO.transform.SetParent(dropdownGO.transform, false);
            
            var templateRect = templateGO.GetComponent<RectTransform>();
            templateRect.anchorMin = new Vector2(0, 0);
            templateRect.anchorMax = new Vector2(1, 0);
            templateRect.pivot = new Vector2(0.5f, 1);
            templateRect.anchoredPosition = new Vector2(0, 2);
            templateRect.sizeDelta = new Vector2(0, 150);
            
            var scrollRect = templateGO.AddComponent<ScrollRect>();
            var templateImage = templateGO.AddComponent<Image>();
            templateImage.color = new Color(0.05f, 0.05f, 0.05f, 0.95f);
            
            // Viewport
            var viewportGO = new GameObject("Viewport", typeof(RectTransform));
            viewportGO.transform.SetParent(templateGO.transform, false);
            
            var viewportRect = viewportGO.GetComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.sizeDelta = Vector2.zero;
            viewportRect.pivot = new Vector2(0, 1);
            
            viewportGO.AddComponent<Mask>();
            viewportGO.AddComponent<Image>().color = Color.clear;
            
            // Content
            var contentGO = new GameObject("Content", typeof(RectTransform));
            contentGO.transform.SetParent(viewportGO.transform, false);
            
            var contentRect = contentGO.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(0, 28);
            
            // Item
            var itemGO = new GameObject("Item", typeof(RectTransform));
            itemGO.transform.SetParent(contentGO.transform, false);
            
            var itemRect = itemGO.GetComponent<RectTransform>();
            itemRect.anchorMin = new Vector2(0, 0.5f);
            itemRect.anchorMax = new Vector2(1, 0.5f);
            itemRect.sizeDelta = new Vector2(0, 20);
            
            var itemToggle = itemGO.AddComponent<Toggle>();
            
            // Item Background
            var itemBgGO = new GameObject("Item Background", typeof(RectTransform));
            itemBgGO.transform.SetParent(itemGO.transform, false);
            
            var itemBgRect = itemBgGO.GetComponent<RectTransform>();
            itemBgRect.anchorMin = Vector2.zero;
            itemBgRect.anchorMax = Vector2.one;
            itemBgRect.sizeDelta = Vector2.zero;
            
            var itemBg = itemBgGO.AddComponent<Image>();
            itemBg.color = Color.clear;
            
            // Item Checkmark
            var itemCheckGO = new GameObject("Item Checkmark", typeof(RectTransform));
            itemCheckGO.transform.SetParent(itemGO.transform, false);
            
            var itemCheckRect = itemCheckGO.GetComponent<RectTransform>();
            itemCheckRect.anchorMin = new Vector2(0, 0.5f);
            itemCheckRect.anchorMax = new Vector2(0, 0.5f);
            itemCheckRect.sizeDelta = new Vector2(20, 20);
            itemCheckRect.anchoredPosition = new Vector2(10, 0);
            
            var itemCheck = itemCheckGO.AddComponent<Image>();
            itemCheck.color = Color.white;
            
            // Item Label
            var itemLabelGO = new GameObject("Item Label", typeof(RectTransform));
            itemLabelGO.transform.SetParent(itemGO.transform, false);
            
            var itemLabelRect = itemLabelGO.GetComponent<RectTransform>();
            itemLabelRect.anchorMin = Vector2.zero;
            itemLabelRect.anchorMax = Vector2.one;
            itemLabelRect.offsetMin = new Vector2(20, 1);
            itemLabelRect.offsetMax = new Vector2(-10, -2);
            
            var itemLabel = itemLabelGO.AddComponent<Text>();
            itemLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            itemLabel.fontSize = 14;
            itemLabel.color = Color.white;
            
            // Setup components
            itemToggle.targetGraphic = itemBg;
            itemToggle.graphic = itemCheck;
            itemToggle.isOn = true;
            
            scrollRect.content = contentRect;
            scrollRect.viewport = viewportRect;
            
            dropdown.template = templateRect;
            dropdown.captionText = label;
            dropdown.itemText = itemLabel;
            
            // Add options
            dropdown.options.Clear();
            foreach(var option in options)
            {
                dropdown.options.Add(new Dropdown.OptionData(option));
            }
            
            dropdown.RefreshShownValue();
            templateGO.SetActive(false);
            
            return dropdown;
        }
        
        public static Slider CreateSlider(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, float minValue, float maxValue, float defaultValue)
        {
            var sliderGO = new GameObject(name, typeof(RectTransform));
            sliderGO.transform.SetParent(parent, false);
            
            var rect = sliderGO.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var slider = sliderGO.AddComponent<Slider>();
            
            // Background
            var bgGO = new GameObject("Background", typeof(RectTransform));
            bgGO.transform.SetParent(sliderGO.transform, false);
            
            var bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0, 0.25f);
            bgRect.anchorMax = new Vector2(1, 0.75f);
            bgRect.sizeDelta = Vector2.zero;
            
            var bgImage = bgGO.AddComponent<Image>();
            bgImage.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            
            // Fill Area
            var fillAreaGO = new GameObject("Fill Area", typeof(RectTransform));
            fillAreaGO.transform.SetParent(sliderGO.transform, false);
            
            var fillAreaRect = fillAreaGO.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = new Vector2(0, 0.25f);
            fillAreaRect.anchorMax = new Vector2(1, 0.75f);
            fillAreaRect.sizeDelta = new Vector2(-20, 0);
            fillAreaRect.anchoredPosition = new Vector2(-5, 0);
            
            // Fill
            var fillGO = new GameObject("Fill", typeof(RectTransform));
            fillGO.transform.SetParent(fillAreaGO.transform, false);
            
            var fillRect = fillGO.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0, 1);
            fillRect.sizeDelta = new Vector2(10, 0);
            
            var fillImage = fillGO.AddComponent<Image>();
            fillImage.color = new Color(0.3f, 0.6f, 0.9f, 1f);
            
            // Handle Slide Area
            var handleAreaGO = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleAreaGO.transform.SetParent(sliderGO.transform, false);
            
            var handleAreaRect = handleAreaGO.GetComponent<RectTransform>();
            handleAreaRect.anchorMin = Vector2.zero;
            handleAreaRect.anchorMax = Vector2.one;
            handleAreaRect.sizeDelta = new Vector2(-20, 0);
            
            // Handle
            var handleGO = new GameObject("Handle", typeof(RectTransform));
            handleGO.transform.SetParent(handleAreaGO.transform, false);
            
            var handleRect = handleGO.GetComponent<RectTransform>();
            handleRect.anchorMin = new Vector2(0, 0);
            handleRect.anchorMax = new Vector2(0, 1);
            handleRect.sizeDelta = new Vector2(20, 0);
            
            var handleImage = handleGO.AddComponent<Image>();
            handleImage.color = Color.white;
            
            // Setup slider
            slider.fillRect = fillRect;
            slider.handleRect = handleRect;
            slider.targetGraphic = handleImage;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = minValue;
            slider.maxValue = maxValue;
            slider.value = defaultValue;
            
            return slider;
        }
        
        public static Toggle CreateToggle(Transform parent, string name, Vector2 anchorPos, string labelText)
        {
            var toggleGO = new GameObject(name, typeof(RectTransform));
            toggleGO.transform.SetParent(parent, false);
            
            var rect = toggleGO.GetComponent<RectTransform>();
            rect.anchorMin = anchorPos - new Vector2(0.1f, 0.025f);
            rect.anchorMax = anchorPos + new Vector2(0.1f, 0.025f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var toggle = toggleGO.AddComponent<Toggle>();
            
            // Background
            var bgGO = new GameObject("Background", typeof(RectTransform));
            bgGO.transform.SetParent(toggleGO.transform, false);
            
            var bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0, 0.5f);
            bgRect.anchorMax = new Vector2(0, 0.5f);
            bgRect.sizeDelta = new Vector2(20, 20);
            bgRect.anchoredPosition = new Vector2(10, 0);
            
            var bgImage = bgGO.AddComponent<Image>();
            bgImage.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            
            // Checkmark
            var checkGO = new GameObject("Checkmark", typeof(RectTransform));
            checkGO.transform.SetParent(bgGO.transform, false);
            
            var checkRect = checkGO.GetComponent<RectTransform>();
            checkRect.anchorMin = Vector2.zero;
            checkRect.anchorMax = Vector2.one;
            checkRect.sizeDelta = new Vector2(-4, -4);
            checkRect.anchoredPosition = Vector2.zero;
            
            var checkImage = checkGO.AddComponent<Image>();
            checkImage.color = new Color(0.3f, 0.8f, 0.3f, 1f);
            
            // Label
            var labelGO = new GameObject("Label", typeof(RectTransform));
            labelGO.transform.SetParent(toggleGO.transform, false);
            
            var labelRect = labelGO.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0, 0);
            labelRect.anchorMax = new Vector2(1, 1);
            labelRect.offsetMin = new Vector2(35, 0);
            labelRect.offsetMax = Vector2.zero;
            
            var label = labelGO.AddComponent<Text>();
            label.text = labelText;
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 14;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleLeft;
            
            // Setup toggle
            toggle.targetGraphic = bgImage;
            toggle.graphic = checkImage;
            toggle.isOn = false;
            
            return toggle;
        }
    }
}