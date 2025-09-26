# 🔄 작업 진행 상황 (v259-v260)

## 완료된 작업
1. ✅ SimpleCombatStarter.cs → .disabled
2. ✅ SimpleCombatUI.cs → .disabled  
3. ✅ CombatSceneForceLoader.cs → .disabled
4. ✅ CombatSceneLoader.cs 수정 (하지만 잘못된 방향)

## 잘못된 작업 (되돌려야 함)
1. ❌ V254로 통합 (Phase 표시 전투)
2. ❌ CombatSceneLoader가 V254 호출
3. ❌ 스토리 전투가 V254 호출

## 해야 할 작업
1. ⬜ CombatSceneManager.cs로 재통합
2. ⬜ 스토리 전투 → CombatScene 로드
3. ⬜ F3 전투 → CombatScene 로드
4. ⬜ V254 시스템 제거

## 핵심 코드 위치
```
Assets/Scripts/Combat/
├── CombatSceneManager.cs (✅ 정상 - 이걸 써야 함)
├── CombatSceneManagerV254.cs (❌ 현재 사용 중 - 제거해야 함)  
├── CombatSceneLoader.cs (수정 필요)
└── 기타 disabled 파일들...

Assets/Scripts/Core/
└── Game.cs (StartCombatWithMonster 메서드 수정 필요)
```

## 테스트 체크리스트
- [ ] F3 키 → Combat Log UI 나오는지
- [ ] 스토리 전투 → Combat Log UI 나오는지
- [ ] CRITICAL 슬롯 표시되는지
- [ ] 좌측에 로그 표시되는지
- [ ] 우측에 BATTLE!/Flee 버튼 있는지

---
**중요: F3 키 막지 마세요!**
