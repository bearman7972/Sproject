// Version: v197 - 전투 후 카드 재생성 수정
using System.Collections;
using UnityEngine;

namespace Sproject  
{
    // 전투 후 카드 재생성을 위한 임시 수정 클래스
    public class PostBattleCardFix : MonoBehaviour
    {
        private CardCombatUI combatUI;
        
        void Awake()
        {
            combatUI = GetComponent<CardCombatUI>();
        }
        
        public void OnBattleEnd()
        {
            if (combatUI != null && combatUI.combatSystem != null)
            {
                Debug.Log("[PostBattleFix] Regenerating cards after battle...");
                
                // 전투가 끝난 상태에서 새 카드 뽑기
                if (!combatUI.combatSystem.isInCombat)
                {
                    combatUI.combatSystem.DrawCards();
                    combatUI.combatSystem.GenerateMonsterCards();
                    combatUI.UpdateCards();
                }
            }
        }
    }
}