# Música y listas de reproducción

Coloca pistas `.ogg` (Vorbis) o `.wav` en `music/` del mod. El ID es relativo a `music/` y no lleva extensión. Por ejemplo, `music/tavern/theme.ogg` tiene el ID `tavern/theme`.

## Archivos de listas

Crea un JSON en `music/playlists/`. Escribe el ID de escena lógica en `Scene` o usa `default` para la lista alternativa. Indica los ID en `MusicNames`, agrupados por `MusicType`. El ejemplo es un extracto de la lista predeterminada de `music_pack`.

```json
{
  "Scene": "default",
  "Musics": [
    { "MusicType": "Ambient", "MusicNames": ["Abyssal Void", "Airborne Melody"] },
    { "MusicType": "Combat", "MusicNames": ["Aura of Decay", "Circuit Dreams II"] }
  ]
}
```

`PlaylistFactory.CreatePlaylist(sceneName)` usa la lista de la escena si tiene pistas. En caso contrario usa `default`. En la escena elegida, la última lista no vacía leída para un `MusicType` sustituye a la anterior. Consulta [Formato de listas](playlists/).

Las escenas normales usan `Ambient`. Las rutas pueden elegir otro tipo mediante `SceneRouteRegistry`. `turn_battle_base` registra `Battle` con `Combat`. Al inicializar otra lista, el reproductor cambia un `Force` previo a `Ambient`. El reproductor elige al azar y evita repetir enseguida si hay otra pista.

## Comandos de escenario

`music <id>` reproduce una pista ambiental sin cambiar la lista elegida para la escena. `music_pause` pausa y `music_play` reanuda la pista. Este ejemplo usa una pista de `music_pack`.

```scenario
music "Abyssal Void"
music_pause
music_play
```

`defaultAmbient` configura un sonido en bucle independiente de `sounds/`. Por ejemplo, `"defaultAmbient": "locations/wind"` usa `AudioService.PlayAmbient`. La música se selecciona por nombre de escena y ruta.

## API del reproductor `MusicPlayerBehaviour`

`Cthangover.Mods.Audio.MusicPlayerBehaviour`

| Miembro | Comportamiento |
| --- | --- |
| `IsCanAutoPlay` | Permite elegir pistas y reproducir automáticamente al cambiar de escena. |
| `EnabledAutoPlay()` | Activa la reproducción automática, detiene la actual e inicia desde el principio la última pista si está disponible. |
| `DisabledAutoPlay()` | Guarda la posición, desactiva la reproducción automática y detiene la pista. |
| `UpdateMusicType(scene)` | Actualiza la lista y la categoría según el nombre de escena o `GodotSceneType`. |
| `PlayMusic(name[, stream][, isLooped])` | Reproduce una pista por nombre o un `AudioStream` dado. `isLooped` no se usa actualmente. |
| `PauseMusic()` / `StopMusic()` | Pausa o detiene la pista. `PlayMusic()` reproduce el flujo que se conservó. |
| `FadeMusic()` | Espera 1 segundo, desvanece durante 6 segundos, detiene la reproducción y restaura el volumen. |
| `NextSound()` | Elige otra pista de la categoría activa. |

Al terminar el combate se intenta recuperar la pista ambiental. Si la posición guardada supera 0,5 segundos y `OggPacketParser` puede recortar el flujo Ogg, se reanuda en el punto correspondiente. Si no puede recortarse, empieza desde el principio.
