# 캐릭터와 액션 카드

`characters_base`는 캐릭터 템플릿, 액션 카드, 초상화와 파티 데이터를 로드합니다. 시나리오, 맵, 전투에서는 고정 ID로 캐릭터를 참조합니다.

## 캐릭터 정의

`Kind: character` JSON의 `Items` 배열에 템플릿을 넣습니다. 로더는 종류로 파일을 찾으며 나중에 로드한 모드는 같은 ID를 덮어쓸 수 있습니다. 예시는 `cthangover_game`의 `wolf_1`입니다.

```json
{
  "Kind": "character",
  "Items": [
    {
      "Id": "wolf_1",
      "Name": "characters/enemies/wolf",
      "Image": "characters/enemies/wolf_1",
      "Behaviour": "base",
      "Level": 1,
      "Point": 1,
      "Health": 15,
      "Defence": 0,
      "Attack": 4,
      "Exp": 5,
      "RecruitmentChance": 0,
      "Actions": [
        "physics/attack",
        "physics/defence"
      ],
      "Loot": [
        {
          "ItemId": "food/wolf_meat",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        },
        {
          "ItemId": "resource/branches",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        }
      ]
    }
  ]
}
```

| 필드 | 의미 |
|---|---|
| `Id`, `Name` | 고유 ID와 표시 이름의 현지화 키입니다. |
| `Image` | `characters` 텍스처 그룹의 초상화 ID입니다. |
| `Behaviour`, `Level` | `base` 같은 동작 ID와 시작 레벨입니다. |
| `Health`, `Defence`, `Attack`, `Point` | 초기 체력, 방어, 공격, 행동 포인트입니다. 체력과 포인트는 최소 1입니다. |
| `Exp` | 경험치 값입니다. 적에게서는 승리 보상이 됩니다. |
| `RecruitmentChance` | 선택적 영입 시스템이 사용하는 확률입니다. |
| `Actions` | 사용 가능한 액션 카드 ID입니다. 찾을 수 없는 ID는 건너뜁니다. |
| `Loot` | `ItemId`, `MinCount`, `MaxCount`, `Probability`를 가진 전리품입니다. 아이템 ID로 배열을 병합합니다. |

## 이미지와 추가 데이터

`Image`는 `characters/` 접두사를 포함하고 확장자를 생략할 수 있습니다. 대화 아바타는 별도 정의를 사용합니다. RPG 걷기 그림은 `Charset`에 `charsets/`의 ID를 지정합니다. 생략하면 RPG가 초상화 경로에 맞는 그림을 찾을 수 있습니다.

추가 템플릿 필드는 `CharacterAttributes.Properties`로 가져옵니다. 단일 값은 타입을 유지하고 배열과 객체는 JSON 텍스트가 됩니다. `stats_base`는 `Stats`와 `Traits`를 읽을 수 있고 다른 시스템도 자체 필드를 사용할 수 있습니다.

## 액션 카드

`Actions`의 각 ID는 별도의 `Kind: action` 엔티티를 가리킵니다. `Type`은 대상입니다. `ToSelf`는 자신, `ToAlias`는 아군, `ToEnemy`는 적입니다. 내장 `physics/attack`은 `characters_base`에 있습니다.

```json
{
  "Kind": "action",
  "Items": [
    {
      "Id": "physics/attack",
      "Name": "characters/action/physics_attack/name",
      "Description": "characters/action/physics_attack/description",
      "Image": "characters/actions/physics_attack",
      "Type": "ToEnemy",
      "Values": [
        "RequiredPoint=1",
        "Attack=1.0",
        "AttackType=Physics"
      ]
    }
  ]
}
```

`Values`는 `Key=Value` 문자열을 담습니다. 팩터리는 첫 `=`에서 나누고 실행기는 지원하는 필드를 읽습니다. `Passive` 카드는 `IgnoreArmor=true` 같은 플래그를 제공합니다. `Active` 카드는 캐릭터 패널에서 쓸 수 있습니다. `ActiveCooldown`과 `LastUsed`가 재사용 대기를 기록합니다.

## 런타임 데이터와 파티

`CharacterFactory.Get(id)`는 템플릿이 없으면 null을 반환합니다. 성공하면 캐릭터와 `CharacterAttributes`를 복사합니다. `Character.Copy()`는 액션과 전리품 목록을 공유하므로 템플릿 데이터로 다룹니다. `ActionCharacterFactory.Get(id)`를 직접 호출하면 카드 복사본이 나옵니다.

`Attribute.Value`는 현재 값이고 `BaseValue`는 `Percent` 같은 비율을 계산하는 초기 값입니다. 같은 `Value`를 대입해도 `OnChange`가 발생합니다. 복사된 속성은 구독을 공유하지 않습니다. 전투 실행기는 성공 여부와 속성 변화를 `ChangedAttributes`로 반환합니다.

`CharacterData`는 파티 기록과 전투 파티를 저장합니다. 해당 모드가 있으면 `action party.add id=Murakami`로 이야기 동료를 추가합니다. 캐릭터 편집기는 이름 번역, 초상화, 걸음 그림, 전투 능력치와 액션 카드를 편집합니다.

- [아바타](../avatars/)
- [RPG 맵](../rpg/)
- [능력치와 장비](../stats/)
- [전투](../battle/)
- [개발 도구](../editor_tools/)
