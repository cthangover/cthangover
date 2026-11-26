# Запуск, тесты и диагностика

Используйте Godot 4.6.3 .NET и .NET SDK 10.0.201 или более новую стабильную ветку SDK 10. Команда `dotnet build Cthangover.csproj` собирает ядро. Моды из `mods/` компилируются через Roslyn при запуске, поэтому проверяйте и журнал этой компиляции.

## Выбор игры или сцены

Передавайте пользовательские аргументы Godot после `--`.

```text
godot --path . -- --game=novel_template --new
godot --path . -- --game=rpg_plus --load=slot_1
godot --path . -- --game=junior_reaper_paper_grief --new
godot --path . -- --game=rpg_plus --new --with-mods=rpg_object_editor --studio
```

| Аргумент | Действие |
| --- | --- |
| `--game=<collection_id>` | Загрузить коллекцию и войти в игру. |
| `--new`, `--load=<slot>` | Начать новую игру или загрузить указанный слот. По умолчанию начинается новая игра. |
| `--with-mods=a,b` | Добавить моды и их обязательные зависимости на этот запуск. |
| `--all-mods` | Загрузить все обычные установленные моды. Фикстуры и неактивные тестовые наборы исключены. |
| `--frontend` | Загрузить набор лаунчера, если не задана игра или загрузка всех модов. |
| `--scene=<logical_id>` | После загрузки перейти в логическую сцену. Неизвестный ID записывает ошибку и сохраняет обычное поведение лаунчера. |
| `--tile-renderer=topdown` / `isometric` | Заменить отрисовщик тайлов коллекции. |
| `--studio` | Открыть редактор сценариев, если он доступен. |
| `--hot-reload`, `--no-hot-reload` | Переопределить политику отслеживания файлов. |
| `--wait-for-debugger` | До загрузки показать диалог подключения отладчика. |

Порядок выбора — `--all-mods`, `--game=`, `--frontend`, затем все моды для аргументов разработки вроде `--scene=`, `--itest=` и `--run-tests`. Без них загружается только лаунчер. Для нативной сцены передайте `.tscn` как позиционный аргумент главной сцены Godot.

## Единый запуск тестов

```text
dotnet run --project tests/Cthangover.TestRunner -- --list
dotnet run --project tests/Cthangover.TestRunner -- --test unit --filter <VSTest-expression>
dotnet run --project tests/Cthangover.TestRunner -- --mod <id> --filter <pattern>
dotnet run --project tests/Cthangover.TestRunner -- --test resource_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test locale_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test coverage
```

Без селектора раннер выполняет набор по умолчанию из `tests/tests.manifest.json`. Для `requiresExplicitSelection: true` нужен точный ID теста. `--no-build` проверяет готовые артефакты. Отчёты и журналы запуска находятся в `tests/artifacts/runs/<run-id>/`. Код 0 означает успешные проверки.

Тесты xUnit находятся в `tests/Cthangover.Tests`. Тесты модов из `test_sources` компилируются отдельно. Запускайте их напрямую через `--run-tests [--mod=<id>]`. Оконные наборы из `test_suites` подключаются как `<host>__<suite>` при совпадении префикса активации или с `--with-test-suites`. Для фикстуры из `tests/fixtures/mods/` добавьте `--test-fixtures` и `--with-mods=<id>`. Оконные проверки требуют работающего отрисовщика и дисплея.

В общей среде `/workspace` запускайте полные наборы и тяжёлые задачи на хосте Windows через `hostserver/client.py action`. Укажите `--description-ru`, дождитесь результата через `action-status <id> --wait` и проверьте код возврата и журналы. В контейнере запускайте один конкретный тест или компонент. См. `/workspace/AGENTS.md` и `/workspace/hostserver/README.md`.

## Автопрохождение и захват

`--choices=0,1 --timeout=30` включает `dialog_base__autoplay`, который листает реплики и выбирает ответы по индексам. `--dialogs=N` завершает прогон через N диалогов для игр с постоянно активным хабом. Проверяйте `[TEST_RESULT]`, ошибки и журналы компиляции.

Запустите игру с `--itest=doc_shots --doc-steps=<file> --shots=<directory>`, чтобы включить `dialog_base__doc_shots`. Он переключает сцены, управляет панелями, отправляет ввод и сохраняет реальные кадры. `cthangover_game__site_shots` и `site/make-shots.ps1` готовят кадры для сайта. Храните исходные кадры и результаты анализа вне репозиториев модов.

## Валидатор и атласы

`validator` проверяет ссылки данных и сценариев, схемы, условия и неизвестные параметры. `resource_atlas` находит ресурсы без транзитивной зависимости, конфликтующих поставщиков и патчи без зависимости. Он сканирует скрипты событий карты и ссылки телепортов. Отсутствующие поставщики дают предупреждения.

`locale_atlas` сопоставляет объявления строк и их использования. Необъявленные ключи, неверный текст или кодировка и противоречивые объявления считаются ошибками. Пропущенный перевод даёт предупреждение, а игра использует запасной текст. Редактор локализации читает отчёт и записывает переводы в файлы мода-владельца.

Прямой запуск с `--resource-atlas` или `--locale-atlas` записывает отчёт и завершает работу. Добавьте `--with-test-suites`, чтобы включить неактивные тестовые ресурсы.

## Цвет скриншотов

Оставьте штатный отрисовщик и `rendering/viewport/hdr_2d=true`. Снимайте через `Cthangover.Mods.Interface.View.ViewportCapture.SavePng(viewport, path)` или `Take(viewport)`. Изображение, полученное из `Take`, нужно освободить. На HDR 2D с RenderingDevice помощник переводит линейный RGB в sRGB до записи в 8 бит. В Compatibility преобразование пропускается, так как цвета уже закодированы. Одного `Convert(Rgba8)` недостаточно. Перед серией проверьте один кадр.
