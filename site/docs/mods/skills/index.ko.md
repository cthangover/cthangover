# 스킬

`skills_base`는 수집형 스킬을 정의합니다. 스킬 패널에는 스킬 카드, 컬렉션 효과, 스킬 획득 시 받는 액션 카드가 표시됩니다.

## 스킬 정의

예시는 `mods/cthangover_game/characters/skills/slave_master.json`에 들어 있습니다. 엔티티 로더는 `Kind: skill`과 `Items` 배열이 있는 JSON 파일을 읽습니다.

```json
{
  "Kind": "skill",
  "Items": [
    {
      "Id": "slave_master",
      "Name": "characters/skills/slave_master_name",
      "Description": "characters/skills/slave_master",
      "Image": "characters/skills/slave_master",
      "Type": 1,
      "Rare": 3,
      "Effects": [
        { "Key": "characters/skills/effects/recruit", "Value": 10, "Percent": true }
      ]
    }
  ]
}
```

| 필드 | 의미 |
|---|---|
| `Id` | 검색과 저장 데이터에 쓰는 고유 ID입니다. |
| `Name`, `Description` | 이름과 설명의 현지화 키입니다. |
| `Image` | `characters/skills` 리소스 그룹에서 가져오는 그림입니다. |
| `Type` | 카드 분류입니다. `Active`(`0`), `Passive`(`1`), `ForCharacter`(`2`) 중 하나를 지정합니다. 패널은 이 필드에 따라 카드를 묶습니다. |
| `Rare` | 테두리 모양을 정하는 희귀도입니다. `Common`(`0`), `Uncommon`(`1`), `Rare`(`2`), `Epic`(`3`), `Legendary`(`4`) 중 하나를 지정합니다. |
| `GrantsAction` | 스킬과 함께 지급할 액션 카드의 선택적 ID입니다. |
| `Effects` | 스킬을 보유할 때의 선택적 수치 효과입니다. |

## 컬렉션 효과

`SkillEffectAggregator`는 보유한 스킬의 `Value`를 `Key`별로 합산합니다. `Key`는 현지화 파일의 표시 문구에도 쓰입니다. 같은 키에는 동일한 단위를 쓰세요. `Percent: true`이면 `%`를 표시합니다. 예시의 스킬에는 영입 확률 `+10%`가 표시됩니다. 게임 시스템에서 합계를 읽어 적용할 수 있습니다.

## 스킬 지급

`SkillService.GrantSkill(id)`는 정의를 찾아 스킬을 `SkillData`에 기록하고, `GrantsAction`이 있으면 해당 카드를 액션 풀에 추가합니다. 플레이어는 캐릭터 액션 패널에서 그 카드를 캐릭터에게 배정할 수 있습니다. 이미 보유한 스킬을 다시 지급해도 풀은 그대로입니다. 알 수 없는 ID는 경고 로그를 남깁니다.

시나리오에서는 다음 액션으로 예시 스킬을 지급합니다.

```scenario
action character.add_skill skill_id=slave_master
```
