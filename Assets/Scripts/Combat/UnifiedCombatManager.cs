using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    /// <summary>
    /// 통합 전투 Scene 매니저 - 하나의 전투 시스템만 사용!
    /// </summary>
    public class UnifiedCombatManager : MonoBehaviour
    {
        public static UnifiedCombatManager Instance { get; private set; }
        
        // 전투 데이터
        private PlayerState player;
        private Monster currentMonster;
        
        // UI 요소들
        public GameObject[] playerSlots = new GameObject[3];
        public GameObject[] enemySlots = new GameObject[3];
        public GameObject[] handCards = new GameObject[5];
        public Text statusText;
        public Button battleButton;
        
        // 크리티컬 존
        private int criticalSlotIndex = -1;
        
        void Awake()
        {
            Instance = this;
        }
        
        void Start()
        {
            Debug.Log("[UnifiedCombat] Combat Scene Ready!");
            SetupCombatUI();
            StartBattle();
        }
        
        void SetupCombatUI()
        {
            // TODO: UI 생성 코드
            Debug.Log("[UnifiedCombat] Setting up unified combat UI...");
        }
        
        void StartBattle()
        {
            // 크리티컬 존 설정
            criticalSlotIndex = Random.Range(0, 3);
            Debug.Log($"[UnifiedCombat] Critical zone: Slot {criticalSlotIndex}");
        }
    }
}