# Модель данных сохранений

## Пакет сохранения

| Поле | Тип | Значение |
| --- | --- | --- |
| `SaveId` | `string` | Логическое имя сохранения, например `slot_1`. |
| `Timestamp` | `DateTime` | Время сохранения в UTC. |
| `CoreVersion` | `string` | Версия ядра, записавшего сохранение. |
| `ModData` | `Dictionary<string, ModSlot>` | Слоты ядра и активных модов по ID владельца. |
| `Game` | `SaveGameInfo` | ID, имя и версия игры, а также ID и версии модов в порядке загрузки. `null` для сохранений без игры. Прежние ID читаются из текущих манифестов. |
| `Dormant` | `Dictionary<string, ModSlot>` | Сохранённые неактивные или несовместимые слоты. `null`, если таких слотов нет. |

## Слот ядра

| Ключ блока | Тип | Значение |
| --- | --- | --- |
| `Time` | `long` | Внутриигровое время в минутах. |
| `Lamp` | `Dictionary<string, float>` | `Radius` и `Influence` как числа с плавающей точкой. |
| `ActionPool` | `List<string>` | ID сохраняемых карт действий. |
| `Skills` | `List<string>` | ID открытых навыков. |
| `CompletedScenarios` | `List<string>` | ID завершённых сценариев. |
| `MapZones` | `MapZoneStateData` | Переопределения видимости и доступности карты мира. |
| `Flags` | `Dictionary<string, string>` | Глобальные флаги и локальные флаги с ключами вида `<map>/<event>:<name>`. |

## Слоты модов

| ID мода | Ключи блоков | Значение |
| --- | --- | --- |
| `characters_base` | `Characters`, `BattleSet` | Снимки отряда и ID участников боевого состава. |
| `items_base` | `Inventory`, `Recipes`, `Storage`, `Instances` | Количество предметов, изученные рецепты, содержимое хранилищ и уникальные экземпляры. Нераспознанные данные сохраняются. |
| `quests_base` | `Quests` | Состояние заданий, включая нераспознанные записи. |
| `rpg` | `Position` | Текущая карта и позиция RPG. |
| `stats_base` | `Stats` | Характеристики и развитие. |
| `equipment` | `Worn` | Экипированные предметы. |
| `recruiting` | `Recruits` | Список рекрутов. |
| `npc_barks_base` | `History` | Уже сыгранные фоновые реплики и оставшееся время до повтора. |
| `map_battle` | `Encounter` | Состояние встречи между командами и журнал завершённых боёв. |
| `fog2d_base` | `RememberedScenes` | Запомненный вид сцен. |
| `exploration_base` | `Exploration` | Исследованные ячейки. |

Каждый владелец пишет свой слот через `IModSaveable`. Для прежних данных персонажей, инвентаря и заданий в `__core__` нужна отдельная миграция. Текущая встреча `turn_battle_base` и позиции выполнения параллельных реплик не сохраняются.

## Метаданные слота

`ModSlot` хранит `Metadata` (`ModMetadata`) для проверок и `Data` (`Dictionary<string, DataBlob>`) для именованных блоков. Ядро заполняет идентификацию и статус неактивности. Мод задаёт `MinCoreVersion`, необязательное `CustomData` и свои блоки данных.

| Поле | Тип | Значение |
| --- | --- | --- |
| `ModId` | `string` | ID мода из `IModInfo.Id`. |
| `ModName` | `string` | Имя для отображения из `IModInfo.DisplayTitle`. |
| `ModVersion` | `string` | Версия загруженного мода, обычно из `manifest.json`. |
| `MinCoreVersion` | `string` | Минимальная совместимая версия ядра. |
| `Dormant` | `bool` | Находится ли слот в неактивном состоянии. |
| `DormantReason` | `string` | `NotLoaded`, `Downgrade`, `CoreTooOld` или `LoadFailed`. |
| `DormantSince` | `DateTime?` | Дата первого перехода в неактивное состояние. |
| `CustomData` | `string` | Необязательный JSON в виде строки. |

## Версионируемые блоки данных

`DataBlob` хранит `Version` и байты данных. Версионируйте каждый логический блок отдельно и используйте в нём один способ доступа.

| Способ доступа | API |
| --- | --- |
| Ключи и значения | `GetInt`/`SetInt`, `GetFloat`/`SetFloat`, `GetString`/`SetString`, `GetBool`/`SetBool` |
| JSON | `ReadJson<T>()`, `WriteJson<T>(data)` |
| Двоичные данные | `GetBytes()`, `SetBytes(byte[])` |

```csharp
new DataBlob();                          // version=1, empty
new DataBlob(version: 2);               // version=2, empty
new DataBlob(version: 2, myObject);      // version=2, serialises myObject as JSON byte payload
new DataBlob(rawBytes);                  // version=1, stores raw bytes
```

`Payload` имеет тип `byte[]`. Если присвоить `null`, получится пустой массив. Перед сериализацией вызовите `GetBytes()`, чтобы перенести изменения ключей в байты. Чтение `Payload` напрямую их не переносит.

## Предварительный просмотр сохранения

В `CustomData` слота `__core__` находятся `CurrentSceneName`, `GameTime` и `CharacterCount` в виде JSON. Игра использует записанное имя сцены для перехода после загрузки. `RuntimeData.CurrentScene` определяется во время игры. `SaveService.ListSaves(gameId)` и прежний `GetSaveSlots(slotCount)` возвращают предварительный просмотр в `SaveSlotInfo`.

| Поле | Тип | Значение |
| --- | --- | --- |
| `FileName` | `string` | Логическое имя слота и ID файла, например `slot_1`. |
| `SaveTime` | `DateTime` | Время UTC или `DateTime.MinValue` для пустого слота. |
| `SceneName` | `string` | Сцена из предварительного просмотра или `unknown`. |
| `ScreenshotPath` | `string` | Путь Godot к необязательной миниатюре PNG. |
| `HasScreenshot` | `bool` | Есть ли миниатюра. |
| `IsEmpty` | `bool` | Пустой ли это слот. |
| `GameTime` | `long` | Игровое время в минутах. |
| `CharacterCount` | `int` | Количество персонажей при сохранении. |
| `GameId, GameName` | `string` | ID игры и её отображаемое имя. |
| `Mods` | `List<SaveGameMod>` | Снимок состава модов. |
| `LampPercent` | `float` | Сейчас заглушка `0f`. |
