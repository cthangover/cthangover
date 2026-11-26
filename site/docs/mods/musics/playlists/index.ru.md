# Плейлисты в JSON

Справочник формата музыкальных плейлистов.

## Полная схема

```jsonc
{
  "Scene": "scene_name",                // Scene name this playlist targets ("default" = fallback for any scene)
  "Musics": [
    {
      "MusicType": "Ambient",  // Category: Ambient (explore), Combat (battle)
      "MusicNames": ["track1", "track2"]   // Track IDs relative to music/ without extensions
    }
  ]
}
```

Когда нужен новый трек, проигрыватель выбирает его случайно и по возможности избегает немедленного повтора. В файле плейлиста нет настроек перемешивания и затухания.

## Поля

| Поле | Тип | Значение |
| --- | --- | --- |
| `Scene` | `string` | Имя сцены. Если у сцены нет непустого плейлиста, используется `"default"`. |
| `MusicType` | `string` | `Ambient` для обычных сцен и `Combat` для маршрута `Battle` из `turn_battle_base`. В перечислении также есть `Force`. Штатные маршруты выбирают `Ambient` или `Combat`. |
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
  "name": "tavern"    // Scene ID — playlists with "Scene": "tavern" apply here
}
```

`defaultAmbient` задаёт циклический фоновый звук через `AudioService.PlayAmbient`.

Команда `music <id>` воспроизводит конкретный трек.

## Как меняется музыка

1. `PlaylistFactory.CreatePlaylist(sceneName)` ищет треки для сцены. Если список пуст, используется `"default"`. Пользовательский маршрут может задать имя для поиска через `musicScene`.
2. `SceneRouteRegistry` задаёт тип. `turn_battle_base` регистрирует маршрут `Battle` с типом `Combat`. При возвращении используется `Ambient`.
3. Если текущий трек есть в той же категории нового плейлиста, он продолжает звучать. По окончании боя проигрыватель пытается восстановить сохранённый фоновый трек.
4. Для одной сцены и `MusicType` последний прочитанный `PlaylistFactory` непустой список заменяет предыдущий.

Треки выбираются случайно в активной группе.

Типы музыки — `Force`, `Combat`, `Ambient`. У `MixerType` есть шины `Sounds`, `Musics` и `Ambient`. Музыка играет через `Musics`.
