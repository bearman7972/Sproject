// Version: v264-R3 - Card Visual Manager (Direct Asset Loading)
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Sproject
{
    /// <summary>
    /// 카드 비주얼 리소스 관리 및 애니메이션
    /// CardHouse 에셋 직접 로드 지원
    /// </summary>
    public class CardVisualManager : MonoBehaviour
    {
        private static CardVisualManager instance;
        public static CardVisualManager Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("CardVisualManager");
                    instance = go.AddComponent<CardVisualManager>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }
        
        // 카드 에셋 경로
        private const string CARD_ASSET_PATH = "Assets/Download/CardHouse/CardHouseCore/Art/GreyWyvernCardSet/";
        private const string ENEMY_ASSET_PATH = "Assets/Download/CardHouse/CardHouseCore/Art/Enemies/";
        
        // 캐시된 스프라이트
        private Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();
        
        // 카드 타입별 문양 매핑
        private readonly Dictionary<CombatCardType, string> suitMapping = new Dictionary<CombatCardType, string>
        {
            { CombatCardType.Attack, "S" },   // Spades = 공격 (검은 스페이드)
            { CombatCardType.Defense, "D" },  // Diamonds = 방어 (빨간 다이아)
            { CombatCardType.Evade, "C" },    // Clubs = 회피 (검은 클로버)
            { CombatCardType.Special, "H" }   // Hearts = 특수 (빨간 하트)
        };
        
        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log("[CardVisualManager] Initialized - Direct asset loading enabled");
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// 카드 스프라이트 직접 로드
        /// </summary>
        public Sprite GetCardSprite(CombatCardType type, int number = 0)
        {
            // 랜덤 번호 사용 (1~13)
            if (number == 0)
                number = Random.Range(1, 14);
            
            string suit = suitMapping.ContainsKey(type) ? suitMapping[type] : "S";
            string fileName = $"{suit}{number:D2}";
            string fullPath = $"{CARD_ASSET_PATH}{fileName}.png";
            
            // 캐시 확인
            if (spriteCache.ContainsKey(fileName))
            {
                return spriteCache[fileName];
            }
            
            // 직접 로드
            Sprite sprite = LoadSpriteFromPath(fullPath);
            
            if (sprite != null)
            {
                spriteCache[fileName] = sprite;
                Debug.Log($"[CardVisualManager] Loaded card sprite: {fileName}");
            }
            else
            {
                Debug.LogWarning($"[CardVisualManager] Failed to load: {fullPath}");
            }
            
            return sprite;
        }
        
        /// <summary>
        /// 몬스터 스프라이트 로드
        /// </summary>
        public Sprite GetMonsterSprite(string monsterName)
        {
            // 한글 이름을 영문으로 변환
            string fileName = ConvertMonsterName(monsterName);
            string fullPath = $"{ENEMY_ASSET_PATH}{fileName}.png";
            
            // 캐시 확인
            if (spriteCache.ContainsKey(fileName))
            {
                return spriteCache[fileName];
            }
            
            // 직접 로드
            Sprite sprite = LoadSpriteFromPath(fullPath);
            
            if (sprite != null)
            {
                spriteCache[fileName] = sprite;
                Debug.Log($"[CardVisualManager] Loaded monster sprite: {fileName}");
            }
            
            return sprite;
        }
        
        /// <summary>
        /// 카드 뒷면 스프라이트
        /// </summary>
        public Sprite GetCardBackSprite(int style = 2)
        {
            string fileName = style < 10 ? $"back{style}" : $"back{(char)('a' + style - 10)}";
            string fullPath = $"{CARD_ASSET_PATH}{fileName}.png";
            
            if (spriteCache.ContainsKey(fileName))
            {
                return spriteCache[fileName];
            }
            
            Sprite sprite = LoadSpriteFromPath(fullPath);
            
            if (sprite != null)
            {
                spriteCache[fileName] = sprite;
            }
            
            return sprite;
        }
        
        /// <summary>
        /// 경로에서 스프라이트 로드
        /// </summary>
        private Sprite LoadSpriteFromPath(string path)
        {
            #if UNITY_EDITOR
            // Editor에서는 AssetDatabase 사용
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null)
            {
                return sprite;
            }
            
            // Texture2D로 시도
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture != null)
            {
                sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), 
                    new Vector2(0.5f, 0.5f), 100f);
                return sprite;
            }
            #else
            // 빌드에서는 Resources 사용 (Resources 폴더에 복사 필요)
            string resourcePath = path.Replace("Assets/Download/CardHouse/CardHouseCore/Art/", "")
                                      .Replace(".png", "");
            return Resources.Load<Sprite>(resourcePath);
            #endif
            
            return null;
        }
        
        /// <summary>
        /// 몬스터 이름 변환
        /// </summary>
        private string ConvertMonsterName(string koreanName)
        {
            Dictionary<string, string> nameMap = new Dictionary<string, string>
            {
                { "슬라임", "slime_a" },
                { "고스트", "ghost" },
                { "오크", "orc" },
                { "드래곤", "dragon" },
                { "네크로맨서", "necro" },
                { "버섯왕", "kingshroom" },
                { "고블린", "goblin" },
                { "닌자", "ninja" },
                { "골렘", "golem" }
            };
            
            if (nameMap.ContainsKey(koreanName))
                return nameMap[koreanName];
                
            return "slime_a"; // 기본값
        }
        
        /// <summary>
        /// 카드 뒤집기 애니메이션
        /// </summary>
        public void FlipCard(GameObject card, bool showFront, float duration = 0.3f)
        {
            if (card == null) return;
            StartCoroutine(FlipCardCoroutine(card, showFront, duration));
        }
        
        IEnumerator FlipCardCoroutine(GameObject card, bool showFront, float duration)
        {
            float elapsed = 0;
            Transform cardTransform = card.transform;
            Image cardImage = card.GetComponent<Image>();
            
            // 현재 스프라이트 저장
            Sprite frontSprite = cardImage.sprite;
            Sprite backSprite = GetCardBackSprite(2);
            
            // 앞면으로 뒤집기
            while (elapsed < duration / 2)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration / 2);
                
                // Y축 회전 (0 -> 90도)
                float angle = Mathf.Lerp(0, 90, t);
                cardTransform.rotation = Quaternion.Euler(0, angle, 0);
                
                yield return null;
            }
            
            // 스프라이트 변경
            cardImage.sprite = showFront ? frontSprite : backSprite;
            
            // 뒷면으로 뒤집기
            elapsed = 0;
            while (elapsed < duration / 2)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration / 2);
                
                // Y축 회전 (90 -> 0도)
                float angle = Mathf.Lerp(90, 0, t);
                cardTransform.rotation = Quaternion.Euler(0, angle, 0);
                
                yield return null;
            }
            
            cardTransform.rotation = Quaternion.identity;
        }
        
        /// <summary>
        /// 카드 드로우 애니메이션
        /// </summary>
        public void DrawCardAnimation(GameObject card, Vector3 fromPos, Vector3 toPos, float duration = 0.5f)
        {
            if (card == null) return;
            StartCoroutine(DrawCardCoroutine(card, fromPos, toPos, duration));
        }
        
        IEnumerator DrawCardCoroutine(GameObject card, Vector3 fromPos, Vector3 toPos, float duration)
        {
            card.transform.position = fromPos;
            card.transform.localScale = Vector3.zero;
            
            // 카드 뒷면으로 시작
            Image cardImage = card.GetComponent<Image>();
            Sprite originalSprite = cardImage.sprite;
            cardImage.sprite = GetCardBackSprite(2);
            
            float elapsed = 0;
            
            // 이동 + 확대
            while (elapsed < duration * 0.7f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (duration * 0.7f);
                
                card.transform.position = Vector3.Lerp(fromPos, toPos, t);
                card.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
                
                yield return null;
            }
            
            // 카드 뒤집기
            yield return FlipCardCoroutine(card, true, 0.3f);
            cardImage.sprite = originalSprite;
        }
        
        /// <summary>
        /// 카드 사용 효과
        /// </summary>
        public void PlayCardUseEffect(GameObject card, Vector3 targetPos)
        {
            if (card == null) return;
            StartCoroutine(CardUseEffectCoroutine(card, targetPos));
        }
        
        IEnumerator CardUseEffectCoroutine(GameObject card, Vector3 targetPos)
        {
            float duration = 0.3f;
            float elapsed = 0;
            
            Vector3 startPos = card.transform.position;
            Vector3 startScale = card.transform.localScale;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // 이동
                card.transform.position = Vector3.Lerp(startPos, targetPos, t);
                
                // 크기 축소
                card.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
                
                // 회전
                card.transform.rotation = Quaternion.Euler(0, 0, t * 360);
                
                // 페이드
                CanvasGroup cg = card.GetComponent<CanvasGroup>();
                if (cg != null)
                {
                    cg.alpha = 1 - t;
                }
                
                yield return null;
            }
            
            Destroy(card);
        }
    }
}