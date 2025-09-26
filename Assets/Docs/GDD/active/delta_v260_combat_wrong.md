# GDD Delta v260 - 전투 시스템 통합 방향 수정 필요
날짜: 2025-01-27
기반: GDD_latest.md Rev.3
작업자: [수정 필요]

## 🚨 긴급 수정 필요

### 문제점
- 현재 V254 (Phase 표시) 전투로 통합됨
- 사용자는 F3 전투 (Combat Log) 원함
- 완전히 반대로 작업됨

### 올바른 통합 방향
**F3 전투 시스템으로 통합**
- Combat Log 표시
- CRITICAL 슬롯 시각화
- 좌측 로그, 우측 버튼 배치
- CombatScene.unity 사용

### 잘못된 현재 상태  
**V254 시스템으로 통합됨**
- Phase 표시
- 깔끔한 중앙 정렬 UI
- 메인 씬에서 직접 실행

## 영향 파일
- CombatSceneManager.cs (이걸로 통합해야 함)
- CombatSceneManagerV254.cs (현재 잘못 사용 중)
- Game.cs (수정 필요)
- StoryUI.cs (수정 필요)

## 코드 변경 필요
### Game.cs
```csharp
// 현재 (잘못됨)
CombatSceneManagerV254.Instance.StartCombat(monster, callback);

// 수정 필요
SceneManager.LoadScene("CombatScene");
// 또는 CombatSceneManager 직접 사용
```

### 주의사항
- F3 키 테스트 기능 유지
- 전투 종료 후 스토리 복귀 처리
