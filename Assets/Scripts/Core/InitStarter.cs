// Version: v148 - CombatTester removed
using UnityEngine;

namespace Sproject
{
    /// <summary>
    /// Play 모드 시작 시 자동으로 게임을 초기화하는 컴포넌트
    /// </summary>
    public class InitStarter : MonoBehaviour
    {
        void Awake()
        {
            Debug.Log("[InitStarter] Awake on " + gameObject.name);
            
            // Add Game component if missing
            var game = GetComponent<Game>();
            if (game == null)
            {
                Debug.Log("[InitStarter] Adding Game component");
                game = gameObject.AddComponent<Game>();
            }
            
            // Add MainMenu component if missing
            var mainMenu = GetComponent<MainMenu>();
            if (mainMenu == null)
            {
                Debug.Log("[InitStarter] Adding MainMenu component");
                mainMenu = gameObject.AddComponent<MainMenu>();
            }
            
            // Add GameManager if missing
            var gameManager = GetComponent<GameManager>();
            if (gameManager == null)
            {
                Debug.Log("[InitStarter] Adding GameManager component");
                gameManager = gameObject.AddComponent<GameManager>();
            }
            
            Debug.Log("[InitStarter] All components added");
        }
        
        void Start()
        {
            Debug.Log("[InitStarter] Start called - ensuring main menu is shown");
            
            // Ensure MainMenu shows
            var mainMenu = GetComponent<MainMenu>();
            if (mainMenu != null)
            {
                // Let MainMenu's Start() handle the UI creation
                Debug.Log("[InitStarter] MainMenu component exists, it should show UI automatically");
            }
            else
            {
                Debug.LogError("[InitStarter] MainMenu component not found!");
            }
        }
    }
}
