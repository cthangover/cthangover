# Listas de reproducción en JSON

Referencia del formato de listas de reproducción.

## Esquema completo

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

No hay campo de reproducción aleatoria. El motor elige una pista al azar al avanzar. El código controla el desvanecimiento para todas las listas.

## Campos

| Campo | Tipo | Descripción |
| --- | --- | --- |
| `Scene` | `string` | Nombre de escena. `"default"` se usa si la escena carece de una lista no vacía. |
| `MusicType` | `string` | `Ambient` es exploración, `Combat` es combate y `Force` es una pista forzada transitoria. La ruta de escena elige el tipo. `turn_battle_base` registra la ruta de combate. En escenas ordinarias se usa `Ambient`. |
| `MusicNames` | `string[]` | IDs de pista relativos a `music/`, sin extensión. El cargador acepta `.ogg` y `.wav`. |

## Ejemplo de lista predeterminada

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

## Varias categorías

Un archivo puede definir varios estados con distintos `MusicType`.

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

## Integración con escenas

Al entrar, `PlaylistFactory.CreatePlaylist(sceneName)` busca un `Scene` coincidente o usa `"default"`.

```jsonc
{
  "name": "town_tavern"    // Scene ID — playlists with "Scene": "town_tavern" apply here
}
```

`defaultAmbient` reproduce un bucle de ambiente mediante `AudioService.PlayAmbient`.

`music <id>` reproduce una pista concreta.

## Cambio de lista

1. Al entrar, `PlaylistFactory.CreatePlaylist(sceneName)` elige la lista de la escena o `"default"`. Una escena ordinaria comienza con `Ambient`.
2. `SceneRouteRegistry` elige el tipo. `turn_battle_base` registra `Battle` con `Combat`. Al volver de la batalla se usa `Ambient`.
3. Al cambiar de escena se aplica la nueva lista. El código controla el desvanecimiento.
4. Para una misma escena y `MusicType`, la última lista no vacía que lee `PlaylistFactory` sustituye a la anterior.

El sistema elige al azar dentro de la categoría activa.

Los tipos son `Force`, `Combat` y `Ambient`. Los buses de `MixerType` son `Sounds`, `Musics` y `Ambient`. La música usa `Musics`.
