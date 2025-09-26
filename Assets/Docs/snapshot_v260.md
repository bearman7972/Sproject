# 프로젝트 스냅샷 - Sproject

## ⚠️ v260 긴급 이슈 (2025-01-27 17:15)
**전투 시스템 통합 방향 완전히 잘못됨**

### 문제점
- 사용자는 F3 전투(Combat Log, CRITICAL 표시)를 원함
- Claude가 반대로 V254(Phase 표시)로 통합함
- 현재 모든 전투가 V254로 실행됨 (잘못됨)

### 올바른 방향
- CombatSceneManager.cs (Combat Log UI) 사용
- CombatScene.unity 로드 방식
- 좌측 로그, 우측 버튼, CRITICAL 표시

### 수정 필요 파일
- Game.cs: StartCombatWithMonster()
- CombatSceneLoader.cs: F3 처리
- V254 시스템 전체 제거

**다음 채팅에서 반드시 수정 필요!**

---

## 최근 작업 내역

### v259 (2025-01-27 17:00)
- CombatSceneLoader.cs 수정 (잘못된 방향)
- CombatSceneForceLoader.cs → .disabled

### v258 (2025-01-27 16:45) 
- SimpleCombatStarter.cs → .disabled
- SimpleCombatUI.cs → .disabled
- 개발자 키 제거 시도

### v257 (2025-01-27 16:15)
- 전투 시스템 단일화 시도
- CombatSceneManagerV254 사용 (잘못된 선택)

---

## 중요 파일 위치

### 전투 시스템
```
Assets/Scripts/Combat/
├── CombatSceneManager.cs (✅ 정상 - 이걸 써야 함)
├── CombatSceneManagerV254.cs (❌ 현재 사용 중 - 제거해야 함)
├── CombatSceneLoader.cs (수정 필요)
└── 기타 disabled 파일들...
```

### 코어 시스템
```
Assets/Scripts/Core/
└── Game.cs (전투 호출 부분)
```

### 씬 파일
```
Assets/Scenes/
├── Main.unity
└── CombatScene.unity (전투용 씬)
```

---

## 다음 채팅 프롬프트
`Assets/Docs/NEXT_CHAT_PROMPT.md` 파일 참조

## F3 키
**절대 막지 마세요! 테스트 필요**
