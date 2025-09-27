using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sproject
{
    /// <summary>
    /// CardHouse의 Phase 시스템을 참고한 전투 단계 관리
    /// 각 단계별로 허용된 동작을 명확히 제어
    /// </summary>
    public class CombatPhaseManager : MonoBehaviour
    {
        public enum Phase
        {
            None,
            DrawPhase,      // 카드 뽑기
            PlanPhase,      // 카드 배치
            ResolvePhase,   // 전투 해결
            ResultPhase,    // 결과 표시
            EnemyPhase,     // 적 턴
            GameOver        // 게임 종료
        }
        
        [System.Serializable]
        public class PhaseSettings
        {
            public Phase phase;
            public string phaseName = "Phase";
            public float duration = 0f; // 0 = 수동 전환
            public bool allowCardDrag = false;
            public bool allowCardPlay = false;
            public bool allowEndTurn = false;
            public List<Button> activeButtons = new List<Button>();
            public Color phaseColor = Color.white;
        }
        
        [Header("Phase Settings")]
        [SerializeField] private PhaseSettings[] phaseConfigs;
        [SerializeField] private Text phaseText;
        [SerializeField] private Image phaseIndicator;
        
        [Header("Buttons")]
        [SerializeField] private Button endTurnButton;
        [SerializeField] private Button drawButton;
        [SerializeField] private Button battleButton;
        
        private Phase currentPhase = Phase.None;
        private PhaseSettings currentSettings;
        private float phaseTimer = 0f;
        private Dictionary<Phase, PhaseSettings> settingsMap = new Dictionary<Phase, PhaseSettings>();
        
        // 이벤트
        public System.Action<Phase, Phase> OnPhaseChanged;
        public System.Action<Phase> OnPhaseStart;
        public System.Action<Phase> OnPhaseEnd;
        
        // 드래그/플레이 검증
        public System.Func<CardView, bool> CardDragValidator;
        public System.Func<CardView, bool> CardPlayValidator;
        
        private static CombatPhaseManager _instance;
        public static CombatPhaseManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<CombatPhaseManager>();
                }
                return _instance;
            }
        }
        
        private void Awake()
        {
            _instance = this;
            InitializePhases();
        }
        
        private void Start()
        {
            // 테스트를 위해 자동 시작
            if (Application.isPlaying)
            {
                StartCombat();
            }
        }
        
        private void Update()
        {
            if (currentSettings != null && currentSettings.duration > 0)
            {
                phaseTimer += Time.deltaTime;
                if (phaseTimer >= currentSettings.duration)
                {
                    NextPhase();
                }
                
                // 타이머 UI 업데이트
                UpdateTimerUI();
            }
        }
        
        private void InitializePhases()
        {
            foreach (var config in phaseConfigs)
            {
                settingsMap[config.phase] = config;
            }
        }
        
        public void StartCombat()
        {
            Debug.Log("[Phase] Starting combat");
            ChangePhase(Phase.DrawPhase);
        }
        
        /// <summary>
        /// 단계 변경 (CardHouse의 Phase 전환 참고)
        /// </summary>
        public void ChangePhase(Phase newPhase)
        {
            if (currentPhase == newPhase) return;
            
            Phase oldPhase = currentPhase;
            
            // 이전 단계 종료
            if (currentPhase != Phase.None)
            {
                OnPhaseEnd?.Invoke(currentPhase);
                DisablePhaseButtons();
            }
            
            // 새 단계 설정
            currentPhase = newPhase;
            currentSettings = GetSettings(newPhase);
            phaseTimer = 0f;
            
            if (currentSettings != null)
            {
                // UI 업데이트
                UpdatePhaseUI();
                
                // 버튼 활성화
                EnablePhaseButtons();
                
                // 단계별 초기화
                InitializePhase(newPhase);
            }
            
            Debug.Log($"[Phase] Changed from {oldPhase} to {newPhase}");
            
            OnPhaseChanged?.Invoke(oldPhase, newPhase);
            OnPhaseStart?.Invoke(newPhase);
        }
        
        private void InitializePhase(Phase phase)
        {
            switch (phase)
            {
                case Phase.DrawPhase:
                    // 카드 뽑기 준비
                    if (drawButton != null)
                    {
                        drawButton.interactable = true;
                        drawButton.onClick.RemoveAllListeners();
                        drawButton.onClick.AddListener(() => {
                            DrawCards(3);
                            ChangePhase(Phase.PlanPhase);
                        });
                    }
                    break;
                    
                case Phase.PlanPhase:
                    // 카드 배치 가능
                    if (battleButton != null)
                    {
                        battleButton.interactable = true;
                        battleButton.onClick.RemoveAllListeners();
                        battleButton.onClick.AddListener(() => {
                            if (ValidateBattle())
                            {
                                ChangePhase(Phase.ResolvePhase);
                            }
                        });
                    }
                    break;
                    
                case Phase.ResolvePhase:
                    // 전투 해결 중 - 입력 차단
                    StartCoroutine(ResolveCombat());
                    break;
                    
                case Phase.ResultPhase:
                    // 결과 표시
                    if (endTurnButton != null)
                    {
                        endTurnButton.interactable = true;
                        endTurnButton.onClick.RemoveAllListeners();
                        endTurnButton.onClick.AddListener(() => {
                            ChangePhase(Phase.DrawPhase);
                        });
                    }
                    break;
                    
                case Phase.EnemyPhase:
                    // 적 행동
                    StartCoroutine(EnemyTurn());
                    break;
            }
        }
        
        /// <summary>
        /// 다음 단계로 자동 전환
        /// </summary>
        public void NextPhase()
        {
            switch (currentPhase)
            {
                case Phase.DrawPhase:
                    ChangePhase(Phase.PlanPhase);
                    break;
                case Phase.PlanPhase:
                    ChangePhase(Phase.ResolvePhase);
                    break;
                case Phase.ResolvePhase:
                    ChangePhase(Phase.ResultPhase);
                    break;
                case Phase.ResultPhase:
                    ChangePhase(Phase.EnemyPhase);
                    break;
                case Phase.EnemyPhase:
                    ChangePhase(Phase.DrawPhase);
                    break;
            }
        }
        
        /// <summary>
        /// 카드 드래그 가능 여부 확인
        /// </summary>
        public bool CanDragCard(CardView card)
        {
            if (currentSettings == null) return false;
            if (!currentSettings.allowCardDrag) return false;
            
            // 추가 검증
            if (CardDragValidator != null)
            {
                return CardDragValidator(card);
            }
            
            return true;
        }
        
        /// <summary>
        /// 카드 플레이 가능 여부 확인
        /// </summary>
        public bool CanPlayCard(CardView card)
        {
            if (currentSettings == null) return false;
            if (!currentSettings.allowCardPlay) return false;
            
            // 추가 검증
            if (CardPlayValidator != null)
            {
                return CardPlayValidator(card);
            }
            
            return true;
        }
        
        private void UpdatePhaseUI()
        {
            if (phaseText != null && currentSettings != null)
            {
                phaseText.text = currentSettings.phaseName;
                phaseText.color = currentSettings.phaseColor;
            }
            
            if (phaseIndicator != null && currentSettings != null)
            {
                phaseIndicator.color = currentSettings.phaseColor;
            }
        }
        
        private void UpdateTimerUI()
        {
            if (currentSettings != null && currentSettings.duration > 0)
            {
                float remaining = currentSettings.duration - phaseTimer;
                if (phaseText != null)
                {
                    phaseText.text = $"{currentSettings.phaseName} ({remaining:F1}s)";
                }
            }
        }
        
        private void EnablePhaseButtons()
        {
            if (currentSettings == null) return;
            
            // 모든 버튼 비활성화
            DisableAllButtons();
            
            // 현재 단계의 버튼만 활성화
            foreach (var button in currentSettings.activeButtons)
            {
                if (button != null)
                {
                    button.interactable = true;
                }
            }
            
            // 특수 버튼 처리
            if (endTurnButton != null)
            {
                endTurnButton.interactable = currentSettings.allowEndTurn;
            }
        }
        
        private void DisablePhaseButtons()
        {
            DisableAllButtons();
        }
        
        private void DisableAllButtons()
        {
            if (endTurnButton != null) endTurnButton.interactable = false;
            if (drawButton != null) drawButton.interactable = false;
            if (battleButton != null) battleButton.interactable = false;
            
            // 모든 설정의 버튼 비활성화
            foreach (var settings in settingsMap.Values)
            {
                foreach (var button in settings.activeButtons)
                {
                    if (button != null)
                    {
                        button.interactable = false;
                    }
                }
            }
        }
        
        // 전투 관련 메서드들
        private void DrawCards(int count)
        {
            Debug.Log($"[Phase] Drawing {count} cards");
            // TODO: 실제 카드 뽑기 구현
        }
        
        private bool ValidateBattle()
        {
            // 전투 시작 조건 검증
            var slotManager = SlotManager.Instance;
            if (slotManager != null)
            {
                // 모든 플레이어 슬롯이 채워졌는지 확인
                return slotManager.AreAllPlayerSlotsFilled();
            }
            return true;
        }
        
        private System.Collections.IEnumerator ResolveCombat()
        {
            Debug.Log("[Phase] Resolving combat...");
            
            // 전투 애니메이션
            yield return new WaitForSeconds(1f);
            
            // 데미지 계산
            yield return new WaitForSeconds(0.5f);
            
            // 카드 효과
            yield return new WaitForSeconds(0.5f);
            
            ChangePhase(Phase.ResultPhase);
        }
        
        private System.Collections.IEnumerator EnemyTurn()
        {
            Debug.Log("[Phase] Enemy turn...");
            
            // 적 AI 행동
            yield return new WaitForSeconds(1f);
            
            // 적 카드 배치
            yield return new WaitForSeconds(0.5f);
            
            ChangePhase(Phase.DrawPhase);
        }
        
        // 유틸리티
        public Phase GetCurrentPhase()
        {
            return currentPhase;
        }
        
        public PhaseSettings GetSettings(Phase phase)
        {
            return settingsMap.ContainsKey(phase) ? settingsMap[phase] : null;
        }
        
        public bool IsPhase(Phase phase)
        {
            return currentPhase == phase;
        }
        
        public bool IsInputAllowed()
        {
            return currentSettings != null && 
                   (currentSettings.allowCardDrag || currentSettings.allowCardPlay);
        }
        
        // 디버그용
        [ContextMenu("Force Next Phase")]
        public void ForceNextPhase()
        {
            NextPhase();
        }
        
        [ContextMenu("Print Phase Info")]
        public void PrintPhaseInfo()
        {
            Debug.Log($"Current Phase: {currentPhase}");
            Debug.Log($"Allow Drag: {currentSettings?.allowCardDrag}");
            Debug.Log($"Allow Play: {currentSettings?.allowCardPlay}");
            Debug.Log($"Timer: {phaseTimer:F2}/{currentSettings?.duration:F2}");
        }
    }
}