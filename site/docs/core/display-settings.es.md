# Ajustes de pantalla

`GameConfig` lee los valores de instalación de `config/game_config.json`. `SettingsData` carga el perfil del dispositivo de `user://settings.json`. Si el perfil falta o no se puede leer, la aplicación usa los valores predeterminados. Al guardar, se escribe por completo un archivo temporal y luego se usa para sustituir el perfil.

| Ajuste | Efecto |
|---|---|
| `WindowMode`, `CurrentScreen`, `ResolutionWidth`, `ResolutionHeight` | Seleccionan el modo de ventana y el monitor. El ancho y el alto se aplican al modo de ventana |
| `VsyncEnabled`, `MaxFps` | Controlan la sincronización vertical y el límite de fotogramas. `MaxFps = 0` elimina el límite |
| `RenderScale3D` | Sobrescribe `Viewport.Scaling3DScale`. Si no se proporciona el ajuste o es `null`, se usa `rendering/scaling_3d/scale` del proyecto |

`DisplaySettingsService.Apply` aplica todo el perfil, incluida la escala 3D. La escala cambia la resolución interna de renderizado 3D y puede reducir la carga de la GPU en equipos más lentos. Godot la aplica al renderizado 3D del viewport. El tamaño de ventana y la interfaz 2D tienen sus propios ajustes.

## Consultar y cambiar los ajustes en ejecución

`settings.read` devuelve los valores efectivos del proceso en `effective` y los del perfil en `profile`. `settings.apply` acepta `preset: "low_power"`, `values` o ambos. Los campos de `values` prevalecen sobre los del ajuste predefinido.

| Campo en `values` | Valor válido |
|---|---|
| `max_fps` | Entero de 0 a 1000 inclusive |
| `vsync_enabled` | Booleano |
| `render_scale_3d` | Número entre 0.25 y 1.0 |

El ajuste `low_power` limita la frecuencia a 30 FPS y la escala 3D a 0.75. Conserva los límites que ya sean más bajos. Por defecto, el comando cambia los valores en ejecución. Envía `persist: true` para guardarlos también en el perfil. La respuesta incluye un `restore_id` que puedes pasar a `settings.restore` para deshacer el cambio. La sincronización vertical no está disponible en modo headless.

```json
{"command":"settings.apply","values":{"max_fps":30,"render_scale_3d":0.75}}
```
