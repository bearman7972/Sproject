// Version: v8-fixed2 - Save/Load UI
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace Sproject
{
    public class SaveLoadUI : MonoBehaviour
    {
        private SaveLoadSystem saveSystem;
        private PlayerState player;
        private Game gameInstance;
        
        private GameObject saveLoadPanel;
        public GameObject GetPanel() => saveLoadPanel;
        private GameObject slotContainer;
        private GameObject confirmDialog;
        
        private List<SaveSlotUI> saveSlots = new List<SaveSlotUI>();
        private string selectedSlot;
        private bool isSaveMode; // true = Save, false = Load
        
        public void Initialize(SaveLoadSystem system, PlayerState playerState, Game game)
        {
            saveSystem = system;
            player = playerState;
            gameInstance = game;
            
            CreateUI();
        }
        
        void CreateUI()
        {
            var canvas = UIHelper.GetCanvas();
            
            // 메인 패널
            saveLoadPanel = UIHelper.CreatePanel(canvas, "SaveLoadPanel");
            var rect = saveLoadPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.2f, 0.1f);
            rect.anchorMax = new Vector2(0.8f, 0.9f);
            
            var bg = saveLoadPanel.GetComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            
            // 제목
            var title = UIHelper.CreateText(saveLoadPanel.transform, "Title", "SAVE / LOAD", 24,
                                          new Vector2(0.5f, 0.95f), Color.white);
            title.alignment = TextAnchor.MiddleCenter;
            title.fontStyle = FontStyle.Bold;
            
            // 슬롯 컨테이너
            slotContainer = new GameObject("SlotContainer", typeof(RectTransform));
            slotContainer.transform.SetParent(saveLoadPanel.transform, false);
            var slotRect = slotContainer.GetComponent<RectTransform>();
            slotRect.anchorMin = new Vector2(0.1f, 0.2f);
            slotRect.anchorMax = new Vector2(0.9f, 0.85f);
            
            // 버튼들
            CreateButtons();
            
            // 슬롯 생성
            CreateSaveSlots();
            
            // 확인 대화상자
            CreateConfirmDialog();
            
            saveLoadPanel.SetActive(false);
        }
        
        void CreateSaveSlots()
        {
            for (int i = 0; i < 5; i++)
            {
                var slot = new SaveSlotUI();
                slot.Create(slotContainer.transform, i, OnSlotClick);
                saveSlots.Add(slot);
            }
            
            // 자동 저장 슬롯
            var autoSlot = new SaveSlotUI();
            autoSlot.Create(slotContainer.transform, -1, OnSlotClick);
            autoSlot.SetAutoSave();
            saveSlots.Add(autoSlot);
        }
        
        void CreateButtons()
        {
            // Save 버튼
            var saveBtn = UIHelper.CreateButton(saveLoadPanel.transform, "SaveBtn", "저장",
                                              new Vector2(0.3f, 0.1f), () => ShowSaveMode());
            var saveBtnRect = saveBtn.GetComponent<RectTransform>();
            saveBtnRect.sizeDelta = new Vector2(120, 40);
            
            // Load 버튼
            var loadBtn = UIHelper.CreateButton(saveLoadPanel.transform, "LoadBtn", "불러오기",
                                              new Vector2(0.5f, 0.1f), () => ShowLoadMode());
            var loadBtnRect = loadBtn.GetComponent<RectTransform>();
            loadBtnRect.sizeDelta = new Vector2(120, 40);
            
            // Close 버튼
            var closeBtn = UIHelper.CreateButton(saveLoadPanel.transform, "CloseBtn", "닫기",
                                               new Vector2(0.7f, 0.1f), Hide);
            var closeBtnRect = closeBtn.GetComponent<RectTransform>();
            closeBtnRect.sizeDelta = new Vector2(120, 40);
        }
        
        void CreateConfirmDialog()
        {
            confirmDialog = UIHelper.CreatePanel(saveLoadPanel, "ConfirmDialog");
            var rect = confirmDialog.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.3f, 0.4f);
            rect.anchorMax = new Vector2(0.7f, 0.6f);
            
            var bg = confirmDialog.GetComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.3f, 1f);
            
            var text = UIHelper.CreateText(confirmDialog.transform, "Text", "덮어쓰시겠습니까?", 16,
                                         new Vector2(0.5f, 0.6f), Color.white);
            text.alignment = TextAnchor.MiddleCenter;
            
            // Yes 버튼
            var yesBtn = UIHelper.CreateButton(confirmDialog.transform, "YesBtn", "예",
                                             new Vector2(0.3f, 0.25f), OnConfirmYes);
            
            // No 버튼  
            var noBtn = UIHelper.CreateButton(confirmDialog.transform, "NoBtn", "아니오",
                                            new Vector2(0.7f, 0.25f), OnConfirmNo);
            
            confirmDialog.SetActive(false);
        }
        
        public void ShowSaveMode()
        {
            isSaveMode = true;
            saveLoadPanel.SetActive(true);
            RefreshSlots();
            
            var title = saveLoadPanel.transform.Find("Title").GetComponent<Text>();
            title.text = "게임 저장";
        }
        
        public void ShowLoadMode()
        {
            isSaveMode = false;
            saveLoadPanel.SetActive(true);
            RefreshSlots();
            
            var title = saveLoadPanel.transform.Find("Title").GetComponent<Text>();
            title.text = "게임 불러오기";
        }
        
        void RefreshSlots()
        {
            var saveList = saveSystem.GetSaveList();
            
            // 모든 슬롯 초기화
            foreach (var slot in saveSlots)
            {
                slot.SetEmpty();
            }
            
            // 세이브 데이터로 슬롯 업데이트
            foreach (var save in saveList)
            {
                // 자동 저장
                if (save.fileName == "autosave")
                {
                    saveSlots[saveSlots.Count - 1].SetData(save);
                }
                // 일반 슬롯
                else if (save.fileName.StartsWith("slot_"))
                {
                    string slotNumStr = save.fileName.Replace("slot_", "");
                    int index;
                    if (int.TryParse(slotNumStr, out index))
                    {
                        if (index >= 0 && index < saveSlots.Count - 1)
                        {
                            saveSlots[index].SetData(save);
                        }
                    }
                }
            }
        }
        
        void OnSlotClick(int slotIndex)
        {
            if (slotIndex == -1)
            {
                selectedSlot = "autosave";
            }
            else
            {
                selectedSlot = $"slot_{slotIndex}";
            }
            
            if (isSaveMode)
            {
                // 저장 모드
                int actualIndex = slotIndex >= 0 ? slotIndex : saveSlots.Count - 1;
                if (actualIndex < saveSlots.Count && saveSlots[actualIndex].HasData)
                {
                    // 덮어쓰기 확인
                    ShowConfirmDialog("이 슬롯에 덮어쓰시겠습니까?");
                }
                else
                {
                    // 빈 슬롯에 바로 저장
                    SaveToSlot();
                }
            }
            else
            {
                // 로드 모드
                int actualIndex = slotIndex >= 0 ? slotIndex : saveSlots.Count - 1;
                if (actualIndex < saveSlots.Count && saveSlots[actualIndex].HasData)
                {
                    LoadFromSlot();
                }
            }
        }
        
        void ShowConfirmDialog(string message)
        {
            confirmDialog.SetActive(true);
            var text = confirmDialog.transform.Find("Text").GetComponent<Text>();
            text.text = message;
        }
        
        void OnConfirmYes()
        {
            confirmDialog.SetActive(false);
            SaveToSlot();
        }
        
        void OnConfirmNo()
        {
            confirmDialog.SetActive(false);
        }
        
        void SaveToSlot()
        {
            // SaveData 생성
            var saveData = CreateSaveData();
            
            // 저장
            if (saveSystem.SaveGame(saveData, selectedSlot))
            {
                Debug.Log($"저장 완료: {selectedSlot}");
                RefreshSlots();
            }
        }
        
        void LoadFromSlot()
        {
            var data = saveSystem.LoadGame(selectedSlot);
            if (data != null)
            {
                ApplySaveData(data);
                Hide();
                Debug.Log($"로드 완료: {selectedSlot}");
            }
        }
        
        SaveData CreateSaveData()
        {
            var data = new SaveData();
            
            // 플레이어 상태
            data.playerState = player;
            
            // 게임 진행 상태
            if (gameInstance != null)
            {
                data.progress = gameInstance.progress;
                data.playTime = Time.time;
                
                // 인벤토리 - List<string>이므로 그대로 복사
                if (player.inventory != null)
                {
                    data.inventory = new List<string>(player.inventory);
                }
                
                // 카드 덱은 private이므로 일단 제외
                data.cardDeck = new List<string>();
            }
            
            data.equips = player.equips;
            data.completedStories = new List<string>();
            
            // flags는 Dictionary<string, bool>이므로 true인 키만 저장
            data.flags = new List<string>();
            if (player.flags != null)
            {
                foreach (var flag in player.flags)
                {
                    if (flag.Value) // true인 플래그만 저장
                        data.flags.Add(flag.Key);
                }
            }
            
            return data;
        }
        
        void ApplySaveData(SaveData data)
        {
            if (data.playerState != null)
            {
                // 플레이어 상태 복원
                player.name = data.playerState.name;
                player.level = data.playerState.level;
                player.exp = data.playerState.exp;
                player.gold = data.playerState.gold;
                player.HP = data.playerState.HP;
                player.MP = data.playerState.MP;
                player.CON = data.playerState.CON;
                player.MNT = data.playerState.MNT;
                player.STR = data.playerState.STR;
                player.DEX = data.playerState.DEX;
                player.INT = data.playerState.INT;
                player.DIV = data.playerState.DIV;
                player.fame = data.playerState.fame;
                player.infamy = data.playerState.infamy;
                
                // 인벤토리 복원
                if (data.inventory != null)
                {
                    player.inventory = new List<string>(data.inventory);
                }
                
                // 장비 복원
                if (data.equips != null)
                {
                    player.equips = data.equips;
                }
                
                // 플래그 복원 - List<string>을 Dictionary<string, bool>로 변환
                if (data.flags != null)
                {
                    player.flags.Clear();
                    foreach (var flagKey in data.flags)
                    {
                        player.flags[flagKey] = true;
                    }
                }
                
                // 게임 상태 복원
                if (gameInstance != null)
                {
                    gameInstance.progress = data.progress;
                    gameInstance.UpdateDisplay();
                }
            }
        }
        
        public void Close()
        {
            Hide();
        }
        
        public void Hide()
        {
            if (saveLoadPanel != null)
                saveLoadPanel.SetActive(false);
        }
        
        // 빠른 저장 (F5)
        public void QuickSave()
        {
            var data = CreateSaveData();
            saveSystem.QuickSave(data);
            Debug.Log("빠른 저장 완료!");
        }
        
        // 빠른 로드 (F9)
        public void QuickLoad()
        {
            var data = saveSystem.LoadGame("autosave");
            if (data != null)
            {
                ApplySaveData(data);
                Debug.Log("빠른 로드 완료!");
            }
        }
    }
    
    // 세이브 슬롯 UI
    public class SaveSlotUI
    {
        private GameObject slotObject;
        private Text nameText;
        private Text levelText;
        private Text timeText;
        private Button button;
        private int index;
        private bool hasData;
        
        public bool HasData => hasData;
        
        public void Create(Transform parent, int slotIndex, System.Action<int> onClick)
        {
            index = slotIndex;
            
            // 슬롯 오브젝트
            slotObject = new GameObject($"Slot_{slotIndex}", typeof(RectTransform));
            slotObject.transform.SetParent(parent, false);
            
            var rect = slotObject.GetComponent<RectTransform>();
            float yPos = 0.9f - (slotIndex >= 0 ? slotIndex : 5) * 0.15f;
            rect.anchorMin = new Vector2(0.05f, yPos - 0.12f);
            rect.anchorMax = new Vector2(0.95f, yPos);
            
            // 배경
            var bg = slotObject.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);
            
            // 버튼
            button = slotObject.AddComponent<Button>();
            button.onClick.AddListener(() => onClick(index));
            
            // 텍스트들
            nameText = UIHelper.CreateText(slotObject.transform, "Name", "빈 슬롯", 14,
                                         new Vector2(0.2f, 0.6f), Color.white);
            
            levelText = UIHelper.CreateText(slotObject.transform, "Level", "", 12,
                                          new Vector2(0.5f, 0.6f), Color.cyan);
            
            timeText = UIHelper.CreateText(slotObject.transform, "Time", "", 10,
                                         new Vector2(0.8f, 0.6f), Color.gray);
        }
        
        public void SetData(SaveInfo info)
        {
            hasData = true;
            nameText.text = $"{info.playerName}";
            levelText.text = $"Lv.{info.level}";
            timeText.text = info.saveTime;
            
            var bg = slotObject.GetComponent<Image>();
            bg.color = new Color(0.3f, 0.3f, 0.4f, 0.9f);
        }
        
        public void SetEmpty()
        {
            hasData = false;
            nameText.text = "빈 슬롯";
            levelText.text = "";
            timeText.text = "";
            
            var bg = slotObject.GetComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);
        }
        
        public void SetAutoSave()
        {
            nameText.text = "자동 저장";
            nameText.color = Color.yellow;
        }
    }
}