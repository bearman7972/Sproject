// Version: v85 - Simple Card Creator
using UnityEngine;
using UnityEngine.UI;

public class SimpleCardCreator : MonoBehaviour
{
    void OnGUI()
    {
        if (GUI.Button(new Rect(10, 10, 200, 50), "Create Cards Now"))
        {
            CreateCards();
        }
    }
    
    void CreateCards()
    {
        Debug.Log("[v85] Creating cards manually");
        
        var canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("Canvas not found!");
            return;
        }
        
        // Find combat panel
        var combatPanel = canvas.transform.Find("CombatPanel");
        if (combatPanel == null)
        {
            Debug.Log("CombatPanel not found, looking for alternatives");
            
            // Try to find any panel with cards
            foreach (Transform child in canvas.transform)
            {
                if (child.name.Contains("Combat") || child.name.Contains("Battle"))
                {
                    combatPanel = child;
                    break;
                }
            }
        }
        
        if (combatPanel == null)
        {
            Debug.Log("Creating new panel");
            var panel = new GameObject("TestCardPanel");
            panel.transform.SetParent(canvas.transform, false);
            
            var image = panel.AddComponent<Image>();
            image.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            
            combatPanel = panel.transform;
        }
        
        // Create card container
        var container = new GameObject("CardContainer");
        container.transform.SetParent(combatPanel, false);
        
        var containerRect = container.GetComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0.1f, 0.1f);
        containerRect.anchorMax = new Vector2(0.9f, 0.4f);
        
        var layout = container.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 10;
        layout.childAlignment = TextAnchor.MiddleCenter;
        
        // Create 5 cards
        for (int i = 0; i < 5; i++)
        {
            var card = new GameObject($"Card_{i}");
            card.transform.SetParent(container.transform, false);
            
            var cardImage = card.AddComponent<Image>();
            cardImage.color = Color.HSVToRGB(i * 0.2f, 0.7f, 0.8f);
            
            var cardRect = card.GetComponent<RectTransform>();
            cardRect.sizeDelta = new Vector2(100, 140);
            
            var layoutElement = card.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 100;
            layoutElement.preferredHeight = 140;
            
            // Add text
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(card.transform, false);
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = $"CARD {i+1}\n\nATK: {5+i}\nDEF: {3+i}";
            text.fontSize = 14;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            
            // Add button
            var button = card.AddComponent<Button>();
            int index = i;
            button.onClick.AddListener(() => {
                Debug.Log($"Card {index + 1} clicked!");
                cardImage.color = Color.green;
            });
        }
        
        Debug.Log("Cards created successfully!");
    }
}