// Version: v264-R2 - Card Resource Loader (Fixed Path)
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

namespace Sproject
{
    /// <summary>
    /// CardHouse 에셋의 리소스를 로드하고 관리
    /// </summary>
    public class CardResourceLoader : MonoBehaviour
    {
        private static CardResourceLoader instance;
        public static CardResourceLoader Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("CardResourceLoader");
                    instance = go.AddComponent<CardResourceLoader>();
                }
                return instance;
            }
        }
        
        // CardHouse 실제 경로
        private const string CARDHOUSE_PATH = "Assets/Download/CardHouse/CardHouseCore/Art/";
        private const string RESOURCES_PATH = "Assets/Resources/Images/";
        
        // 리소스 타입별 경로
        public enum ResourceType
        {
            Card,
            Monster,
            Icon,
            Particle
        }
        
        // 카드 타입별 매핑
        private readonly Dictionary<CombatCardType, string> cardTypeMapping = new Dictionary<CombatCardType, string>
        {
            { CombatCardType.Attack, "S" },   // Spades = 공격
            { CombatCardType.Defense, "D" },  // Diamonds = 방어  
            { CombatCardType.Evade, "C" },    // Clubs = 회피
            { CombatCardType.Special, "H" }   // Hearts = 특수
        };
        
        // 몬스터 이름 매핑 (한글 → 영문)
        private readonly Dictionary<string, string> monsterNameMapping = new Dictionary<string, string>
        {
            { "슬라임", "slime_a" },
            { "고스트", "ghost" },
            { "오크", "orc" },
            { "드래곤", "dragon" },
            { "네크로맨서", "necro" },
            { "버섯왕", "kingshroom" },
            { "고블린", "goblin" },
            { "닌자", "ninja" },
            { "골렘", "golem" },
            { "해적", "pirate" }
        };
        
        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log("[CardResourceLoader] Initialized");
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// Resources.Load를 사용해서 스프라이트 로드
        /// </summary>
        public Sprite LoadSprite(string spriteName, ResourceType type)
        {
            string path = GetResourcePath(spriteName, type);
            
            // Resources.Load는 Resources 폴더 아래 경로만 필요 (확장자 제외)
            string resourcePath = path.Replace("Images/", "");
            if (resourcePath.EndsWith(".png"))
                resourcePath = resourcePath.Replace(".png", "");
                
            Sprite sprite = Resources.Load<Sprite>(resourcePath);
            
            if (sprite == null)
            {
                Debug.LogWarning($"[CardResourceLoader] Failed to load sprite: {resourcePath}");
            }
            
            return sprite;
        }
        
        /// <summary>
        /// 직접 경로로 스프라이트 로드 (Editor 전용)
        /// </summary>
        public Sprite LoadSpriteDirectly(string fullPath)
        {
            #if UNITY_EDITOR
            Sprite sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(fullPath);
            if (sprite != null)
            {
                return sprite;
            }
            #endif
            
            return null;
        }
        
        /// <summary>
        /// 카드 타입에 맞는 스프라이트 이름 반환
        /// </summary>
        public string GetRecommendedCardSprite(CombatCardType type, int number)
        {
            if (!cardTypeMapping.ContainsKey(type))
                return "back2"; // 기본 뒷면
                
            string prefix = cardTypeMapping[type];
            string cardNumber = number.ToString("D2"); // 01, 02, ... 13
            
            return $"{prefix}{cardNumber}";
        }
        
        /// <summary>
        /// 몬스터 이름에 맞는 스프라이트 이름 반환
        /// </summary>
        public string GetMonsterSpriteName(string koreanName)
        {
            if (monsterNameMapping.ContainsKey(koreanName))
                return monsterNameMapping[koreanName];
                
            // 매핑 없으면 기본 슬라임
            return "slime_a";
        }
        
        /// <summary>
        /// 리소스 경로 반환
        /// </summary>
        private string GetResourcePath(string fileName, ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Card:
                    return $"Images/Cards/{fileName}";
                    
                case ResourceType.Monster:
                    return $"Images/Enemies/{fileName}";
                    
                case ResourceType.Icon:
                    return $"Images/Icons/{fileName}";
                    
                case ResourceType.Particle:
                    return $"Images/Particles/{fileName}";
                    
                default:
                    return $"Images/{fileName}";
            }
        }
        
#if UNITY_EDITOR
        /// <summary>
        /// CardHouse 에셋을 Resources 폴더로 복사 (Editor 전용)
        /// </summary>
        [MenuItem("Tools/Sproject/Copy CardHouse Assets to Resources")]
        public static void CopyAssetsToResources()
        {
            Debug.Log("[CardResourceLoader] Copying CardHouse assets to Resources...");
            
            // 폴더 생성
            CreateResourceFolders();
            
            // 카드 이미지 복사
            CopyCardImages();
            
            // 몬스터 이미지 복사
            CopyMonsterImages();
            
            // 아이콘 복사
            CopyIcons();
            
            AssetDatabase.Refresh();
            Debug.Log("[CardResourceLoader] Copy complete! Refresh Unity if images don't appear.");
        }
        
        static void CreateResourceFolders()
        {
            string[] folders = new[]
            {
                "Assets/Resources/Images",
                "Assets/Resources/Images/Cards",
                "Assets/Resources/Images/Enemies",
                "Assets/Resources/Images/Icons",
                "Assets/Resources/Images/Particles"
            };
            
            foreach (var folder in folders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
                    string newFolder = Path.GetFileName(folder);
                    AssetDatabase.CreateFolder(parent, newFolder);
                    Debug.Log($"Created folder: {folder}");
                }
            }
        }
        
        static void CopyCardImages()
        {
            string sourcePath = CARDHOUSE_PATH + "GreyWyvernCardSet/";
            string destPath = RESOURCES_PATH + "Cards/";
            
            // 플레잉 카드 복사
            string[] suits = new[] { "C", "D", "H", "S" };
            foreach (var suit in suits)
            {
                for (int i = 1; i <= 13; i++)
                {
                    string fileName = $"{suit}{i:D2}.png";
                    CopyAsset(sourcePath + fileName, destPath + fileName);
                }
            }
            
            // 카드 뒷면 복사
            string[] backs = new[] { "back2", "back3", "back4", "back5", "back6", "back7", "back8", "back9", "backa", "backb", "backc", "backd" };
            foreach (var back in backs)
            {
                CopyAsset(sourcePath + back + ".png", destPath + back + ".png");
            }
            
            // 조커 복사
            CopyAsset(sourcePath + "joker1.png", destPath + "joker1.png");
            CopyAsset(sourcePath + "joker2.png", destPath + "joker2.png");
        }
        
        static void CopyMonsterImages()
        {
            string sourcePath = CARDHOUSE_PATH + "Enemies/";
            string destPath = RESOURCES_PATH + "Enemies/";
            
            // Enemies 폴더가 있는지 확인
            if (Directory.Exists(sourcePath))
            {
                var files = Directory.GetFiles(sourcePath, "*.png");
                foreach (var file in files)
                {
                    string fileName = Path.GetFileName(file);
                    CopyAsset(sourcePath + fileName, destPath + fileName);
                }
            }
        }
        
        static void CopyIcons()
        {
            string sourcePath = CARDHOUSE_PATH + "famfamfam_mini_icons/";
            string destPath = RESOURCES_PATH + "Icons/";
            
            // 주요 아이콘만 복사
            string[] importantIcons = new[]
            {
                "icon_wand.gif",
                "icon_security.gif", 
                "action_refresh.gif",
                "icon_favourites.gif",
                "icon_info.gif",
                "icon_accept.gif",
                "icon_error.gif",
                "page_key.gif"
            };
            
            foreach (var icon in importantIcons)
            {
                CopyAsset(sourcePath + icon, destPath + icon.Replace(".gif", ".png"));
            }
        }
        
        static void CopyAsset(string source, string dest)
        {
            if (File.Exists(source))
            {
                AssetDatabase.CopyAsset(source, dest);
                Debug.Log($"Copied: {Path.GetFileName(source)}");
            }
            else
            {
                Debug.LogWarning($"Source not found: {source}");
            }
        }
#endif
        
        /// <summary>
        /// CardHouse 경로에서 직접 카드 스프라이트 로드
        /// </summary>
        public Sprite GetCardSprite(CombatCardType type, int number = 1)
        {
            string prefix = cardTypeMapping.ContainsKey(type) ? cardTypeMapping[type] : "S";
            string cardFile = $"{prefix}{number:D2}";
            
            // 먼저 Resources에서 시도
            Sprite sprite = LoadSprite($"Cards/{cardFile}", ResourceType.Card);
            
            // Resources에 없으면 직접 경로로 시도
            if (sprite == null)
            {
                string directPath = $"{CARDHOUSE_PATH}GreyWyvernCardSet/{cardFile}.png";
                sprite = LoadSpriteDirectly(directPath);
            }
            
            return sprite;
        }
        
        /// <summary>
        /// 카드 뒷면 스프라이트 로드
        /// </summary>
        public Sprite GetCardBackSprite(int style = 2)
        {
            string backName = style < 10 ? $"back{style}" : $"back{(char)('a' + style - 10)}";
            
            // Resources에서 시도
            Sprite sprite = LoadSprite($"Cards/{backName}", ResourceType.Card);
            
            // 직접 경로로 시도
            if (sprite == null)
            {
                string directPath = $"{CARDHOUSE_PATH}GreyWyvernCardSet/{backName}.png";
                sprite = LoadSpriteDirectly(directPath);
            }
            
            return sprite;
        }
    }
}
