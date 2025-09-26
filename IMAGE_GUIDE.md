# Shaman Story - 이미지/영상 추가 가이드

## 이미지 추가 방법

### 1. 이미지 파일 준비
- 권장 포맷: PNG 또는 JPG
- 권장 크기: 1920x1080 또는 16:9 비율
- 파일명: 영문으로 작성 (예: forest.png, village.jpg, cave_dark.png)

### 2. Unity에 이미지 추가
1. Unity 프로젝트에서 `Assets/Resources/Images/` 폴더 생성
2. 준비한 이미지 파일을 이 폴더로 드래그&드롭
3. 이미지 선택 후 Inspector에서:
   - Texture Type: `Sprite (2D and UI)`로 설정
   - Apply 버튼 클릭

### 3. 스토리에 이미지 연결

#### JSON 방식 (권장)
`Assets/Resources/Json/Stories/` 폴더에 스토리 JSON 파일 생성:

```json
{
  "stories": [
    {
      "id": "forest_encounter",
      "text": "깊은 숲 속에서 신비한 빛을 발견했다.",
      "imageKey": "forest",  // Resources/Images/forest.png를 자동 로드
      "type": "Short",
      "progressGain": 2,
      "choices": [...]
    }
  ]
}
```

#### 코드에서 직접 설정
```csharp
var story = new Story
{
    id = "custom_story",
    text = "동굴 입구가 보인다.",
    imageKey = "cave_entrance",  // Resources/Images/cave_entrance.png
    // ...
};
```

## 영상 추가 방법

### 1. Video Player 컴포넌트 사용
1. Unity에서 GameObject > Create Empty
2. Add Component > Video > Video Player
3. Video Clip 또는 URL 설정

### 2. 스토리에 영상 URL 연결
```json
{
  "id": "boss_intro",
  "text": "최종 보스가 나타났다!",
  "videoUrl": "https://example.com/boss_intro.mp4",
  "imageKey": "boss_silhouette",  // 영상 로드 실패시 대체 이미지
  // ...
}
```

## 이미지 리소스 구조

```
Assets/
├── Resources/
│   ├── Images/
│   │   ├── forest.png
│   │   ├── village.png
│   │   ├── cave.png
│   │   ├── combat/
│   │   │   ├── goblin.png
│   │   │   ├── wolf.png
│   │   │   └── bandit.png
│   │   └── items/
│   │       ├── sword.png
│   │       └── potion.png
│   └── Json/
│       └── Stories/
│           ├── main_stories.json
│           └── random_stories.json
```

## 권장 이미지 키워드

기본 장소:
- `village` - 마을
- `forest` - 숲
- `cave` - 동굴
- `swamp` - 늪지
- `mountain` - 산
- `desert` - 사막

전투:
- `combat` - 일반 전투
- `boss` - 보스전
- `goblin` - 고블린
- `wolf` - 늑대
- `bandit` - 도적

특수:
- `merchant` - 상인
- `treasure` - 보물
- `trap` - 함정
- `mystery` - 신비한 장면

## 동적 이미지 로드 우선순위

1. `story.imageKey`가 있으면 Resources에서 로드
2. 이미지가 없으면 텍스트 키워드로 색상 변경
3. 완전히 랜덤 스토리는 location 기반 이미지 자동 선택

## 트러블슈팅

### 이미지가 표시되지 않을 때
1. 파일 경로 확인 (Resources/Images/ 폴더)
2. 파일명 확인 (대소문자 구분)
3. Texture Type이 Sprite로 설정되었는지 확인
4. Console 창에서 에러 메시지 확인

### 이미지가 깨져 보일 때
1. Import Settings에서:
   - Filter Mode: Bilinear
   - Compression: High Quality
   - Max Size: 2048 이상

## 예제 스토리 JSON

```json
{
  "stories": [
    {
      "id": "forest_mushroom",
      "text": "숲에서 빛나는 버섯을 발견했다.",
      "imageKey": "forest_mushroom",
      "type": "Short",
      "progressGain": 2,
      "choices": [
        {
          "text": "버섯을 먹는다",
          "stat": "CON",
          "baseChance": 50,
          "successRewards": [
            {"type": "mp", "value": 10}
          ],
          "failPenalties": [
            {"type": "hp", "value": -10}
          ]
        },
        {
          "text": "버섯을 채취한다",
          "stat": "INT",
          "baseChance": 60,
          "successRewards": [
            {"type": "item", "key": "magic_mushroom", "value": 1}
          ]
        }
      ]
    }
  ]
}
```
