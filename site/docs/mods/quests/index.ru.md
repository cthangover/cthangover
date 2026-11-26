# Квесты

Мод `quests_base` добавляет журнал и хранит состояние, номер этапа и теги каждого квеста. Сценарии могут менять эти значения и проверять их в условиях.

## Определения и журнал

В файле `Kind: quest` определения находятся в массиве `Items`. Используйте постоянный `Id`, ключ перевода в `Name` и необязательный объект `StatusToDescription`, который связывает номера этапов с ключами описаний. Пример из `mods/cthangover_game/quests/quests.json`.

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

Храните переводы в файлах `locale/` мода. Журнал скрывает квесты со статусом `NotStarted`. Он показывает текущий этап и зачёркивает предыдущие записи. Квест без описаний, например `OldHouseQuest`, тоже может появиться в журнале.

## Состояние и этап

`QuestBase.Status` хранит именованное состояние. `NotStarted` (`0`) означает, что квест не начат, `Progress` (`1`) — активен, `End` (`2`) — завершён. `quest.set_status` принимает эти имена без учёта регистра. Этап — отдельное целое число в `QuestData.Status`. Для его изменения используется `quest.set_data_status level=N`. Каждая команда меняет только своё поле.

```scenario
action quest.set_status quest_id=AwakeningQuest status=Progress
action quest.set_data_status quest_id=AwakeningQuest level=3
action quest.set_status quest_id=AwakeningQuest status=End
action quest.set_status quest_id=OldHouseQuest status=Progress
action quest.send_notification quest_id=OldHouseQuest
```

Команды взяты из пролога Cthangover. Команда уведомления показывает перевод сообщения об обновлении журнала и сохраняет текущее состояние квеста.

## Теги, условия и бои

Используйте `quest.add_tag` и `quest.remove_tag` с полями `quest_id` и `tag`. Перевод метки в журнале берётся по ключу `{Name}/tag/{tag}`, например `quest/meeting/murakami/tag/wolf_battle`.

Это условие используется в `mods/cthangover_murakami/scenarios/murakami/meeting/murakami_meeting_after_battle.scenario`. Оно проверяет наличие тега победы над волком и отсутствие тега победы над боссом.

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

Интеграция квестов с `turn_battle_base` добавляет `new_tag` после победы, если в `battle.init` указан `quest_id`. В примере сценарий также переходит в `Battle`, чтобы начать бой.

## События и сохранения

| Событие | Данные |
|---|---|
| `quest_status_changed` | `quest_id`, `old_status`, `new_status` |
| `quest_tag_changed` | `quest_id`, `tag`, `added` |

Событие состояния публикуется при его изменении. В `new_status` попадает текст, переданный в сервис, поэтому сравнивайте его без учёта регистра. Событие тега тоже публикуется только при изменении. При попытке изменить неизвестный квест движок пишет сообщение в журнал и пропускает действие.

Мод `quests_base` сохраняет состояние, числовой этап и теги в блоке `Quests`. Фабрика восстанавливает данные по ID. Записи отсутствующих квестов остаются в `Unresolved` и записываются снова, чтобы их можно было восстановить при возвращении мода. Новая игра сбрасывает квесты. В C# используйте `IQuestService.Exists(id)` перед прямым вызовом `Get(id)`, если квест может отсутствовать.

- [Условия сценариев](../scenes/scenarios/dsl/conditions/)
- [Шина событий](../events/)
