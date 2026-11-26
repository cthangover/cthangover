# Valores de instalación — game_config.json

`GameConfig` lee `res://config/game_config.json` y proporciona los valores iniciales de audio, idioma y pantalla a `SettingsData`. El menú escribe los cambios del usuario en `user://settings.json`. El registro usa directamente la configuración de instalación.

## Ejemplo de configuración

```json
{
  "audio": {
    "sounds_enabled": true,
    "musics_enabled": true,
    "ambient_enabled": true,
    "sounds_volume": 100,
    "musics_volume": 15,
    "ambient_volume": 100
  },
  "language": "en-en",
  "display": {
    "window_mode": 3,
    "resolution_width": 2560,
    "resolution_height": 1440,
    "current_screen": 0,
    "vsync_enabled": false,
    "max_fps": 0
  },
  "logging": {
    "enabled": true,
    "console_enabled": true,
    "minimum_level": "Debug",
    "max_file_size_mb": 10,
    "max_files": 3
  }
}
```

## Audio

| Campos | Significado |
| --- | --- |
| `sounds_enabled`, `musics_enabled`, `ambient_enabled` | Interruptores de efectos, música y sonidos ambientales en bucle. |
| `sounds_volume`, `musics_volume`, `ambient_volume` | Volumen entero de cada canal, entre 0 y 100. El archivo distribuido usa 100, 15 y 100. Los valores del código son 100, 5 y 5. |

## Idioma

`language` es un código de idioma. El archivo distribuido usa `en-en`. Se usa la etiqueta principal, así que `en-en` y `en` seleccionan el mismo idioma. El `settings.language` de la colección activa prevalece sobre el ajuste guardado. Un código no admitido usa `ru`.

## Pantalla

| Campos | Significado |
| --- | --- |
| `window_mode` | Modo de ventana Godot. `0` ventana, `1` minimizada, `2` maximizada, `3` pantalla completa, `4` pantalla completa exclusiva. |
| `resolution_width`, `resolution_height` | Dimensiones de ventana en píxeles. El archivo distribuido usa 2560×1440 y el código usa 1920×1080. En pantalla completa se usa la resolución del monitor. |
| `current_screen` | Índice del monitor desde 0. |
| `vsync_enabled` | Sincronización vertical. |
| `max_fps` | Límite de fotogramas. `0` lo deja ilimitado. |

La vista base es de 1920×1024 con extensión `canvas_items`. `RenderScale3D` se puede ajustar en el perfil del usuario. Consulta [Ajustes de pantalla](/docs/core/display-settings).

## Registro

| Campos | Significado |
| --- | --- |
| `enabled` | Activa el registro. Las pruebas con contexto de ejecución tienen sus propios destinos. |
| `console_enabled` | Añade salida de consola. |
| `minimum_level` | Nivel mínimo. Usa `Debug`, `Message`, `Warning` o `Error`. Si el valor no es válido, se usa `Debug`. |
| `enabled_categories` | El registrador lee la lista. El filtro por categorías está desactivado. El archivo distribuido incluye nombres históricos con `LOG_`. |
| `max_file_size_mb`, `max_files` | Rotación por tamaño máximo en MiB y número de archivos que conserva cada destino, incluido el activo. Los valores iniciales son 10 y 3. Ambos tienen mínimo 1. |

## Archivos y categorías de registro

El registro principal es `user://logs/cthangover.log`. Los errores se copian en `user://logs/cthangover_errors.log`. En una ejecución normal, `--log-file=<path>` cambia la ruta principal. El ejecutor usa rutas separadas para las pruebas aisladas.

Las categorías son cadenas que se pasan a `GameLogger.Log`. Por ejemplo, `CONFIG` cubre la configuración, `MODS_COMPILE` la compilación, `MODS_REGISTRY` el registro de mods, `LANG` la localización, `SCENE` las transiciones, `BATTLE` los combates y `SAVE` las partidas guardadas.
