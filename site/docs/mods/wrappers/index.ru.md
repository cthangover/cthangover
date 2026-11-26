# Панели, оверлеи и шаблоны интерфейса

Объявляйте интерфейс в массиве `ui` файла `manifest.json`. `UiHost` строит сцену `.tscn` с корневым `Control`. У `panel` есть кнопка в панели инструментов. `overlay` может появляться при входе в сцену или по команде из кода или сценария.

## Примеры панели и оверлеев

Панель ниже взята из `mods/map_base/manifest.json`. Кнопка использует иконку интерфейса и перевод подсказки. См. [Карта и зоны перехода](../map/).

```json
{
  "ui": [
    {
      "id": "map",
      "kind": "panel",
      "slot": "ModBeforeUIPanel",
      "scene_path": "scenes/ui/map_widget.tscn",
      "button": {
        "icon": "map",
        "locale": "ui/map/title",
        "index": 10
      },
      "priority": 10
    }
  ]
}
```

Эти оверлеи взяты из `mods/cooking/manifest.json`. Верстак кешируется при первом использовании и изначально скрыт. Панель припасов показывается при входе на кухню и освобождается при выходе.

```json
{
  "ui": [
    {
      "id": "cooking_workbench",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "ModLastPanel",
      "scene_path": "scenes/cooking_panel.tscn",
      "once": true,
      "show_on_start": false,
      "priority": 10
    },
    {
      "id": "ration_stats",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "Lastground",
      "scene_path": "scenes/ration_statistics_panel.tscn",
      "once": false,
      "show_on_start": true,
      "priority": 20
    }
  ]
}
```

## Поля записи

| Поле | Назначение |
| --- | --- |
| `id` | Используйте уникальный ID во всей активной коллекции. Хост использует его для поиска и кеширования. |
| `kind` | `panel` для кнопки на панели инструментов или `overlay` для элемента без кнопки. |
| `scene` | Необязательный ID логической сцены. Привязанный элемент доступен в этой сцене, а при выходе скрывается или освобождается. |
| `slot` | Имя точки крепления, обязательное в манифесте. Временные оверлеи добавляются в этот узел. Панели и оверлеи с `once` используют постоянный слой хоста. |
| `scene_path` | Путь к `.tscn` относительно мода, корень должен быть `Control`. См. [Загрузка TSCN в рантайме](../scenes/tscn-runtime/). |
| `once` | Оставляет экземпляр оверлея в текущем хосте. При `false` привязанный к сцене оверлей освобождается при выходе. Панели всегда ведут себя как с `once`. |
| `show_on_start` | Показать оверлей при входе в сцену. Без привязки к сцене — когда готова оболочка. |
| `priority` | Порядок записей внутри мода. По умолчанию 10, одинаковые значения сортируются по ID. |
| `button` | Обязательно для панелей, недоступно для оверлеев. Укажите `icon`, `locale` и необязательный `index`. Кнопки сортируются по индексу, порядку модов и ID. |

`UiRegistry` записывает ошибки и пропускает неверные объявления. Чтобы переключить `cooking_workbench` из сценария, сначала задайте переменную диалога `name`. См. [Действия сценария](../scenes/scenarios/actions/).

```scenario
set name cooking_workbench
action ui.toggle_panel
```

## События сцены

Добавьте `.scenario` или C#-класс с `[SceneEvent]` для очереди сцены. На события жизненного цикла можно подписаться через [шину событий](../events/). См. [Сцены](../scenes/) и [Метаданные событий](../metadata/).

## Прежние файлы `.wrappertmpl`

`WrapperTemplateResolver` рекурсивно читает `wrappers/` загруженных модов. `WrapperTemplates.Collect()` возвращает записи с `ModId`, именем файла без расширения `Name` и исходным `Content`. Мод может обработать их явно. Старое поле `subscriptions` больше не привязывает шаблоны к сценам.

## Виджет на C#

Наследуйте `Cthangover.Mods.Interface.Base.Lists.ModWidget` из `ui_base` и переопределяйте `Construct()`. `UiHost` вызывает `EnsureConstructed()` у `IUiLazyConstruct`. При создании элемента вручную вызовите его перед показом. Повторные вызовы не строят виджет заново, а `Destruct()` вызывается при выходе собранного виджета из дерева.

```csharp
using Cthangover.Mods.Interface.Base.Lists;
using Godot;

public partial class MyPanel : ModWidget
{
    protected override void Construct()
    {
        AddChild(new Label { Text = "Hello from mod!" });
    }
}
```
