# API сохранений для модов

Создайте один публичный класс `IModSaveable` на мод в его обычных исходниках. `ModAssemblyLoader.RegisterAssembly(assembly, modId)` вызывает `ModSaveableConsumer`, который регистрирует обработчик в `ModSaveableRegistry`.

## Контракт обработчика

```csharp
namespace ExampleMod
{
    using Cthangover.Core.Mods;
    using Cthangover.Core.Settings;

    public class CounterSave : IModSaveable
    {
        public static int Visits { get; set; }

        public void OnSave(ModSlot slot)
        {
            // ModId, ModName and ModVersion are already populated.
            slot.Data["Visits"] = new DataBlob(1, Visits);
        }

        public bool OnLoad(ModSlot slot, out string errorMessage)
        {
            errorMessage = null;
            if (slot?.Data == null || !slot.Data.TryGetValue("Visits", out var blob))
                return true;
            if (blob.Version != 1)
            {
                errorMessage = "Unsupported Visits blob version";
                return false;
            }
            Visits = blob.ReadJson<int>();
            return true;
        }

        public void OnJoinedExistingGame()
        {
            // Optional: supply starter state when no slot was restored.
        }
    }
}
```

`CollectSaveData()` заполняет `ModId`, `ModName` и `ModVersion` перед вызовом `OnSave`. Обработчик может установить `MinCoreVersion` и необязательное `CustomData`, а данные пишет в `Data`. При обычном сохранении исключение из `OnSave` попадает в журнал, и новый слот пропускается. Если контрольная точка перезагрузки требует полного состояния, исключение прерывает её создание.

`DispatchLoad(modData, failedModIds)` передаёт совместимые слоты в `OnLoad`. При `false` или исключении исходный слот сохраняется с причиной `LoadFailed`. Другие совместимые слоты загружаются. По умолчанию `OnLoad` вызывает старый `OnLoadVoid`, поэтому реализуйте хотя бы один метод. Выполняйте миграции в моде и не привязывайте данные к порядку вызовов.

После восстановления слотов `NotifyJoined(restoredModIds)` вызывает `OnJoinedExistingGame()` у модов без восстановленных данных, в том числе при неактивном или отклонённом слоте. Сброс для новой игры реализуйте отдельно. По умолчанию `OnJoinedExistingGame()` ничего не делает.

## Блоки данных и миграции

Обрабатывайте отсутствующие ключи через `TryGetValue` и проверяйте `blob.Version` перед чтением. Версионируйте каждый блок независимо. Преобразуйте старые DTO при загрузке, а записывайте только текущую версию. Если миграция невозможна, верните `false` с пояснением. Для каждого блока используйте один способ записи. Запись цельного JSON и изменение отдельных ключей могут перезаписать друг друга.

- JSON через `new DataBlob(2, data)` и `ReadJson<T>()`.
- Ключи и значения через `SetInt`/`GetInt`, `SetFloat`/`GetFloat`, `SetString`/`GetString`, `SetBool`/`GetBool`. После записи отдельных ключей вызовите `GetBytes()`, чтобы обновить байты перед помещением блока в слот.
- Байты через `new DataBlob(bytes)` или `SetBytes`/`GetBytes`.

## API списка сохранений

| Член SaveService | Назначение |
| --- | --- |
| `SaveDirectory`, `Path` | Каталог сохранений активной игры в Godot и файловый путь. |
| `Save(fileName)`, `Load(fileName)` | Записать или загрузить логический слот активной игры. |
| `BuildPackage(saveId)`, `ApplyPackage(package, sourceName)` | Создать или применить пакет сохранения в памяти. |
| `GameDirectory(gameId)` | Получить каталог сохранений игры. |
| `ListSaves(gameId)` | Получить все сохранения игры с предварительным просмотром. |
| `GetSaveSlots(slotCount)` | Заполнить старую сетку, включая пустые слоты. |
| `ListGamesWithSaves()` | Перечислить игры с сохранениями. |
| `NextSlotName(gameId)` | Получить следующее свободное имя слота. |
| `ReadPackage(gameId, fileName)` | Прочитать пакет без загрузки в игру. |
| `BackupSave(gameId, fileName)` | Создать резервную копию сохранения. |
| `CopyGameSaves(fromGameId, toGameId)` | Скопировать сохранения в другую игру и обновить записанный ID игры. |
| `LastLoadDormancy` | Прочитать состояние слотов после последней загрузки. |
| `PurgeDormantData()` | Удалить неактивные слоты из файлов и текущего сеанса. |
| `DeleteSave(fileName)` | Удалить JSON и PNG слота активной игры. |

Игровые сохранения находятся в `user://saves/<game_id>/`. Запуск без игры использует `user://saves/`. ID игр и имена слотов приводятся к допустимым для файловой системы.

## Предварительный просмотр и миниатюры

`RuntimeSerializer.ReadSlotPreview(metadata)` читает `CurrentSceneName`, `GameTime` и `CharacterCount` из `CustomData` слота ядра. В `SaveSlotInfo` также есть ID игры и сохранённый состав модов. См. [Модель данных](data-model.md).

`SaveScreenshotService.CaptureAndSave(fileName)` сохраняет текстуру текущего фона как PNG размером 320×180 рядом с JSON. Без фона используется однотонная заливка. `LoadScreenshot(fileName)` читает миниатюру активной игры, а `LoadScreenshotFromPath(path)` читает PNG по пути. Оба возвращают `null`, если файл отсутствует или не читается.
