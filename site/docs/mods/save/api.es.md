# API de guardado para mods

Implementa una clase pública `IModSaveable` por mod en sus fuentes normales. `ModAssemblyLoader.RegisterAssembly(assembly, modId)` llama a `ModSaveableConsumer`, que registra el controlador en `ModSaveableRegistry`.

## Contrato del controlador

```csharp
namespace ExampleMod
{
    using Cthangover.Core.Mods;
    using Cthangover.Core.Settings;

    public class CounterSave : IModSaveable
    {
        public static int Visits { get; set; }

        public void OnSave(ModSlot slot)
        {
            // ModId, ModName and ModVersion are already populated.
            slot.Data["Visits"] = new DataBlob(1, Visits);
        }

        public bool OnLoad(ModSlot slot, out string errorMessage)
        {
            errorMessage = null;
            if (slot?.Data == null || !slot.Data.TryGetValue("Visits", out var blob))
                return true;
            if (blob.Version != 1)
            {
                errorMessage = "Unsupported Visits blob version";
                return false;
            }
            Visits = blob.ReadJson<int>();
            return true;
        }

        public void OnJoinedExistingGame()
        {
            // Optional: supply starter state when no slot was restored.
        }
    }
}
```

`CollectSaveData()` rellena `ModId`, `ModName` y `ModVersion` antes de llamar a `OnSave`. El controlador puede indicar `MinCoreVersion` y `CustomData` opcional, y escribe sus datos en `Data`. Si `OnSave` lanza una excepción durante un guardado normal, se registra y se omite la ranura nueva. Un punto de restauración por recarga que requiera el estado completo falla en este caso.

`DispatchLoad(modData, failedModIds)` entrega las ranuras compatibles a `OnLoad`. Si devuelve `false` o lanza una excepción, conserva la ranura original con `LoadFailed`. Las otras ranuras compatibles se siguen cargando. `OnLoad` llama por defecto al antiguo `OnLoadVoid`. Implementa al menos uno, gestiona las migraciones en el mod y evita depender del orden de los controladores.

Tras restaurar las ranuras, `NotifyJoined(restoredModIds)` llama a `OnJoinedExistingGame()` para los mods sin datos restaurados, incluidas las ranuras inactivas o rechazadas. Implementa por separado el reinicio para una partida nueva. `OnJoinedExistingGame()` no hace nada por defecto.

## Bloques de datos y migraciones

Usa `TryGetValue` para las claves ausentes y revisa `blob.Version` antes de leer. Versiona cada bloque por separado, convierte los DTO antiguos al cargar y escribe solo la versión actual. Devuelve `false` con una explicación si no puedes convertirlos. Usa un modo de acceso por bloque. Escribir JSON completo y escribir claves individuales pueden sobrescribirse entre sí.

- JSON con `new DataBlob(2, data)` y `ReadJson<T>()`.
- Clave-valor con `SetInt`/`GetInt`, `SetFloat`/`GetFloat`, `SetString`/`GetString`, `SetBool`/`GetBool`. Después de escribir por clave, llama a `GetBytes()` para actualizar los bytes antes de guardar el bloque en la ranura.
- Datos binarios con `new DataBlob(bytes)` o `SetBytes`/`GetBytes`.

## API del navegador de guardados

| Miembro de SaveService | Uso |
| --- | --- |
| `SaveDirectory`, `Path` | Directorio Godot y ruta del sistema de archivos para el juego activo. |
| `Save(fileName)`, `Load(fileName)` | Escribir o cargar una ranura lógica del juego activo. |
| `BuildPackage(saveId)`, `ApplyPackage(package, sourceName)` | Crear o restaurar un paquete en memoria. |
| `GameDirectory(gameId)` | Obtener el directorio de un juego. |
| `ListSaves(gameId)` | Listar todos los guardados de un juego con vistas previas. |
| `GetSaveSlots(slotCount)` | Rellenar la cuadrícula antigua, incluidas las posiciones vacías. |
| `ListGamesWithSaves()` | Listar juegos con partidas guardadas. |
| `NextSlotName(gameId)` | Obtener el siguiente nombre de ranura disponible. |
| `ReadPackage(gameId, fileName)` | Leer un paquete sin aplicarlo. |
| `BackupSave(gameId, fileName)` | Crear una copia de respaldo. |
| `CopyGameSaves(fromGameId, toGameId)` | Copiar partidas a otro juego y actualizar el ID guardado. |
| `LastLoadDormancy` | Consultar la clasificación de la última carga. |
| `PurgeDormantData()` | Purgar ranuras inactivas de los archivos y la sesión. |
| `DeleteSave(fileName)` | Eliminar el JSON y PNG de una ranura del juego activo. |

Los guardados de un juego viven en `user://saves/<game_id>/`. Sin juego activo se usa `user://saves/`. Se adaptan los ID y nombres de ranura al sistema de archivos.

## Vista previa y miniaturas

`RuntimeSerializer.ReadSlotPreview(metadata)` lee `CurrentSceneName`, `GameTime` y `CharacterCount` de `CustomData` en la ranura del núcleo. `SaveSlotInfo` incluye la identidad del juego y la composición guardada. Consulta [Modelo de datos](data-model.md).

`SaveScreenshotService.CaptureAndSave(fileName)` reduce la textura del fondo a un PNG de 320×180 junto al JSON. Si falta el fondo, usa un color sólido. `LoadScreenshot(fileName)` carga desde el juego activo. `LoadScreenshotFromPath(path)` carga por ruta. Ambas devuelven `null` si el archivo falta o no se puede leer.
