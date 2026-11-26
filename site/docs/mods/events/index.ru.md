# Шина событий

`ModEventBus` позволяет загруженным модам публиковать события и подписываться на изменения игры. C# использует типы, наследующие `ModEvent`. Скрипты используют строковые ключи и словари. Строковый слой работает через autoload Godot.

## Подписки C#

```csharp
using Cthangover.Core.Events;
using Cthangover.Core.Utils;

ModEventBus.Subscribe<SceneEnteredEvent>(e =>
{
    GameLogger.Log("MY_MOD", $"Entered {e.SceneName}");
}, priority: 0, modId: "my_mod");
```

Вызовите `ModEventBus.Subscribe<T>(handler, priority, modId)` и сохраните делегат для отписки. У `[LifecycleEvent]` раньше вызываются меньшие приоритеты. При равенстве и для обычных типизированных событий действует порядок подписки. Обработчики выполняются синхронно в потоке публикации. Исключения записываются в `EVENT_BUS`, остальные обработчики продолжают работу.

Укажите ID мода, чтобы `ClearForMod(modId)` мог удалить его подписки при выгрузке. При выгрузке сборок также снимаются типизированные подписки выгружаемого кода. Для явной отписки используйте `Unsubscribe<T>(handler)`.

## GDScript и собственные события

Типизированный `Publish` сначала вызывает подписчиков C#. В главном потоке при доступном autoload `[EventKey]` также передаёт словарь в строковый слой. Ненулевые публичные свойства, включая унаследованные, превращаются в ключи `snake_case`. Например, `SceneName` становится `scene_name`. Объекты Godot передаются по ссылке. `SenderModId` и `Tick` задаёт отправитель, по умолчанию они `null` и `0`.

```csharp
using Cthangover.Core.Events;

[EventKey("my_mod_ready")]
public sealed class MyReadyEvent : ModEvent
{
    public string Message { get; init; }

    public static void Send(string message)
    {
        ModEventBus.Publish(new MyReadyEvent { SenderModId = "my_mod", Message = message });
    }
}
```

```gdscript
func on_mod_event_my_mod_ready(data: Dictionary) -> void:
    print(data.get("message", ""))
```

Метод GDScript `on_mod_event_<key>(data)` автоматически подписывается на этот ключ. Строковые обработчики идут в порядке регистрации. `ctx.PublishEvent(key, data)` отправляет данные только строковым подписчикам. Из C# можно подписаться на строковый ключ через `ModEventBus.Instance.Subscribe(key, callable, modId: ...)`. См. [Жизненный цикл GDScript](../src/gdscript/lifecycle.md).

## События игровых систем

| Тип и ключ | Когда публикуется |
| --- | --- |
| `SceneExitedEvent`, `SceneEnteredEvent`<br>`scene_exited`, `scene_entered` | Выход из логической сцены или вход в неё. При входе передаются `scene_name` и `root`. |
| `ShellReadyEvent`<br>`shell_ready` | Оболочка интерфейса готова, передаётся `root`. |
| `BattleStartedEvent`, `BattleEndedEvent`<br>`battle_started`, `battle_ended` | Начало и завершение боя из `turn_battle_base`. При завершении `result` содержит, например, `victory` или `defeat`. |
| `CharacterDiedEvent`, `CharactersDefeatedEvent`<br>`character_died`, `characters_defeated` | Погиб участник боя или побеждена группа. Рекрутинг слушает событие группы. |
| `QuestStatusChangedEvent`, `QuestTagChangedEvent`, `QuestDataStatusChangedEvent`, `QuestStateRestoredEvent`<br>`quest_status_changed`, `quest_tag_changed`, `quest_data_status_changed`, `quest_state_restored` | Сменились состояние, теги или числовой прогресс задания. Для числового события передаются `old` и `new`. После восстановления заданий из сохранения публикуется `QuestStateRestoredEvent`. |
| `FlagChangedEvent`, `InteractiveStateChangedEvent`, `MapZoneChangedEvent`<br>`flag_changed`, `interactive_state_changed`, `map_zone_changed` | Изменился сюжетный флаг или зона карты, либо удалён интерактивный объект. |
| `ConditionStateChangedEvent`<br>`condition_state_changed` | Изменились данные, от которых зависят условия. Уведомление может прийти до конца изменения, поэтому отложите чтение. |
| `InventoryChangedEvent`, `TimeTickEvent`<br>`inventory_changed`, `time_tick` | Изменилась сумка или время в игре. |
| `NewGameStartedEvent`<br>`new_game_started` | Состояние сброшено для новой игры. |
| `DialogEndedEvent`<br>`dialog_ended` | Завершился диалог. `locker_id` указывает на событие-владелец, если оно есть. `dialog_id` сейчас не заполняется. |
| `NotificationRequestedEvent`<br>`notification_requested` | Запрошено уведомление. |
| `ModLoadedEvent`, `ModResourcesReadyEvent`<br>`mod_loaded`, `mod_resources_ready` | Загрузка мода или готовность ресурсов. |
| `ScenarioContentChangedEvent`, `ModSetReloadedEvent`<br>`scenario_content_changed`, `mod_set_reloaded` | Изменились определения или завершилась перезагрузка модов. Перед пересборкой проверьте `applied`. |
| `BarkSpeechEvent`<br>`npc_speech` | Реплика началась, завершилась или прервалась. См. [Фоновые сценарии NPC](../scenes/scenarios/background.md). |

На `scene_entered` подписчики фона и звука используют приоритеты 0 и 5. `audio_base` выбирает музыку на 10, `UiHost` управляет привязанным интерфейсом на 30. `SceneManager` собирает очередь сценариев при переключении сцены. `SceneComposedEvent` сообщает о результатах отбора.

`DialogStartedEvent`, `RecruitJoinedEvent` и `RecruitLeftEvent` объявлены в коде. Текущий движок их не публикует.
