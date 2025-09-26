# 프로젝트 정리 액션 플랜
// Version: v149
// Date: 2025-01-11

## 🔴 긴급 처리 (오늘)

### 1. 백업 생성
```powershell
Compress-Archive -Path 'C:\Users\gomgom\Desktop\project\Sproject\Assets','C:\Users\gomgom\Desktop\project\Sproject\Packages','C:\Users\gomgom\Desktop\project\Sproject\ProjectSettings' -DestinationPath 'D:\Backups\Sproject_20250111_backup.zip' -Force
```

### 2. 컴파일 에러 확인
- [x] 현재 컴파일 에러 없음
- [ ] Game.cs:451 경고 검토

### 3. 테스트 실행
- [ ] Play 모드 테스트 (F3키 전투)
- [ ] 스토리 진행 테스트
- [ ] 저장/불러오기 테스트

## 🟡 단기 처리 (1-2일)

### 1. 파일 정리
#### 삭제 대상 (.disabled 파일)
```
Test/
├── CombatTester.cs.disabled
├── DirectCombatStarter.cs.disabled
├── EmergencyUI.cs.disabled
├── QuickCardTest.cs.disabled
├── QuickSetup.cs.disabled
├── SimpleStarter.cs.disabled
├── TestCombatSetup.cs.disabled
├── TestDebug.cs.disabled
├── TestNegativeTraits.cs.disabled
└── TestRunner.cs.disabled
```

#### 백업 파일 제거
- 모든 .bak 파일 (15개)
- 모든 .old 파일 (5개)
- .backup 파일 (2개)

### 2. 전투 시스템 통합
- [ ] SimpleBattleSystem.cs 제거
- [ ] CardBattleSystem.cs 제거
- [ ] DeckBattleSystem.cs 제거
- [ ] 관련 UI 파일 정리

### 3. 데이터 구조 정리
- [ ] Story/Stories 폴더 통합
- [ ] 테스트 JSON 분리
- [ ] 빈 폴더 제거

## 🟢 중기 처리 (3-7일)

### 1. 코드 리팩토링
- [ ] V82 클래스 현재 버전으로 통합
- [ ] 네임스페이스 정리
- [ ] 중복 코드 제거

### 2. UI 최적화
- [ ] Canvas 분리 (성능)
- [ ] 프리팹 정리
- [ ] 툴팁 시스템 통합

### 3. 씬 정리
- [ ] 테스트 씬 제거/보관
- [ ] Main.unity 최적화
- [ ] GameRoot 구조 개선

## 🔵 장기 개선 (1-2주)

### 1. 아키텍처 개선
- [ ] 의존성 주입 패턴 도입
- [ ] 이벤트 시스템 구축
- [ ] 모듈화 강화

### 2. 성능 최적화
- [ ] 오브젝트 풀링 구현
- [ ] 리소스 로딩 최적화
- [ ] 메모리 프로파일링

### 3. 문서화
- [ ] 코드 주석 보강
- [ ] API 문서 작성
- [ ] 게임 디자인 문서

## 체크리스트

### 일일 체크
- [ ] 백업 생성
- [ ] 컴파일 에러 확인
- [ ] Play 테스트
- [ ] SEED 업데이트

### 주간 체크
- [ ] 코드 리뷰
- [ ] 성능 측정
- [ ] 버그 리스트 업데이트

## 위험 요소

### High Risk
1. **GameRoot 의존성**: 모든 시스템이 의존
2. **초기화 순서**: 복잡한 의존 관계
3. **데이터 무결성**: JSON 참조 오류 가능

### Medium Risk
1. 중복 코드로 인한 유지보수 어려움
2. 테스트 코드 부재
3. 버전 관리 혼재

### Low Risk
1. UI 성능 이슈
2. 메모리 누수 가능성
3. 씬 로딩 시간

## 예상 결과

### 정리 후 효과
- 코드 라인: 약 30% 감소
- 빌드 크기: 약 20% 감소
- 컴파일 시간: 약 40% 단축
- 유지보수성: 크게 향상

## 다음 단계

1. **즉시**: 백업 생성
2. **오늘**: .disabled 파일 제거
3. **내일**: 전투 시스템 통합
4. **이번 주**: 데이터 구조 정리
5. **다음 주**: 코드 리팩토링

## 명령어 모음

### 백업
```powershell
Compress-Archive -Path 'C:\Users\gomgom\Desktop\project\Sproject\Assets','C:\Users\gomgom\Desktop\project\Sproject\Packages','C:\Users\gomgom\Desktop\project\Sproject\ProjectSettings' -DestinationPath 'D:\Backups\Sproject_$(Get-Date -Format "yyyyMMdd_HHmmss").zip' -Force
```

### 파일 정리
```powershell
# .disabled 파일 제거
Remove-Item "C:\Users\gomgom\Desktop\project\Sproject\Assets\Scripts\Test\*.disabled" -Force

# .bak 파일 제거
Get-ChildItem -Path "C:\Users\gomgom\Desktop\project\Sproject\Assets" -Recurse -Filter "*.bak" | Remove-Item -Force

# .old 파일 제거
Get-ChildItem -Path "C:\Users\gomgom\Desktop\project\Sproject\Assets" -Recurse -Filter "*.old" | Remove-Item -Force
```