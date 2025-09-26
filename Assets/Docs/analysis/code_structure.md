# Sproject 코드 구조 분석
// Version: v149
// Date: 2025-01-11
// Analyzer: Unity Project Analyzer

## 프로젝트 개요
- **Root**: C:\Users\gomgom\Desktop\project\Sproject  
- **Unity Version**: 2023.2 LTS
- **Namespace**: Sproject
- **현재 버전**: v148 (DeckCombat 복구 완료)

## 핵심 시스템 구조

### 1. Core 시스템 (Assets/Scripts/Core/)
- **Game.cs**: 메인 게임 컨트롤러, 싱글톤 패턴
- **GameManager.cs**: 게임 상태 관리
- **GameStateManager.cs**: 게임 진행 상태 추적
- **InitStarter.cs**: 초기화 담당
- **StartupFix.cs**: 시작 버그 수정용

### 2. 전투 시스템 (Assets/Scripts/Systems/)
#### 현재 활성 시스템
- **DeckCombatSystem.cs**: 메인 전투 시스템 (v148에서 복구)
  - 3슬롯 카드 배치
  - 드래그&드롭 구현
  - 크리티컬 존 지원

#### 비활성/백업 시스템
- SimpleBattleSystem.cs: 구버전
- CardBattleSystem.cs: 대체 시스템
- DeckBattleSystem.cs: 중간 버전
- 다수의 .bak/.old 파일들 존재

### 3. UI 시스템 (Assets/Scripts/UI/)
#### 메인 UI
- **MainMenu.cs**: 메인 메뉴
- **StoryUI.cs**: 스토리 표시
- **DeckCombatUI.cs**: 전투 UI (현재 활성)
- **CardDragHandler.cs**: 카드 드래그 처리 (v147 신규)

#### 보조 UI
- InventoryUI.cs: 인벤토리
- SkillUI.cs: 스킬 관리
- MerchantUI.cs: 상점
- SaveLoadUI.cs: 저장/불러오기

### 4. 데이터 시스템 (Assets/Scripts/Data/)
- **AllDefinitions.cs**: 모든 데이터 정의
- **DataManager.cs**: 데이터 로드/관리
- **GameDataTypes.cs**: 게임 타입 정의

### 5. 모델 (Assets/Scripts/Models/)
- PlayerState.cs: 플레이어 상태
- MonsterTemplates.cs: 몬스터 템플릿
- StoryData.cs: 스토리 데이터
- TraitSystem.cs: 특성 시스템
- PlayerTraitV82.cs, SkillV82.cs: 버전별 구현

## 문제점 분석

### 1. 코드 중복
- 3개의 전투 시스템 (Simple/Card/Deck)
- 여러 버전의 UI 컴포넌트
- 다수의 백업 파일(.bak, .old, .disabled)

### 2. Test 폴더 파일들
- 모든 테스트 파일이 .disabled로 비활성화됨
- 총 11개의 테스트 관련 파일

### 3. 네이밍 불일치
- V82 접미사가 붙은 클래스들
- 버전 관리 혼재

### 4. UiCard 외부 라이브러리
- UiCard-master 폴더: 외부 카드 UI 라이브러리
- 프로젝트와 통합 상태 불명확

## 의존성 관계

```
Game.cs (싱글톤)
├── GameManager
├── StoryEngine
├── DeckCombatSystem
│   └── DeckCombatUI
│       └── CardDragHandler
├── DataManager
└── PlayerState
```

## 파일 통계
- 총 활성 .cs 파일: 약 70개
- 비활성 파일(.disabled): 11개  
- 백업 파일(.bak/.old): 약 15개
- Editor 스크립트: 5개

## 권장 정리 작업
1. Test 폴더 정리: .disabled 파일들 제거 또는 별도 보관
2. 백업 파일 정리: .bak/.old 파일들 제거
3. 전투 시스템 통합: DeckCombatSystem만 유지
4. V82 클래스들 정리: 현재 버전으로 통합
5. UiCard 라이브러리 정리: 사용 여부 확인 후 정리