# Versionado y compatibilidad

## Formatos de guardado antiguos

La carga requiere la entrada `__core__` en `ModData`. Un archivo `SaveData` antiguo sin esta ranura requiere un conversor. El motor tampoco mueve automáticamente los bloques antiguos `Characters`/`BattleSet`, `Inventory`/`Recipes` ni `Quests` fuera de `__core__`. Sus propietarios leen ranuras de mods independientes y usan valores iniciales si faltan los datos.

## Cómo se comparan las versiones

`VersionHelper.Compare` recorta los espacios, divide las cadenas en segmentos separados por puntos y rellena la más corta con `0`. Compara los números si ambos segmentos se convierten en `int`. En los demás casos usa `String.CompareOrdinal`. El primer par distinto decide el resultado. El comparador interpreta una versión vacía como `0.0.0.0`.

| Ejemplo | Resultado |
| --- | --- |
| `1.0` y `1.0.0` | Equivalentes tras añadir ceros. |
| `2.9` < `2.10` | Comparación numérica en el segmento distinto. |
| `1b.2.0` | Comparación ordinal en el segmento distinto que contiene una letra. |
| `v2` > `v10`, `Enigma1.5`, `alpha-1` | Los prefijos, nombres en clave y etiquetas también se comparan de forma ordinal. |

## Qué se carga

Se compara `ModMetadata.ModVersion` de la ranura con `IModInfo.Version` del mod cargado. Si el mod cargado no indica versión, usa `0.0.0`. Si la ranura no tiene versión guardada, se omite esta comparación.

| Condición | Resultado |
| --- | --- |
| El mod falta o está desactivado. | Queda inactiva con el motivo `NotLoaded`. |
| La versión guardada del mod es más reciente. | Queda inactiva con el motivo `Downgrade`. |
| La ranura requiere un núcleo más reciente mediante `MinCoreVersion`. | Queda inactiva con el motivo `CoreTooOld`. |
| La ranura supera estas comprobaciones. | Se entrega a `OnLoad`. |
| El mod rechaza los datos o su controlador de carga lanza una excepción. | Queda inactiva con el motivo `LoadFailed`. |

El mod recibe las ranuras que superan estas comprobaciones, incluidas las de versiones anteriores. Gestiona las migraciones en `OnLoad`. Las ranuras inactivas pasan a los próximos guardados, se pueden recuperar cuando el mod sea compatible y se pueden eliminar desde los ajustes. Un mod nuevo sin datos restaurados recibe `OnJoinedExistingGame()` tras preparar sus valores iniciales. Consulta [Sistema de guardado](index.md).

## Cambiar de nombre un mod

Mantén un `id` estable. Si cambias el ID, indica el anterior en `legacy_save_id` de `manifest.json`. El alias funciona si el ID anterior no está cargado y solo un mod lo reclama. Una ranura con el ID actual tiene prioridad aunque esté inactiva.

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "0.1.0",
  "legacy_save_id": "old_mod_id",
  "sources": ["src/**/*.cs"]
}
```

## Reglas para autores de mods

- Usa una versión numérica como `0.1.0` en `manifest.json`. Pasa por `ModManifest.Version` → `IModInfo.Version` → `ModMetadata.ModVersion`.
- Implementa un `IModSaveable` por mod. El núcleo rellena `ModId`, `ModName` y `ModVersion`. Indica `MinCoreVersion`, `CustomData` opcional y `Data`.
- Implementa `bool OnLoad(ModSlot, out string)` para informar explícitamente de un fallo. El método anterior `OnLoadVoid` informa del error mediante una excepción.
- Versiona cada bloque `DataBlob` por separado, usa valores iniciales para las claves ausentes y mantén el estado independiente del orden de carga.
