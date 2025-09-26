// Version: v238 - Combat Scene Loader
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sproject
{
    /// <summary>
    /// Main 씬에서 F3로 CombatScene을 로드하는 간단한 스크립트
    /// </summary>
    public class CombatSceneLoader : MonoBehaviour
    {
        private static CombatSceneLoader instance;
        
        void Awake()
        {
            // Main 씬에서만 작동
            if (SceneManager.GetActiveScene().name != "Main")
            {
                Destroy(gameObject);
                return;
            }
            
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            Debug.Log("[Combat] CombatSceneLoader ready - Press F3 for combat scene");
        }
        
        void Update()
        {
            // F3 테스트용 전투 - CombatScene 로드
            if (Input.GetKeyDown(KeyCode.F3))
            {
                Debug.Log("[Fixed] F3 pressed - Loading CombatScene for test");
                StartTestCombat();
            }
        }
        
        void StartTestCombat()
        {
            // 테스트용 몬스터 생성
            var testMonster = new Monster
            {
                id = "goblin_test",
                name = "고블린 (테스트)",
                cp = 20,
                hp = 30,
                currentHP = 30,
                attack = 5,
                defense = 2,
                attackSpeed = 1.0f,
                exp = 50,
                gold = 30
            };
            
            // 몬스터 정보 저장 후 CombatScene 로드
            PlayerPrefs.SetString("CombatMonsterName", testMonster.name);
            PlayerPrefs.SetInt("CombatMonsterHP", testMonster.currentHP);
            PlayerPrefs.SetInt("CombatMonsterMaxHP", testMonster.hp);
            PlayerPrefs.SetInt("CombatMonsterATK", testMonster.attack);
            PlayerPrefs.SetInt("CombatMonsterDEF", testMonster.defense);
            
            // 플레이어 HP 설정
            var player = Game.Instance?.player;
            if (player != null)
            {
                PlayerPrefs.SetInt("CombatPlayerHP", player.HP);
            }
            else
            {
                PlayerPrefs.SetInt("CombatPlayerHP", 100);
            }
            
            PlayerPrefs.SetString("PreviousScene", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            PlayerPrefs.Save();
            
            // CombatScene 로드
            LoadCombatScene();
        }
        
        public static void LoadCombatScene()
        {
            // 현재 씬 저장
            PlayerPrefs.SetString("PreviousScene", SceneManager.GetActiveScene().name);
            PlayerPrefs.Save();
            
            // CombatScene 로드
            SceneManager.LoadScene("CombatScene");
        }
        
        public static void LoadCombatSceneWithMonster(Monster monster)
        {
            // 몬스터 정보 저장 (나중에 구현)
            if (monster != null)
            {
                PlayerPrefs.SetString("CombatMonsterName", monster.name);
                PlayerPrefs.SetInt("CombatMonsterHP", monster.hp);
                PlayerPrefs.SetInt("CombatMonsterATK", monster.attack);
                PlayerPrefs.SetInt("CombatMonsterDEF", monster.defense);
                PlayerPrefs.Save();
            }
            
            LoadCombatScene();
        }
    }
}