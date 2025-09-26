// Version: v260 - P0 Critical Bug Fixes Complete
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace Sproject
{
    /// <summary>
    /// 전투 상태 관리자 - P0 문제 완전 해결
    /// </summary>
    public class CombatStateController : MonoBehaviour
    {
        public enum CombatPhase
        {
            None,
            Placement,    // 카드 배치 단계
            Resolving,    // 전투 해결 중 (잠금)
            Result,       // 결과 표시
            Reward        // 보상 화면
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
            
            // P0-03 Fix: Show result screen flow
            StartCoroutine(ShowResultScreen(victory));
        }
        
        // P0-02 Fix: Complete interaction locking
        void LockInteraction()
        {
            // SlotManager 잠금
            if (SlotManager.Instance != null)
            {
                SlotManager.Instance.SetLocked(true);
            }
            
            // 모든 카드 상호작용 비활성화
            var cards = FindObjectsByType<CardView>(FindObjectsSortMode.None);
            foreach (var card in cards)
            {
                if (card.canvasGroup != null)
                {
                    card.canvasGroup.interactable = false;
                    card.canvasGroup.blocksRaycasts = false;
                }
            }
            
            // 모든 버튼 비활성화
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
            // SlotManager 잠금 해제
            if (SlotManager.Instance != null)
            {
                SlotManager.Instance.SetLocked(false);
            }
            
            // 카드 상호작용 복원
            var cards = FindObjectsByType<CardView>(FindObjectsSortMode.None);
            foreach (var card in cards)
            {
                if (card.canvasGroup != null && !card.IsInSlot)
                {
                    card.canvasGroup.interactable = true;
                    card.canvasGroup.blocksRaycasts = true;
                }
            }
            
            // 버튼 상태 복원 (전투 종료가 아닌 경우만)
            if (combatUI != null && CurrentPhase == CombatPhase.Placement)
            {
                if (combatUI.resetButton != null) combatUI.resetButton.interactable = true;
                if (combatUI.escapeButton != null) combatUI.escapeButton.interactable = true;
                // BATTLE 버튼은 ValidateBattleButton에서 관리
            }
            
            Debug.Log("[CombatState] Interaction UNLOCKED");
        }
        
        // P0-03 Fix: Complete result screen flow
        IEnumerator ShowResultScreen(bool victory)
        {
            yield return new WaitForSeconds(0.5f);
            
            // 결과 패널 생성
            CreateResultPanel(victory);
            
            // Show result for 3 seconds
            yield return new WaitForSeconds(3f);
            
            if (resultPanel != null)
                Destroy(resultPanel);
            
            if (victory)
            {
                // Show reward screen
                ShowRewardScreen();
            }
            else
            {
                // Defeat - wait a bit then return
                yield return new WaitForSeconds(1f);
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
            
            // 반투명 배경
            var bg = resultPanel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.8f);
            
            // 결과 텍스트
            var textObj = new GameObject("ResultText");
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
            
            // 통계 표시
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
            Debug.Log("[CombatState] Showing reward screen");
            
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
            
            // 보상 내용
            if (combatSystem != null && combatSystem.currentMonster != null)
            {
                var monster = combatSystem.currentMonster;
                
                // 타이틀
                CreateRewardText(rewardPanel, "REWARDS", 32, new Vector2(0, 0.7f), new Vector2(1, 0.9f), Color.yellow);
                
                // 보상 목록 (줄바꿈 포함)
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
                    Debug.Log("[CombatState] Continue button clicked");
                    if (rewardPanel != null)
                        Destroy(rewardPanel);
                    // P0-03 Fix: Small delay before returning
                    StartCoroutine(DelayedReturnToStory());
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
            
            // P0-03 Fix: Unlock everything before returning
            UnlockInteraction();
            if (SlotManager.Instance != null)
            {
                SlotManager.Instance.SetLocked(false);
            }
            
            // Game.cs의 OnCombatComplete 호출
            var game = FindFirstObjectByType<Game>();
            if (game != null)
            {
                game.OnCombatComplete();
            }
            
            // 전투 UI 숨기기
            if (combatUI != null)
            {
                combatUI.ShowCombatPanel(false);
            }
            
            // P0-03 Fix: Update HUD immediately
            var hudPanel = GameObject.Find("HUDPanel");
            if (hudPanel != null)
            {
                hudPanel.SetActive(true);
            }
        }
        
        // P0-03 Fix: Delayed return for smoother transition
        IEnumerator DelayedReturnToStory()
        {
            yield return new WaitForSeconds(0.3f);
            ReturnToStory();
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
        
        // P0-05 수정: 배틀 버튼 유효성 검증
        void Update()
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