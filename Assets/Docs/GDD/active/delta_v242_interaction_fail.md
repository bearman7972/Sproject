# Delta v242 - 카드 인터랙션 시스템 (실패)
날짜: 2025-01-27 17:20
기반: GDD_latest.md Rev.2
작업자: AI Assistant

## 시도한 변경사항
### [전투 시스템] - 카드 인터랙션
- 변경 전: 정적 UI만 표시
- 변경 후: 클릭/드래그 가능한 카드 (실패)
- 이유: 사용자 인터랙션 구현
- 영향 파일: CombatUIInteractive.cs

## 문제점 발견
1. **UI 스크립트 중복**
   - CombatUIForcer.cs
   - CombatUIInteractive.cs
   - CombatSceneManager.cs
   - SimpleCombatScene.cs
   → 4개가 동시 실행되어 충돌

2. **EventSystem 충돌**
   - 각 스크립트가 EventSystem 생성
   - 중복된 EventSystem으로 인한 오작동

3. **Canvas 중첩**
   - sortingOrder 충돌
   - Raycast 혼선

## 해결 방안 (v243 예정)
```csharp
// 통합 컨트롤러 생성
public class UnifiedCombatSceneController
{
    // 1. 단일 UI 생성
    // 2. 단일 EventSystem
    // 3. 명확한 인터랙션
}
```

## 롤백 권고
- 현재 상태는 불안정
- v241로 롤백 후 재구현 권장

## 코드 변경
- CombatUIInteractive.cs: 신규 생성 (작동 안함)
- CardDragHandler.cs: CardDragHandler → CombatCardDrag 이름 변경