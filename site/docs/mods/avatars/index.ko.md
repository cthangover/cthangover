# 대화 초상화

대화 초상화는 `first=`로 왼쪽에, `second=`로 오른쪽에 표시합니다. 보통 왼쪽은 플레이어, 오른쪽은 대화 상대입니다.

프리셋 그룹과 투명 PNG 합성은 [논리 아바타와 PNG 레이어](layers.md)를 참조하세요. 이 API는 대화 초상화와 별도로 동작합니다.

## 디렉터리 구조

```filestree
avatars/
└── {character_name}/
    └── {expression}.png
```

## 게임 예시: 무라카미

`mods/cthangover_murakami/avatars/murakami/`의 파일입니다.

```filestree
murakami/
├── normal_1.png      # neutral expression
├── normal_2.png      # neutral variant
├── fear_1.png        # scared
└── fear_2.png        # terrified
```

`Avatars.cs`의 상수 목록에는 `murakami/normal_3`도 있습니다. `first=`와 `second=`에는 `.png` 없이 `<character>/<expression>`을 지정합니다.

## 시나리오에서 사용

`text` 명령에 초상화를 지정합니다.

```scenario
text "- Help me..." key=murakami/help second=murakami/fear_1
text "- What are you doing here alone?" key=murakami/alone first=marao/think
```

- `first=`는 왼쪽 화자이며 보통 플레이어입니다.
- `second=`는 오른쪽 화자이며 보통 NPC입니다.
- 값은 `.png`를 빼고 `{character}/{expression}`으로 지정합니다.

## 초상화 모음 추가

1. 모드에 `avatars/{character_name}/`를 만듭니다.
2. 표정마다 PNG를 추가합니다.
3. 캐릭터 JSON의 `Image`는 캐릭터 패널에 표시할 그림입니다. 대화 줄에는 그에 사용할 초상화를 별도로 지정합니다.

   ```jsonc
   {
     "Id": "Murakami",                                        // Unique character identifier
     "Image": "characters/player/murakami"                    // Base path to character textures
   }
   ```

4. 시나리오에서 `first=murakami/normal_1` 또는 `second=murakami/fear_1`을 사용합니다.

## 여러 캐릭터

모든 캐릭터에 같은 표정 이름 규칙을 사용합니다.

```filestree
avatars/
├── marao/
│   ├── sad.png
│   ├── smile.png
│   └── think.png
└── murakami/
    ├── normal_1.png
    ├── normal_2.png
    ├── fear_1.png
    └── fear_2.png
```

파일과 상수 목록은 다를 수 있습니다. `Avatars.cs`에는 Marao의 `angry`, `what`, `relax` 및 무라카미의 `normal_3`도 있습니다. Marao의 `sad`는 파일에만 있습니다. 모드의 `avatars/`에서 실제 파일을 확인하세요.

## 파일 형식

- 투명 PNG를 사용합니다.
- 대화 레이아웃에 맞는 크기를 선택합니다. 임의 크기의 사각형 이미지를 지원합니다.
- 소문자로 쓰고 단어는 `_`로 나눕니다. 예: `fear_1`, `very_happy`.
- 엔진은 확장자 없는 값을 `avatars/{character}/{expression}.png`로 해석합니다.
