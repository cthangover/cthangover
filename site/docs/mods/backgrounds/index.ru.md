# Фоны сцен

Загрузчик сцен и команда `background` ищут фоновое изображение и необязательные файлы с суффиксами `_depth` и `_albedo`. Шейдер 2D-освещения использует обе карты при включённом освещении по времени суток.

## Структура каталогов

```filestree
backgrounds/
└── {scene_name}/
    ├── {image_name}.png
    └── {image_name}_depth.png   # optional depth map
```

## Пример из игры: встреча с Мураками

Файлы из `mods/cthangover_murakami/backgrounds/town/meetingmurakami/`.

```filestree
meetingmurakami/
├── 00002-1920617752.png       # wolf tracks at the door
├── 00002-1920617752_depth.png
├── 00014-1724512349.png       # Murakami at her door
├── 00014-1724512349_depth.png
├── 00024-3950100873.png
├── 00024-3950100873_depth.png
├── 00031-3535505844.png       # werewolf reveal
├── 00031-3535505844_depth.png
├── 00055-1920617752.png
├── 00055-1920617752_depth.png
├── 00078-2783395178.png       # inside, different angle
├── 00078-2783395178_depth.png
├── 00079-2783395178.png       # inside the house
├── 00079-2783395178_depth.png
├── 00136-3647329618.png       # dark room
└── 00136-3647329618_depth.png
```

У каждого фона в примере есть карта `_depth.png` в оттенках серого. Шейдер 2D-освещения по ней регулирует вклад света в каждом пикселе. Команда `light_set` задаёт положение, радиус, цвет и силу источников.

## Использование в сценариях

```scenario
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks

background "town/meetingmurakami/00014-1724512349"
text "- Dear lady!" key=meeting/after_wolf/greeting first=marao/think
```

Путь указывается относительно `backgrounds/`, без расширения `.png`.

## Фон по умолчанию

Описание сцены может задавать фон, который загрузится при входе.

```jsonc
{
  "name": "home_kitchen",                                  // Scene identifier
  "defaultBackground": "home/kitchen",                     // Background image loaded when entering the scene
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario" // Fallback when the scene has no candidates
}
```

`priority` задаёт порядок подходящих событий сцены. Чтобы сменить фон, задайте `defaultBackground` или вызовите `background`. Повторяющиеся ID картинок разрешаются по [порядку загрузки модов](../load-order/).

## Добавление фона

1. Создайте `backgrounds/{scene}/{name}.png` в своём моде.
2. При необходимости добавьте карту глубины `{name}_depth.png` в оттенках серого.
3. Вызовите `background "scene/name"` в сценарии.
4. Для фона по умолчанию задайте `defaultBackground` в JSON сцены.

## Генерация фонов

В проекте для фонов используют в том числе Stable Diffusion и Flux.

1. Составьте текстовое описание сцены.
2. Сгенерируйте основной PNG.
3. Получите карту глубины с помощью модели оценки глубины или ControlNet.
4. Поместите оба файла в каталог фонов.
