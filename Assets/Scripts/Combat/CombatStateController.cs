// Version: v259 - P0 치명 버그 ?�정 (?�투 ?�태 관�?강화)
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace Sproject
{
    /// <summary>
    /// ?�투 ?�태 관리자 - P0-03, P0-04 문제 ?�결
    /// </summary>
    public class CombatStateController : MonoBehaviour
    {
        public enum CombatPhase
        {
            None,
            Placement,    // 카드 배치 ?�계
            Resolving,    // ?�투 ?�결 �?(?�금)
            Result,       // 결과 ?�시
            Reward        // 보상 ?�면
        }
        
        public CombatPhase CurrentPhase { get; private set; } = CombatPhase.None;
        
        private CardCombatUI combatUI;
        private CardCombatSystem combatSystem;
        
        // UI 참조
        private GameObject resultPanel;
        private GameObject rewardPanel;
        
        void Awake()
        {
            combatUI = FindFirstObjectByType<CardCombatUI>();
            combatSystem = FindFirstObjectByType<CardCombatSystem>();
        }
        
        public void StartCombat()
        {
            CurrentPhase = CombatPhase.Placement;
            UnlockInteraction();
            Debug.Log("[CombatState] Phase: PLACEMENT");
        }
        
        public void StartResolving()
        {
            CurrentPhase = CombatPhase.Resolving;
            LockInteraction();
            Debug.Log("[CombatState] Phase: RESOLVING (Locked)");
        }
        
        public void ShowResult(bool victory)
        {
            CurrentPhase = CombatPhase.Result;
            Debug.Log($"[CombatState] Phase: RESULT - Victory: {victory}");
            
            // P0-04 ?�정: 결과 ?�면 ?�시
            StartCoroutine(ShowResultScreen(victory));
        }
        
        // P0-03 ?�정: ?�호?�용 ?�금/?�제
        void LockInteraction()
        {
            // SlotManager ?�금
            if (SlotManager.Instance != null)
            {
                SlotManager.Instance.SetLocked(true);
            }
            
            // 모든 카드 ?�호?�용 비활?�화
            var cards = FindObjectsByType<CardView>(FindObjectsSortMode.None);
            foreach (var card in cards)
            {
                if (card.canvasGroup != null)
                {
                    card.canvasGroup.interactable = false;
                    card.canvasGroup.blocksRaycasts = false;
                }
            }
            
            // 모든 버튼 비활?�화
            if (combatUI != null)
            {
                if (combatUI.endTurnButton != null) combatUI.endTurnButton.interactable = false;
                if (combatUI.resetButton != null) combatUI.resetButton.interactable = false;
                if (combatUI.escapeButton != null) combatUI.escapeButton.interactable = false;
            }
            
            Debug.Log("[CombatState] Interaction LOCKED");
        }
        
        void UnlockInteraction()
        {
            // SlotManager ?�금 ?�제
            if (SlotManager.Instance != null)
            {
                SlotManager.Instance.SetLocked(false);
            }
            
            // 카드 ?�호?�용 복원
            var cards = FindObjectsByType<CardView>(FindObjectsSortMode.None);
            foreach (var card in cards)
            {
                if (card.canvasGroup != null && !card.IsInSlot)
                {
                    card.canvasGroup.interactable = true;
                    card.canvasGroup.blocksRaycasts = true;
                }
            }
            
            // 버튼 ?�태 복원 (?�투 종료가 ?�닌 경우�?
            if (combatUI != null && CurrentPhase == CombatPhase.Placement)
            {
                if (combatUI.resetButton != null) combatUI.resetButton.interactable = true;
                if (combatUI.escapeButton != null) combatUI.escapeButton.interactable = true;
                // BATTLE 버튼?� ValidateBattleButton?�서 관�?            }
            
            Debug.Log("[CombatState] Interaction UNLOCKED");
        }
        
        // P0-04 ?�정: ?�투 결과 ?�면
        IEnumerator ShowResultScreen(bool victory)
        {
            yield return new WaitForSeconds(0.5f);
            
            // 결과 ?�널 ?�성
            CreateResultPanel(victory);
            
            // 3�????�동?�로 보상 ?�면?�로
            yield return new WaitForSeconds(3f);
            
            if (resultPanel != null)
                Destroy(resultPanel);
            
            if (victory)
            {
                ShowRewardScreen();
            }
            else
            {
                // ?�배 ??바로 ?�토리로 복�?
                ReturnToStory();
            }
        }
        
        void CreateResultPanel(bool victory)
        {
            var canvas = GetCanvas();
            
            resultPanel = new GameObject("ResultPanel");
            resultPanel.transform.SetParent(canvas.transform, false);
            
            var rect = resultPanel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            // 반투�?배경
            var bg = resultPanel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.8f);
            
            // 결과 ?�스??            var textObj = new GameObject("ResultText");
            textObj.transform.SetParent(resultPanel.transform, false);
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 72;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = victory ? Color.yellow : Color.red;
            text.text = victory ? "VICTORY!" : "DEFEAT";
            
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            // ?�계 ?�시
            if (combatSystem != null)
            {
                var statsObj = new GameObject("Stats");
                statsObj.transform.SetParent(resultPanel.transform, false);
                
                var stats = statsObj.AddComponent<Text>();
                stats.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                stats.fontSize = 24;
                stats.alignment = TextAnchor.MiddleCenter;
                stats.color = Color.white;
                
                int turnCount = combatSystem.currentTurn + 1;
                stats.text = $"\nTurns: {turnCount}\nPlayer HP: {combatSystem.player.HP}";
                
                var statsRect = statsObj.GetComponent<RectTransform>();
                statsRect.anchorMin = new Vector2(0, 0.2f);
                statsRect.anchorMax = new Vector2(1, 0.4f);
                statsRect.offsetMin = Vector2.zero;
                statsRect.offsetMax = Vector2.zero;
            }
        }
        
        void ShowRewardScreen()
        {
            CurrentPhase = CombatPhase.Reward;
            
            var canvas = GetCanvas();
            
            rewardPanel = new GameObject("RewardPanel");
            rewardPanel.transform.SetParent(canvas.transform, false);
            
            var rect = rewardPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.25f, 0.25f);
            rect.anchorMax = new Vector2(0.75f, 0.75f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            var bg = rewardPanel.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            
            // 보상 ?�용
            if (combatSystem != null && combatSystem.currentMonster != null)
            {
                var monster = combatSystem.currentMonster;
                
                // ?�?��?
                CreateRewardText(rewardPanel, "REWARDS", 32, new Vector2(0, 0.7f), new Vector2(1, 0.9f), Color.yellow);
                
                // 보상 목록 (줄바�??�함)
                string rewardText = $"Experience: +{monster.exp}\n\n" +
                                   $"Gold: +{monster.gold}\n\n" +
                                   $"Items: Coming soon...";
                
                CreateRewardText(rewardPanel, rewardText, 20, new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.65f), Color.white);
                
                // 계속 버튼
                var buttonObj = new GameObject("ContinueButton");
                buttonObj.transform.SetParent(rewardPanel.transform, false);
                
                var btnRect = buttonObj.AddComponent<RectTransform>();
                btnRect.anchorMin = new Vector2(0.35f, 0.05f);
                btnRect.anchorMax = new Vector2(0.65f, 0.15f);
                btnRect.offsetMin = Vector2.zero;
                btnRect.offsetMax = Vector2.zero;
                
                var btnImg = buttonObj.AddComponent<Image>();
                btnImg.color = new Color(0.2f, 0.5f, 0.2f);
                
                var button = buttonObj.AddComponent<Button>();
                button.onClick.AddListener(() => {
                    Destroy(rewardPanel);
                    ReturnToStory();
                });
                
                CreateRewardText(buttonObj, "Continue", 18, Vector2.zero, Vector2.one, Color.white);
            }
        }
        
        void CreateRewardText(GameObject parent, string text, int fontSize, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(parent.transform, false);
            
            var textComp = textObj.AddComponent<Text>();
            textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComp.text = text;
            textComp.fontSize = fontSize;
            textComp.color = color;
            textComp.alignment = TextAnchor.MiddleCenter;
            
            var rect = textObj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        
        void ReturnToStory()
        {
            Debug.Log("[CombatState] Returning to story...");
            
            CurrentPhase = CombatPhase.None;
            
            // Game.cs??OnCombatComplete ?�출
            var game = FindFirstObjectByType<Game>();
            if (game != null)
            {
                game.OnCombatComplete();
            }
            
            // ?�투 UI ?�기�?            if (combatUI != null)
            {
                combatUI.ShowCombatPanel(false);
            }
        }
        
        GameObject GetCanvas()
        {
            var canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                canvas = new GameObject("Canvas");
                var canvasComp = canvas.AddComponent<Canvas>();
                canvasComp.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasComp.sortingOrder = 100;
                canvas.AddComponent<CanvasScaler>();
                canvas.AddComponent<GraphicRaycaster>();
            }
            return canvas;
        }
        
        // P0-05 ?�정: �??�레???�효??검�?        void Update()
        {
            if (CurrentPhase == CombatPhase.Placement && combatUI != null)
            {
                ValidateBattleButton();
            }
        }
        
        void ValidateBattleButton()
        {
            if (combatUI.endTurnButton == null) return;
            
            bool shouldEnable = SlotManager.Instance != null && SlotManager.Instance.AreAllPlayerSlotsFilled();
            
            if (combatUI.endTurnButton.interactable != shouldEnable)
            {
                combatUI.endTurnButton.interactable = shouldEnable;
                
                var btnText = combatUI.endTurnButton.GetComponentInChildren<Text>();
                if (btnText != null)
                {
                    if (shouldEnable)
                    {
                        btnText.text = "BATTLE";
                        btnText.color = Color.white;
                    }
                    else
                    {
                        int placed = SlotManager.Instance?.GetPlacedCardCount(SlotType.Player) ?? 0;
                        btnText.text = $"Place {3 - placed} more";
                        btnText.color = new Color(0.7f, 0.7f, 0.7f);
                    }
                }
            }
        }
    }
}
}