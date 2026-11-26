# Listas de reproducción en JSON

Referencia del formato de listas de reproducción.

## Esquema completo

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

Cuando el reproductor necesita una pista nueva, elige una al azar y evita repetir la anterior si hay otra disponible. La lista no tiene ajustes de orden aleatorio ni de desvanecimiento.

## Campos

| Campo | Tipo | Descripción |
| --- | --- | --- |
| `Scene` | `string` | Nombre de escena. `"default"` se usa si la escena carece de una lista no vacía. |
| `MusicType` | `string` | `Ambient` para escenas normales y `Combat` para la ruta `Battle` de `turn_battle_base`. El enum también contiene `Force`. Las rutas incluidas seleccionan `Ambient` o `Combat`. |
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
  "name": "tavern"    // Scene ID — playlists with "Scene": "tavern" apply here
}
```

`defaultAmbient` reproduce un bucle de ambiente mediante `AudioService.PlayAmbient`.

`music <id>` reproduce una pista concreta.

## Cambio de lista

1. `PlaylistFactory.CreatePlaylist(sceneName)` busca pistas para la escena. Si no encuentra ninguna, usa `"default"`. Una ruta personalizada puede indicar el nombre de búsqueda con `musicScene`.
2. `SceneRouteRegistry` elige el tipo. `turn_battle_base` registra `Battle` con `Combat`. Al volver de la batalla se usa `Ambient`.
3. Si la pista actual sigue en la misma categoría de la nueva lista, continúa sonando. Al terminar el combate, el reproductor intenta recuperar la pista ambiental guardada.
4. Para una misma escena y `MusicType`, la última lista no vacía que lee `PlaylistFactory` sustituye a la anterior.

El sistema elige al azar dentro de la categoría activa.

Los tipos son `Force`, `Combat` y `Ambient`. Los buses de `MixerType` son `Sounds`, `Musics` y `Ambient`. La música usa `Musics`.
