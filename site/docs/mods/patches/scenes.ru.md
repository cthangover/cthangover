# Патчи сцен

Мод может изменить `.tscn` по заданному пути с помощью патча в формате наследования сцен Godot. Патч перечисляет правки, а остальные данные берутся из базового файла, выбранного движком. Патчи сущностей используют отдельный формат. [Патчи сущностей](index.md)

## Создание патча

В Godot выберите «Файл → Новая унаследованная сцена», укажите базу и сохраните результат в любой подпапке `patches/scenes/` мода. Корень создаёт экземпляр `PackedScene`, а путь ресурса указывает на цель. `scenes/menu/main_menu.tscn`, `res://scenes/menu/main_menu.tscn` и `res://mods/<mod>/scenes/menu/main_menu.tscn` обозначают одну сцену.

```ini
[gd_scene format=3]

[ext_resource type="PackedScene" path="res://mods/my_mod/scenes/menu/main_menu.tscn" id="1_target"]

[node name="MainMenuScene" instance=ExtResource("1_target")]
```

## Порядок применения

Движок сначала выбирает базовую сцену в обычном порядке переопределения ресурсов. Затем применяет патчи в порядке загрузки модов, сортируя файлы внутри каждого мода по пути. Префиксы `00-` и `10-` помогают задать нужный порядок. Каждый слой видит результат предыдущих.

Например, `shell2d_base` предоставляет `scenes/ui/base_scene.tscn`. Патч `dialog_base` подключает скрипт диалогов и добавляет `DialogCanvas` в `Scene` с индексом 2. Мод `rpg` зависит от `dialog_base` и вставляет `RpgWorldHost` с тем же индексом, поэтому клеточный мир оказывается под диалогом.

```ini
[gd_scene load_steps=4 format=3]

[ext_resource type="PackedScene" path="res://mods/shell2d_base/scenes/ui/base_scene.tscn" id="1_target"]
[ext_resource type="Script" path="res://mods/dialog_base/src/UI/Executable/ExecutableMainEventChain.cs" id="2_chain"]
[ext_resource type="PackedScene" path="res://scenes/ui/dialog_canvas.tscn" id="3_dialog"]

[node name="BaseScene" instance=ExtResource("1_target")]
script = ExtResource("2_chain")

[node name="DialogCanvas" parent="Scene" index="2" instance=ExtResource("3_dialog")]
```

## Операции

Заголовок узла с `type=` или `instance=` добавляет узел. Заголовок без них изменяет существующий путь. Для отсутствующего пути движок пишет сообщение в журнал и пропускает операцию. Обычные операции можно задать в редакторе Godot, остальные — через зарезервированные метаданные в `.tscn`.

| Операция | Синтаксис |
|---|---|
| Изменить корень сцены или свойство узла. | `key = value` |
| Добавить узел или экземпляр сцены. | `type=` / `instance=ExtResource(...)` |
| Заменить скрипт, изменить порядок соседних узлов или заменить группы. | `script`, `index`, `groups` |
| Добавить или удалить отдельные группы. | `metadata/_patch_add_groups` / `metadata/_patch_remove_groups` |
| Изменить экспортированные ссылки на узлы. | `node_paths` / `NodePath(...)` |
| Удалить узел или вложенный ресурс. | `metadata/_patch_delete = true` |
| Удалить потомков по шаблону пути. | `metadata/_patch_delete_nodes` |
| Удалить свойства по ключу или шаблону. | `metadata/_patch_remove` |
| Удалить соединения по условиям. | `metadata/_patch_remove_connections` |
| Удалить неиспользуемые внешние ресурсы по ID. | `metadata/_patch_remove_ext_resources` |
| Собрать ресурсы без ссылок после всех слоёв. | `metadata/_patch_gc = true` |
| Изменить точку входа в рантайме. | `__entry_point` |

```ini
[node name="TelegramLink" parent="."]
metadata/_patch_delete = true

[node name="LoadBtn" parent="MenuContainer"]
metadata/_patch_remove = PackedStringArray("theme_override_*")
```

При удалении узла исчезают его потомки, соединения с поддеревом и ведущие в него привязки `NodePath`. Корневой узел сохраняется. Пути начинаются с потомков корня. `*` совпадает с любой последовательностью, включая `/`, а `?` — с одним символом. После удаления свойства применяется значение Godot по умолчанию. Массивы заменяются целиком.

## Соединения и ресурсы

Чтобы добавить соединение, используйте секцию `[connection ...]`. В `from` укажите путь от корня, например `Panel/Button`, а в `to` — `"."` для корневого узла. Парсер рантайма сохраняет соединения с корнем. Сборщик проверяет сигнал источника и метод назначения. Чтобы удалить соединения, укажите `_patch_remove_connections` на корне патча. Для каждой записи нужны `signal` и хотя бы одно из полей `from` и `to`. Также можно указать `method` и `flags`. Пропущенное поле совпадает с любым значением.

```ini
[connection signal="pressed" from="MenuContainer/LoadBtn" to="." method="_on_load_pressed"]
```

```ini
[node name="MainMenuScene" instance=ExtResource("1_target")]
metadata/_patch_remove_connections = PackedStringArray(
    "from=MenuContainer/LoadBtn;signal=pressed",
    "to=.;signal=quit"
)
```

Движок переиспользует внешний ресурс с таким же типом и путём. При совпадении ID разных ресурсов добавляет суффикс `_pN` и переписывает ссылки. `_patch_gc` удаляет неиспользуемые внешние и вложенные ресурсы один раз после всех слоёв.

## Проверка итоговой сцены

В редакторе Godot видно отдельную унаследованную сцену. Чтобы посмотреть итог применения нескольких модов, используйте `ScenePatchDebug.DumpEffective(scene, label)` и категорию журнала `TSCN`. Сохраняйте пути узлов, на которые ссылаются другие моды. Патчи предназначены для текстовых сцен `.tscn`. После применения патча встроенная сцена тоже проходит через сборщик рантайма.
