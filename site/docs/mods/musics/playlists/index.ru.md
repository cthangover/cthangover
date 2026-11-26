# Плейлисты в JSON

Справочник формата музыкальных плейлистов.

## Полная схема

```jsonc
{
  "Scene": "scene_name",                // Scene name this playlist targets ("default" = fallback for any scene)
  "Musics": [
    {
      "MusicType": "Force | Combat | Ambient",  // Category: Ambient (explore), Combat (battle), Force (transient)
      "MusicNames": ["track1", "track2", "..."]   // Track IDs relative to music/ without extensions
    }
  ]
}
```

Отдельного параметра перемешивания нет. При выборе следующего трека движок выбирает случайный трек. Плавное затухание задаётся кодом и не настраивается в файле плейлиста.

## Поля

| Поле | Тип | Значение |
| --- | --- | --- |
| `Scene` | `string` | Имя сцены. Если у сцены нет непустого плейлиста, используется `"default"`. |
| `MusicType` | `string` | `Ambient` используется при исследовании, `Combat` — в бою, `Force` служит для временного принудительного трека. Тип выбирает маршрут сцены, а боевой маршрут задаёт `turn_battle_base`. В обычной сцене используется `Ambient`. |
| `MusicNames` | `string[]` | ID треков относительно `music/` без расширений. Загрузчик поддерживает `.ogg` и `.wav`. |

## Пример плейлиста по умолчанию

```jsonc
{
  "Scene": "default",               // Scene name; "default" is the fallback playlist
  "Musics": [
    {
      "MusicType": "Ambient",       // Exploration music
      "MusicNames": [
        "Abyssal Void", "Airborne Melody", "Binary Prelude",
        "Cinders of Dawn", "Melancholic Journey",
        "Nebula Pulse Echoes", "Quantum Archive", "Twilight Interlude"
      ]
    },
    {
      "MusicType": "Combat",        // Battle music — auto-switched by engine
      "MusicNames": [
        "Aura of Decay", "Circuit Dreams II", "Crimson Echoes",
        "Crimson Horizon", "Glass Symphony", "Hex Doom Cart",
        "Iron Resonance", "Iron Resonance II", "Luminous Twilight",
        "Rusty Frequencies", "Skull Resonance", "Venom's Embrace",
        "Empty Save Room"
      ]
    }
  ]
}
```

## Несколько групп в файле

Один файл может задавать несколько состояний с разными `MusicType`.

```jsonc
// music/playlists/tavern.json — applies to the scene named "tavern"
{
  "Scene": "tavern",
  "Musics": [
    { "MusicType": "Ambient", "MusicNames": ["Tavern_Day", "Tavern_Night"] },
    { "MusicType": "Combat", "MusicNames": ["Tavern_Fight_01", "Tavern_Fight_02"] }
  ]
}
```

## Связь со сценой

При входе `PlaylistFactory.CreatePlaylist(sceneName)` ищет плейлист с подходящим `Scene`. Если его нет, выбирает `"default"`.

```jsonc
{
  "name": "town_tavern"    // Scene ID — playlists with "Scene": "town_tavern" apply here
}
```

`defaultAmbient` задаёт циклический фоновый звук через `AudioService.PlayAmbient`.

Команда `music <id>` воспроизводит конкретный трек.

## Как меняется музыка

1. При входе в сцену `PlaylistFactory.CreatePlaylist(sceneName)` выбирает её плейлист либо `"default"`. Обычная сцена начинает с `Ambient`.
2. `SceneRouteRegistry` задаёт тип. `turn_battle_base` регистрирует маршрут `Battle` с типом `Combat`. При возвращении используется `Ambient`.
3. При смене сцены меняется плейлист. Затухание регулирует код.
4. Для одной сцены и `MusicType` последний прочитанный `PlaylistFactory` непустой список заменяет предыдущий.

Треки выбираются случайно в активной группе.

Типы музыки — `Force`, `Combat`, `Ambient`. У `MixerType` есть шины `Sounds`, `Musics` и `Ambient`. Музыка играет через `Musics`.
