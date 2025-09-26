// Version: v17-sound-stub
using UnityEngine;

namespace Sproject
{
    public class SoundSystem : MonoBehaviour
    {
        public static SoundSystem Instance { get; private set; }
        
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
        
        public void PlayContextBGM(string context) 
        {
            // TODO: Implement BGM system
        }
        
        public void PlayButtonClick() 
        {
            // TODO: Implement button click sound
        }
        
        public void PlayPageTurn() 
        {
            // TODO: Implement page turn sound
        }
        
        public void PlaySuccess() 
        {
            // TODO: Implement success sound
        }
        
        public void PlayError() 
        {
            // TODO: Implement error sound
        }
        
        public void PlayUISound(string soundName) 
        {
            // TODO: Implement UI sound
        }
        
        public void PlaySFXRandomPitch(string soundName, float minPitch, float maxPitch) 
        {
            // TODO: Implement SFX with random pitch
        }
        
        public void StopBGM(float fadeTime) 
        {
            // TODO: Implement BGM stop with fade
        }
        
        public void SetBGMVolume(float volume)
        {
            PlayerPrefs.SetFloat("BGMVolume", volume);
            // TODO: Apply to BGM audio source
        }
        
        public void SetSFXVolume(float volume)
        {
            PlayerPrefs.SetFloat("SFXVolume", volume);
            // TODO: Apply to SFX audio sources
        }
        
        public void SaveVolumeSettings()
        {
            PlayerPrefs.Save();
        }
    }
}