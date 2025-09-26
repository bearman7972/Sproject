# 전투 시스템 정리 완료
// Version: v150
// Date: 2025-01-11

## ✅ 전투 연출 연결 완료!

### 🎬 ShowBattleIntro 연출
```
1. VS 화면 표시
2. 플레이어 vs 몬스터 CP 비교
3. 예상 승률 표시
4. FIGHT! 텍스트 애니메이션
5. 전투 UI 표시
```

### 📝 수정 내용

#### DeckCombatUI.cs (v150)
- InitializeCombat에 ShowBattleIntroAndStart 코루틴 추가
- CombatAnimations.ShowBattleIntro 호출
- 연출 후 전투 UI 표시

### 🔧 블록 처리 대상

#### 즉시 비활성화 (.disabled)
```bash
# SimpleBattle 관련
mv Scripts/Systems/SimpleBattleSystem.cs Scripts/Systems/SimpleBattleSystem.cs.disabled
mv Scripts/UI/SimpleBattleUI.cs Scripts/UI/SimpleBattleUI.cs.disabled

# CardBattle 관련 (일부 기능 보존)
mv Scripts/Systems/CardBattleSystem.cs Scripts/Systems/CardBattleSystem.cs.disabled
mv Scripts/UI/CardBattleUI.cs Scripts/UI/CardBattleUI.cs.disabled

# DeckBattle (구버전)
mv Scripts/Systems/DeckBattleSystem.cs Scripts/Systems/DeckBattleSystem.cs.disabled
mv Scripts/UI/DeckBattleUI.cs Scripts/UI/DeckBattleUI.cs.disabled

# 중복/테스트 파일
mv Scripts/UI/CombatSceneSetup.cs Scripts/UI/CombatSceneSetup.cs.disabled
mv Scripts/UI/CombatTestMode.cs Scripts/UI/CombatTestMode.cs.disabled
mv Scripts/UI/ImprovedCardUI.cs Scripts/UI/ImprovedCardUI.cs.disabled
```

### ✅ 활성 시스템 (유지)

#### 핵심 전투
- **DeckCombatSystem.cs** - 메인 전투 로직
- **DeckCombatUI.cs** - 전투 UI (v150 업데이트)
- **CombatAnimations.cs** - 전투 연출 ⭐

#### 카드 관련
- **CardDragHandler.cs** - 드래그&드롭
- **CardHandManager.cs** - 카드 핸드 관리
- **CardAnimation.cs** - 카드 애니메이션

#### UiCard 라이브러리
- UiCardScripts/ 전체 유지

### 🎮 동작 흐름

```
스토리에서 전투 선택
    ↓
Game.StartCombatWithMonster()
    ↓
DeckCombatSystem.StartCombat()
    ↓
DeckCombatUI.InitializeCombat()
    ↓
CombatAnimations.ShowBattleIntro() ⭐ NEW!
    - VS 화면
    - CP 비교
    - FIGHT! 애니메이션
    ↓
전투 UI 표시 및 전투 시작
```

### 📊 테스트 방법

1. **F3키 테스트**
   - 즉시 전투 테스트
   - 연출 확인

2. **스토리 전투**
   - 전투 선택지 클릭
   - 연출 → 전투 진행

### 🚀 다음 단계

1. **파일 정리**
   ```powershell
   # .disabled 파일 제거
   Remove-Item "*.disabled" -Recurse
   
   # .bak/.old 파일 제거  
   Remove-Item "*.bak" -Recurse
   Remove-Item "*.old" -Recurse
   ```

2. **애니메이션 강화**
   - 카드 타입별 이펙트
   - 승리/패배 연출
   - 파티클 효과

3. **UI 개선**
   - 3슬롯 시각화
   - 크리티컬 존 표시
   - 카드 공개 효과