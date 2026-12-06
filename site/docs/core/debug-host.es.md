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

### Actualizar terreno y vegetación en vivo

En una ubicación jugable, estos comandos releen los archivos guardados. Si cambia un atlas o una receta, ejecuta `assets.refresh` y vuelve a publicar el perfil. Las respuestas incluyen `elapsed_ms`.

| Comando | Parámetros y resultado |
|---|---|
| `terrain.cover.refresh` | `world` obligatorio, `species` opcional. Recarga composiciones y mapas de tierra, agua y exclusión, incluidas las playas del canal azul. Devuelve `updated_sessions`, `refreshed_profiles` y `replaced_cells`. Mantiene los búferes de las celdas idénticas. Si cambia la paleta o el contrato de dispersión, reconstruye el perfil. |
| `terrain.material.refresh` | `world` obligatorio. Recarga parámetros y texturas. Reasigna `rebound_patches` conservando mallas y colisiones. El propietario debe reasignar un material externo compartido. |
| `terrain.species.refresh` | `world` y `species` obligatorios. `model` selecciona una variante cargada de una sola pieza con geometría compatible, o el donante del atlas. Conserva los búferes de instancias. Devuelve `updated_sessions`, `refreshed_profiles`, `replaced_cells` y `rebound_groups`. |
| `water.presentation.refresh` | `location` obligatorio. Sustituye masas de agua y materiales, conserva el reloj y devuelve `replaced_bodies` y `water_time`. Para soportes flotantes o volúmenes secos usa `mod.reload` con punto de control. |
| `aquatic.placement.refresh` | `location` obligatorio. Prepara y sustituye los hábitats acuáticos modificados. Devuelve `replaced_patches`, `resident_patches` y `resident_instances`. |
| `graphics3d.presets.refresh` | `preset` opcional. Relee el catálogo y aplica temporalmente el ajuste. Los rangos de hierba proceden de `terrain_base/definitions/grass_bands.json`. Devuelve `preset` y `effective_terrain_values`. |

```jsonl
{"provider":"terrain_base","command":"terrain.cover.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.material.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"command":"assets.refresh","mod":"temperate_plants_pack","path":"models3d/temperate_plants/cornflower.plant","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.species.refresh","world":"ognishchanin/wilderness","species":"ognishchanin/wilderness/biome_flowers","model":"temperate_plants/cornflower","operation_id":"<UUID>"}
{"provider":"water3d_base","command":"water.presentation.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"vegetation3d_base__water","command":"aquatic.placement.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"graphics3d_base","command":"graphics3d.presets.refresh","preset":"graphics3d/high","operation_id":"<UUID>"}
```

Para medir la entrada, sal y vuelve con `scene.switch` en el mismo proceso. Espera el estado jugable y el avance de los fotogramas. Usa `mod.reload` con `checkpoint=true` cuando cambie un ensamblado propietario de nodos de la escena. Revisa `applied`, `elapsed_ms`, las fugas y el estado jugable tras la restauración.

Para revisar el río, el lago o el prado, usa [la receta de vistas](terrain-review.md). Una llamada a `script.run` espera la estabilización, captura con `ViewportCapture` y devuelve los tiempos de fotograma.

[Medición de la ruta del valle](wilderness-route.md) con el mismo PID, tres ajustes y métricas de fotogramas.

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

`terrain.cover.sample` mide una superficie de hasta 100 m y devuelve conteos y percentiles de escala por modelo. Usa `world`, `x`, `z` y `size` opcional. `composition` permite evaluar datos alternativos sin cambiar la escena.

## Recarga con pérdida explícita de datos sin guardar

Solo con consentimiento humano explícito para esta solicitud. Un agente nunca debe activar el indicador por iniciativa propia. El booleano JSON opcional `destroy_unsaved_data_and_accept_loss` solo se lee de `mod.reload` y solo permite reemplazar una escena de juego activa sin `checkpoint=true`. Al omitirlo o usar `false`, se conserva el rechazo si la escena contiene nodos afectados.

El juego reinicia el estado no guardado y vuelve a entrar en la escena lógica (o en la entrada del juego si fue retirada). Conserva los archivos guardados. La respuesta incluye `lost` y, mediante MCP, `human_consent_warning`. Compruebe por separado si la escena está lista.

```json
{"command":"mod.reload","mod":"terrain_base","destroy_unsaved_data_and_accept_loss":true,"operation_id":"<UUID>"}
```

## Transferir el estado compatible en memoria

Use `transfer_live_state: true` en `mod.reload`, sin checkpoint ni descarte. Cada mod descargado debe declarar una sola versión de `Cthangover.LiveSceneTransfer` mediante `AssemblyMetadata`, igual en ambos binarios. Una versión ausente o incompatible conserva intacta la escena.

El núcleo transporta un paquete JSON de hasta 128 MiB sin escribir un archivo. Los propietarios usan `IModSaveable` y `ModLiveSceneTransfer.IsTransferring`; su lógica debe incluir cámara y terreno si se requieren. La respuesta incluye `transferred_state_owners`.

```json
{"command":"mod.reload","mod":"my_state_provider","transfer_live_state":true,"operation_id":"<UUID>"}
```

En la zona Wilderness de Ognishchanin, use `mod: "ognishchanin_game"` con la cámara orbital de juego activa. Se conservan sus ángulos, zoom y lente, y se verifica la firma del terreno antes de preparar la vista bajo la pantalla de carga. Salga del vuelo libre o del modo foto y espere a que la zona vuelva a estar lista.
