// Version: v206 - Combat State Machine
using System.Collections;
using UnityEngine;

namespace Sproject
{
    public enum CombatState
    {
        Ready,      // 전투 준비 상태
        Opening,    // 시작 연출 (2초)
        Combat,     // 전투 루프 (자동 평타/카드)
        Result      // 전투 종료
    }
    
    public class CombatStateMachine : MonoBehaviour
    {
        [Header("State")]
        public CombatState currentState = CombatState.Ready;
        public float autoAttackTimer = 0f;
        public float attackSpeed = 2.0f; // 초당 공격 횟수
        public int currentEnergy = 0;
        public int maxEnergy = 4;
        
        [Header("References")]
        public CardCombatSystem combatSystem;
        public CardCombatUI combatUI;
        
        [Header("Combat Settings")]
        public float openingDuration = 2.0f;
        public int initialCardDraw = 3;
        public bool isAutoPlaying = false;
        
        private Coroutine combatLoopCoroutine;
        private float stateTimer = 0f;
        
        void Awake()
        {
            Time.timeScale = 1f; // Ensure normal time
        }
        
        public void StartCombat(CardCombatSystem system, CardCombatUI ui)
        {
            Debug.Log("[CombatSTM] Starting combat sequence");
            
            combatSystem = system;
            combatUI = ui;
            
            // Stop any existing combat
            if (combatLoopCoroutine != null)
            {
                StopCoroutine(combatLoopCoroutine);
                combatLoopCoroutine = null;
            }
            
            // D) 단일 진입점
            combatLoopCoroutine = StartCoroutine(SingleEntryPointCombat());
        }
        
        IEnumerator SingleEntryPointCombat()
        {
            // === D) READY State - 단일 초기화 ===
            SetState(CombatState.Ready);
            Debug.Log("[CombatSTM] READY - Single entry point initialization");
            
            // 1. 카드 n장 드로우
            combatSystem.DrawCards();
            
            // 2. EP=0, 스탯 스냅샷
            currentEnergy = 0;
            
            // 3. 적 AI 준비
            combatSystem.GenerateMonsterCards();
            
            // 4. UI 초기화
            combatUI.Initialize(combatSystem);
            combatUI.UpdateUI();
            combatUI.ShowCombatPanel(true);
            
            // 5. 레이캐스트 정리
            FixAllRaycastBlockers();
            
            yield return new WaitForSeconds(0.5f);
            
            // === D) OPENING State - 2초 연출 ===
            SetState(CombatState.Opening);
            Debug.Log($"[CombatSTM] OPENING - {openingDuration}s animation");
            
            // Opening animation
            float openingTimer = 0f;
            while (openingTimer < openingDuration)
            {
                openingTimer += Time.deltaTime;
                
                // Visual effects during opening
                float t = openingTimer / openingDuration;
                
                // Pulse effect on UI elements
                if (combatUI.combatRoot != null)
                {
                    float pulse = Mathf.Sin(t * Mathf.PI * 2) * 0.02f + 1f;
                    combatUI.combatRoot.transform.localScale = Vector3.one * pulse;
                }
                
                yield return null;
            }
            
            // Reset scale
            if (combatUI.combatRoot != null)
            {
                combatUI.combatRoot.transform.localScale = Vector3.one;
            }
            
            // === D) COMBAT State - 자동 전이 ===
            SetState(CombatState.Combat);
            Debug.Log($"[COMBAT] enter=Opening→Combat, timescale={Time.timeScale}, loopTimer=active");
            isAutoPlaying = true;
            
            // Combat loop
            while (currentState == CombatState.Combat)
            {
                // Auto attack timer
                autoAttackTimer += Time.deltaTime;
                
                if (autoAttackTimer >= (1f / attackSpeed))
                {
                    autoAttackTimer = 0f;
                    ExecuteAutoAttack();
                    
                    // Check for combat end
                    if (CheckCombatEnd())
                    {
                        break;
                    }
                }
                
                // Energy display update
                UpdateEnergyDisplay();
                
                yield return null;
            }
            
            // === RESULT State ===
            SetState(CombatState.Result);
            Debug.Log("[CombatSTM] RESULT - Combat ended");
            
            yield return new WaitForSeconds(1f);
            
            // Show result panel
            ShowResultPanel();
            
            isAutoPlaying = false;
            combatLoopCoroutine = null;
        }
        
        void SetState(CombatState newState)
        {
            currentState = newState;
            stateTimer = 0f;
            Debug.Log($"[CombatSTM] State changed to: {newState}");
        }
        
        void ExecuteAutoAttack()
        {
            Debug.Log($"[CombatSTM] Auto-attack! Energy: {currentEnergy}/{maxEnergy}");
            
            // Basic attack damage
            int damage = 3 + (combatSystem.player.STR / 5);
            
            // Apply damage
            if (combatSystem.currentMonster != null)
            {
                combatSystem.currentMonster.currentHP -= damage;
                Debug.Log($"[CombatSTM] Dealt {damage} damage to monster");
                
                // Gain energy on successful hit
                if (currentEnergy < maxEnergy)
                {
                    currentEnergy++;
                    Debug.Log($"[CombatSTM] Energy gained: {currentEnergy}/{maxEnergy}");
                }
            }
            
            // Update UI
            if (combatUI != null)
            {
                combatUI.UpdateUI(true);
            }
        }
        
        bool CheckCombatEnd()
        {
            if (combatSystem.player.HP <= 0)
            {
                Debug.Log("[CombatSTM] Player defeated!");
                return true;
            }
            
            if (combatSystem.currentMonster != null && combatSystem.currentMonster.currentHP <= 0)
            {
                Debug.Log("[CombatSTM] Monster defeated!");
                return true;
            }
            
            return false;
        }
        
        void UpdateEnergyDisplay()
        {
            // TODO: Update energy UI
            // For now, just log periodically
            stateTimer += Time.deltaTime;
            if (stateTimer >= 1f)
            {
                stateTimer = 0f;
                Debug.Log($"[CombatSTM] Energy: {currentEnergy}/{maxEnergy}");
            }
        }
        
        void ShowResultPanel()
        {
            // TODO: Create result panel
            Debug.Log("[CombatSTM] Showing result panel");
            
            bool playerWon = combatSystem.player.HP > 0;
            string resultText = playerWon ? "VICTORY!" : "DEFEAT";
            
            Debug.Log($"[CombatSTM] Result: {resultText}");
        }
        
        void FixAllRaycastBlockers()
        {
            var images = FindObjectsOfType<UnityEngine.UI.Image>(true);
            int fixedCount = 0;
            
            foreach (var img in images)
            {
                // Check if should block
                bool hasSlot = img.GetComponent<CardSlot>() != null;
                bool hasCard = img.GetComponent<CardView>() != null;
                bool hasButton = img.GetComponent<UnityEngine.UI.Button>() != null;
                
                bool shouldBlock = hasSlot || hasCard || hasButton;
                
                // Backgrounds should not block
                if (img.name.Contains("Background") || 
                    img.name.Contains("Panel") || 
                    img.name.Contains("Illustration") ||
                    img.name.Contains("Mask") ||
                    img.name.Contains("Fill"))
                {
                    if (!shouldBlock && img.raycastTarget)
                    {
                        img.raycastTarget = false;
                        fixedCount++;
                    }
                }
                
                // Card children should not block
                var parent = img.transform.parent;
                if (parent != null && parent.GetComponent<CardView>() != null && img.gameObject != parent.gameObject)
                {
                    if (img.raycastTarget)
                    {
                        img.raycastTarget = false;
                        fixedCount++;
                    }
                }
            }
            
            Debug.Log($"[CombatSTM] Fixed {fixedCount} raycast blockers");
        }
        
        void OnDestroy()
        {
            if (combatLoopCoroutine != null)
            {
                StopCoroutine(combatLoopCoroutine);
            }
        }
    }
}