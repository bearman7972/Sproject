# Delta v260 - P0 Critical Fixes
날짜: 2025-01-28
기반: GDD_latest.md Rev.259
작업자: AI Assistant

## P0 이슈 수정

### P0-01: 카드 회수/교체 시 소실
- **문제**: 슬롯→다른 슬롯 이동/회수 시 카드가 사라지거나 손패 수량이 꼬임
- **해결**: 
  - CardView에 명확한 상태 관리 추가
  - SlotManager와 CardCombatUI 간 동기화 강화
  - 드래그 종료 시 명확한 처리 흐름

### P0-02: 해결 단계에서도 조작 가능
- **문제**: BATTLE 이후 공개/계산 중에도 카드 조작 가능
- **해결**: 
  - CombatPhase enum 활용 강화
  - 모든 상호작용 요소 잠금 처리
  - SlotManager.SetLocked() 완전 구현

### P0-03: 전투 종료 처리 없음
- **문제**: 승리해도 결과/보상 화면 없이 다시 배틀 가능
- **해결**:
  - CombatStateController.ShowResult() 연결
  - 보상 화면 → 스토리 자동 복귀 구현
  - 전투 종료 후 BATTLE 버튼 영구 비활성화

## 코드 변경
- CardView.cs: line 85-150 - 드래그/드롭 로직 개선
- SlotManager.cs: line 50-60 - 잠금 상태 관리
- CombatStateController.cs: line 50-57 - ShowResult 연결
- CardCombatUI.cs: line 1450-1500 - BattleAnimation 수정

## 영향 파일
- Assets/Scripts/Combat/UI/CardView.cs
- Assets/Scripts/Combat/SlotManager.cs  
- Assets/Scripts/Combat/CombatStateController.cs
- Assets/Scripts/Combat/CardCombatUI.cs