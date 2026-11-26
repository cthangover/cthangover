# 퀘스트

`quests_base`는 일지를 추가하고 퀘스트의 상태, 숫자 단계, 태그를 기록합니다. 시나리오는 값을 바꾸거나 조건에서 검사할 수 있습니다.

## 정의와 일지

`Kind: quest` 파일의 `Items` 배열에 정의를 둡니다. 고정된 `Id`, 현지화 키인 `Name`, 단계 번호와 설명 키를 잇는 선택적 `StatusToDescription` 객체를 지정합니다. 예시는 `mods/cthangover_game/quests/quests.json`에서 가져왔습니다.

```json
{
  "Kind": "quest",
  "Items": [
    {
      "Id": "AwakeningQuest",
      "Name": "quest/awakening",
      "StatusToDescription": {
        "0": "quest/awakening/0",
        "1": "quest/awakening/1",
        "2": "quest/awakening/2",
        "3": "quest/awakening/3",
        "4": "quest/awakening/4",
        "5": "quest/awakening/5"
      }
    },
    {
      "Id": "OldHouseQuest",
      "Name": "quest/old_house"
    }
  ]
}
```

번역은 모드의 `locale/` 파일에 둡니다. 일지는 `NotStarted` 퀘스트를 숨기고 현재 단계를 보여 주며 이전 단계에는 취소선을 긋습니다. 예시의 `OldHouseQuest`처럼 설명이 없어도 일지에 나타날 수 있습니다.

## 상태와 단계

`QuestBase.Status`에서 `NotStarted`(`0`)는 시작 전, `Progress`(`1`)는 진행 중, `End`(`2`)는 완료입니다. `quest.set_status`는 이름의 대소문자를 구분하지 않습니다. 단계는 `QuestData.Status`의 별도 정수이며 `quest.set_data_status level=N`으로 바꿉니다. 각 명령은 자신이 맡은 필드만 바꿉니다.

```scenario
action quest.set_status quest_id=AwakeningQuest status=Progress
action quest.set_data_status quest_id=AwakeningQuest level=3
action quest.set_status quest_id=AwakeningQuest status=End
action quest.set_status quest_id=OldHouseQuest status=Progress
action quest.send_notification quest_id=OldHouseQuest
```

아래 명령은 Cthangover 프롤로그 일부입니다. 알림 액션은 현지화된 일지 갱신 배너를 표시하고 퀘스트 상태는 유지합니다.

## 태그, 조건과 전투

`quest.add_tag`와 `quest.remove_tag`에 `quest_id`, `tag`를 지정합니다. 일지 태그의 현지화 키는 `{Name}/tag/{tag}`이며 예시는 `quest/meeting/murakami/tag/wolf_battle`입니다.

아래 조건은 `mods/cthangover_murakami/scenarios/murakami/meeting/murakami_meeting_after_battle.scenario`에서 쓰입니다. 늑대 전투 태그가 있고 보스 태그는 아직 없는지 확인합니다.

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

`turn_battle_base`의 퀘스트 통합은 `battle.init`에 `quest_id`가 있으면 승리할 때 `new_tag`를 추가합니다. 예시에서는 `Battle`로 전환해 전투를 시작합니다.

## 이벤트와 저장

| 이벤트 | 페이로드 |
|---|---|
| `quest_status_changed` | `quest_id`, `old_status`, `new_status` |
| `quest_tag_changed` | `quest_id`, `tag`, `added` |

상태 이벤트는 상태가 바뀔 때 발행합니다. `new_status`에는 서비스에 전달한 텍스트가 들어가므로 대소문자를 무시하고 비교할 수 있습니다. 태그 이벤트 역시 바뀔 때만 발행합니다. 모르는 ID를 바꾸려 하면 로그를 남기고 건너뜁니다.

`quests_base`는 상태, 숫자 단계, 태그를 `Quests` 데이터에 저장합니다. 팩터리는 ID로 상태를 복원합니다. 없는 퀘스트의 기록은 `Unresolved`에 보관했다가 다시 저장하므로 모드가 돌아오면 복원할 수 있습니다. 새 게임을 시작하면 퀘스트가 초기화됩니다. C#에서 퀘스트가 없을 수 있다면 `Get(id)`를 직접 부르기 전에 `IQuestService.Exists(id)`로 확인합니다.

- [시나리오 조건](../scenes/scenarios/dsl/conditions/)
- [이벤트 버스](../events/)
