# CardCombat v154 - 에러 수정 완료

## 수정된 에러
1. ✅ `CardData` → `CombatCardData` (DataManager와 이름 충돌 해결)
2. ✅ `CardType` → `CombatCardType` (enum 이름 변경)
3. ✅ `Player` → `PlayerState` (올바른 타입 사용)
4. ✅ 중복 메서드 제거 (Game.cs와 Game_CardCombat.cs)

## 변경된 파일
- Combat/CardData.cs - CombatCardData로 변경
- Combat/CardCombatSystem.cs - PlayerState 사용
- Combat/UI/CardView.cs - CombatCardType 사용
- Combat/CardCombatUI.cs - CombatCardType 사용
- Core/Game_CardCombat.cs - 중복 메서드 제거
- Core/Game.cs - CardCombat 호출로 변경

## Unity 재시작 필요
partial class 수정으로 Unity 재컴파일 필요합니다.

## 테스트 방법
1. Unity 재시작
2. F3 키 → CardCombat 테스트
3. 카드 클릭 → 확대
4. 드래그&드롭 → 슬롯 배치
5. BATTLE! 버튼 → 전투 실행

## 주요 변경사항
- DeckCombat 완전 제거
- CardCombat 시스템으로 통합
- 모든 전투는 CardCombat 사용
