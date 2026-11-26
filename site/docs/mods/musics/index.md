# Music and playlists

Put `.ogg` (Vorbis) or `.wav` tracks in the mod's `music/` directory. Use an ID relative to `music/` without an extension. For example, `music/tavern/theme.ogg` has ID `tavern/theme`.

## Playlist files

Add a JSON file in `music/playlists/`. Set `Scene` to a logical scene ID, or use `default` as a fallback. Put track IDs under `MusicNames`, grouped by `MusicType`. This is an excerpt from the `music_pack` default playlist.

```json
{
  "Scene": "default",
  "Musics": [
    { "MusicType": "Ambient", "MusicNames": ["Abyssal Void", "Airborne Melody"] },
    { "MusicType": "Combat", "MusicNames": ["Aura of Decay", "Circuit Dreams II"] }
  ]
}
```

`PlaylistFactory.CreatePlaylist(sceneName)` uses the scene's playlist if it has tracks. Otherwise it uses `default`. Within the selected scene, the last nonempty list read for a `MusicType` replaces that whole list. See [Playlist format](playlists/).

Ordinary scenes use `Ambient`. Routes can select a different type through `SceneRouteRegistry`. `turn_battle_base` registers `Battle` with `Combat`. When initializing a different playlist, the player resets a previous `Force` type to `Ambient`. Playback picks a random track and avoids immediately repeating the same track when another is available.

## Scenario commands

`music <id>` starts one track as ambient music. The command leaves the scene playlist selection in place. `music_pause` pauses the track and `music_play` resumes it. This example uses a track from `music_pack`.

```scenario
music "Abyssal Void"
music_pause
music_play
```

The scene's `defaultAmbient` sets a separate looping sound from `sounds/`. For example, `"defaultAmbient": "locations/wind"` uses `AudioService.PlayAmbient`. Music is selected by scene name and route.

## Music player API `MusicPlayerBehaviour`

`Cthangover.Mods.Audio.MusicPlayerBehaviour`

| Member | Behavior |
| --- | --- |
| `IsCanAutoPlay` | Allows automatic track selection and playback on scene changes. |
| `EnabledAutoPlay()` | Enables autoplay, stops current playback and starts the last named track from the beginning if available. |
| `DisabledAutoPlay()` | Saves the position of the playing track, disables autoplay and stops playback. |
| `UpdateMusicType(scene)` | Updates the playlist and category for a scene name or a `GodotSceneType`. |
| `PlayMusic(name[, stream][, isLooped])` | Starts a named track or plays a supplied `AudioStream`. `isLooped` is currently unused. |
| `PauseMusic()` / `StopMusic()` | Pauses or stops the current track. Call `PlayMusic()` to play the retained stream. |
| `FadeMusic()` | Waits 1 second, fades for 6 seconds, then stops playback and restores volume. |
| `NextSound()` | Selects another track from the active playlist category. |

When combat ends, the player tries to restore the saved ambient track. If the saved position exceeds 0.5 seconds and `OggPacketParser` can trim the Ogg stream, playback starts at the corresponding point. If trimming is unavailable, the track starts from the beginning.
