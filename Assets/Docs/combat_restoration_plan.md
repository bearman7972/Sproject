# 🎮 전투 시스템 완전 복구 계획 (v147)

## 📸 스크린샷 분석 (원본 전투 UI)
- **상단**: 플레이어/몬스터 HP 바 (녹색)
- **중앙**: 3개 카드 슬롯 (플레이어/몬스터 각각)
- **하단**: 손패 카드들 (드래그 가능)
- **우측**: 턴/페이즈 정보
- **카드 배치**: 물리적으로 카드를 슬롯에 드래그

## 🔥 핵심 문제점
1. **DeckCombatUI가 전혀 표시 안 됨**
2. **Game.cs에서 DeckCombatUI 생성/초기화 안 함**
3. **스토리에서 전투 선택 시 SimpleBattleUI만 나옴**
4. **카드 슬롯 UI 오브젝트들이 씬에 없음**

## ✅ 복구해야 할 핵심 기능들

### 1. **DeckCombatUI 완전 복구**
```csharp
// DeckCombatUI.cs가 실제로 화면에 표시되도록
public class DeckCombatUI : MonoBehaviour
{
    // 3슬롯 시스템
    private Transform[] playerSlots = new Transform[3];
    private Transform[] monsterSlots = new Transform[3];
    
    // 카드 드래그 & 드롭
    private bool isDragging = false;
    private GameObject draggedCard;
    
    // 손패 표시
    private Transform cardHandContainer;
    private List<GameObject> handCards;
}
```

### 2. **Game.cs 수정 필요**
```csharp
// Game.cs에 추가해야 할 내용
void StartDeckCombat(Monster monster)
{
    // SimpleBattleUI 대신 DeckCombatUI 사용
    if (deckCombatUI == null)
    {
        var gameRoot = GameObject.Find("GameRoot");
        deckCombatUI = gameRoot.AddComponent<DeckCombatUI>();
    }
    
    // DeckCombatSystem 초기화
    if (deckCombatSystem == null)
    {
        deckCombatSystem = new DeckCombatSystem(player, inventorySystem);
    }
    
    // 전투 UI 표시
    deckCombatUI.ShowCombatPanel();
    deckCombatUI.InitializeCombat(deckCombatSystem);
    
    // 전투 시작
    deckCombatSystem.StartCombat(monster);
}
```

### 3. **카드 슬롯 UI 생성**
```csharp
// DeckCombatUI_CreateUI.cs에서 생성해야 할 UI
void CreateSlots()
{
    // 플레이어 슬롯 3개
    for (int i = 0; i < 3; i++)
    {
        var slot = CreateSlot($"PlayerSlot{i}", 
            new Vector2(-200 + i * 200, -100));
        playerSlots[i] = slot.transform;
        
        // 슬롯 시각화
        var slotBg = slot.GetComponent<Image>();
        slotBg.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
    }
    
    // 몬스터 슬롯 3개
    for (int i = 0; i < 3; i++)
    {
        var slot = CreateSlot($"MonsterSlot{i}", 
            new Vector2(-200 + i * 200, 100));
        monsterSlots[i] = slot.transform;
    }
}
```

### 4. **카드 드래그 시스템**
```csharp
public class CardDragHandler : MonoBehaviour, 
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 originalPosition;
    private Transform originalParent;
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        originalPosition = transform.position;
        originalParent = transform.parent;
        
        // 드래그 중 최상위로
        transform.SetParent(canvas.transform);
        GetComponent<CanvasGroup>().blocksRaycasts = false;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        // 슬롯 위에 놓았는지 체크
        if (IsOverSlot(eventData))
        {
            PlaceCardInSlot();
        }
        else
        {
            // 원위치로
            transform.position = originalPosition;
            transform.SetParent(originalParent);
        }
    }
}
```

### 5. **전투 흐름 복구**
```
1. 전투 시작 → 카드 3장 드로우
2. 배치 페이즈 (30초) → 카드를 슬롯에 드래그
3. 확인 버튼 → 몬스터도 카드 배치
4. 결과 페이즈 → 슬롯별 대결
5. HP 업데이트 → 다음 턴
```

### 6. **크리티컬 슬롯 시각화**
```csharp
void HighlightCriticalSlot(int slot)
{
    // 번개 아이콘 표시
    var icon = Instantiate(lightningIconPrefab);
    icon.transform.SetParent(playerSlots[slot]);
    
    // 노란색 테두리
    var outline = playerSlots[slot].GetComponent<Outline>();
    outline.effectColor = Color.yellow;
    outline.effectDistance = new Vector2(3, 3);
    
    // 펄스 애니메이션
    StartCoroutine(PulseAnimation(playerSlots[slot]));
}
```

## 🔧 즉시 수정 작업

### STEP 1: Game.cs 수정
```csharp
// StartCombatWithMonster 메서드 수정
void StartCombatWithMonster()
{
    // SimpleBattleUI 제거
    // StartDeckCombat 호출로 변경
    var monster = GetCurrentMonster();
    StartDeckCombat(monster);
}
```

### STEP 2: DeckCombatUI 활성화
```csharp
public void ShowCombatPanel()
{
    if (combatPanel == null)
    {
        CreateCombatUI(); // UI 생성
    }
    
    combatPanel.SetActive(true);
    gamePlayPanel.SetActive(false); // 스토리 UI 숨김
}
```

### STEP 3: 카드 생성 및 표시
```csharp
void CreateHandCards()
{
    // 손패 카드 생성
    foreach (var card in combatSystem.PlayerHand)
    {
        var cardObj = CreateCardObject(card);
        cardObj.transform.SetParent(cardHandContainer);
        
        // 드래그 컴포넌트 추가
        cardObj.AddComponent<CardDragHandler>();
        
        handCards.Add(cardObj);
    }
}
```

## 📝 SEED 업데이트 내용

```
[SEED v147]
Root:Sproject | Scene:Main | Obj:GameRoot
Scope:DeckCombatUI 완전 복구
State:Broken-SimpleBattle만 작동
Files(Fix필요):
  - Game.cs: StartDeckCombat 메서드 추가
  - DeckCombatUI.cs: ShowCombatPanel 구현
  - DeckCombatUI_CreateUI.cs: 슬롯 생성 코드
  - CardDragHandler.cs: 새로 생성 필요
Decisions:SimpleBattleUI 완전 제거, DeckCombat으로 통일
Next:
  1. Game.cs에서 DeckCombatUI 초기화
  2. 카드 슬롯 UI 오브젝트 생성
  3. 카드 드래그 시스템 구현
  4. 전투 흐름 테스트
START v147:2025-01-11 19:00 | refs=combat_analysis
```

## 🚨 주의사항
- **SimpleBattleSystem/UI 완전 제거**
- **모든 전투는 DeckCombatSystem/UI 사용**
- **F3 테스트도 DeckCombat으로 변경**
- **스토리 전투 선택 시 DeckCombat 호출**

## 🎯 최종 목표
스크린샷과 동일한 UI:
- 3개 카드 슬롯 (드래그 가능)
- HP 바 상단 표시
- 손패 하단 표시
- 카드 배치 후 대결
- 크리티컬 슬롯 효과