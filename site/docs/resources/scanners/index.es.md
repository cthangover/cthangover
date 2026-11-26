# Escáneres — `IModScanner`

Los escáneres identifican las raíces de las fuentes y enumeran posibles entradas de mods. `IModScanner` extiende `IModDiscoveryProvider`, que ofrece un `Name` para el diagnóstico y `IsCanProvide(url)` para comprobar la disponibilidad.

```csharp
public interface IModScanner : IModDiscoveryProvider
{
    IEnumerable<ModSourceRoot> GetRoots();
    IEnumerable<DiscoveredModEntry> Discover(string rootUrl);
}
```

`ModSourceRoot` contiene `Url` y `Priority`. `DiscoveredModEntry` incluye `Url` para el cargador y `EntryName` para el diagnóstico y la selección de un ID alternativo.

## Escáneres integrados

| Escáner | Raíces en tiempo de ejecución | Prioridad |
|---|---|---|
| `UserDataModScanner` | Ruta absoluta de `user://mods/` | 0 |
| `GameDirModScanner` | `mods/` y, si existe, `mods_private/` en el proyecto o junto al juego exportado | 1 |

En tiempo de ejecución, `GameDirModScanner` también añade el directorio `tests/fixtures/mods/`, si existe, con prioridad 1 cuando hay un contexto de prueba o se especifica `--test-fixtures`.

Fuera de Godot, el escáner del juego devuelve ubicaciones relativas con prioridad 0 y el escáner de usuario devuelve literalmente `user://mods/`. La comprobación requiere un directorio existente.

## Cuándo se ejecutan

`ModBootPipeline.PreparePaths` reúne las raíces de todos los escáneres registrados en el hilo de Godot. `DiscoverAndCompile` comprueba `IsCanProvide` y llama a `Discover` en el escáner que suministró cada raíz disponible. Los escáneres de directorios enumeran sus hijos inmediatos. El proceso omite las entradas ocultas y pasa las demás URL al [registro de cargadores](../discovery-registry/). Para consultar las raíces disponibles sin ejecutar el arranque, usa `ModRoots.ResolveModsRoots()`.
