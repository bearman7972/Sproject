// Version: v17-tutorial-stub
using UnityEngine;

namespace Sproject
{
    public class TutorialSystem : MonoBehaviour
    {
        public static TutorialSystem Instance { get; private set; }
        
        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        public void StartTutorial(bool forceShow = false)
        {
            Debug.Log("[TutorialSystem] Tutorial would start here");
            // TODO: Implement tutorial system
            if (!forceShow && PlayerPrefs.HasKey("TutorialCompleted"))
                return;
                
            // Mark as completed for now
            PlayerPrefs.SetString("TutorialCompleted", "true");
        }
    }
}