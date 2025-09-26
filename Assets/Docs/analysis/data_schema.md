# 데이터 스키마 분석
// Version: v149
// Date: 2025-01-11

## JSON 데이터 구조

### 1. Stories (Resources/Json/Stories/)
```
Stories/
├── main.json                  # 메인 스토리
├── main_stories.json          # 메인 스토리 컬렉션
├── main_story_collection.json # 스토리 모음
├── sub_stories.json           # 서브 스토리
├── random_stories.json        # 랜덤 스토리
├── forest_stories.json        # 숲 스토리
├── village_stories.json       # 마을 스토리  
├── dungeon_stories.json       # 던전 스토리
├── sample_stories.json        # 샘플
├── test_stories.json          # 테스트
├── test_combat.json           # 전투 테스트
└── tutorial.json              # 튜토리얼
```

### 2. Story 개별 파일 (Resources/Json/Story/)
```
Story/
├── tutorial_start.json        # 튜토리얼 시작
├── peaceful_forest.json       # 평화로운 숲
├── goblin_encounter.json      # 고블린 조우
├── wolf_encounter.json        # 늑대 조우  
├── merchant_meet.json         # 상인 만남
└── stories.json              # 스토리 목록
```

### 3. Skills (Resources/Json/Skills/)
```
Skills/
├── skills.json               # 전체 스킬 목록
├── basic.json               # 기본 스킬
├── Basic/
│   ├── brave.json          # 용감 특성
│   ├── merchant.json       # 상인 특성
│   └── scholar.json        # 학자 특성
├── Combat/
│   ├── assassin.json       # 암살자 스킬
│   └── guardian.json       # 수호자 스킬
└── Negative/
    ├── coward.json         # 겁쟁이 특성
    ├── greedy.json         # 탐욕 특성
    └── swindler.json       # 사기꾼 특성
```

### 4. Monsters (Resources/Json/Monsters/)
```
Monsters/
├── monsters.json               # 전체 몬스터 목록
├── basic.json                 # 기본 몬스터
└── test_negative_traits.json  # 부정 특성 테스트
```

### 5. Items (Resources/Json/Items/)
```
Items/
├── items.json                 # 아이템 목록
└── weapons.json              # 무기 목록
```

### 6. Endings (Resources/Json/Endings/)
```
Endings/
├── endings.json              # 엔딩 목록
└── death.json               # 사망 엔딩
```

## 스키마 예상 구조

### Story 스키마
```json
{
  "id": "string",
  "title": "string",
  "content": "string",
  "choices": [
    {
      "text": "string",
      "nextStoryId": "string",
      "requirements": {},
      "effects": {}
    }
  ],
  "weight": "number",
  "type": "main|sub|random"
}
```

### Skill 스키마
```json
{
  "id": "string",
  "name": "string",
  "description": "string",
  "type": "basic|combat|negative",
  "effects": {
    "stat": "value"
  },
  "level": "number"
}
```

### Monster 스키마
```json
{
  "id": "string",
  "name": "string",
  "hp": "number",
  "attack": "number",
  "defense": "number",
  "exp": "number",
  "gold": "number",
  "traits": []
}
```

### Item 스키마
```json
{
  "id": "string",
  "name": "string",
  "type": "weapon|armor|consumable",
  "price": "number",
  "effects": {},
  "description": "string"
}
```

## 데이터 구조 문제점

### 1. 중복 파일
- main.json vs main_stories.json vs main_story_collection.json
- Stories/ vs Story/ 폴더 분리
- 용도 불명확

### 2. 네이밍 불일치
- 단수/복수 혼재 (Story/Stories)
- 언더스코어/카멜케이스 혼재

### 3. 빈 폴더
- Resources/Data/Cards/ (비어있음)
- Resources/Data/Skills/ (비어있음)
- 실제 데이터는 Json/ 폴더에

### 4. 테스트 데이터 혼재
- test_combat.json
- test_stories.json
- test_negative_traits.json

## 권장 정리 작업

### 즉시 처리
1. Story/Stories 폴더 통합
2. 중복 파일 제거
3. 테스트 데이터 분리

### 구조 개선
1. 일관된 네이밍 규칙 적용
2. Data/ 폴더와 Json/ 폴더 통합
3. 스키마 문서화

### 데이터 검증
1. JSON 유효성 검사
2. 참조 무결성 확인
3. 누락 데이터 확인