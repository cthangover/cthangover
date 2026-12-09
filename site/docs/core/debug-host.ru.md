# DebugHost

`DebugHost` передаёт JSON-команды работающей игре. Команды выполняются последовательно на потоке Godot, в том числе при паузе дерева. Терминальный клиент и отдельный MCP-адаптер используют один диспетчер.

## Подключение терминала или MCP

Запустите игру с `--development-control` после `--` или включите `development_control` в `config/mod_config.json`. У каждого процесса есть локальный канал для того же пользователя. `--no-development-control` блокирует внешние подключения. Чтобы опубликовать файл обнаружения, задайте `development_discovery`, например `user://dev_host.json`. В примере подставьте PID Godot.

```shell
godot --path . -- --development-control
python3 -B DebugClient/dev_control.py --pid 12345 status
```

Для MCP добавьте `debug_client` в активную коллекцию или передайте `--with-mods=debug_client` после `--`. В настройках клиента укажите Python 3 и абсолютный путь к `DebugClient/mcp_stdio.py`. Адаптер и игра работают под одним пользователем на одной ОС, в Linux им нужен общий `TMPDIR`. Если игр несколько, добавьте `--pid`.

## Поиск команд и отслеживание запросов

| Команды | Назначение |
|---|---|
| `status`, `commands`, `describe` | Узнать процесс и посмотреть доступные команды. Моды могут добавлять свои. |
| `diagnose`, `errors.pull` | Прочитать диагностику запуска и ошибки. Для следующей страницы передайте полученное `next` как `since`. |
| `inspect`, `node.inspect` | Проверить узлы, ресурсы и зарегистрированные данные. `list_properties=true` в `node.inspect` перечисляет имена и типы свойств. |
| `args.read`, `args.catalog`, `args.set` | Прочитать или изменить действующие аргументы запуска. |
| `memory.stats`, `memory.inspect` | Прочитать зарегистрированные метрики и предпросмотры памяти. |
| `settings.read`, `settings.apply`, `settings.restore` | Прочитать, применить или восстановить настройки экрана. |
| `scene.switch`, `assets.refresh`, `mod.attach`, `mod.reload` | Сменить сцену, обновить ресурсы, подключить мод или перезагрузить его. |
| `operation.status` | Проверить состояние команды по `operation_id`. |

Для изменений передавайте UUID `operation_id`. При обрыве соединения проверьте `operation.status` с тем же UUID перед повтором. `--connect-timeout` ограничивает подключение к каналу. Ответ о постановке в очередь приходит до окончания работы. Проверяйте итог по ответу или артефактам теста. `--pid PID raw -` читает JSON из stdin. Есть отдельная позиционная форма `PID -`.

## Осмотр работающей сцены

Найдите путь через `inspect` с `area=node` и фильтром `query` или `type`. В `node.set`, `node.tween`, `node.sine` и `node.motion.stop` передайте `path` и `property`. Векторы 3D задаются как `[x, y, z]`. Новое движение заменяет прежнее для этого свойства. Синусоида берёт текущее значение за середину, остановка фиксирует значение. Проверяйте результат через `node.inspect`.

| Команды | Назначение |
|---|---|
| `node.set` | `property="scale"`, `value=[1.5,1.5,1.5]` |
| `node.tween` | `property="rotation_degrees"`, `value=[-15,40,0]`, `duration_s=6` |
| `node.sine` | `property="position"`, `amplitude=[0,0.2,0]`, `period_s=4` |
| `node.motion.stop` | `property="position"` |

В поддерживаемой 3D-локации F7 включает свободную камеру. Мышь поворачивает камеру, WASD двигает её. Space/Ctrl меняет высоту, Shift ускоряет, Alt освобождает указатель. F7 или Esc возвращает прежний вид.

## Замеры нескольких вариантов в одном процессе

С `perf_overlay` сбрасывайте выборку через `perf.configure` и читайте через `perf.read`. Для временного варианта экрана вызовите `settings.apply` с выключенным `persist`, сохраните `restore_id` и после замера передайте его в `settings.restore`. Сохраняйте одинаковые seed, маршрут, базовые настройки графики, прогрев и интервал. Холодный запуск измеряйте отдельными процессами. Полные прогоны Windows в рабочей среде выполняются по инструкции hostserver.

```powershell
$gamePid = 12345
py -3 -B DebugClient/dev_control.py --pid $gamePid --connect-timeout 45 status
@{ provider = 'perf_overlay'; command = 'perf.configure'; enabled = $true; overlay = $false; reset = $true; operation_id = [guid]::NewGuid().ToString() } |
    ConvertTo-Json -Compress | py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
'{"provider":"perf_overlay","command":"perf.read"}' |
    py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
```

Например, тестовый набор боя «Огнищанина» предоставляет `battle.status` и `battle.profile` через `ognishchanin_game__battle_profile`. Он ставит варианты в очередь в одном Godot-процессе. Сравните `process_id` и `scene_host_id` в отчётах, чтобы проверить повторное использование процесса и ожидаемый сброс сцены. `result.scheduled` считает поставленные задания. В первом эксперименте возникли ошибки первого удара, поэтому его замеры не подтвердили сравнение коллизий.

<a id="repeated-location-preparation-after-editing-textures"></a>

<a id="debug-panel"></a>

## Переключатель для владельца

`ui_base` рисует на экране панель отладки. Её элементы при использовании выполняют запросы DebugHost, так что для сравнения не нужно набирать JSON. Агент задаёт только смысл: `id`, произвольную подпись `label` (владелец читает по-русски), вид `kind`, привязанный запрос и для элементов со значением начальное `value`, варианты `choices` или `min`/`max`/`step`. Панель сама располагается у правого верхнего края, группирует элементы по `section`, прокручивается, когда длинная, и скрывается, когда пуста. Кнопка `−` в заголовке сворачивает её в маленький ярлык, `+` разворачивает. Щелчки принимает только сама панель, фокус клавиатуры не забирает ни один элемент. Она живёт под `ModRoot`, поэтому переживает смену сцены, но перезагрузка `ui_base` её сбрасывает: элементы нужно добавить заново.

| Вид | Что отправляет |
|---|---|
| `button` | `request` как есть |
| `check` | `request` с `true`/`false` в `value_field` или явные запросы `on` / `off` |
| `option` | собственный `request` варианта или `request` с `value` варианта (по умолчанию его `id`) в `value_field` |
| `slider` | `request` с числом в `value_field` при отпускании; число округляется до `step` и ограничивается `min`..`max` |
| `section` | ничего; заголовок для элементов, у которых `section` равен его подписи |

Шаблон запроса: `{"provider": "<мод, для команд ядра не указывается>", "command": "<имя>", "fields": {...}}`. Панель сама добавляет к каждому использованию `command`, `provider` и новый `operation_id`. Запрос идёт через ту же очередь, что и внешний (`DebugHost.ExecuteAsync`), с теми же проверками и правилами согласия. Пока запрос элемента выполняется, элемент недоступен. После ответа он коротко показывает `✓`, а при ошибке `✗ <код>: <сообщение>` до следующего использования. Значение сохраняется только после успешного вызова, поэтому отклонённый переключатель возвращается назад.

Элемент со значением может нести `read` (шаблон запроса, который сообщает текущее состояние) и `read_field` (путь через точку в `result` этого ответа, например `far_end` или `frame.mean_ms`). Панель отправляет все `read` после `debug_panel.add`, после каждого успешного использования элемента (пресет может сдвинуть другие значения) и когда владелец нажимает ⟳ в заголовке. Флажок считает включением `true` или ненулевое число, ползунок округляет число до шага, список ищет вариант по `id` или `value`. Без `read` элемент показывает последнее значение, заданное через панель, и оно устаревает, если его меняет кто-то другой.

| Команда (провайдер `ui_base`) | Действие |
|---|---|
| `debug_panel.add` | Добавляет элемент или заменяет на месте элемент с тем же `id`. Замена без `value` сохраняет текущее значение владельца |
| `debug_panel.remove` | Удаляет один элемент по `id` или все элементы одной секции `section` вместе с заголовком |
| `debug_panel.clear` | Удаляет все элементы; ответ на запрос, который ещё выполняется, уже не попадёт ни в один элемент |
| `debug_panel.list` | Возвращает элементы с текущими `value`, `busy`, `calls`, `last_ok`, `last_code` и `last_message` |

Отказы: `panel_control_invalid` (описание противоречит виду, например ползунок без `min` < `max` или поле шаблона с именем транспортного поля) и `panel_control_unknown` (нет такого `id` или `section`).

```json
{"provider":"ui_base","command":"debug_panel.add","id":"far_band","label":"Дальняя полоса травы","kind":"check","section":"Обзор травы","value":true,
 "on":{"provider":"terrain_base","command":"terrain.grass.layers","fields":{"reset":true}},
 "off":{"provider":"terrain_base","command":"terrain.grass.layers","fields":{"far_end":0}}}
{"provider":"ui_base","command":"debug_panel.add","id":"far_end","label":"Конец дальней полосы, м","kind":"slider","section":"Обзор травы",
 "request":{"provider":"terrain_base","command":"terrain.grass.layers"},"value_field":"far_end","min":0,"max":200,"step":5,
 "read":{"provider":"terrain_base","command":"terrain.grass.layers"},"read_field":"far_end"}
{"provider":"ui_base","command":"debug_panel.remove","section":"Обзор травы"}
{"provider":"ui_base","command":"debug_panel.clear"}
```

Выбор владельца читается через `debug_panel.list`. Если файл запроса проходит через оболочку Windows, пишите кириллицу экранированием `\u`: файл без метки порядка байтов теряет кириллицу.

## Обновление ресурсов и замена инструмента

После изменения файлов текстур наблюдатель показывает кнопку перезагрузки на две минуты. Чтобы применить изменения, нажмите кнопку или `Ctrl+Shift+R`. Сравните `MODS_RELOAD`, экземпляр сцены и счётчики кадров. Готовый DebugHost и пустой журнал ошибок возможны, пока сцена ещё готовится. `terrain.species.refresh` с ID `world` и `species` перечитывает сохранённые ресурсы и заменяет только этот вид. Проверьте `updated_sessions` и совпадение ID сцены и рельефа. Показ кадров системой и видимость окна можно проверить отдельно от счётчиков Godot.

### Живое обновление рельефа и растительности

В готовой локации команды модов перечитывают сохранённые файлы. При изменении рецепта или атласа сначала вызовите `assets.refresh`, затем обновите профиль рассеивания. Ответ содержит `elapsed_ms` и число заменённых элементов.

| Команда | Параметры и результат |
|---|---|
| `terrain.cover.refresh` | Обязателен `world`, необязателен `species`. Перечитывает составы биомов и карты суши, воды и исключений, включая пляжи в синем канале. Возвращает `updated_sessions`, `refreshed_profiles`, `replaced_cells`. При неизменных палитре моделей и правилах размещения совпадающие ячейки сохраняют буферы. Иначе профиль заменяется целиком. |
| `terrain.material.refresh` | Обязателен `world`. Перечитывает параметры и текстуры материала и переназначает его на `rebound_patches` готовых участках. Сохраняет геометрию, коллизии и ID сцены. Общий внешний материал переназначает его владелец. |
| `terrain.species.refresh` | Обязательны `world` и ID подключённого профиля `species`. Без `model` обновляет профиль и нужные рецепты. `model` выбирает загруженный одночастный вариант с совместимыми мешем и дальней ступенью. Буферы размещения сохраняются. Для общего атласа передайте модель-донор. Возвращает `updated_sessions`, `refreshed_profiles`, `replaced_cells`, `rebound_groups`. |
| `water.presentation.refresh` | Обязателен `location`. Заменяет водоёмы и параметры их материалов, сохраняет ход часов воды. Возвращает `replaced_bodies` и `water_time`. Для плавучих опор и сухих объёмов используйте `mod.reload` с контрольной точкой. |
| `aquatic.placement.refresh` | Обязателен `location`, поле водных растений должно быть готово. Перечитывает местообитания и подготавливает изменённые группы перед заменой. Возвращает `replaced_patches`, `resident_patches`, `resident_instances`. |
| `graphics3d.presets.refresh` | Необязателен `preset`. Перечитывает каталог и временно применяет текущую или заданную ступень. Дистанции травы берутся из `terrain_base/definitions/grass_bands.json`. Возвращает `preset` и `effective_terrain_values`. |

```jsonl
{"provider":"terrain_base","command":"terrain.cover.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.material.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"command":"assets.refresh","mod":"temperate_plants_pack","path":"models3d/temperate_plants/cornflower.plant","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.species.refresh","world":"ognishchanin/wilderness","species":"ognishchanin/wilderness/biome_flowers","model":"temperate_plants/cornflower","operation_id":"<UUID>"}
{"provider":"water3d_base","command":"water.presentation.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"vegetation3d_base__water","command":"aquatic.placement.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"graphics3d_base","command":"graphics3d.presets.refresh","preset":"graphics3d/high","operation_id":"<UUID>"}
```

Для замера входа выйдите из локации и вернитесь через `scene.switch` в том же процессе. Дождитесь готовности и проверьте, что кадры обновляются. Для замены сборки, владеющей узлами сцены, используйте `mod.reload` с `checkpoint=true`. Проверьте `applied`, `elapsed_ms`, затронутые модули, утечки контекстов и готовность сцены после восстановления.

Для осмотра берега или луга используйте [рецепт именованных видов](terrain-review.md). Один вызов `script.run` дожидается стабилизации окна, снимает кадр через `ViewportCapture` и возвращает статистику времени кадров.

[Замер маршрута долины и бюджетов этапов](wilderness-route.md) использует тот же PID для повторного входа, трёх ступеней качества, снимков и статистики кадров.

Оставьте `ui_base` активным, пока заменяете инструмент с `IToolDraftState`. Выполните `tool.draft.suspend`, перезагрузите мод инструмента и вызовите `tool.draft.reopen` с полученным `capture_id`. Для каждого запроса используйте новый UUID. Кеш хранит JSON и вложения черновика во временном каталоге `cthangover-tool-drafts`. `tool.draft.capture` сохраняет снимок открытого окна, `tool.draft.inspect` читает его, а `tool.draft.restore` восстанавливает в существующее окно по пути.

```jsonl
{"provider":"ui_base","command":"tool.draft.suspend","path":"<window path>","tool":"vegetation3d_editor","operation_id":"<UUID>"}
{"command":"mod.reload","mod":"vegetation3d_editor","checkpoint":false,"operation_id":"<UUID>"}
{"provider":"ui_base","command":"tool.draft.reopen","capture_id":"<capture_id>","operation_id":"<UUID>"}
```

Проверьте `mapping_complete`, `unmapped` и `preview_succeeded`. Даже завершившийся запрос может вернуть несопоставленные поля с исходными значениями и причинами. При открытии нового окна обновляется локализация. В проверке редактора растений заменились сборки редактора и генератора, а PID и ID сцены совпали. Временный снимок переносит черновик. Чтобы записать правку в мод, отдельно сохраните документ.

## Одноразовый запуск доверенного C#

Для `script.run` нужен `--allow-debug-scripts` в исходных и действующих аргументах. `--no-development-control` блокирует команду. Передайте публичный класс с `IDebugRuntimeScript` в `source` до 32 КиБ, при необходимости ссылки в `mods` и `timeout_ms` от 100 до 30 000 (по умолчанию 5000). Ответ содержит отдельный JSON, диагностику и состояние выгрузки сборки. Код работает с правами игрового процесса. Используйте доверенный код, который проверяет запрос отмены.

- [Аргументы запуска](launch-arguments.md)
- [Метрики памяти](memory.md)
- [Настройки экрана](display-settings.md)
- [Конфигурация модов](../mods/configs/mod_config.md)
- [Инструменты разработчика](../mods/editor_tools/)

`terrain.cover.sample` возвращает число растений и перцентили масштаба по моделям в квадрате до 100 м. Передайте `world`, локальные `x`, `z` и при необходимости `size`. Параметр `composition` проверяет другой состав на действующих растрах. Ячейки сцены не заменяются.

## Штатный выход

`app.quit` вызывает тот же путь завершения, что закрытие окна. Передайте новый UUID в `operation_id`. Pipe и MCP отправляют `accepted=true` и `code="shutdown_accepted"` до начала закрытия. Затем отдельно дождитесь завершения процесса. При штатном выходе его код равен 0. Таймаут в клиенте не означает, что игра уже завершилась. Сама команда никогда не обрывает процесс.

```json
{"command":"app.quit","operation_id":"96753f52-b676-41a3-aea3-91463a52713f"}
```

Для несохранённого черновика или открытой игровой сцены ответ `ok=false`, `result.code="unsaved_state"` и `result.unsaved` перечисляют состояние, которое пропадёт. Процесс остаётся открыт. Только `destroy_unsaved_data_and_accept_loss=true` в самом запросе разрешает потерю, ответ перечислит её в `result.lost`. Передавайте флаг только с явного согласия человека на этот вызов, а команду чужому процессу — только по прямой просьбе владельца. `--no-development-control` блокирует команду.

## Журнал и отчёты тестов

Перед действием поставьте `log.mark` с именем отметки. После действия прочтите `log.summary`, затем уточните фильтры для `log.query`. Курсор `next` учитывает просмотренные несовпадения, а `through` фиксирует границу страницы. Подробности и ограничения приведены в [контракте журнала](debug-host-log.md).

При отказе перехода, обращения скрипта к моду или поиска категории кэша используйте структурные фильтры `code`, `mod` и `missing`. [Коды и примеры запросов](debug-host-log.md#diagnose-a-failed-scene-or-script).

Для тестов используйте `tests.list`, `tests.run` для случаев с явным `LiveSafe=true`, `tests.status` и `tests.results`. Читайте оглавление, затем нужные метрики и срезы. Вложения выдаёт `tests.attachment`, получение подтверждает `tests.results.ack`. Локальный клиент может прочесть серию запросов по одному каналу с `keep_connection:true` и запросить до 512 КиБ за ответ (по умолчанию 32 КиБ). Выделенный запуск с `--test-results-in-memory --test-report-wait=60` позволяет забрать результат и закрыть игру через `app.quit`. JSON и JSONL можно запросить параметром `--test-report-export`. См. [команды тестов](debug-host-tests.md) и [API данных](debug-host-test-data.md).

## Перезагрузка с уничтожением несохранённых данных

Нужно явное согласие человека именно на этот вызов. Агент по собственной инициативе флаг не ставит. `mod.reload` принимает необязательное булево поле JSON `destroy_unsaved_data_and_accept_loss` только из самого запроса. Без поля или при `false` сохраняется обычный отказ, если сцена владеет узлами заменяемой сборки. `true` допускается только при замене текущей игровой сцены, без `checkpoint=true` и только у `mod.reload`.

После установки сборок игра сбрасывает несохранённое состояние и заново входит в ту же логическую сцену (в точку входа игры, если прежней сцены больше нет). Файлы сохранений остаются. В ответе `lost` перечисляет категории и владельцев сброшенного состояния. MCP `run` дополнительно возвращает `human_consent_warning`. Готовность управления проверяется отдельно.

```json
{"command":"mod.reload","mod":"terrain_base","destroy_unsaved_data_and_accept_loss":true,"operation_id":"<UUID>"}
```

## Перенос совместимого состояния в памяти

`mod.reload` принимает `transfer_live_state: true` при замене игровой сцены, без `checkpoint=true` и без разрешения на сброс. Каждый выгружаемый мод обязан один раз объявить `[assembly: AssemblyMetadata("Cthangover.LiveSceneTransfer", "1")]` с одинаковой версией в старой и подготовленной сборках. Ядро читает метаданные DLL до её активации. Если версия отсутствует, дублируется или отличается, сцена остаётся на месте.

Пакет JSON до 128 МиБ принадлежит ядру и не записывается в слот. Моды отдают и принимают данные через `IModSaveable`; временные поля можно включать при `ModLiveSceneTransfer.IsTransferring`. При успехе логическая сцена пересоздаётся, ID узлов меняются. Перенос живой камеры и рельефа требует поддержки их владельцев. Ответ содержит `transferred_state_owners`; готовность к игре проверяется отдельно.

```json
{"command":"mod.reload","mod":"my_state_provider","transfer_live_state":true,"operation_id":"<UUID>"}
```

В Глуши Огнищанина укажите `mod: "ognishchanin_game"` при включённой игровой орбитальной камере. Игра переносит углы, приближение и объектив, сверяет подпись исходного рельефа и готовит покрытие под заслоном для восстановленного взгляда. Выйдите из свободного полёта или фоторежима перед вызовом. Для сравнения дождитесь готовности локации к управлению. Этот вариант предназначен для замены кода при неизменных данных рельефа.
