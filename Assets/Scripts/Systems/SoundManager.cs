// Version: v252 - Full Sound System Implementation
using UnityEngine;
using UnityEngine.Audio;
using System.Collections;
using System.Collections.Generic;

namespace Sproject
{
    public class SoundManager : MonoBehaviour
    {
        private static SoundManager instance;
        public static SoundManager Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("SoundManager");
                    instance = go.AddComponent<SoundManager>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }
        
        // Audio Sources
        private AudioSource bgmSource;
        private AudioSource sfxSource;
        private AudioSource uiSource;
        private List<AudioSource> pooledSources = new List<AudioSource>();
        
        // Volume settings
        private float masterVolume = 1f;
        private float bgmVolume = 0.7f;
        private float sfxVolume = 0.8f;
        private float uiVolume = 0.9f;
        
        // Audio clips storage
        private Dictionary<string, AudioClip> audioClips = new Dictionary<string, AudioClip>();
        
        // Current states
        private string currentBGM = "";
        private Coroutine fadeCoroutine;
        
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            Initialize();
        }
        
        void Initialize()
        {
            // Create audio sources
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.priority = 128;
            bgmSource.volume = bgmVolume;
            
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.priority = 100;
            sfxSource.volume = sfxVolume;
            
            uiSource = gameObject.AddComponent<AudioSource>();
            uiSource.priority = 90;
            uiSource.volume = uiVolume;
            
            // Create pooled sources for overlapping sounds
            for (int i = 0; i < 5; i++)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                pooledSources.Add(source);
            }
            
            // Load saved volume settings
            LoadVolumeSettings();
            
            // Generate or load audio clips
            GenerateProceduralSounds();
        }
        
        void GenerateProceduralSounds()
        {
            // Generate simple procedural sounds since we can't load external files
            
            // UI Click sound
            audioClips["ui_click"] = GenerateClickSound();
            
            // Success sound
            audioClips["success"] = GenerateSuccessSound();
            
            // Failure sound  
            audioClips["failure"] = GenerateFailureSound();
            
            // Combat hit
            audioClips["combat_hit"] = GenerateHitSound();
            
            // Level up
            audioClips["levelup"] = GenerateLevelUpSound();
            
            // Coin pickup
            audioClips["coin"] = GenerateCoinSound();
            
            // Page turn
            audioClips["page_turn"] = GeneratePageTurnSound();
            
            // Card sounds
            audioClips["card_draw"] = GenerateCardDrawSound();
            audioClips["card_place"] = GenerateCardPlaceSound();
            audioClips["card_flip"] = GenerateCardFlipSound();
        }
        
        // Sound generation methods
        AudioClip GenerateClickSound()
        {
            int sampleRate = 44100;
            float duration = 0.1f;
            AudioClip clip = AudioClip.Create("click", (int)(sampleRate * duration), 1, sampleRate, false);
            
            float[] data = new float[(int)(sampleRate * duration)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Sharp click with envelope
                float envelope = Mathf.Exp(-t * 50f);
                data[i] = Mathf.Sin(2 * Mathf.PI * 1000 * t) * envelope;
                data[i] += Mathf.Sin(2 * Mathf.PI * 2000 * t) * envelope * 0.5f;
            }
            
            clip.SetData(data, 0);
            return clip;
        }
        
        AudioClip GenerateSuccessSound()
        {
            int sampleRate = 44100;
            float duration = 0.5f;
            AudioClip clip = AudioClip.Create("success", (int)(sampleRate * duration), 1, sampleRate, false);
            
            float[] data = new float[(int)(sampleRate * duration)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Rising arpeggio
                float freq = 440 * Mathf.Pow(2, (t * 4) / 12f);
                float envelope = Mathf.Exp(-t * 2f);
                data[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * envelope * 0.3f;
            }
            
            clip.SetData(data, 0);
            return clip;
        }
        
        AudioClip GenerateFailureSound()
        {
            int sampleRate = 44100;
            float duration = 0.5f;
            AudioClip clip = AudioClip.Create("failure", (int)(sampleRate * duration), 1, sampleRate, false);
            
            float[] data = new float[(int)(sampleRate * duration)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Descending tone
                float freq = 440 * Mathf.Pow(2, (-t * 4) / 12f);
                float envelope = Mathf.Exp(-t * 2f);
                data[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * envelope * 0.3f;
            }
            
            clip.SetData(data, 0);
            return clip;
        }
        
        AudioClip GenerateHitSound()
        {
            int sampleRate = 44100;
            float duration = 0.2f;
            AudioClip clip = AudioClip.Create("hit", (int)(sampleRate * duration), 1, sampleRate, false);
            
            float[] data = new float[(int)(sampleRate * duration)];
            System.Random rand = new System.Random();
            
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Noise burst with envelope
                float envelope = Mathf.Exp(-t * 20f);
                data[i] = ((float)rand.NextDouble() * 2 - 1) * envelope * 0.5f;
                // Add low frequency thump
                data[i] += Mathf.Sin(2 * Mathf.PI * 60 * t) * envelope;
            }
            
            clip.SetData(data, 0);
            return clip;
        }
        
        AudioClip GenerateLevelUpSound()
        {
            int sampleRate = 44100;
            float duration = 1f;
            AudioClip clip = AudioClip.Create("levelup", (int)(sampleRate * duration), 1, sampleRate, false);
            
            float[] data = new float[(int)(sampleRate * duration)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Triumphant chord
                float envelope = Mathf.Exp(-t * 0.5f);
                data[i] = Mathf.Sin(2 * Mathf.PI * 523.25f * t) * envelope * 0.2f; // C5
                data[i] += Mathf.Sin(2 * Mathf.PI * 659.25f * t) * envelope * 0.2f; // E5
                data[i] += Mathf.Sin(2 * Mathf.PI * 783.99f * t) * envelope * 0.2f; // G5
                data[i] += Mathf.Sin(2 * Mathf.PI * 1046.5f * t) * envelope * 0.2f; // C6
            }
            
            clip.SetData(data, 0);
            return clip;
        }
        
        AudioClip GenerateCoinSound()
        {
            int sampleRate = 44100;
            float duration = 0.3f;
            AudioClip clip = AudioClip.Create("coin", (int)(sampleRate * duration), 1, sampleRate, false);
            
            float[] data = new float[(int)(sampleRate * duration)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Two quick high notes
                float envelope = Mathf.Exp(-t * 10f);
                if (t < 0.1f)
                    data[i] = Mathf.Sin(2 * Mathf.PI * 1760 * t) * envelope * 0.3f;
                else if (t > 0.15f)
                    data[i] = Mathf.Sin(2 * Mathf.PI * 2093 * t) * envelope * 0.3f;
            }
            
            clip.SetData(data, 0);
            return clip;
        }
        
        AudioClip GeneratePageTurnSound()
        {
            int sampleRate = 44100;
            float duration = 0.3f;
            AudioClip clip = AudioClip.Create("page", (int)(sampleRate * duration), 1, sampleRate, false);
            
            float[] data = new float[(int)(sampleRate * duration)];
            System.Random rand = new System.Random();
            
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Filtered noise sweep
                float envelope = Mathf.Sin(Mathf.PI * t / duration);
                float noise = (float)rand.NextDouble() * 2 - 1;
                // Simple low-pass filter simulation
                float freq = 2000 + 3000 * t;
                data[i] = noise * envelope * 0.2f * Mathf.Exp(-t * 5);
            }
            
            clip.SetData(data, 0);
            return clip;
        }
        
        AudioClip GenerateCardDrawSound()
        {
            int sampleRate = 44100;
            float duration = 0.2f;
            AudioClip clip = AudioClip.Create("card_draw", (int)(sampleRate * duration), 1, sampleRate, false);
            
            float[] data = new float[(int)(sampleRate * duration)];
            System.Random rand = new System.Random();
            
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Quick swoosh
                float envelope = Mathf.Sin(Mathf.PI * t / duration);
                float noise = (float)rand.NextDouble() * 2 - 1;
                data[i] = noise * envelope * 0.3f;
                // Add slight pitch sweep
                data[i] += Mathf.Sin(2 * Mathf.PI * (500 + t * 2000) * t) * envelope * 0.1f;
            }
            
            clip.SetData(data, 0);
            return clip;
        }
        
        AudioClip GenerateCardPlaceSound()
        {
            int sampleRate = 44100;
            float duration = 0.15f;
            AudioClip clip = AudioClip.Create("card_place", (int)(sampleRate * duration), 1, sampleRate, false);
            
            float[] data = new float[(int)(sampleRate * duration)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Soft thud
                float envelope = Mathf.Exp(-t * 30f);
                data[i] = Mathf.Sin(2 * Mathf.PI * 150 * t) * envelope * 0.5f;
                data[i] += Mathf.Sin(2 * Mathf.PI * 300 * t) * envelope * 0.25f;
            }
            
            clip.SetData(data, 0);
            return clip;
        }
        
        AudioClip GenerateCardFlipSound()
        {
            int sampleRate = 44100;
            float duration = 0.1f;
            AudioClip clip = AudioClip.Create("card_flip", (int)(sampleRate * duration), 1, sampleRate, false);
            
            float[] data = new float[(int)(sampleRate * duration)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / sampleRate;
                // Quick snap
                float envelope = Mathf.Exp(-t * 50f);
                data[i] = Mathf.Sin(2 * Mathf.PI * 1500 * t) * envelope * 0.3f;
                data[i] += Mathf.Sin(2 * Mathf.PI * 3000 * t) * envelope * 0.15f;
            }
            
            clip.SetData(data, 0);
            return clip;
        }
        
        // Public API methods
        public void PlayBGM(string bgmName, float fadeTime = 1f)
        {
            if (currentBGM == bgmName) return;
            
            currentBGM = bgmName;
            
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);
            
            fadeCoroutine = StartCoroutine(FadeBGM(bgmName, fadeTime));
        }
        
        public void StopBGM(float fadeTime = 1f)
        {
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);
            
            fadeCoroutine = StartCoroutine(FadeOutBGM(fadeTime));
        }
        
        public void PlaySFX(string soundName, float volumeScale = 1f)
        {
            if (audioClips.ContainsKey(soundName))
            {
                // Find free pooled source
                AudioSource source = GetFreeAudioSource();
                source.volume = sfxVolume * volumeScale * masterVolume;
                source.clip = audioClips[soundName];
                source.pitch = 1f;
                source.Play();
            }
            else
            {
                Debug.LogWarning($"[SoundManager] Sound not found: {soundName}");
            }
        }
        
        public void PlayUI(string soundName, float volumeScale = 1f)
        {
            if (audioClips.ContainsKey(soundName))
            {
                uiSource.volume = uiVolume * volumeScale * masterVolume;
                uiSource.clip = audioClips[soundName];
                uiSource.pitch = 1f;
                uiSource.Play();
            }
        }
        
        public void PlayRandomPitch(string soundName, float minPitch = 0.9f, float maxPitch = 1.1f)
        {
            if (audioClips.ContainsKey(soundName))
            {
                AudioSource source = GetFreeAudioSource();
                source.volume = sfxVolume * masterVolume;
                source.clip = audioClips[soundName];
                source.pitch = Random.Range(minPitch, maxPitch);
                source.Play();
            }
        }
        
        // Card-specific sounds
        public void PlayCardDraw()
        {
            PlayRandomPitch("card_draw", 0.95f, 1.05f);
        }
        
        public void PlayCardPlace()
        {
            PlayRandomPitch("card_place", 0.9f, 1.1f);
        }
        
        public void PlayCardFlip()
        {
            PlaySFX("card_flip");
        }
        
        public void PlayCombatHit()
        {
            PlayRandomPitch("combat_hit", 0.8f, 1.2f);
        }
        
        // UI sounds
        public void PlayButtonClick()
        {
            PlayUI("ui_click");
        }
        
        public void PlaySuccess()
        {
            PlaySFX("success");
        }
        
        public void PlayFailure()
        {
            PlaySFX("failure");
        }
        
        public void PlayLevelUp()
        {
            PlaySFX("levelup");
        }
        
        public void PlayCoinPickup()
        {
            PlaySFX("coin");
        }
        
        public void PlayPageTurn()
        {
            PlayUI("page_turn");
        }
        
        // Volume control
        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            UpdateAllVolumes();
            SaveVolumeSettings();
        }
        
        public void SetBGMVolume(float volume)
        {
            bgmVolume = Mathf.Clamp01(volume);
            bgmSource.volume = bgmVolume * masterVolume;
            SaveVolumeSettings();
        }
        
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            sfxSource.volume = sfxVolume * masterVolume;
            SaveVolumeSettings();
        }
        
        public void SetUIVolume(float volume)
        {
            uiVolume = Mathf.Clamp01(volume);
            uiSource.volume = uiVolume * masterVolume;
            SaveVolumeSettings();
        }
        
        void UpdateAllVolumes()
        {
            bgmSource.volume = bgmVolume * masterVolume;
            sfxSource.volume = sfxVolume * masterVolume;
            uiSource.volume = uiVolume * masterVolume;
        }
        
        void SaveVolumeSettings()
        {
            PlayerPrefs.SetFloat("MasterVolume", masterVolume);
            PlayerPrefs.SetFloat("BGMVolume", bgmVolume);
            PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
            PlayerPrefs.SetFloat("UIVolume", uiVolume);
            PlayerPrefs.Save();
        }
        
        void LoadVolumeSettings()
        {
            masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
            bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 0.7f);
            sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
            uiVolume = PlayerPrefs.GetFloat("UIVolume", 0.9f);
            UpdateAllVolumes();
        }
        
        AudioSource GetFreeAudioSource()
        {
            foreach (var source in pooledSources)
            {
                if (!source.isPlaying)
                {
                    return source;
                }
            }
            
            // If all are busy, use the first one
            return pooledSources[0];
        }
        
        IEnumerator FadeBGM(string newBGM, float fadeTime)
        {
            // Fade out current
            float startVolume = bgmSource.volume;
            float timer = 0;
            
            while (timer < fadeTime / 2)
            {
                timer += Time.deltaTime;
                bgmSource.volume = Mathf.Lerp(startVolume, 0, timer / (fadeTime / 2));
                yield return null;
            }
            
            // Change BGM
            if (audioClips.ContainsKey(newBGM))
            {
                bgmSource.clip = audioClips[newBGM];
                bgmSource.Play();
            }
            
            // Fade in new
            timer = 0;
            while (timer < fadeTime / 2)
            {
                timer += Time.deltaTime;
                bgmSource.volume = Mathf.Lerp(0, bgmVolume * masterVolume, timer / (fadeTime / 2));
                yield return null;
            }
            
            fadeCoroutine = null;
        }
        
        IEnumerator FadeOutBGM(float fadeTime)
        {
            float startVolume = bgmSource.volume;
            float timer = 0;
            
            while (timer < fadeTime)
            {
                timer += Time.deltaTime;
                bgmSource.volume = Mathf.Lerp(startVolume, 0, timer / fadeTime);
                yield return null;
            }
            
            bgmSource.Stop();
            currentBGM = "";
            fadeCoroutine = null;
        }
    }
}