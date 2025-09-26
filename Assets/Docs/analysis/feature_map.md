# 기능별 시스템 맵
// Version: v149
// Date: 2025-01-11

## 1. 스토리 시스템

### 핵심 컴포넌트
- **StoryEngine.cs**: 스토리 진행 엔진
- **StoryUI.cs**: 스토리 표시 UI
- **StoryData.cs**: 스토리 데이터 모델
- **RandomStoryGenerator.cs**: 랜덤 스토리 생성

### 데이터 흐름
```
JSON Files → DataManager → StoryEngine → StoryUI → Player
```

### 게임 루프
1. 스토리 표시 (Short 99% / Sub 1% 가중치)
2. 선택지 제시 (성공률 계산)
3. 결과 처리 (보상/페널티)
4. 진행도 +2
5. 다음 이벤트 (전투/상인/특수)

## 2. 전투 시스템

### 현재 활성: DeckCombat
- **DeckCombatSystem.cs**: 메인 전투 로직
- **DeckCombatUI.cs**: 전투 UI
- **CardDragHandler.cs**: 카드 드래그 처리
- **MonsterAISystem.cs**: 몬스터 AI

### 전투 메커니즘
- 3슬롯 카드 배치
- 에너지 시스템 (0~4)
- 카드 4계열: 공격/방어/회복/특수
- 크리티컬 존
- 카드 공개 (부정 특성)
- 콤보 시스템
- CP 보정

### 비활성 시스템 (제거 대상)
- SimpleBattleSystem.cs
- CardBattleSystem.cs
- DeckBattleSystem.cs

## 3. 캐릭터 시스템

### 플레이어
- **PlayerState.cs**: 상태 관리
- **PlayerTraitV82.cs**: 특성 시스템
- **TraitSystem.cs**: 특성 로직
- **NegativeTraitSystem.cs**: 부정 특성

### 스킬
- **SkillSystem.cs**: 스킬 관리
- **SkillV82.cs**: 스킬 데이터
- **SkillUI.cs**: 스킬 UI
- **SkillLevelUpUI.cs**: 레벨업 UI

### 특성 종류
- 기본: 용감, 상인, 학자
- 전투: 암살자, 수호자
- 부정: 겁쟁이, 탐욕, 사기꾼

## 4. 아이템/인벤토리

### 시스템
- **InventorySystem.cs**: 인벤토리 로직
- **InventoryUI.cs**: 인벤토리 UI
- **MerchantSystem.cs**: 상점 시스템
- **MerchantUI.cs**: 상점 UI

### 인벤토리 규칙
- 기본 10칸
- STR 3마다 +1칸
- 판매가: 구매가의 30%

## 5. 진행/엔딩

### 진행도
- 0~150 범위
- 150 도달 시 엔딩
- 매 선택 후 +2

### 엔딩 시스템
- **EndingSystem.cs**: 엔딩 처리
- **RankingSystem.cs**: 랭킹 관리
- **RankingUI.cs**: 랭킹 표시

### 점수 계산
- Exp × 11
- Property = (Gold/30) × 7.7 + 11
- Reputation = (Fame×7.7 + Infamy×4.4) + 41
- Battle = (승−패) × 77 + 37
- Skill = |양성+전투−부정| × 11 + 21

## 6. 부가 시스템

### 저장/불러오기
- **SaveLoadSystem.cs**: 세이브 로직
- **SaveLoadUI.cs**: 세이브 UI

### 업적/컬렉션
- **AchievementSystem.cs**: 업적 관리
- **CollectionSystem.cs**: 수집 요소
- **CollectionUI.cs**: 컬렉션 UI

### 사운드/효과
- **SoundSystem.cs**: 사운드 관리
- **TextEffectSystem.cs**: 텍스트 효과
- **FeedbackSystem.cs**: 피드백 시스템

### 최적화
- **PerformanceOptimizer.cs**: 성능 최적화
- **OptimizationManager.cs**: 최적화 관리

## 7. UI 시스템

### 메인 UI
- **MainMenu.cs**: 메인 메뉴
- **UIPanelManager.cs**: 패널 관리
- **UILayoutManager.cs**: 레이아웃
- **UIHelper.cs**: UI 헬퍼

### 툴팁
- **TooltipSystem.cs**: 툴팁 시스템
- **CardTooltipTrigger.cs**: 카드 툴팁

## 8. 데이터 관리

### 로더
- **DataManager.cs**: 데이터 관리
- **ResourceLoader.cs**: 리소스 로드
- **JsonHelper.cs**: JSON 파싱

### 아이콘
- **IconSystem.cs**: 아이콘 관리

## 시스템 의존성 그래프

```
Game (Entry Point)
├── DataManager (데이터 로드)
├── StoryEngine (스토리 진행)
│   └── StoryUI
├── DeckCombatSystem (전투)
│   ├── DeckCombatUI
│   └── MonsterAISystem
├── PlayerState (상태)
│   ├── SkillSystem
│   └── TraitSystem
├── InventorySystem (아이템)
│   └── MerchantSystem
└── SaveLoadSystem (저장)
```

## 크리티컬 기능 (삭제 금지)
1. Combat.CriticalZone
2. Combat.CardReveal
3. Combat.Combo
4. Combat.CPAssist