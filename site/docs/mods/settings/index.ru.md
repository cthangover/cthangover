# Настройки модов

Моды могут добавлять элементы во вкладку «Настройки модов» в игре. Слева перечислены моды с настройками. Выберите мод, чтобы открыть его параметры справа.

## Подключение настроек

Добавьте в мод одну реализацию `IModSettings` и включите её файл в `sources` манифеста. Движок обнаружит класс при загрузке сборки.

- `GetDefinitions()` возвращает строки настроек в порядке показа.
- `WriteValues(DataBlob blob)` записывает текущие значения для заполнения элементов меню.
- `ReadValues(DataBlob blob)` применяет значения с диска или из изменённого поля. Инициализируйте поля мода значениями по умолчанию для первого запуска.

В примере заданы ползунок и переключатель.

```csharp
using System.Collections.Generic;
using Cthangover.Core.Mods;
using Cthangover.Core.Settings;

public class MyModSettings : IModSettings
{
    private float _explosionRadius = 1.5f;
    private bool _debugMode;

    public IReadOnlyList<ModSettingDefinition> GetDefinitions()
    {
        return new List<ModSettingDefinition>
        {
            new()
            {
                Key = "explosion_radius",
                Name = "mymod/explosion_radius",
                Type = SettingType.Slider,
                DefaultValue = "1.5",
                Min = 0.5f,
                Max = 10f,
                Step = 0.5f
            },
            new()
            {
                Key = "debug_mode",
                Name = "mymod/debug_mode",
                Type = SettingType.Bool,
                DefaultValue = "false"
            }
        };
    }

    public void WriteValues(DataBlob blob)
    {
        blob.SetFloat("explosion_radius", _explosionRadius);
        blob.SetBool("debug_mode", _debugMode);
    }

    public void ReadValues(DataBlob blob)
    {
        _explosionRadius = blob.GetFloat("explosion_radius", 1.5f);
        _debugMode = blob.GetBool("debug_mode", false);
    }
}
```

![Пример ползунка и переключателя](/docs/mods/settings/mod_example.png)

## Элементы управления и перевод

| Тип | Элемент Godot | Параметры |
|---|---|---|
| `Bool` | `CheckButton` | Переключатель. |
| `Integer` | `SpinBox` | Целые числа. |
| `Float` | `SpinBox` | Дробные числа. |
| `String` | `LineEdit` | Текст. |
| `Enum` | `OptionButton` | `Options` сопоставляет сохраняемое значение с ключом перевода. |
| `Slider` | `HSlider` | `Min`, `Max` и `Step` задают диапазон и шаг. |
| `Action` | `Button` | `ActionText` задаёт надпись на кнопке. `ConfirmText` добавляет необязательное подтверждение. |

У каждой настройки есть постоянный `Key` и ключ перевода `Name`. `DefaultValue` задаёт запасное значение для интерфейса. Добавьте переводы `Name`, вариантов списка и строк кнопок в файлы `locale/` мода. В примере списка по умолчанию используется внутреннее значение `normal`.

```csharp
new ModSettingDefinition
{
    Key = "difficulty",
    Name = "mymod/difficulty",
    Type = SettingType.Enum,
    DefaultValue = "normal",
    Options = new Dictionary<string, string>
    {
        { "easy",   "mymod/diff_easy" },
        { "normal", "mymod/diff_normal" },
        { "hard",   "mymod/diff_hard" }
    }
}
```

![Пример раскрывающегося списка](/docs/mods/settings/mod_example_enum.png)

Для строки `Action` реализуйте также `IModSettingsActions.RunAction(string key)` и верните сообщение о результате. Кнопка выполняет команду без сохранения значения.

## Сохранение и сброс

- При запуске и смене коллекции реестр загружает сохранённые настройки. При правке меню сохраняет значения элементов и сразу вызывает `ReadValues`.
- Значения записываются в JSON по адресу `user://mod_settings/{modId}.json`. В файл попадают пары ключей и значений. Загруженный `DataBlob` получает `Version = 1`. Сохраняйте прежние ключи и указывайте запасные значения для новых.
- Сброс удаляет файл настроек и строит панель заново из текущих значений экземпляра. Работающий мод продолжает их использовать, пока игрок не изменит их или мод не загрузится заново с исходными значениями.

- [Манифест и исходники мода](../configs/)
- [Локализация](../locale/)
