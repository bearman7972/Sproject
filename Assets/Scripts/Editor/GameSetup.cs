using UnityEngine;
using UnityEditor;

namespace Sproject
{
    public class GameSetup
    {
        [MenuItem("Sproject/Setup Game")]
        public static void SetupGame()
        {
            var gameRoot = GameObject.Find("GameRoot");
            if (gameRoot == null)
            {
                gameRoot = new GameObject("GameRoot");
            }
            
            if (gameRoot.GetComponent<Game>() == null)
            {
                gameRoot.AddComponent<Game>();
            }
            
            if (gameRoot.GetComponent<UiRouter>() == null)
            {
                gameRoot.AddComponent<UiRouter>();
            }
            
            Debug.Log("Game setup complete!");
        }
    }
}