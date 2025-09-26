# Sproject - 프로젝트 구조 가이드
> 새 채팅에서도 쉽게 이어서 작업할 수 있도록 정리된 문서

## 🎮 프로젝트 개요
- **프로젝트명**: Sproject (Text RPG)
- **Unity 버전**: 2022.3 LTS
- **네임스페이스**: Sproject
- **현재 버전**: v14-settings-and-fixes

## 📁 핵심 파일 구조
```
C:\Users\gomgom\Desktop\project\Sproject\
├── snapshot_seed.txt          # 버전 기록 (항상 먼저 확인!)
├── PROJECT_STRUCTURE.md       # 이 파일
├── bug_list.md               # 버그 리스트
└── Assets/
    ├── Scenes/
    │   └── MainScene.unity   # 메인 씬
    ├── Resources/Json/       # 게임 데이터
    │   ├── Stories/         # 스토리 JSON
    │   ├── Items/          # 아이템 JSON
    │   ├── Monsters/       # 몬스터 JSON
    │   ├── Endings/        # 엔딩 JSON
    │   └── Skills/         # 스킬 JSON (v13 추가)
    └── Scripts/
        ├── Core/           # 핵심 시스템
        │   ├── Game.cs            # ⭐ 메인 게임 컨트롤러
        │   └── GameStateManager.cs
        ├── Models/         # 데이터 모델
        │   ├── GameModels.cs      # ⭐ 모든 데이터 클래스
        │   ├── PlayerState.cs
        │   └── StoryData.cs
        ├── Systems/        # 게임 시스템
        │   ├── StoryEngine.cs     # ⭐ 스토리 진행
        │   ├── CombatSystem.cs    # 전투 로직
        │   ├── InventorySystem.cs
        │   ├── MerchantSystem.cs
        │   ├── EndingSystem.cs
        │   ├── CollectionSystem.cs
        │   ├── AchievementSystem.cs
        │   ├── FeedbackSystem.cs
        │   ├── SkillSystem.cs     # ⭐ 스킬 관리 (v13)
        │   └── TextEffectSystem.cs # 텍스트 효과 (v12)
        └── UI/            # UI 컴포넌트
            ├── UiRouter.cs        # ⭐ UI 라우팅
            ├── MainMenu.cs
            ├── CombatUI.cs       # 전투 UI
            ├── InventoryUI.cs
            ├── MerchantUI.cs
            ├── CollectionUI.cs
            ├── SkillUI.cs        # ⭐ 스킬 UI (v13)
            ├── SettingsUI.cs     # ⭐ 설정 UI (v14)
            └── UILayoutManager.cs
```

## 🔧 작업 시작 체크리스트
```bash
1. snapshot_seed.txt 읽기 → 현재 버전 확인
2. bug_list.md 확인 → 현재 이슈 파악  
3. Unity 에디터 상태 확인 (play/stop)
4. 콘솔 에러 확인
5. 필요한 파일만 수정 (전체 재작성 금지!)
```

## 💡 중요 규칙
1. **MonoBehaviour는 Game.cs와 UiRouter.cs만 사용**
2. **네임스페이스 Sproject 통일**
3. **버전 업데이트 시 snapshot_seed.txt 갱신**
4. **새 기능 추가 시 기존 코드 수정 최소화**
5. **플레이 테스트로 기능 검증**

## 🎯 현재 작업 중점
1. **사운드 시스템**: BGM & SFX 추가
2. **Continue 버튼**: 세이브 파일 체크
3. **콘텐츠 확장**: 스토리/몬스터/아이템
4. **전투 밸런스**: 난이도 조정

## 📝 MCP 명령어 템플릿
```python
# 파일 읽기
unity-mcp:manage_script action="read" name="Game" path="Assets/Scripts/Core/"

# 씬 계층 확인
unity-mcp:manage_scene action="get_hierarchy"

# 콘솔 확인
unity-mcp:read_console action="get" count=30 types=["error"]

# 에디터 제어
unity-mcp:manage_editor action="play"  # 또는 "stop"
```

## ⚠️ 주의사항
- **절대 전체 파일을 새로 작성하지 말 것**
- **기존 구조를 최대한 유지하며 수정**
- **테스트는 항상 MainScene에서**
- **수정 후 반드시 컴파일 에러 확인**
- **플레이 테스트를 통해 기능 검증**

## 🐛 알려진 주요 버그
1. Continue 버튼 체크 없음
2. 사운드 시스템 미구현
3. 전투 밸런스 조정 필요
4. 튜토리얼 시스템 없음

## ✅ 최근 완료 작업
- v12: 텍스트 효과 & 전투 카드 시스템
- v13: 스킬 시스템 구현 (8종 스킬)
- v14: 설정 메뉴 & 버그 수정

---
*이 문서를 먼저 읽고 작업을 시작하세요!*