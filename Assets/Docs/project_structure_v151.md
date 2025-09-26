# Sproject - Shaman Story 구조 문서 (v151)
## 2025-09-11 업데이트

### 🎮 프로젝트 개요
- **타입**: 텍스트 기반 어드벤처 RPG
- **Unity 버전**: 2023.2 LTS
- **네임스페이스**: Sproject
- **루트 경로**: C:\Users\gomgom\Desktop\project\Sproject

### 📁 프로젝트 구조

#### Core Systems (핵심 시스템)
```
Assets/Scripts/Core/
├── Game.cs (partial) - 메인 게임 로직 (v151 - partial 클래스)
├── GameCombatIntro.cs - 전투 연출 확장 (partial Game)
├── GameStateManager.cs - 게임 상태 관리
└── GameManager.cs - 게임 매니저
```

#### Battle Systems (전투 시스템) 
```
Assets/Scripts/Systems/
├── DeckCombatSystem.cs ✅ - 메인 전투 시스템 (활성)
├── DeckBattleSystem.cs.disabled ❌ - 비활성화
├── CardBattleSystem.cs.disabled ❌ - 비활성화
└── SimpleBattleSystem.cs.disabled ❌ - 비활성화
```

#### UI Systems (UI 시스템)
```
Assets/Scripts/UI/
├── DeckCombatUI.cs ✅ - 전투 UI (활성)
├── CombatAnimations.cs - 전투 애니메이션
├── Combat/
│   └── CombatIntro.cs - 전투 시작 연출 (FIGHT!)
├── CardDragHandler.cs - 카드 드래그 처리
├── CardHandManager.cs - 카드 손패 관리
└── [기타 UI 파일들...]
```

### ⚔️ 전투 시스템 상세

#### DeckCombat 시스템 (현재 메인)
- **카드 덱**: 3~7장 (전투력에 따라)
- **카드 슬롯**: 3개 배치 시스템
- **크리티컬 존**: 구현됨
- **카드 타입**: 공격/방어/회피/특수/트릭
- **전투 연출**: CombatAnimations 사용
- **드래그&드롭**: CardDragHandler로 구현

#### 전투 시작 플로우
1. 스토리에서 "전투" 선택지 클릭
2. `StartCombatWithMonsterWithIntro()` 호출
3. CombatIntro 연출 재생 (FIGHT!)
4. DeckCombatSystem 초기화
5. DeckCombatUI 표시
6. 전투 진행

### 🎮 테스트 키
- **F1**: 테스트 자원 획득 (골드/경험치)
- **F2**: 엔딩 근처로 이동
- **F3**: 전투 테스트 (연출 포함) ⭐
- **F4**: 상인 상점 열기
- **F5**: 빠른 저장
- **F9**: 빠른 불러오기

### 🔧 현재 상태 (v151)

#### ✅ 완료된 작업
- Game.cs에 partial 키워드 추가
- DeckCombat 시스템 활성화
- 전투 연출 시스템 통합
- CombatIntro 연출 구현

#### ⚠️ 주의사항
- Unity 재시작 필요 (partial 클래스 변경)
- .meta 파일 경고 있음 (무시 가능)
- DeckBattleUI.cs.meta 등 누락된 파일 참조

#### 📝 다음 작업
1. Unity 재시작 후 컴파일 확인
2. F3 키로 전투 테스트
3. 전투 연출 동작 확인
4. 카드 애니메이션 테스트

### 🎯 게임 플로우

#### 스토리 → 전투
```
1. 스토리 진행 중 전투 선택지 출현
   - "싸운다" / "전투하기" 등
2. 선택 시 전투 연출 시작
   - VS 화면
   - FIGHT! 텍스트 애니메이션
3. DeckCombat UI 표시
   - 플레이어/몬스터 HP
   - 카드 손패
   - 전투 로그
4. 전투 종료
   - 승리/패배 연출
   - 보상 획득
   - 스토리로 복귀
```

### 📊 데이터 구조

#### 몬스터 템플릿
```csharp
Monster {
    id: "goblin_01",
    name: "고블린",
    cp: 10,        // 전투력
    hp: 20,        // 체력
    attack: 5,     // 공격력
    defense: 2,    // 방어력
    exp: 50,       // 경험치 보상
    gold: 30       // 골드 보상
}
```

#### 카드 시스템
```csharp
CombatCard {
    type: KoreanCardType,  // 공격/방어/회피/특수/트릭
    name: "기본 공격",
    description: "적에게 5 데미지",
    value: 5
}
```

### 🐛 알려진 이슈
1. Unity 에디터 캐시로 인한 컴파일 에러 표시
   - 해결: Unity 재시작
2. .meta 파일 경고
   - 원인: 삭제된 파일의 메타 파일 잔존
   - 영향: 게임 실행에는 문제 없음

### 📚 참고 링크
- 이전 개발 기록: https://claude.ai/share/eb75448c-dff3-436c-9dfa-190f637f8602
- 전투 시스템 구현: v147-v150 참조

---
*마지막 업데이트: 2025-09-11 13:40*
*버전: v151*
