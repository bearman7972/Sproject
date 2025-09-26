# Sproject — Shaman Story
## 프로젝트 스냅샷 v260 
날짜: 2025-01-27 17:35

## 🎮 전투 시스템 통합 완료

### 현재 전투 시스템 상태 ✅
- **단일 전투 시스템**: `CombatSceneManager.cs` (CombatScene 기반)
- **모든 전투 진입점 통일**:
  - F3 테스트 전투 → CombatScene 로드
  - 스토리 전투 선택지 → CombatScene 로드
- **전투 UI 특징**:
  - Combat Log (좌측)
  - CRITICAL 슬롯 표시 
  - 3개 카드 슬롯 배치
  - BATTLE! 버튼 (우측)
  - 카드 클릭/드래그로 배치

### 비활성화된 구버전 시스템 🚫
- `CombatSceneManagerV245.cs.disabled` - GDD 기반 구버전
- `CombatSceneManagerV247.cs.disabled` - 구버전
- `CombatSceneManagerV248.cs.disabled` - 구버전  
- `CombatSceneManagerV254.cs.disabled` - Phase 표시 버전 (제거됨)
- `SimpleCombatScene.cs.disabled`
- `UnifiedCombatSceneController.cs.disabled`
- `CombatSceneForceLoader.cs.disabled`

## 📂 파일 구조

### Core/
- **Game.cs**: 
  - `StartCombatWithMonster()`: CombatScene 로드 방식
  - `HandleCombatReturnDelayed()`: 전투 복귀 후 결과 처리
  - PlayerPrefs로 몬스터 정보 전달

### Combat/
- **CombatSceneManager.cs**: 현재 활성 전투 시스템
  - RuntimeInitializeOnLoadMethod 활성화
  - CombatScene에서 자동 실행
  - 전투 결과 저장 (PlayerPrefs)
  
- **CombatSceneLoader.cs**: F3 테스트 진입점
  - F3 키 → CombatScene 로드
  - 테스트 몬스터 데이터 설정

## 🎯 전투 시스템 특징

### 카드 배치 시스템
- 3개 슬롯 (플레이어/몬스터)
- 클릭 또는 드래그로 배치
- 숫자키 1,2,3 빠른 배치

### 크리티컬 존
- 매 턴 랜덤 1슬롯
- ⚡ 아이콘으로 표시
- 2배 데미지
- DEX 20+ 보너스

### CP 격차 보정
- CP < 0.7: 약자 보너스 2.5배
- CP > 1.5: 강자 페널티 1.5배

### 카드 타입 및 상성
- ⚔️ 공격 (빨강)
- 🛡️ 방어 (파랑)
- 💨 회피 (초록)
- ✨ 특수 (노랑)

## 📊 전투 데이터 흐름

### 전투 시작
1. 스토리/F3에서 전투 선택
2. PlayerPrefs에 몬스터 정보 저장
3. CombatScene 로드
4. CombatSceneManager 자동 실행

### 전투 종료
1. 전투 결과 PlayerPrefs에 저장
2. Main 씬으로 복귀
3. HandleCombatReturnDelayed() 실행
4. 보상/패널티 처리
5. 스토리 계속

## ⚠️ 중요 사항

### 앞으로 전투 수정 시
- **CombatSceneManager.cs만 수정**
- 다른 버전 파일들은 모두 .disabled
- CombatScene.unity 씬 파일 필요

### PlayerPrefs 키
- `CombatMonsterName`: 몬스터 이름
- `CombatMonsterHP`: 현재 HP
- `CombatMonsterMaxHP`: 최대 HP
- `CombatPlayerHP`: 플레이어 HP
- `CombatResult`: 전투 결과 (0/1)
- `PreviousScene`: 돌아갈 씬

## ✅ 테스트 확인 사항
- [ ] F3 키 → Combat Log UI 표시
- [ ] 스토리 전투 → 동일한 UI 표시
- [ ] 카드 3개 배치 → BATTLE 버튼 활성화
- [ ] 전투 종료 → Main 씬 복귀
- [ ] 전투 결과 → 스토리에 반영

## 🚀 다음 작업 예정
- 카드 효과 다양화
- 몬스터 AI 개선
- 아이템 카드 추가
- 전투 애니메이션 개선

---
*이 스냅샷은 v260 시점의 프로젝트 상태를 기록합니다.*
*전투 시스템이 완전히 통합되어 단일 시스템만 사용합니다.*