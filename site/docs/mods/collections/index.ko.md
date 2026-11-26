# 모드 컬렉션

컬렉션은 모드를 고르고 이야기, 전투, 제작 도구 같은 기능으로 묶습니다. 런처는 그 구성으로 게임을 조립합니다. 같은 모드가 어떤 컬렉션에서는 필수, 다른 곳에서는 선택일 수 있습니다.

## 패키지와 우선순위

폴더나 ZIP에 `collection.json`, 선택 표지와 `locale/<lang>.properties`를 넣습니다. 기본 패키지는 `res://collections/`, 플레이어 패키지는 `user://collections/`에 있습니다. `ModCollectionStore.LoadAll()`은 ID로 합칩니다. 우선순위는 카탈로그, 기본, 플레이어 순으로 높아집니다. 공개 컬렉션은 카탈로그 루트 `collections`에서 배포하고, 다운로드 항목으로 리소스까지 담은 패키지를 제공할 수 있습니다.

`kind`는 `game`, `component`, `toolset`, `frontend`이며 기본은 `game`입니다. 게임은 실행 갤러리에 표시됩니다. 컴포넌트와 도구 모음은 블록으로 넣을 수 있습니다. `frontend`는 공용 메뉴로, 게임 선택 전에 실행할 수 있습니다.

## 컬렉션 필드

예시는 Novel Template을 줄이고 기본으로 꺼진 선택 카드 전투 블록을 더한 구성입니다.

```json
{
  "id": "my_novel",
  "kind": "game",
  "name": "My Novel",
  "entry": { "scene": "my_novel_town" },
  "settings": { "battle.core": "card_battle" },
  "locale": [
    { "lang": "ru", "name": "Моя новелла", "description": "Вечер в маленьком городе." }
  ],
  "mechanics": [
    {
      "id": "story",
      "name": "Story",
      "role": "story",
      "mods": ["my_novel_game>=0.1.0", "town_pack>=0.1.0"]
    },
    {
      "id": "cards",
      "name": "Card battles",
      "role": "battle",
      "mods": ["card_battle>=0.1.0"],
      "optional": true,
      "selected": false
    }
  ]
}
```

| 필드 | 역할 |
|---|---|
| `id`, `name`, `description`, `author`, `version`, `cover`, `tags` | 컬렉션 ID, 표시 이름, 설명, 작성자, 버전, 표지 경로와 검색 태그입니다. |
| `entry.scene`, `settings` | 시작 논리 씬과 `battle.core`, `tile.renderer` 같은 문자열 설정입니다. |
| `mechanics` | 순서가 있는 모드 블록입니다. 필요에 따라 `id`, `name`, `description`, `role`, `mods`를 지정합니다. |
| `includes` | 다른 컬렉션 참조입니다. `ref`, `role`, `optional`, `selected`와 지역 이름, 설명인 `label`, `note`를 설정할 수 있습니다. |
| `provides`, `requires` | 기능 ID입니다. 구성도는 충족되지 않은 요구와 같은 필수 역할 충돌을 보고할 수 있습니다. |
| `locale` | 번역의 `lang`, `name`, `description`입니다. 각 기능도 `locale`을 가질 수 있습니다. |

`mechanics[].mods`와 `includes[].ref`는 `card_battle>=0.1.0` 같은 의존 문법을 씁니다. `optional: true`로 사용자가 블록을 끌 수 있게 합니다. `selected`를 생략하면 켜며 필수 블록은 켜진 상태입니다. `includes` 참조는 병합된 컬렉션 저장소에서 찾습니다.

## 이름과 설명 번역

먼저 `locale`에서 선택한 언어를 찾습니다. 이후 기본 필드, 영어, 텍스트가 있는 첫 항목, 마지막으로 이름의 ID 또는 빈 설명을 사용합니다. 표시 필드의 `@key`는 현지화 서비스에서 해석합니다. 패키지의 `locale/<lang>.properties`에 번역을 넣습니다. `@collections/my_novel/name`이 예시입니다.

## 게임 구성과 편집

`ModCollectionResolver`는 포함을 재귀 확장하고 기능별로 모드를 묶습니다. 매니페스트에서 직접 및 전이 의존성을 계산합니다. 구성도는 블록 누락, 순환, 필수 역할 충돌, 기능 누락을 보고합니다. 모드 상태는 `Installed`, `Disabled`, `InCatalog`, `VersionMismatch`, `Missing`입니다. `ModCollectionPlan.Build`는 다운로드와 활성화 계획을 만들고 버전 불일치 및 누락을 기록합니다.

모드와 컬렉션 → 컬렉션에서 게임을 고릅니다. 구성 편집에서 기능과 카탈로그 블록을 넣고 선택 항목을 바꾸며 의존성, 검사, 계획을 볼 수 있습니다. 저장은 플레이어 패키지를 쓰고 적용은 다운로드하고 설치된 모드를 활성화합니다. 필수 모드 누락이나 구성 오류는 적용을 막습니다. 버전 불일치는 계획에 표시됩니다. 게임에 다시 들어가면 새 구성을 로드할 수 있습니다.

## 새 컬렉션 만들기

`collections/novel_template`을 새 폴더로 복사하고 고유 `id`, `entry.scene`, `cover`, `mechanics`를 지정하고 이름과 설명을 번역합니다. 이야기와 데이터는 `<game>_game` 모드에 두고 엔진이나 아트는 의존성을 통해 재사용합니다. Cthangover와 RPG Plus는 다른 전투 코어를 고르는 실제 예입니다. `--game=novel_template --new`로 템플릿을 시험합니다.

- [모드 카탈로그](../catalog/)
- [로드 순서와 의존성](../load-order/)
- [기본 제공 모드](../modules/)
- [게임 설정](../configs/game_config.md)
