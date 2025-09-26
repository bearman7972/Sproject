using UnityEngine;

namespace Sproject
{
    public class UiRouter : MonoBehaviour
    {
        public static UiRouter Instance { get; private set; }
        
        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            Initialize();
        }
        
        void Initialize()
        {
            // TODO: Initialize UI systems
            Debug.Log("UiRouter initialized");
        }
        
        public void NavigateTo(string screenName)
        {
            // TODO: Implement screen navigation
            Debug.Log($"Navigating to {screenName}");
        }
    }
}