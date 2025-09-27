using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace Sproject
{
    /// <summary>
    /// CardHouse의 CardGroup 시스템을 참고한 카드 그룹 관리
    /// 손패, 덱, 슬롯 등 카드 영역을 관리
    /// </summary>
    public class CardGroupManager : MonoBehaviour
    {
        public enum GroupType
        {
            Hand,       // 손패
            PlayerSlots,// 플레이어 전투 슬롯
            EnemySlots, // 적 전투 슬롯
            Deck,       // 덱
            Discard,    // 버린 카드 더미
            Preview     // 미리보기 영역
        }
        
        public enum LayoutMode
        {
            Horizontal,     // 가로 정렬
            Vertical,       // 세로 정렬
            Grid,           // 그리드
            Fan,            // 부채꼴
            Stack           // 겹쳐서
        }
        
        [System.Serializable]
        public class GroupSettings
        {
            public GroupType type;
            public Transform container;
            public int maxCards = 10;
            public LayoutMode layout = LayoutMode.Horizontal;
            public float spacing = 150f;
            public bool allowDrop = true;
            public bool autoSort = true;
            public Vector2 cardSize = new Vector2(120, 180);
        }
        
        [Header("Groups")]
        [SerializeField] private GroupSettings[] groupSettings;
        
        // 그룹별 카드 목록
        private Dictionary<GroupType, List<CardView>> cardsByGroup = new Dictionary<GroupType, List<CardView>>();
        private Dictionary<GroupType, GroupSettings> settingsMap = new Dictionary<GroupType, GroupSettings>();
        
        // 드래그 상태
        private CardView draggingCard = null;
        private GroupType? dragOriginGroup = null;
        
        // 이벤트
        public System.Action<CardView, GroupType, GroupType> OnCardMoved;
        public System.Action<GroupType> OnGroupChanged;
        
        private static CardGroupManager _instance;
        public static CardGroupManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<CardGroupManager>();
                }
                return _instance;
            }
        }
        
        private void Awake()
        {
            _instance = this;
            InitializeGroups();
        }
        
        private void InitializeGroups()
        {
            foreach (var setting in groupSettings)
            {
                cardsByGroup[setting.type] = new List<CardView>();
                settingsMap[setting.type] = setting;
            }
        }
        
        /// <summary>
        /// 카드를 그룹에 추가 (CardHouse의 Mount 참고)
        /// </summary>
        public bool AddCard(CardView card, GroupType group, int? index = null)
        {
            if (card == null) return false;
            
            var settings = GetSettings(group);
            if (settings == null) return false;
            
            // 수량 제한 체크
            if (cardsByGroup[group].Count >= settings.maxCards)
            {
                Debug.LogWarning($"[CardGroup] Group {group} is full ({settings.maxCards} cards)");
                return false;
            }
            
            // 기존 그룹에서 제거
            RemoveCardFromAllGroups(card);
            
            // 새 그룹에 추가
            if (index.HasValue && index.Value >= 0 && index.Value <= cardsByGroup[group].Count)
            {
                cardsByGroup[group].Insert(index.Value, card);
            }
            else
            {
                cardsByGroup[group].Add(card);
            }
            
            // 부모 설정
            if (settings.container != null)
            {
                card.transform.SetParent(settings.container);
            }
            
            // 정렬
            if (settings.autoSort)
            {
                ApplyLayout(group);
            }
            
            Debug.Log($"[CardGroup] Card {card.name} added to {group}");
            OnGroupChanged?.Invoke(group);
            
            return true;
        }
        
        /// <summary>
        /// 카드를 그룹에서 제거 (CardHouse의 UnMount 참고)
        /// </summary>
        public bool RemoveCard(CardView card, GroupType group)
        {
            if (!cardsByGroup[group].Contains(card)) return false;
            
            cardsByGroup[group].Remove(card);
            
            // 정렬
            var settings = GetSettings(group);
            if (settings != null && settings.autoSort)
            {
                ApplyLayout(group);
            }
            
            Debug.Log($"[CardGroup] Card {card.name} removed from {group}");
            OnGroupChanged?.Invoke(group);
            
            return true;
        }
        
        private void RemoveCardFromAllGroups(CardView card)
        {
            foreach (var group in cardsByGroup.Keys.ToList())
            {
                RemoveCard(card, group);
            }
        }
        
        /// <summary>
        /// 레이아웃 적용 (CardHouse의 ApplyStrategy 참고)
        /// </summary>
        public void ApplyLayout(GroupType group)
        {
            var settings = GetSettings(group);
            if (settings == null) return;
            
            var cards = cardsByGroup[group];
            if (cards.Count == 0) return;
            
            switch (settings.layout)
            {
                case LayoutMode.Horizontal:
                    ApplyHorizontalLayout(cards, settings);
                    break;
                    
                case LayoutMode.Vertical:
                    ApplyVerticalLayout(cards, settings);
                    break;
                    
                case LayoutMode.Grid:
                    ApplyGridLayout(cards, settings);
                    break;
                    
                case LayoutMode.Fan:
                    ApplyFanLayout(cards, settings);
                    break;
                    
                case LayoutMode.Stack:
                    ApplyStackLayout(cards, settings);
                    break;
            }
        }
        
        private void ApplyHorizontalLayout(List<CardView> cards, GroupSettings settings)
        {
            float totalWidth = (cards.Count - 1) * settings.spacing;
            float startX = -totalWidth * 0.5f;
            
            for (int i = 0; i < cards.Count; i++)
            {
                Vector3 targetPos = new Vector3(startX + i * settings.spacing, 0, -i * 0.1f);
                
                // CardAnimationController가 있으면 부드럽게 이동
                var animator = cards[i].GetComponent<CardAnimationController>();
                if (animator != null)
                {
                    animator.MoveTo(targetPos);
                }
                else
                {
                    cards[i].transform.localPosition = targetPos;
                }
                
                // 정렬 순서
                var canvas = cards[i].GetComponent<Canvas>();
                if (canvas != null)
                {
                    canvas.sortingOrder = i;
                }
            }
        }
        
        private void ApplyVerticalLayout(List<CardView> cards, GroupSettings settings)
        {
            float startY = (cards.Count - 1) * settings.spacing * 0.5f;
            
            for (int i = 0; i < cards.Count; i++)
            {
                Vector3 targetPos = new Vector3(0, startY - i * settings.spacing, -i * 0.1f);
                
                var animator = cards[i].GetComponent<CardAnimationController>();
                if (animator != null)
                {
                    animator.MoveTo(targetPos);
                }
                else
                {
                    cards[i].transform.localPosition = targetPos;
                }
            }
        }
        
        private void ApplyGridLayout(List<CardView> cards, GroupSettings settings)
        {
            int columns = Mathf.CeilToInt(Mathf.Sqrt(cards.Count));
            int rows = Mathf.CeilToInt((float)cards.Count / columns);
            
            for (int i = 0; i < cards.Count; i++)
            {
                int col = i % columns;
                int row = i / columns;
                
                float x = (col - columns * 0.5f + 0.5f) * settings.spacing;
                float y = (row - rows * 0.5f + 0.5f) * -settings.spacing;
                
                Vector3 targetPos = new Vector3(x, y, -i * 0.1f);
                
                var animator = cards[i].GetComponent<CardAnimationController>();
                if (animator != null)
                {
                    animator.MoveTo(targetPos);
                }
                else
                {
                    cards[i].transform.localPosition = targetPos;
                }
            }
        }
        
        private void ApplyFanLayout(List<CardView> cards, GroupSettings settings)
        {
            float angleStep = 5f; // 카드 간 각도
            float totalAngle = (cards.Count - 1) * angleStep;
            float startAngle = -totalAngle * 0.5f;
            float radius = 500f; // 부채꼴 반지름
            
            for (int i = 0; i < cards.Count; i++)
            {
                float angle = startAngle + i * angleStep;
                float rad = angle * Mathf.Deg2Rad;
                
                float x = Mathf.Sin(rad) * radius;
                float y = -radius + Mathf.Cos(rad) * radius + 100f;
                
                Vector3 targetPos = new Vector3(x, y, -i * 0.1f);
                Quaternion targetRot = Quaternion.Euler(0, 0, -angle);
                
                var animator = cards[i].GetComponent<CardAnimationController>();
                if (animator != null)
                {
                    animator.MoveTo(targetPos);
                    animator.RotateTo(targetRot);
                }
                else
                {
                    cards[i].transform.localPosition = targetPos;
                    cards[i].transform.localRotation = targetRot;
                }
            }
        }
        
        private void ApplyStackLayout(List<CardView> cards, GroupSettings settings)
        {
            for (int i = 0; i < cards.Count; i++)
            {
                Vector3 targetPos = new Vector3(i * 2f, i * 2f, -i * 0.1f);
                
                var animator = cards[i].GetComponent<CardAnimationController>();
                if (animator != null)
                {
                    animator.MoveTo(targetPos);
                }
                else
                {
                    cards[i].transform.localPosition = targetPos;
                }
            }
        }
        
        /// <summary>
        /// 카드 섞기 (CardHouse의 Shuffle 참고)
        /// </summary>
        public void ShuffleGroup(GroupType group)
        {
            var cards = cardsByGroup[group];
            if (cards.Count <= 1) return;
            
            // Fisher-Yates shuffle
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                var temp = cards[i];
                cards[i] = cards[j];
                cards[j] = temp;
            }
            
            ApplyLayout(group);
            Debug.Log($"[CardGroup] Group {group} shuffled");
        }
        
        /// <summary>
        /// 그룹 간 카드 이동
        /// </summary>
        public bool MoveCard(CardView card, GroupType from, GroupType to, int? index = null)
        {
            if (!cardsByGroup[from].Contains(card))
            {
                Debug.LogWarning($"[CardGroup] Card not in source group {from}");
                return false;
            }
            
            if (RemoveCard(card, from))
            {
                if (AddCard(card, to, index))
                {
                    OnCardMoved?.Invoke(card, from, to);
                    return true;
                }
            }
            
            return false;
        }
        
        /// <summary>
        /// 가장 가까운 인덱스 찾기 (드래그 드롭용)
        /// </summary>
        public int GetClosestIndex(GroupType group, Vector3 worldPos)
        {
            var cards = cardsByGroup[group];
            if (cards.Count == 0) return 0;
            
            float minDist = float.MaxValue;
            int closestIndex = cards.Count;
            
            for (int i = 0; i <= cards.Count; i++)
            {
                Vector3 checkPos;
                
                if (i < cards.Count)
                {
                    checkPos = cards[i].transform.position;
                }
                else if (cards.Count > 0)
                {
                    // 마지막 위치 다음
                    var lastCard = cards[cards.Count - 1];
                    var settings = GetSettings(group);
                    checkPos = lastCard.transform.position + Vector3.right * settings.spacing;
                }
                else
                {
                    checkPos = settingsMap[group].container.position;
                }
                
                float dist = Vector3.Distance(worldPos, checkPos);
                if (dist < minDist)
                {
                    minDist = dist;
                    closestIndex = i;
                }
            }
            
            return closestIndex;
        }
        
        // 유틸리티 메서드들
        public List<CardView> GetCards(GroupType group)
        {
            return new List<CardView>(cardsByGroup[group]);
        }
        
        public int GetCardCount(GroupType group)
        {
            return cardsByGroup[group].Count;
        }
        
        public bool HasRoom(GroupType group)
        {
            var settings = GetSettings(group);
            return settings != null && cardsByGroup[group].Count < settings.maxCards;
        }
        
        public GroupSettings GetSettings(GroupType group)
        {
            return settingsMap.ContainsKey(group) ? settingsMap[group] : null;
        }
        
        public void ClearGroup(GroupType group)
        {
            var cards = GetCards(group);
            foreach (var card in cards)
            {
                RemoveCard(card, group);
            }
        }
        
        /// <summary>
        /// 드래그 시작 처리
        /// </summary>
        public void OnDragStart(CardView card)
        {
            draggingCard = card;
            
            // 어느 그룹에서 드래그 시작했는지 찾기
            foreach (var kvp in cardsByGroup)
            {
                if (kvp.Value.Contains(card))
                {
                    dragOriginGroup = kvp.Key;
                    break;
                }
            }
            
            Debug.Log($"[CardGroup] Drag started: {card.name} from {dragOriginGroup}");
        }
        
        /// <summary>
        /// 드래그 끝 처리
        /// </summary>
        public void OnDragEnd(CardView card, Vector3 dropPosition)
        {
            if (draggingCard != card) return;
            
            // 드롭 위치에서 가장 가까운 그룹 찾기
            GroupType? targetGroup = null;
            float minDist = float.MaxValue;
            
            foreach (var setting in groupSettings)
            {
                if (!setting.allowDrop) continue;
                if (setting.container == null) continue;
                
                float dist = Vector3.Distance(dropPosition, setting.container.position);
                if (dist < minDist && dist < 200f) // 200 픽셀 이내
                {
                    minDist = dist;
                    targetGroup = setting.type;
                }
            }
            
            // 이동 처리
            if (targetGroup.HasValue && dragOriginGroup.HasValue)
            {
                if (targetGroup.Value != dragOriginGroup.Value)
                {
                    int index = GetClosestIndex(targetGroup.Value, dropPosition);
                    MoveCard(card, dragOriginGroup.Value, targetGroup.Value, index);
                }
                else
                {
                    // 같은 그룹 내 재정렬
                    ApplyLayout(targetGroup.Value);
                }
            }
            else if (dragOriginGroup.HasValue)
            {
                // 원래 위치로 복귀
                ApplyLayout(dragOriginGroup.Value);
            }
            
            draggingCard = null;
            dragOriginGroup = null;
            
            Debug.Log($"[CardGroup] Drag ended: {card.name} to {targetGroup}");
        }
    }
}