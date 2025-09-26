# CardCombat System v153 - 개발 완료

## 구현 완료 항목
- ✅ CardData.cs - 카드 데이터 구조체 (타입, 이미지, 설명)
- ✅ CardSlot.cs - 슬롯 시스템 (플레이어 3, 몬스터 3, 크리티컬 1)
- ✅ CardCombatSystem.cs - 메인 전투 로직
- ✅ CardView.cs - 카드 표시 및 인터랙션 (클릭, 드래그, 확대)
- ✅ CardCombatUI.cs - 전체 UI 관리
- ✅ CardAnimations.cs - 전투 연출 시스템
- ✅ Game_CardCombat.cs - Game.cs와 통합 (partial class)

## 카드 시스템 특징
1. **카드 타입 (4종)**
   - Attack (공격) - 빨간색 - ⚔️
   - Defense (방어) - 파란색 - 🛡️
   - Evade (회피) - 초록색 - 💨
   - Special (특수) - 노란색 - ✨

2. **인터랙션**
   - 카드 클릭 → 하이라이트 + 확대
   - 확대 상태에서 슬롯 클릭 또는 드래그&드롭 → 배치
   - 배치된 카드 클릭 → 손으로 회수
   - 모든 슬롯 채움 → BATTLE! 버튼 활성화

3. **덱 시스템**
   - 기본 3장 (전투력에 따라 최대 7장)
   - 턴마다 새로 뽑기

4. **크리티컬 존**
   - 중앙 슬롯에 배치 시 2배 효과

## 테스트 방법
1. Unity 재시작 (partial class 때문)
2. F3 키로 테스트 전투 시작
3. 카드 드래그&드롭으로 슬롯에 배치
4. BATTLE! 버튼으로 전투 실행

## 파일 구조
```
Assets/Scripts/Combat/
├── CardData.cs          # 데이터 구조
├── CardSlot.cs          # 슬롯 시스템
├── CardCombatSystem.cs  # 메인 로직
├── CardAnimations.cs    # 연출
└── UI/
    ├── CardView.cs      # 카드 표시
    └── CardCombatUI.cs  # UI 관리

Assets/Scripts/Core/
└── Game_CardCombat.cs   # Game.cs 통합
```

## Unity 재시작 필요
partial class 추가로 인해 Unity 재시작이 필요합니다.
재시작 후 F3 키로 테스트해주세요.
