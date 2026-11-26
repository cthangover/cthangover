# Modelo de datos de guardado

## Paquete de guardado

| Campo | Tipo | Significado |
| --- | --- | --- |
| `SaveId` | `string` | Nombre lógico del guardado, por ejemplo `slot_1`. |
| `Timestamp` | `DateTime` | Fecha y hora de guardado en UTC. |
| `CoreVersion` | `string` | Versión del núcleo que guardó la partida. |
| `ModData` | `Dictionary<string, ModSlot>` | Ranuras activas del núcleo y los mods, por ID del propietario. |
| `Game` | `SaveGameInfo` | ID, título y versión del juego, y lista de ID y versiones de mods en orden de carga. `null` si se guarda sin un juego activo. Los ID anteriores se leen de los manifiestos actuales. |
| `Dormant` | `Dictionary<string, ModSlot>` | Ranuras inactivas o incompatibles que se conservan. `null` si no hay ranuras inactivas. |

## Ranura del núcleo

| Clave del bloque | Tipo | Significado |
| --- | --- | --- |
| `Time` | `long` | Reloj del juego en minutos. |
| `Lamp` | `Dictionary<string, float>` | `Radius` e `Influence` como números de coma flotante. |
| `ActionPool` | `List<string>` | ID de cartas de acción persistentes. |
| `Skills` | `List<string>` | ID de habilidades desbloqueadas. |
| `CompletedScenarios` | `List<string>` | ID de escenarios completados. |
| `MapZones` | `MapZoneStateData` | Cambios de visibilidad y acceso en el mapa del mundo. |
| `Flags` | `Dictionary<string, string>` | Marcas globales y locales con claves como `<map>/<event>:<name>`. |

## Ranuras de mods

| ID del mod | Claves de bloque | Significado |
| --- | --- | --- |
| `characters_base` | `Characters`, `BattleSet` | Estado del grupo e ID del equipo de combate. |
| `items_base` | `Inventory`, `Recipes`, `Storage`, `Instances` | Cantidades, recetas aprendidas, almacenamiento e instancias únicas. Se conservan los datos sin resolver. |
| `quests_base` | `Quests` | Estado de misiones, incluidas las entradas sin resolver. |
| `rpg` | `Position` | Mapa y posición actual en el RPG. |
| `stats_base` | `Stats` | Estadísticas y progresión. |
| `equipment` | `Worn` | Objetos equipados. |
| `recruiting` | `Recruits` | Lista de reclutas. |
| `npc_barks_base` | `History` | Frases ambientales ya reproducidas y tiempos restantes de espera. |
| `map_battle` | `Encounter` | Estado del encuentro entre comandos y registro de batallas completadas. |
| `fog2d_base` | `RememberedScenes` | Recuerdo visual por escena. |
| `exploration_base` | `Exploration` | Celdas exploradas. |

Cada mod escribe su propia ranura mediante `IModSaveable`. Los datos anteriores de personajes, inventario y misiones en `__core__` requieren migración explícita. El encuentro activo de `turn_battle_base` y la posición de las frases paralelas son temporales.

## Metadatos de la ranura

Un `ModSlot` tiene `Metadata` (`ModMetadata`) para la validación y `Data` (`Dictionary<string, DataBlob>`) para los bloques con nombre. El núcleo rellena la identidad y el estado de inactividad. El mod indica `MinCoreVersion`, `CustomData` opcional y sus bloques.

| Campo | Tipo | Significado |
| --- | --- | --- |
| `ModId` | `string` | ID de `IModInfo.Id`. |
| `ModName` | `string` | Nombre visible de `IModInfo.DisplayTitle`. |
| `ModVersion` | `string` | Versión del mod cargado, normalmente de `manifest.json`. |
| `MinCoreVersion` | `string` | Versión mínima compatible del núcleo. |
| `Dormant` | `bool` | Si la ranura está inactiva. |
| `DormantReason` | `string` | `NotLoaded`, `Downgrade`, `CoreTooOld` o `LoadFailed`. |
| `DormantSince` | `DateTime?` | Primera fecha de inactividad. |
| `CustomData` | `string` | JSON opcional almacenado como cadena. |

## Bloques de datos versionados

`DataBlob` contiene `Version` y un contenido en bytes. Versiona cada bloque por separado y usa un modo de acceso por bloque.

| Modo de acceso | API |
| --- | --- |
| Clave-valor | `GetInt`/`SetInt`, `GetFloat`/`SetFloat`, `GetString`/`SetString`, `GetBool`/`SetBool` |
| JSON | `ReadJson<T>()`, `WriteJson<T>(data)` |
| Binario | `GetBytes()`, `SetBytes(byte[])` |

```csharp
new DataBlob();                          // version=1, empty
new DataBlob(version: 2);               // version=2, empty
new DataBlob(version: 2, myObject);      // version=2, serialises myObject as JSON byte payload
new DataBlob(rawBytes);                  // version=1, stores raw bytes
```

`Payload` es un `byte[]`. Si le asignas `null`, queda un arreglo vacío. Llama a `GetBytes()` para volcar los cambios por clave antes de serializar. Leer `Payload` directamente no hace ese volcado.

## Vista previa de guardados

El `CustomData` de `__core__` guarda `CurrentSceneName`, `GameTime` y `CharacterCount` como JSON. Al cargar se navega a la escena indicada. `RuntimeData.CurrentScene` se resuelve en ejecución. `SaveService.ListSaves(gameId)` y el antiguo `GetSaveSlots(slotCount)` ofrecen la vista previa como `SaveSlotInfo`.

| Campo | Tipo | Significado |
| --- | --- | --- |
| `FileName` | `string` | Nombre lógico e identificador de archivo, por ejemplo `slot_1`. |
| `SaveTime` | `DateTime` | Fecha UTC o `DateTime.MinValue` para ranuras vacías. |
| `SceneName` | `string` | Escena de la vista previa o `unknown`. |
| `ScreenshotPath` | `string` | Ruta Godot de la miniatura PNG opcional. |
| `HasScreenshot` | `bool` | Si existe la miniatura. |
| `IsEmpty` | `bool` | Si la ranura es un marcador vacío. |
| `GameTime` | `long` | Tiempo de juego en minutos. |
| `CharacterCount` | `int` | Número de personajes guardado. |
| `GameId, GameName` | `string` | ID y nombre visible del juego. |
| `Mods` | `List<SaveGameMod>` | Composición de mods guardada. |
| `LampPercent` | `float` | Actualmente es un valor de relleno `0f`. |
