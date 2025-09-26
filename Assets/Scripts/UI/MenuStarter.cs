// Version: v168 - Simple direct activation
using UnityEngine;

namespace Sproject
{
    public class MenuStarter : MonoBehaviour
    {
        void Start()
        {
            Debug.Log("[MenuStarter] Starting main menu activation");
            
            // Find GameRoot and activate it
            GameObject gameRoot = GameObject.Find("GameRoot");
            if (gameRoot != null && !gameRoot.activeSelf)
            {
                Debug.Log("[MenuStarter] Activating GameRoot");
                gameRoot.SetActive(true);
            }
            
            // Find and show MainMenu
            MainMenu mainMenu = FindFirstObjectByType<MainMenu>();
            if (mainMenu != null)
            {
                Debug.Log("[MenuStarter] Showing main menu");
                mainMenu.ShowMainMenu();
            }
            else
            {
                Debug.LogError("[MenuStarter] MainMenu not found!");
            }
            
            // Self destruct after activation
            Destroy(gameObject, 0.1f);
        }
    }
}
