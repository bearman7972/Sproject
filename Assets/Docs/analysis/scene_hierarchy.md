# Scene 구조 분석
// Version: v149
// Date: 2025-01-11

## 활성 씬: Main.unity

### 씬 계층 구조
```
Main.unity
├── Main Camera (Tag: MainCamera)
│   └── Position: (0, 1, -10)
├── Directional Light
│   └── Rotation: (50, 330, 0)
├── EventSystem
├── Canvas
│   └── Position: (960, 540, 0)
└── GameRoot ⭐ (핵심 오브젝트)
    └── [동적 생성 컴포넌트들]
```

## 기타 씬 파일
1. **CombatTestScene.unity**: 전투 테스트용
2. **MainScene.unity**: 구버전 메인 씬
3. **SampleScene.unity**: Unity 기본 씬
4. **TestNegativeTraits.unity**: 부정 특성 테스트
5. **UICardTest.unity**: 카드 UI 테스트
6. **Demo.unity**: Fantasy GUI 데모 씬

## GameRoot 구조 (런타임 생성)

### 예상 자식 오브젝트
```
GameRoot
├── UIRoot
│   ├── MainMenuPanel
│   ├── StoryPanel
│   ├── ChoicePanel
│   ├── CombatPanel
│   ├── InventoryPanel
│   └── SkillPanel
├── Systems
│   ├── StoryEngine
│   ├── DeckCombatSystem
│   └── DataManager
└── Managers
    ├── GameManager
    ├── SoundSystem
    └── SaveLoadSystem
```

## 씬 설정 문제

### 1. 씬 구조 단순함
- UI 요소가 씬에 없음 (런타임 생성)
- 프리팹 의존도 높음

### 2. 여러 테스트 씬
- 5개의 추가 씬 파일
- 용도 불명확

### 3. GameRoot 의존성
- 모든 시스템이 GameRoot에 의존
- 단일 실패 지점(Single Point of Failure)

## Canvas 설정
- Render Mode: Screen Space - Overlay (추정)
- Resolution: 1920x1080
- UI Scale Mode: Scale With Screen Size

## 조명 설정
- Directional Light 1개
- Ambient Light: 기본값

## 카메라 설정
- Type: Perspective (3D)
- Position: (0, 1, -10)
- 기본 설정 사용

## 권장 개선사항

### 즉시 처리
1. 불필요한 테스트 씬 정리
2. Main.unity와 MainScene.unity 통합

### 구조 개선
1. UI 프리팹을 씬에 미리 배치
2. GameRoot 의존성 분산
3. 씬 로딩 최적화

### 성능 최적화
1. 라이트맵 베이킹 고려
2. Occlusion Culling 설정
3. UI 최적화 (Canvas 분리)

## Build Settings
- 현재 Main.unity만 빌드에 포함 추정
- 다른 씬들은 테스트용으로만 사용