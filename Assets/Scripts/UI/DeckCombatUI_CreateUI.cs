// Version: v139 - Restored Critical Zone and 3 Card Battle
using UnityEngine;
using UnityEngine.UI;

namespace Sproject
{
    public partial class DeckCombatUI : MonoBehaviour
    {
        void CreateCombatUIElements()
        {
            Debug.Log("[DeckCombatUI] Creating combat UI elements - v139 restored");
            
            var canvas = UIHelper.GetCanvas();
            if (canvas == null)
            {
                Debug.LogError("[DeckCombatUI] Failed to get canvas!");
                return;
            }
            
            // v93 - First try to find existing CombatPanel prefab in scene
            combatPanel = GameObject.Find("CombatPanel");
            if (combatPanel != null)
            {
                Debug.Log("[DeckCombatUI] Found existing CombatPanel, reusing it");
                // Ensure it's active
                combatPanel.SetActive(true);
            }
            else
            {
                Debug.Log("[DeckCombatUI] Creating new CombatPanel");
                // Create new if not found
                combatPanel = UIHelper.CreatePanel(canvas, "CombatPanel");
                combatPanel.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            }
            
            // v52 - Initialize slot arrays
            if (playerSlots == null || playerSlots.Length != 3)
                playerSlots = new Transform[3];
            if (monsterSlots == null || monsterSlots.Length != 3)
                monsterSlots = new Transform[3];
            
            // Create result panel first if needed
            if (resultPanel == null)
            {
                resultPanel = UIHelper.CreatePanel(combatPanel, "ResultPanel");
                var resultRect = resultPanel.GetComponent<RectTransform>();
                resultRect.anchorMin = new Vector2(0.25f, 0.3f);
                resultRect.anchorMax = new Vector2(0.75f, 0.7f);
                
                var titleObj = UIHelper.CreateText(resultPanel.transform, "ResultTitle", "전투 결과", 
                    32, new Vector2(0.5f, 0.8f), Color.white);
                titleObj.alignment = TextAnchor.MiddleCenter;
                titleObj.fontStyle = FontStyle.Bold;
                
                resultDetailsText = UIHelper.CreateText(resultPanel.transform, "ResultDetails", "", 
                    18, new Vector2(0.5f, 0.5f), Color.white);
                resultDetailsText.alignment = TextAnchor.MiddleCenter;
                
                resultPanel.SetActive(false);
            }
            
            // Create continue button in result panel
            if (continueButton == null && resultPanel != null)
            {
                // v127 - Fixed to use ContinueBattle instead of EndCombat
                var btnObj = UIHelper.CreateButton(resultPanel.transform, "ContinueButton", "계속하기", 
                    new Vector2(0.5f, 0.2f), () => ContinueBattle());
                
                var btnRect = btnObj.GetComponent<RectTransform>();
                btnRect.sizeDelta = new Vector2(150, 50);
                
                continueButton = btnObj.GetComponent<Button>();
                Debug.Log("[DeckCombatUI] Created continue button");
            }
            
            // v75 - Create HP bars at the top (adjusted)
            if (playerHPBar == null)
            {
                var hpContainer = new GameObject("PlayerHPBar", typeof(RectTransform));
                hpContainer.transform.SetParent(combatPanel.transform, false);
                
                var hpRect = hpContainer.GetComponent<RectTransform>();
                hpRect.anchorMin = new Vector2(0.05f, 0.91f);
                hpRect.anchorMax = new Vector2(0.35f, 0.96f);
                hpRect.offsetMin = Vector2.zero;
                hpRect.offsetMax = Vector2.zero;
                
                playerHPBar = hpContainer.AddComponent<Slider>();
                playerHPBar.fillRect = CreateFillImage(hpContainer.transform, Color.green);
                playerHPBar.interactable = false;
                
                // Create HP text
                var hpTextObj = new GameObject("HPText", typeof(RectTransform));
                hpTextObj.transform.SetParent(hpContainer.transform, false);
                var hpTextRect = hpTextObj.GetComponent<RectTransform>();
                hpTextRect.anchorMin = Vector2.zero;
                hpTextRect.anchorMax = Vector2.one;
                
                var hpText = hpTextObj.AddComponent<Text>();
                hpText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                hpText.text = "20/20";
                hpText.alignment = TextAnchor.MiddleCenter;
                hpText.color = Color.white;
            }
            
            if (monsterHPBar == null)
            {
                var hpContainer = new GameObject("MonsterHPBar", typeof(RectTransform));
                hpContainer.transform.SetParent(combatPanel.transform, false);
                
                var hpRect = hpContainer.GetComponent<RectTransform>();
                hpRect.anchorMin = new Vector2(0.65f, 0.91f);
                hpRect.anchorMax = new Vector2(0.95f, 0.96f);
                hpRect.offsetMin = Vector2.zero;
                hpRect.offsetMax = Vector2.zero;
                
                monsterHPBar = hpContainer.AddComponent<Slider>();
                monsterHPBar.fillRect = CreateFillImage(hpContainer.transform, Color.red);
                monsterHPBar.interactable = false;
                
                // Create HP text
                var hpTextObj = new GameObject("HPText", typeof(RectTransform));
                hpTextObj.transform.SetParent(hpContainer.transform, false);
                var hpTextRect = hpTextObj.GetComponent<RectTransform>();
                hpTextRect.anchorMin = Vector2.zero;
                hpTextRect.anchorMax = Vector2.one;
                
                var hpText2 = hpTextObj.AddComponent<Text>();
                hpText2.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                hpText2.text = "20/20";
                hpText2.alignment = TextAnchor.MiddleCenter;
                hpText2.color = Color.white;
            }
            
            // v145 - CRITICAL ZONE REMOVED (사용자 요청)
            
            // v139 - Create 3 CARD SLOTS (for player card placement)
            for (int i = 0; i < 3; i++)
            {
                var cardSlot = new GameObject($"CardSlot{i}", typeof(RectTransform));
                cardSlot.transform.SetParent(combatPanel.transform, false);
                
                var slotRect = cardSlot.GetComponent<RectTransform>();
                float xPos = 0.25f + (i * 0.25f);  // 0.25, 0.50, 0.75
                slotRect.anchorMin = new Vector2(xPos - 0.08f, 0.26f);
                slotRect.anchorMax = new Vector2(xPos + 0.08f, 0.42f);
                slotRect.offsetMin = Vector2.zero;
                slotRect.offsetMax = Vector2.zero;
                
                var slotImage = cardSlot.AddComponent<Image>();
                slotImage.color = new Color(0.4f, 0.4f, 0.5f, 0.6f);
                
                // Add Card text placeholder
                var cardText = UIHelper.CreateText(cardSlot.transform, "CardText", "Card", 
                    14, new Vector2(0.5f, 0.5f), Color.white);
                cardText.alignment = TextAnchor.MiddleCenter;
                
                // Slot number
                var slotNum = UIHelper.CreateText(cardSlot.transform, "SlotNum", $"P{i + 1}", 
                    10, new Vector2(0.5f, 0.9f), Color.cyan);
                slotNum.alignment = TextAnchor.UpperCenter;
                
                if (playerSlots != null && i < playerSlots.Length)
                    playerSlots[i] = cardSlot.transform;
            }
            
            // v75 - Create monster placement slots (adjusted spacing)
            for (int i = 0; i < 3; i++)
            {
                if (monsterSlots[i] == null)
                {
                    var slotObj = new GameObject($"MonsterSlot{i}", typeof(RectTransform));
                    slotObj.transform.SetParent(combatPanel.transform, false);
                    
                    var slotRect = slotObj.GetComponent<RectTransform>();
                    float xPos = 0.25f + (i * 0.25f);  // 0.25, 0.50, 0.75
                    slotRect.anchorMin = new Vector2(xPos - 0.06f, 0.67f);
                    slotRect.anchorMax = new Vector2(xPos + 0.06f, 0.84f);
                    slotRect.offsetMin = Vector2.zero;
                    slotRect.offsetMax = Vector2.zero;
                    
                    var slotImage = slotObj.AddComponent<Image>();
                    slotImage.color = new Color(0.4f, 0.2f, 0.2f, 0.3f);
                    
                    var slotLabel = UIHelper.CreateText(slotObj.transform, "SlotLabel", $"M{i + 1}", 
                        12, new Vector2(0.5f, 0.95f), new Color(1f, 0.8f, 0.8f, 0.8f));
                    slotLabel.alignment = TextAnchor.UpperCenter;
                    
                    monsterSlots[i] = slotObj.transform;
                }
            }
            
            // v75 - Create combat log (better positioning)
            if (logText == null)
            {
                var logObj = new GameObject("CombatLog", typeof(RectTransform));
                logObj.transform.SetParent(combatPanel.transform, false);
                
                var logRect = logObj.GetComponent<RectTransform>();
                logRect.anchorMin = new Vector2(0.15f, 0.53f);
                logRect.anchorMax = new Vector2(0.85f, 0.65f);
                logRect.offsetMin = Vector2.zero;
                logRect.offsetMax = Vector2.zero;
                
                var logBg = logObj.AddComponent<Image>();
                logBg.color = new Color(0, 0, 0, 0.5f);
                
                var scrollView = new GameObject("ScrollView", typeof(RectTransform));
                scrollView.transform.SetParent(logObj.transform, false);
                var scrollRect = scrollView.AddComponent<ScrollRect>();
                logScrollRect = scrollRect;
                
                var scrollRectTrans = scrollView.GetComponent<RectTransform>();
                scrollRectTrans.anchorMin = Vector2.zero;
                scrollRectTrans.anchorMax = Vector2.one;
                scrollRectTrans.offsetMin = new Vector2(10, 10);
                scrollRectTrans.offsetMax = new Vector2(-10, -10);
                
                // Viewport
                var viewport = new GameObject("Viewport", typeof(RectTransform));
                viewport.transform.SetParent(scrollView.transform, false);
                viewport.AddComponent<RectMask2D>();
                
                var viewportRect = viewport.GetComponent<RectTransform>();
                viewportRect.anchorMin = Vector2.zero;
                viewportRect.anchorMax = Vector2.one;
                viewportRect.offsetMin = Vector2.zero;
                viewportRect.offsetMax = Vector2.zero;
                
                // Content
                var content = new GameObject("Content", typeof(RectTransform));
                content.transform.SetParent(viewport.transform, false);
                
                var contentRect = content.GetComponent<RectTransform>();
                contentRect.anchorMin = new Vector2(0, 1);
                contentRect.anchorMax = new Vector2(1, 1);
                contentRect.pivot = new Vector2(0.5f, 1);
                contentRect.sizeDelta = new Vector2(0, 100);
                
                logText = content.AddComponent<Text>();
                logText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                logText.fontSize = 12;
                logText.color = Color.white;
                logText.supportRichText = true;
                logText.horizontalOverflow = HorizontalWrapMode.Wrap;
                
                var fitter = content.AddComponent<ContentSizeFitter>();
                fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                
                scrollRect.viewport = viewportRect;
                scrollRect.content = contentRect;
                scrollRect.vertical = true;
                scrollRect.horizontal = false;
            }
            
            // v75 - Create player placement slots (adjusted)
            for (int i = 0; i < 3; i++)
            {
                if (playerSlots[i] == null)
                {
                    var slotObj = new GameObject($"PlayerSlot{i}", typeof(RectTransform));
                    slotObj.transform.SetParent(combatPanel.transform, false);
                    
                    var slotRect = slotObj.GetComponent<RectTransform>();
                    float xPos = 0.25f + (i * 0.25f);  // 0.25, 0.50, 0.75
                    slotRect.anchorMin = new Vector2(xPos - 0.06f, 0.34f);
                    slotRect.anchorMax = new Vector2(xPos + 0.06f, 0.51f);
                    slotRect.offsetMin = Vector2.zero;
                    slotRect.offsetMax = Vector2.zero;
                    
                    var slotImage = slotObj.AddComponent<Image>();
                    slotImage.color = new Color(0.2f, 0.4f, 0.2f, 0.3f);
                    
                    var slotLabel = UIHelper.CreateText(slotObj.transform, "SlotLabel", $"P{i + 1}", 
                        12, new Vector2(0.5f, 0.95f), new Color(0.8f, 1f, 0.8f, 0.8f));
                    slotLabel.alignment = TextAnchor.UpperCenter;
                    
                    playerSlots[i] = slotObj.transform;
                }
            }
            
            // v123 - Card hand container for fan layout (centered at bottom)
            if (cardHandContainer == null)
            {
                var handObj = new GameObject("CardHandContainer", typeof(RectTransform));
                handObj.transform.SetParent(combatPanel.transform, false);
                
                var handRect = handObj.GetComponent<RectTransform>();
                // v123 - Center at bottom of screen for fan layout
                handRect.anchorMin = new Vector2(0.5f, 0.05f);
                handRect.anchorMax = new Vector2(0.5f, 0.05f);
                handRect.pivot = new Vector2(0.5f, 0.5f);
                handRect.anchoredPosition = new Vector2(0, 100);  // 100 pixels up from bottom
                handRect.sizeDelta = new Vector2(800, 200);  // Container size
                
                // v123 - NO LAYOUT GROUP! Cards will be positioned manually for fan layout
                // HorizontalLayoutGroup was causing the left alignment issue
                
                cardHandContainer = handObj.transform;
            }
            
            // v74 - Create small button panel (right bottom)
            var buttonPanel = combatPanel.transform.Find("ButtonPanel");
            if (buttonPanel == null)
            {
                var btnPanelObj = new GameObject("ButtonPanel", typeof(RectTransform));
                btnPanelObj.transform.SetParent(combatPanel.transform, false);
                var btnPanelRect = btnPanelObj.GetComponent<RectTransform>();
                btnPanelRect.anchorMin = new Vector2(0.72f, 0.03f);
                btnPanelRect.anchorMax = new Vector2(0.97f, 0.09f);
                buttonPanel = btnPanelObj.transform;
            }
            
            // Create small buttons
            if (resetButton == null)
            {
                var btnObj = UIHelper.CreateButton(buttonPanel, "ResetButton", "초기화", 
                    Vector2.zero, () => ResetPlacement());
                resetButton = btnObj.GetComponent<Button>();
            }
            
            if (confirmButton == null)
            {
                var btnObj = UIHelper.CreateButton(buttonPanel, "ConfirmButton", "턴 종료", 
                    Vector2.zero, () => ConfirmPlacement());
                confirmButton = btnObj.GetComponent<Button>();
            }
            
            if (quickBattleButton == null)
            {
                var btnObj = UIHelper.CreateButton(buttonPanel, "QuickBattleButton", "빠른진행", 
                    Vector2.zero, () => QuickBattle());
                quickBattleButton = btnObj.GetComponent<Button>();
            }
            
            // Position buttons in panel
            if (resetButton != null)
            {
                resetButton.transform.SetParent(buttonPanel, false);
                var btnRect = resetButton.GetComponent<RectTransform>();
                btnRect.anchorMin = new Vector2(0, 0);
                btnRect.anchorMax = new Vector2(0.3f, 1);
                btnRect.offsetMin = Vector2.zero;
                btnRect.offsetMax = Vector2.zero;
                
                var btnText = resetButton.GetComponentInChildren<Text>();
                if (btnText != null)
                {
                    btnText.fontSize = 12;
                }
            }
            
            if (confirmButton != null)
            {
                confirmButton.transform.SetParent(buttonPanel, false);
                var btnRect = confirmButton.GetComponent<RectTransform>();
                btnRect.anchorMin = new Vector2(0.35f, 0);
                btnRect.anchorMax = new Vector2(0.65f, 1);
                btnRect.offsetMin = Vector2.zero;
                btnRect.offsetMax = Vector2.zero;
                
                var btnText = confirmButton.GetComponentInChildren<Text>();
                if (btnText != null)
                {
                    btnText.fontSize = 12;
                    btnText.fontStyle = FontStyle.Bold;
                }
            }
            
            if (quickBattleButton != null)
            {
                quickBattleButton.transform.SetParent(buttonPanel, false);
                var btnRect = quickBattleButton.GetComponent<RectTransform>();
                btnRect.anchorMin = new Vector2(0.7f, 0);
                btnRect.anchorMax = new Vector2(1f, 1);
                btnRect.offsetMin = Vector2.zero;
                btnRect.offsetMax = Vector2.zero;
                
                var btnText = quickBattleButton.GetComponentInChildren<Text>();
                if (btnText != null)
                {
                    btnText.fontSize = 12;
                }
            }
            
            // Create info texts
            if (placementTimerText == null)
            {
                placementTimerText = UIHelper.CreateText(combatPanel.transform, "PlacementTimer", "배치 시간: 10.0초",
                    14, new Vector2(0.5f, 0.87f), Color.yellow);
                placementTimerText.alignment = TextAnchor.MiddleCenter;
                placementTimerText.gameObject.SetActive(false);
            }
            
            if (placedCardsInfoText == null)
            {
                placedCardsInfoText = UIHelper.CreateText(combatPanel.transform, "PlacedCardsInfo", 
                    "배치된 카드: 없음", 
                    12, new Vector2(0.5f, 0.31f), Color.white);
                placedCardsInfoText.alignment = TextAnchor.MiddleCenter;
            }
            
            if (handInfoText == null)
            {
                handInfoText = UIHelper.CreateText(combatPanel.transform, "HandInfo", 
                    "손패: 0/0장", 
                    13, new Vector2(0.08f, 0.11f), Color.cyan);
                handInfoText.alignment = TextAnchor.MiddleLeft;
            }
            
            if (carryOverText == null)
            {
                carryOverText = UIHelper.CreateText(combatPanel.transform, "CarryOverText", 
                    "다음 턴: 0장", 
                    13, new Vector2(0.92f, 0.11f), Color.green);
                carryOverText.alignment = TextAnchor.MiddleRight;
                carryOverText.gameObject.SetActive(false);
            }
            
            // Create text displays
            if (monsterNameText == null)
            {
                var monsterText = UIHelper.CreateText(combatPanel.transform, "MonsterName", "Monster", 
                    18, new Vector2(0.5f, 0.85f), Color.yellow);
                monsterText.alignment = TextAnchor.MiddleCenter;
            }
            
            if (turnText == null)
            {
                turnText = UIHelper.CreateText(combatPanel.transform, "TurnText", "Turn 1", 
                    14, new Vector2(0.06f, 0.87f), Color.white);
                turnText.alignment = TextAnchor.MiddleLeft;
            }
            
            if (phaseText == null)
            {
                phaseText = UIHelper.CreateText(combatPanel.transform, "PhaseText", "Phase", 
                    14, new Vector2(0.94f, 0.87f), Color.cyan);
                phaseText.alignment = TextAnchor.MiddleRight;
            }
        }
        
        RectTransform CreateFillImage(Transform parent, Color color)
        {
            var fillContainer = new GameObject("FillArea", typeof(RectTransform));
            fillContainer.transform.SetParent(parent, false);
            var fillContainerRect = fillContainer.GetComponent<RectTransform>();
            fillContainerRect.anchorMin = Vector2.zero;
            fillContainerRect.anchorMax = Vector2.one;
            fillContainerRect.sizeDelta = Vector2.zero;
            
            var fill = new GameObject("Fill", typeof(RectTransform));
            fill.transform.SetParent(fillContainer.transform, false);
            var fillImage = fill.AddComponent<Image>();
            fillImage.color = color;
            
            var fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            
            return fillRect;
        }
    }
}
