// Version: v128-SIMPLE
using UnityEngine;

namespace Sproject
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        
        private Game game;
        
        void Awake()
        {
            Debug.Log("[GameManager] Awake called");
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Get Game component
            game = GetComponent<Game>();
            if (game == null)
            {
                Debug.Log("[GameManager] Adding Game component");
                game = gameObject.AddComponent<Game>();
            }
        }
        
        void Start()
        {
            Debug.Log("[GameManager] Start called");
            // Auto start game
            if (game != null)
            {
                StartCoroutine(AutoStartGame());
            }
        }
        
        System.Collections.IEnumerator AutoStartGame()
        {
            yield return new WaitForSeconds(0.5f);
            
            Debug.Log("[GameManager] Starting game...");
            
            // Set test player
            if (game.player != null)
            {
                game.player.name = "샤먼";
                game.player.level = 1;
                game.player.HP = 20;
                game.player.MP = 10;
                game.player.gold = 100;
                game.player.CON = 10;
                game.player.MNT = 10;
                game.player.STR = 10;
                game.player.DEX = 10;
                game.player.INT = 10;
                game.player.DIV = 10;
            }
            
            // Start game
            game.StartNewGame();
            Debug.Log("[GameManager] Game started!");
        }
        
        public PlayerState GetPlayerState()
        {
            return game?.player;
        }
        
        public void OnCombatComplete()
        {
            if (game != null)
            {
                game.ContinueStoryAfterMerchant();
            }
        }
    }
}