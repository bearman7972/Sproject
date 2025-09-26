# 다음 세션 v164 개발 정리

## 🔴 현재 상태
- **최종 버전**: v163 (카드 전투 시스템 완성)
- **Unity**: 2023.2 LTS
- **프로젝트 루트**: C:\Users\gomgom\Desktop\project\Sproject

## ⚠️ 긴급 수정 필요 - 에러
```
NullReferenceException: Object reference not set to an instance of an object
Sproject.CardView.Initialize (at Assets/Scripts/Combat/UI/CardView.cs:65)
```

**원인**: `originalPosition = rectTransform.localPosition;` 에서 rectTransform이 null
**해결책**:
```csharp
// CardView.cs line 61-65 수정
public void Initialize(CardInstance card, CardCombatUI ui)
{
    cardInstance = card;
    combatUI = ui;
    card.cardObject = gameObject;
    
    // null 체크 추가
    if (rectTransform == null)
        rectTransform = GetComponent<RectTransform>();
    
    // 원래 위치 정보 저장
    originalParent = transform.parent;
    originalPosition = rectTransform.localPosition;
    originalSiblingIndex = transform.GetSiblingIndex();
    
    UpdateCardVisual();
}
```

## 📋 개발 필요 사항

### 1. 더블클릭 빠른 배치 기능
- **현재**: Shift+클릭 코드가 있지만 미완성 (line 127-133 제거 필요)
- **목표**: 카드 더블클릭 시 빈 슬롯 순서대로 자동 배치
- **구현 위치**: CardView.cs OnPointerClick 메서드

### 2. 하이라이트 + 슬롯 클릭 배치 개선
- **현재**: 부분 구현됨 (selectedCard 시스템 있음)
- **목표**: 카드 선택 → 빈 슬롯 클릭 → 즉시 배치
- **파일**: CardSlot.cs, CardView.cs

### 3. 카드 충돌 연출 강화
- **현재**: 중앙으로 이동 + 스케일 변화만 있음
- **필요**: 
  - 실제 충돌 파티클 효과
  - 충돌음 (SFX)
  - 화면 흔들림
  - 데미지 팝업
- **파일**: CardCombatUI.cs BattleAnimation 메서드

### 4. 실시간 체력 변동
- **현재**: 전투 끝나고 한 번에 체력 감소
- **필요**: 카드 충돌 시점에 즉시 HP바 변화
- **위치**: CardCombatUI.cs line 850-900 근처

### 5. 전투 종료 버그
- **증상**: 한 번 공격하면 전투가 바로 끝남
- **의심 위치**: 
  - CardCombatSystem.cs의 CheckCombatEnd() 메서드
  - 턴 카운트 로직
  - 몬스터 HP 체크 로직

## 🗂️ 핵심 파일 경로
```
Assets/Scripts/Combat/
├── CardCombatSystem.cs     // 전투 로직, 턴 시스템
├── CardCombatUI.cs         // UI 매니저, 애니메이션
├── CardData.cs            // 카드 데이터 구조
├── CardSlot.cs           // 슬롯 시스템
└── UI/
    └── CardView.cs       // 카드 뷰 (에러 위치)
```

## 🔧 시작 절차
1. Unity 열기 (이미 열려있음)
2. 콘솔 에러 클리어
3. CardView.cs line 65 수정 (null 체크 추가)
4. Play 모드 진입
5. F3 키로 전투 테스트

## 💬 다음 세션 시작 메시지
```
이전 세션 v163에서 카드 전투 시스템을 완성했는데, 몇 가지 버그와 개선사항이 있습니다:

1. CardView.cs:65 NullReference 에러 수정 필요
2. 더블클릭 빠른 배치 기능 구현
3. 카드 충돌 연출 강화 (파티클, 사운드, 데미지 팝업)
4. 실시간 체력 변동 구현
5. 전투가 한 번 공격 후 바로 끝나는 버그 수정

v164로 진행해주세요.
```

## 📝 추가 메모
- **Shift+클릭 코드 제거**: CardView.cs line 127-133은 미완성 코드이므로 제거
- **카드 배치 방식**: 드래그&드롭과 클릭→슬롯 방식만 유지
- **연출 우선순위**: 실시간 체력 변동 > 충돌 연출 > 더블클릭 기능
