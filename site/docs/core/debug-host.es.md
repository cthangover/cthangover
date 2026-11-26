# DebugHost

`DebugHost` envía comandos JSON al juego en ejecución. Los ejecuta en orden en el hilo de Godot, incluso con el árbol en pausa. El cliente de terminal y el adaptador MCP usan el mismo despachador.

## Conectar un cliente de terminal o MCP

Inicia el juego con `--development-control` después de `--` o activa `development_control` en `config/mod_config.json`. Cada proceso tiene su propio canal local para el mismo usuario. `--no-development-control` bloquea las conexiones externas. Para publicar un archivo de detección, configura `development_discovery`, por ejemplo `user://dev_host.json`. Sustituye el PID de Godot en el ejemplo.

```shell
godot --path . -- --development-control
python3 -B DebugClient/dev_control.py --pid 12345 status
```

Para MCP, añade `debug_client` a la colección activa o pasa `--with-mods=debug_client` tras `--`. Configura el cliente MCP con Python 3 y la ruta absoluta de `DebugClient/mcp_stdio.py`. Juego y adaptador deben ejecutarse con el mismo usuario en el mismo SO y compartir `TMPDIR` en Linux. Si hay varios juegos, añade `--pid`.

## Buscar comandos y seguir peticiones

| Comandos | Función |
|---|---|
| `status`, `commands`, `describe` | Identificar el proceso o listar los contratos. Los mods pueden añadir comandos. |
| `diagnose`, `errors.pull` | Leer diagnósticos de inicio y paginar errores con el valor `next` como `since`. |
| `inspect`, `node.inspect` | Inspeccionar nodos, recursos o estado registrado. `list_properties=true` en `node.inspect` lista nombres y tipos. |
| `args.read`, `args.catalog`, `args.set` | Leer o cambiar los argumentos efectivos. |
| `memory.stats`, `memory.inspect` | Leer métricas y vistas previas de memoria registradas. |
| `settings.read`, `settings.apply`, `settings.restore` | Leer, aplicar o restaurar ajustes de pantalla. |
| `scene.switch`, `assets.refresh`, `mod.attach`, `mod.reload` | Cambiar de escena, actualizar recursos, adjuntar o volver a cargar un mod. |
| `operation.status` | Consultar una orden por `operation_id`. |

Pon un UUID `operation_id` en las mutaciones. Si se corta la conexión, consulta `operation.status` con el mismo UUID antes de repetir. `--connect-timeout` limita la apertura del canal. Una confirmación puede indicar que el trabajo está en cola. Comprueba el resultado o los artefactos de prueba. `--pid PID raw -` lee JSON de stdin. La forma posicional aparte es `PID -`.

## Inspeccionar una escena activa

Usa `inspect` con `area=node` y filtro `query` o `type`. Para `node.set`, `node.tween`, `node.sine` y `node.motion.stop`, pasa `path` y `property`. Los vectores 3D son `[x, y, z]`. Un movimiento nuevo sustituye al anterior de esa propiedad. La onda usa el valor actual como centro y detener fija el valor. Verifica el resultado con `node.inspect`.

| Comandos | Función |
|---|---|
| `node.set` | `property="scale"`, `value=[1.5,1.5,1.5]` |
| `node.tween` | `property="rotation_degrees"`, `value=[-15,40,0]`, `duration_s=6` |
| `node.sine` | `property="position"`, `amplitude=[0,0.2,0]`, `period_s=4` |
| `node.motion.stop` | `property="position"` |

En ubicaciones 3D compatibles, F7 activa la cámara libre. Mira con el ratón y vuela con WASD. Espacio/Ctrl cambia la altura, Mayús acelera y Alt libera el puntero. F7 o Esc vuelve a la vista anterior.

## Medir variantes en un proceso

Con `perf_overlay`, reinicia la muestra mediante `perf.configure` y léela con `perf.read`. Para una variante de pantalla temporal, guarda `restore_id` de `settings.apply` con `persist` desactivado y llama a `settings.restore` al terminar. Mantén semilla, ruta, gráficos, calentamiento e intervalo. Mide arranques en frío con procesos separados. En el entorno de desarrollo, sigue hostserver para pruebas completas en Windows.

```powershell
$gamePid = 12345
py -3 -B DebugClient/dev_control.py --pid $gamePid --connect-timeout 45 status
@{ provider = 'perf_overlay'; command = 'perf.configure'; enabled = $true; overlay = $false; reset = $true; operation_id = [guid]::NewGuid().ToString() } |
    ConvertTo-Json -Compress | py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
'{"provider":"perf_overlay","command":"perf.read"}' |
    py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
```

La prueba de combate de Ognishchanin ofrece `battle.status` y `battle.profile` mediante `ognishchanin_game__battle_profile`. Puede programar variantes dentro de un proceso Godot. Compara `process_id` y `scene_host_id` de los informes para verificar reutilización y reinicio de escena. `result.scheduled` cuenta los casos en cola. El primer experimento falló en ataques iniciales, por lo que sus cifras no establecieron una comparación de colisiones.

<a id="repeated-location-preparation-after-editing-textures"></a>

## Actualizar recursos y sustituir una herramienta

Cuando cambian los archivos de texturas, el observador muestra un botón de recarga durante dos minutos. Pulsa el botón o `Ctrl+Shift+R` para aplicar los cambios. Compara `MODS_RELOAD`, la instancia de escena y los fotogramas. DebugHost puede estar listo mientras la escena sigue preparándose. `terrain.species.refresh`, con ID `world` y `species`, relee recursos guardados y sustituye esa especie. Verifica `updated_sessions` y que los ID de escena y terreno se conserven. Se puede comprobar por separado la presentación real de fotogramas y la visibilidad de la ventana.

Mantén `ui_base` cargado al sustituir una herramienta que implemente `IToolDraftState`. Ejecuta `tool.draft.suspend`, recarga su mod y llama a `tool.draft.reopen` con el `capture_id` obtenido. Usa un UUID nuevo en cada solicitud. La caché temporal `cthangover-tool-drafts` guarda JSON y adjuntos. `tool.draft.capture` captura una ventana abierta, `tool.draft.inspect` lee la captura y `tool.draft.restore` la aplica a una ventana existente.

```jsonl
{"provider":"ui_base","command":"tool.draft.suspend","path":"<window path>","tool":"vegetation3d_editor","operation_id":"<UUID>"}
{"command":"mod.reload","mod":"vegetation3d_editor","checkpoint":false,"operation_id":"<UUID>"}
{"provider":"ui_base","command":"tool.draft.reopen","capture_id":"<capture_id>","operation_id":"<UUID>"}
```

Comprueba `mapping_complete`, `unmapped` y `preview_succeeded`. Una solicitud completada puede incluir campos sin correspondencia, sus valores originales y un motivo. Reabrir actualiza las traducciones. Al probar el editor de plantas cambiaron los ensamblados del editor y el generador, mientras se conservaron el PID y la escena. La captura temporal conserva el borrador. Guarda el documento para escribir los cambios en el mod.

## Ejecutar C# de confianza una vez

`script.run` requiere `--allow-debug-scripts` en los argumentos iniciales y efectivos. `--no-development-control` lo bloquea. En `source` pon una clase pública `IDebugRuntimeScript` de hasta 32 KiB. `mods` permite referencias y `timeout_ms` admite de 100 a 30 000, con 5000 por defecto. La respuesta incluye JSON independiente, diagnósticos y estado de descarga. Usa código de confianza que atienda la cancelación. Se ejecuta con los permisos del juego.

- [Argumentos de inicio](launch-arguments.md)
- [Métricas de memoria](memory.md)
- [Ajustes de pantalla](display-settings.md)
- [Configuración de mods](../mods/configs/mod_config.md)
- [Herramientas de desarrollo](../mods/editor_tools/)
