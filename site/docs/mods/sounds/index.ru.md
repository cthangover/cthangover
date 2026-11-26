# Звуковые эффекты

Разовые звуки в `.ogg` и `.wav` лежат в папках по категориям и вызываются командой `sound`.

## Структура каталогов

```filestree
sounds/
├── battle/           # combat sounds
│   ├── hit.ogg
│   ├── damage.ogg
│   └── stun.ogg
├── locations/        # ambient location sounds
│   ├── door_open.ogg
│   └── fire_crackle.ogg
├── ui/               # interface feedback
│   ├── click.ogg
│   ├── hover.ogg
│   └── notification.ogg
└── record_scratch.ogg
```

## Формат файлов

- Загрузчик декодирует `.ogg` (Vorbis) и `.wav` и ищет их в этом порядке. При чтении `config/mod_config.json` текущий `ModConfig.Load` сохраняет этот порядок из кода.
- Рекомендуемая длительность эффекта — 0,1–5 секунд.
- ID — путь от `sounds/` без расширения. Например, `sounds/ui/click.ogg` → `ui/click`.

## Пример из `cthangover_game/sounds/`

```filestree
sounds/
├── record_scratch.ogg         # comedic timing effect
├── locations/
│   └── prolog/
│       ├── police.ogg
│       └── police_go_on.ogg
└── ui/
    ├── button.ogg
    ├── click.ogg
    └── new_character.ogg
```

## Пример из `card_battle/sounds/`

```filestree
sounds/
└── battle/
    ├── card_pick_1.ogg
    ├── card_pick_2.ogg
    ├── card_pick_3.ogg
    ├── card_pick_4.ogg
    ├── card_drop_1.ogg
    ├── card_physics_damage.ogg
    └── card_stun_electro.ogg
```

## Сценарии

```scenario
sound ui/click
text "- ..." key=dialogue_line
sound locations/prolog/police
delay 0.5
sound ui/new_character
```

- `sound` запускает воспроизведение через `SoundType.UI`, и сценарий сразу продолжается. Следующая команда `sound` заменяет текущий звук на этом проигрывателе.
- Звуки разных типов могут звучать одновременно.
- У каждого типа свой плеер. Новый звук того же типа заменяет текущий.

## Вызов из C#

Звуки воспроизводит `Cthangover.Core.Audio.IAudioService`. Реализация — `AudioService` в `audio_base`.

```csharp
var audio = GetNodeOrNull<AudioService>("/root/AudioService");

// Exact id
audio.PlaySound("ui/click", SoundType.UI);

// With random variations: picks "battle/card_pick_1" .. "battle/card_pick_4"
audio.PlaySound("battle/card_pick", 4, SoundType.CardAction);
```

`SoundType` выбирает плеер. Новый `CardEffect` прерывает предыдущий, а `UI` звучит отдельно. Доступны `Timed`, `Background`, `Foreground`, `UI`, `Notification`, `CardEffect` и `CardAction`.

### Дополнительные методы

- `IsMusicPlaying()` сообщает, играет ли выделенный музыкальный плеер. Интерфейс может показывать статус через этот метод.
- `LinearToDb(float linear)` преобразует амплитуду 0–1 в децибелы по `20 * log10(linear)`, с нижней границей −80 дБ.
- `MixerType` обозначает шины `Sounds`, `Musics` и `Ambient`. Используйте `SetVolume(MixerType, float)` и `SetEnabled(MixerType, bool)` для их громкости и включения.

## Добавление звука

1. Положите `.ogg` или `.wav` в `sounds/{category}/`.
2. Укажите `sound category/filename` в сценарии без расширения.
3. Звуки обнаруживаются при загрузке мода.

## Категории

Подкаталоги помогают организовать звуки.

| Категория | Применение |
| --- | --- |
| `battle/` | Удары, блоки, оглушение и гибель |
| `locations/` | Двери, вода, ветер и огонь |
| `ui/` | Клики, наведение и уведомления |
| `music/` | Музыкальные треки кладите в `music/` |

Музыку храните в `music/` и управляйте ею командами `music`, `music_play` и `music_pause`. Для зацикленного звука локации из `sounds/` задайте `defaultAmbient` в JSON сцены. См. [Музыка и плейлисты](../musics/).
