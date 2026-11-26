# Sounds — Sound Effects

One-shot sound effect files (`.ogg` / `.wav`) organized by category, referenced from scenarios via the `sound` command.

## Directory structure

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

## File format

- The loader decodes `.ogg` (Vorbis) and `.wav` and tries them in that order. The current `ModConfig.Load` keeps those code defaults when reading `config/mod_config.json`.
- Short duration (0.1–5 seconds) recommended for one-shot effects
- The sound id is the path relative to the mod's `sounds/` folder, minus extension: `sounds/ui/click.ogg` → `ui/click`, `battle/hit`

## Real example — `cthangover_game/sounds/`

From `mods/cthangover_game/sounds/`:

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

## Real example — `card_battle/sounds/`

From `mods/card_battle/sounds/`:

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

## Usage in scenarios

```scenario
sound ui/click
text "- ..." key=dialogue_line
sound locations/prolog/police
delay 0.5
sound ui/new_character
```

- `sound` starts playback on `SoundType.UI` and the script continues. Another `sound` command replaces the current sound on that player.
- Multiple sounds can play simultaneously
- Each sound type has its own player. A new sound of the same type replaces the current one

## Usage from C#

Sounds are played through `Cthangover.Core.Audio.IAudioService` (implemented by `AudioService`):

```csharp
var audio = GetNodeOrNull<AudioService>("/root/AudioService");

// Exact id
audio.PlaySound("ui/click", SoundType.UI);

// With random variations: picks "battle/card_pick_1" .. "battle/card_pick_4"
audio.PlaySound("battle/card_pick", 4, SoundType.CardAction);
```

`SoundType` selects the playback pool — each type gets its own player, so a new
`CardEffect` sound cuts the previous one while a `UI` sound plays independently:
`Timed`, `Background`, `Foreground`, `UI`, `Notification`, `CardEffect`, `CardAction`.

### Engine internals

A few extra members on `AudioService` are useful for mod code:

- `IsMusicPlaying()` — returns `true` when the dedicated Music player is
  currently producing audio; lets UI display playback state without touching
  the player node directly
- `static LinearToDb(float linear)` — public helper converting a linear
  amplitude (0–1) to decibels via `20 * log10(linear)`, clamped to −80 dB at
  the bottom so zero never becomes `-infinity`
- `MixerType` enum (`Sounds`, `Musics`, `Ambient`) — identifies the three audio
  buses (SFX / Music / Ambient) used by `SetVolume(MixerType, float)` and
  `SetEnabled(MixerType, bool)` for per-bus volume and mute control

## Adding a new sound

1. Place the `.ogg` or `.wav` file in `sounds/{category}/`
2. Reference in scenario: `sound category/filename` (no extension)
3. No config or registration needed — audio files are discovered at load time

## Sound categories

Categories are organizational, not enforced. Use whatever folder structure fits your mod:

| Category | Typical use |
|---|---|
| `battle/` | Combat sounds: hits, blocks, stuns, death |
| `locations/` | Environmental: doors, water, wind, fire |
| `ui/` | Interface feedback: clicks, hovers, notifications |
| `music/` | Note: music tracks go in `music/`, not `sounds/` |

Put music in `music/` and control it with `music`, `music_play` and `music_pause`. For a looping location sound from `sounds/`, set `defaultAmbient` in the scene JSON. See [Music and playlists](../musics/).
