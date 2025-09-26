// Version: v206 - CardCombat 강제 시작 테스트
using UnityEngine;

namespace Sproject
{
    public class ForceStartCombat : MonoBehaviour
    {
        void Start()
        {
            Debug.Log("[ForceStart] Waiting to start combat test...");
            Invoke("ForceStart", 2f);
        }
        
        void ForceStart()
        {
            Debug.Log("[ForceStart] Force starting combat!");
            
            var game = GameObject.Find("GameRoot")?.GetComponent<Game>();
            if (game == null)
            {
                Debug.LogError("[ForceStart] Game not found!");
                return;
            }
            
            // 스토리 UI 숨기기
            if (game.gamePlayPanel != null)
                game.gamePlayPanel.SetActive(false);
            
            // 테스트 몬스터 생성
            var monster = new Monster
            {
                id = "test_goblin",
                name = "테스트 고블린",
                cp = 10,
                hp = 30,
                currentHP = 30,
                attack = 8,
                defense = 5,
                exp = 100,
                gold = 50
            };
            
            // CardCombatSystem 초기화
            if (game.cardCombatSystem == null)
            {
                game.cardCombatSystem = game.gameObject.AddComponent<CardCombatSystem>();
                game.cardCombatSystem.Initialize(game.player, game.inventorySystem);
                Debug.Log("[ForceStart] CardCombatSystem initialized");
            }
            
            // CardCombatUI 초기화
            var combatUI = game.GetComponent<CardCombatUI>();
            if (combatUI == null)
            {
                combatUI = game.gameObject.AddComponent<CardCombatUI>();
                Debug.Log("[ForceStart] CardCombatUI added");
            }
            
            // 전투 시작
            game.cardCombatSystem.StartCombat(monster);
            combatUI.Initialize(game.cardCombatSystem);
            
            Debug.Log("[ForceStart] Combat started!");
        }
    }
}