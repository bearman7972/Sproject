# 전투 시스템 분석 및 정리
// Version: v149
// Date: 2025-01-11

## 🎮 발견된 전투 시스템들

### 1. **SimpleBattleSystem.cs**
- 위치: Scripts/Systems/
- 상태: 기본 전투
- 특징: 단순한 턴제 전투

### 2. **CardBattleSystem.cs** ⭐
- 위치: Scripts/Systems/
- 버전: v84 - Clean Rebuild
- 특징:
  - 기본 카드 전투 (Strike/Defend)
  - 에너지 시스템 (3 에너지)
  - 카드 5장 드로우
  - 콤보 시스템
  - 버프/디버프
  - 몬스터 AI (Intent 시스템)
  - **CardReveal 시스템 임시 비활성화 (v91)**

### 3. **DeckCombatSystem.cs** ⭐⭐⭐ (찾던 시스템!)
- 위치: Scripts/Systems/
- 버전: v84 - Clean Rebuild (Restored from backup)
- 특징:
  - ✅ **전투력(CP)에 따라 3~7장 카드 지급**
  - ✅ **3슬롯 카드 배치 시스템**
  - ✅ **공격/방어/회피/특수 카드 타입**
  - ✅ **크리티컬 존 (1개 슬롯 2배 효과)**
  - ✅ **부정 특성 (카드 공개)**
  - ✅ **한국어 카드 타입 (KoreanCardType)**
  - CP 시스템 (Combat Power)
  - 에너지 시스템 (0~4)

### 4. **DeckBattleSystem.cs**
- 위치: Scripts/Systems/
- 상태: 중간 버전
- 용도: DeckCombat의 이전 버전

## 🎨 UI 시스템들

### 전투 UI
1. **SimpleBattleUI.cs** - SimpleBattle용
2. **CardBattleUI.cs** - CardBattle용
3. **DeckCombatUI.cs** ⭐ - DeckCombat용 (현재 활성)
4. **DeckBattleUI.cs** - DeckBattle용
5. **ImprovedCardUI.cs** - 개선된 카드 UI

### 카드 관련 UI
1. **CardHandManager.cs** ⭐
   - 부채꼴 카드 핸드 관리
   - 호버/선택 애니메이션
   - 드래그 앤 드롭

2. **CardDragHandler.cs** (v147 신규)
   - 카드 드래그 처리

3. **CardAnimation.cs**
   - 카드 애니메이션

4. **SimpleCardHand.cs**
   - 간단한 카드 핸드

## 📚 UiCard 라이브러리 (GitHub)

### 구조
```
UiCardScripts/
├── UICard/
│   ├── UiCardComponent/    # 카드 컴포넌트
│   ├── UiCardParameters/   # 카드 파라미터
│   ├── UiCardPile/         # 카드 더미
│   ├── UiCardTransform/    # 카드 변형
│   ├── UiCardZones/        # 카드 구역
│   └── UiPlayerHand/       # 플레이어 핸드
├── Patterns/               # 디자인 패턴
├── Extensions/             # 확장 기능
└── Tools/                  # 도구
```

### 프리팹
```
UiCardPrefabs/
├── Canvas.prefab
├── CardPrefabPure.prefab
├── DropZoneBattlefield.prefab
├── DropZoneHand.prefab
├── GameViewP1.prefab
└── GameViewP2.prefab
```

## ✅ 당신이 찾던 시스템: DeckCombatSystem

### 핵심 기능
```csharp
// CP에 따른 카드 수 계산
int CalculateHandSize(int cp) {
    if (cp < 50) return 3;
    if (cp < 100) return 4;
    if (cp < 150) return 5;
    if (cp < 200) return 6;
    return 7;
}

// 3슬롯 배치
CombatCard[] playerPlacement = new CombatCard[3];
CombatCard[] monsterPlacement = new CombatCard[3];

// 카드 타입 (한국어)
enum KoreanCardType {
    Attack,   // 공격
    Defense,  // 방어
    Evade,    // 회피
    Crush,    // 분쇄
    Magic,    // 마법
    Special   // 특수
}
```

### 애니메이션 차별화
- 공격: ⚔️ 빨간색 이펙트
- 방어: 🛡️ 파란색 이펙트
- 회피: 💨 흰색 이펙트
- 특수: ✨ 노란색 이펙트

## 🔧 현재 상태

### 활성 시스템
- **DeckCombatSystem.cs** + **DeckCombatUI.cs**
- CardDragHandler.cs (드래그 지원)
- UiCard 라이브러리 부분 통합

### 비활성/백업
- SimpleBattleSystem (구버전)
- CardBattleSystem (대체 시스템)
- 다수의 .bak 파일들

## 📋 정리 계획

### 즉시 처리
1. ✅ DeckCombatSystem이 메인 시스템 확인
2. [ ] UiCard 라이브러리 완전 통합
3. [ ] 불필요한 전투 시스템 제거

### 통합 작업
```
DeckCombatSystem.cs (로직)
    ↓
DeckCombatUI.cs (UI)
    ↓
UiCard 라이브러리 (비주얼)
    - UiPlayerHand (핸드 관리)
    - UiCardComponent (카드 컴포넌트)
    - CardDragHandler (드래그)
```

### 제거 대상
- SimpleBattleSystem.cs
- SimpleBattleUI.cs
- CardBattleSystem.cs (CardReveal 부분 살리기)
- CardBattleUI.cs
- DeckBattleSystem.cs
- DeckBattleUI.cs
- 모든 .bak, .old 파일들

## 💡 권장사항

1. **DeckCombatSystem 활성화**
   - Game.cs에서 호출 확인
   - UI 연결 확인

2. **UiCard 통합**
   - 프리팹 연결
   - 드래그&드롭 완성

3. **애니메이션 구현**
   - 카드 타입별 이펙트
   - 파티클 시스템 추가

4. **테스트**
   - F3키로 전투 테스트
   - 3~7장 카드 지급 확인
   - 3슬롯 배치 확인