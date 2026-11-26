# Создание инструмента

Укажите зависимости от `tools_base>=0.1.0` и `ui_base>=0.1.0`. В `sources` манифеста добавьте новые `.cs`. Объявите три класса в отдельных файлах. Окно открывается из игровой панели инструментов.

## 1. Провайдер — `IToolProvider`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public class MyToolProvider : IToolProvider
    {
        public string Id => "my_tool";
        public string LocaleKey => "tools/my_tool/title";
        public Window CreateWindow() => new MyToolWindow();

    }
}
```

## 2. Окно на основе `ToolWindow`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public partial class MyToolWindow : ToolWindow
    {
        public MyToolWindow() : base("tools/my_tool/title")
        {
            var root = CreateFillContainer();
            AddChild(root);

            var toolbar = CreateToolbar();
            root.AddChild(toolbar);

            var closeBtn = new Button { Text = TranslationServer.Translate("tools/my_tool/close") };
            closeBtn.Pressed += () => QueueFree();
            toolbar.AddChild(closeBtn);
        }
    }
}
```

## 3. Кнопка панели — `IToolBoxButton`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public class MyToolBoxButton : IToolBoxButton
    {
        public string ToolId => "my_tool";
        public string IconPath => "";
        public string LocaleKey => "tools/my_tool/title";
        public bool IsVisible() => true;
    }
}
```

## 4. Добавьте ключи перевода

Поместите строки в `locale/ui_en.properties` своего мода.

```properties
tools/my_tool/title = My Custom Tool
tools/my_tool/close = Close
```

## Проверка регистрации

| Шаг | Действие |
| --- | --- |
| 1 | Создайте реализацию `IToolProvider` с уникальным `Id`. |
| 2 | Создайте подкласс `ToolWindow` и соберите содержимое с `CreateFillContainer` и `CreateToolbar`. |
| 3 | Добавьте `IToolBoxButton` для списка инструментов. |
| 4 | Определите ключи в `locale/ui_en.properties`. |
| 5 | Проверьте, что `sources` в `manifest.json` включает новые `.cs`. |

При загрузке сборки движок находит провайдер и кнопку через рефлексию.

## Справочник ключей

| Ключ | Назначение |
| --- | --- |
| `tools/unsaved_title` | Заголовок подтверждения при несохранённых изменениях |
| `tools/unsaved_text` | Текст подтверждения при несохранённых изменениях |

Ключи `tools/<tool_id>/...` храните в языковых файлах мода инструмента.

## См. также

- [C# в модах](../src/) — компиляция и запуск.
- [Сцены](../scenes/) — жизненный цикл и подключение инструментов.
- [Интерактивные объекты](../interactives/) — их создаёт `interactive_editor`.
- [Локализация](../locale/) — файлы `.properties` интерфейса.
