# Efectos de sonido

Los efectos breves `.ogg` y `.wav` se organizan por categoría y se reproducen con el comando `sound`.

## Estructura de directorios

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

## Formatos

- El cargador decodifica `.ogg` (Vorbis) y `.wav` y los prueba en ese orden. El `ModConfig.Load` actual conserva ese orden del código al leer `config/mod_config.json`.
- Duración recomendada de 0,1 a 5 segundos.
- El ID es la ruta dentro de `sounds/` sin extensión. Por ejemplo, `sounds/ui/click.ogg` → `ui/click`.

## Ejemplo de `cthangover_game/sounds/`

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

## Ejemplo de `card_battle/sounds/`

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

## Uso en guiones

```scenario
sound ui/click
text "- ..." key=dialogue_line
sound locations/prolog/police
delay 0.5
sound ui/new_character
```

- `sound` inicia la reproducción en `SoundType.UI` y el guion continúa. Otro comando `sound` sustituye el sonido en ese reproductor.
- Los tipos distintos pueden sonar a la vez.
- Cada tipo tiene su reproductor. Un efecto del mismo tipo sustituye al actual.

## Uso desde C#

`AudioService`, de `audio_base`, implementa `Cthangover.Core.Audio.IAudioService`.

```csharp
var audio = GetNodeOrNull<AudioService>("/root/AudioService");

// Exact id
audio.PlaySound("ui/click", SoundType.UI);

// With random variations: picks "battle/card_pick_1" .. "battle/card_pick_4"
audio.PlaySound("battle/card_pick", 4, SoundType.CardAction);
```

`SoundType` elige el reproductor. Un `CardEffect` nuevo interrumpe al anterior y `UI` suena por separado. Tipos disponibles: `Timed`, `Background`, `Foreground`, `UI`, `Notification`, `CardEffect` y `CardAction`.

### Funciones adicionales

- `IsMusicPlaying()` indica si el reproductor de música está reproduciendo audio. La interfaz puede consultarlo.
- `LinearToDb(float linear)` convierte amplitud 0–1 con `20 * log10(linear)` y aplica un mínimo de −80 dB.
- `MixerType` distingue `Sounds`, `Musics` y `Ambient`. `SetVolume(MixerType, float)` y `SetEnabled(MixerType, bool)` controlan volumen y activación.

## Añadir un sonido

1. Coloca el `.ogg` o `.wav` en `sounds/{category}/`.
2. Escribe `sound category/filename` en el guion sin extensión.
3. El sonido se descubre al cargar el mod.

## Categorías

Organiza los efectos en los subdirectorios que necesites.

| Categoría | Uso |
| --- | --- |
| `battle/` | Golpes, bloqueos, aturdimiento y muerte |
| `locations/` | Puertas, agua, viento y fuego |
| `ui/` | Clics, puntero y notificaciones |
| `music/` | Las pistas de música van en `music/` |

Guarda la música en `music/` y contrólala con `music`, `music_play` y `music_pause`. Para un sonido de ambiente en bucle de `sounds/`, usa `defaultAmbient` en el JSON de la escena. Consulta [Música y listas](../musics/).
