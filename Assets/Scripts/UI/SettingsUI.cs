// Version: v17-settings-fixed
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace Sproject
{
    public class SettingsUI : MonoBehaviour
    {
        private GameObject settingsPanel;
        public GameObject GetPanel() => settingsPanel;
        private Slider textSpeedSlider;
        private Toggle autoPlayToggle;
        private Slider volumeSlider;
        private Slider bgmVolumeSlider;
        private Slider sfxVolumeSlider;
        
        // Settings values
        public static float TextSpeed { get; private set; } = 0.05f;
        public static bool AutoPlay { get; private set; } = false;
        public static float Volume { get; private set; } = 0.7f;
        public static int FontSize { get; private set; } = 20;
        
        void Start()
        {
            LoadSettings();
            CreateSettingsUI();
        }
        
        void CreateSettingsUI()
        {
            var canvas = UIHelper.GetCanvas();
            
            // Settings Panel
            settingsPanel = new GameObject("SettingsPanel", typeof(RectTransform));
            settingsPanel.transform.SetParent(canvas.transform, false);
            
            var panelRect = settingsPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.25f, 0.2f);
            panelRect.anchorMax = new Vector2(0.75f, 0.8f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            
            var bg = settingsPanel.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.17f, 0.98f);
            
            CreateSettingsContent();
            
            settingsPanel.SetActive(false);
        }
        
        void CreateSettingsContent()
        {
            // Title
            var title = UIHelper.CreateText(settingsPanel.transform, "Title", "⚙️ 설정", 28,
                new Vector2(0.5f, 0.9f), Color.white);
            
            // Settings Container
            var container = new GameObject("Container", typeof(RectTransform));
            container.transform.SetParent(settingsPanel.transform, false);
            var containerRect = container.GetComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.1f, 0.25f);
            containerRect.anchorMax = new Vector2(0.9f, 0.8f);
            containerRect.offsetMin = Vector2.zero;
            containerRect.offsetMax = Vector2.zero;
            
            float yPos = 0.8f;
            float spacing = 0.2f;
            
            // Text Speed
            CreateSettingRow(container.transform, "텍스트 속도", yPos);
            CreateTextSpeedSlider(container.transform, yPos);
            yPos -= spacing;
            
            // Auto Play
            CreateSettingRow(container.transform, "자동 진행", yPos);
            CreateAutoPlayToggle(container.transform, yPos);
            yPos -= spacing;
            
            // Master Volume
            CreateSettingRow(container.transform, "전체 볼륨", yPos);
            CreateVolumeSlider(container.transform, yPos);
            yPos -= spacing;
            
            // BGM Volume  
            CreateSettingRow(container.transform, "BGM 볼륨", yPos);
            CreateBGMVolumeSlider(container.transform, yPos);
            yPos -= spacing;
            
            // SFX Volume
            CreateSettingRow(container.transform, "SFX 볼륨", yPos);
            CreateSFXVolumeSlider(container.transform, yPos);
            
            CreateButtons();
        }
        
        void CreateSettingRow(Transform parent, string labelText, float yPos)
        {
            var label = UIHelper.CreateText(parent, labelText + "Label", labelText, 18,
                new Vector2(0.2f, yPos), Color.white);
            label.alignment = TextAnchor.MiddleLeft;
        }
        
        void CreateTextSpeedSlider(Transform parent, float yPos)
        {
            var sliderObj = UIHelper.CreateSlider(parent, "TextSpeedSlider",
                new Vector2(0.4f, yPos - 0.04f), new Vector2(0.75f, yPos + 0.04f),
                0.01f, 0.2f, TextSpeed);
            textSpeedSlider = sliderObj;
            
            var valueText = UIHelper.CreateText(parent, "TextSpeedValue", GetSpeedText(TextSpeed), 14,
                new Vector2(0.85f, yPos), Color.yellow);
            
            textSpeedSlider.onValueChanged.AddListener((value) => {
                valueText.text = GetSpeedText(value);
            });
        }
        
        void CreateAutoPlayToggle(Transform parent, float yPos)
        {
            var toggleObj = UIHelper.CreateToggle(parent, "AutoPlayToggle",
                new Vector2(0.5f, yPos), "자동 진행");
            autoPlayToggle = toggleObj;
            autoPlayToggle.isOn = AutoPlay;
            
            var desc = UIHelper.CreateText(parent, "AutoPlayDesc", "읽은 텍스트 자동 스킵", 12,
                new Vector2(0.65f, yPos), new Color(0.7f, 0.7f, 0.7f));
        }
        
        void CreateVolumeSlider(Transform parent, float yPos)
        {
            var sliderObj = UIHelper.CreateSlider(parent, "VolumeSlider",
                new Vector2(0.4f, yPos - 0.04f), new Vector2(0.75f, yPos + 0.04f),
                0f, 1f, Volume);
            volumeSlider = sliderObj;
            
            var valueText = UIHelper.CreateText(parent, "VolumeValue", $"{(int)(Volume * 100)}%", 14,
                new Vector2(0.85f, yPos), Color.yellow);
            
            volumeSlider.onValueChanged.AddListener((value) => {
                valueText.text = $"{(int)(value * 100)}%";
                AudioListener.volume = value;
            });
        }
        
        void CreateBGMVolumeSlider(Transform parent, float yPos)
        {
            float bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 0.5f);
            var sliderObj = UIHelper.CreateSlider(parent, "BGMVolumeSlider",
                new Vector2(0.4f, yPos - 0.04f), new Vector2(0.75f, yPos + 0.04f),
                0f, 1f, bgmVolume);
            bgmVolumeSlider = sliderObj;
            
            var valueText = UIHelper.CreateText(parent, "BGMValue", $"{(int)(bgmVolume * 100)}%", 14,
                new Vector2(0.85f, yPos), Color.yellow);
            
            bgmVolumeSlider.onValueChanged.AddListener((value) => {
                valueText.text = $"{(int)(value * 100)}%";
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.SetBGMVolume(value);
            });
        }
        
        void CreateSFXVolumeSlider(Transform parent, float yPos)
        {
            float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.7f);
            var sliderObj = UIHelper.CreateSlider(parent, "SFXVolumeSlider",
                new Vector2(0.4f, yPos - 0.04f), new Vector2(0.75f, yPos + 0.04f),
                0f, 1f, sfxVolume);
            sfxVolumeSlider = sliderObj;
            
            var valueText = UIHelper.CreateText(parent, "SFXValue", $"{(int)(sfxVolume * 100)}%", 14,
                new Vector2(0.85f, yPos), Color.yellow);
            
            sfxVolumeSlider.onValueChanged.AddListener((value) => {
                valueText.text = $"{(int)(value * 100)}%";
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.SetSFXVolume(value);
            });
        }
        
        void CreateButtons()
        {
            var saveBtn = UIHelper.CreateButton(settingsPanel.transform, "SaveBtn", "💾 저장",
                new Vector2(0.35f, 0.14f), () => SaveSettings());
            
            var cancelBtn = UIHelper.CreateButton(settingsPanel.transform, "CancelBtn", "❌ 취소",
                new Vector2(0.65f, 0.14f), () => Close());
        }
        
        string GetSpeedText(float speed)
        {
            if (speed <= 0.03f) return "매우 빠름";
            if (speed <= 0.05f) return "빠름";
            if (speed <= 0.1f) return "보통";
            if (speed <= 0.15f) return "느림";
            return "매우 느림";
        }
        
        public void Open()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
                LoadSettings();
                UpdateUI();
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayUISound("open_menu");
            }
        }
        
        public void Close()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
                if (SoundSystem.Instance != null)
                    SoundSystem.Instance.PlayUISound("close_menu");
            }
        }
        
        void SaveSettings()
        {
            if (textSpeedSlider != null)
                TextSpeed = textSpeedSlider.value;
            
            if (autoPlayToggle != null)
                AutoPlay = autoPlayToggle.isOn;
            
            if (volumeSlider != null)
                Volume = volumeSlider.value;
            
            // Save sound volumes
            if (SoundSystem.Instance != null)
            {
                if (bgmVolumeSlider != null)
                    SoundSystem.Instance.SetBGMVolume(bgmVolumeSlider.value);
                if (sfxVolumeSlider != null)
                    SoundSystem.Instance.SetSFXVolume(sfxVolumeSlider.value);
                SoundSystem.Instance.SaveVolumeSettings();
            }
            
            // Save to PlayerPrefs
            PlayerPrefs.SetFloat("TextSpeed", TextSpeed);
            PlayerPrefs.SetInt("AutoPlay", AutoPlay ? 1 : 0);
            PlayerPrefs.SetFloat("Volume", Volume);
            PlayerPrefs.SetInt("FontSize", FontSize);
            PlayerPrefs.Save();
            
            ApplySettings();
            
            if (FeedbackSystem.Instance != null)
            {
                FeedbackSystem.Instance.ShowFloatingText("설정이 저장되었습니다!", Vector3.zero, Color.green, 20);
            }
            
            Close();
        }
        
        void LoadSettings()
        {
            TextSpeed = PlayerPrefs.GetFloat("TextSpeed", 0.05f);
            AutoPlay = PlayerPrefs.GetInt("AutoPlay", 0) == 1;
            Volume = PlayerPrefs.GetFloat("Volume", 0.7f);
            FontSize = PlayerPrefs.GetInt("FontSize", 20);
            
            ApplySettings();
        }
        
        void UpdateUI()
        {
            if (textSpeedSlider != null)
                textSpeedSlider.value = TextSpeed;
            
            if (autoPlayToggle != null)
                autoPlayToggle.isOn = AutoPlay;
            
            if (volumeSlider != null)
                volumeSlider.value = Volume;
            
            if (bgmVolumeSlider != null)
            {
                float bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 0.5f);
                bgmVolumeSlider.value = bgmVolume;
            }
            
            if (sfxVolumeSlider != null)
            {
                float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.7f);
                sfxVolumeSlider.value = sfxVolume;
            }
        }
        
        void ApplySettings()
        {
            AudioListener.volume = Volume;
            
            if (TextEffectSystem.Instance != null)
            {
                TextEffectSystem.Instance.typeSpeed = TextSpeed;
            }
            
            if (Game.Instance != null && Game.Instance.storyText != null)
            {
                Game.Instance.storyText.fontSize = FontSize;
            }
        }
    }
}