# Sistema de guardado

Un `SavePackage` contiene la ranura reservada `__core__`, las ranuras de los mods en `ModData`, la composición de la partida en `Game` y las ranuras inactivas conservadas en `Dormant`. El núcleo entrega los datos a sus propietarios sin interpretarlos.

## Dónde se guardan las partidas

Las partidas y sus miniaturas PNG viven en `user://saves/<game_id>/`. El listado admite cualquier cantidad de partidas. `slot_1`, `slot_2` y demás son nombres lógicos. Las ejecuciones de desarrollo sin juego activo usan el directorio común. `Game` registra el ID, el nombre y la versión de la colección y las versiones de los mods al guardar. Al cargar no se reinstala esa composición.

## Guardar y cargar

```mermaid
flowchart TD
    S[Guardar] --> C[Preparar la ranura del núcleo]
    S --> M[Recopilar las ranuras de mods]
    C --> P[Escribir el paquete con Game y Dormant]
    M --> P
    P --> L[Cargar y validar la ranura del núcleo]
    L --> D[Clasificar las ranuras de mods]
    D --> R[Restaurar las ranuras compatibles]
    D --> K[Conservar las incompatibles en Dormant]
    R --> J[Avisar a los mods que se unen a la partida]
```

La carga requiere una ranura del núcleo válida. Las ranuras de mods se comparan con los mods **cargados** y sus versiones. Después se restaura el núcleo y se entregan los datos compatibles. Una ranura queda inactiva si falta su mod, si este tiene una versión anterior, si requiere un núcleo más reciente o si rechaza los datos. Estos fallos locales permiten continuar la carga. Los motivos son `NotLoaded`, `Downgrade`, `CoreTooOld` y `LoadFailed`.

Los datos inactivos pasan intactos a los siguientes guardados y pueden recuperarse cuando vuelva un mod compatible. Las mecánicas nuevas sin datos reciben los valores de una partida nueva y la llamada `IModSaveable.OnJoinedExistingGame()`. Se pueden eliminar los datos inactivos expresamente en los ajustes de guardado con `SaveService.PurgeDormantData()`. Los mods también conservan los registros de objetos y misiones que ya no pueden resolver.

## Propiedad del estado

El núcleo guarda el tiempo, la lámpara, las habilidades y la reserva de acciones, los escenarios completados, los cambios en el mapa del mundo y las marcas de historia. Los personajes, el inventario, las recetas, las misiones, la posición en el RPG, las estadísticas, el equipo, los reclutas y el historial de PNJ de fondo tienen ranuras propias. `map_battle` guarda el estado del encuentro entre comandos. `turn_battle_base` no guarda un combate activo. Las posiciones de los diálogos paralelos son temporales.

Si se retira una mecánica de la colección, su ranura se conserva. Esto no migra partidas anteriores al traslado de un subsistema fuera de `__core__`. Consulta [Versionado](versioning.md).

Un mod que cambie de nombre puede declarar `legacy_save_id` en `manifest.json` para reclamar un ID anterior. Ese ID debe estar ausente del conjunto actual y solo un mod activo puede reclamarlo.

## Contrato del mod

Implementa `IModSaveable`. El descubrimiento asigna una ranura a cada mod. El núcleo rellena `ModId`, `ModName` y `ModVersion`. El mod indica `MinCoreVersion`, `CustomData` opcional y `Data`. El DTO actual no incluye `IsRequired`. Versiona tus datos, contempla claves ausentes y limita la ranura al estado de tu mod.

`__core__` es una ranura reservada. Al cargar, se elige la escena con `CurrentSceneName` de la vista previa del núcleo. Los mods restauran su estado antes de reanudar la partida.

- [Modelo de datos](data-model.md) — paquete, ranuras, datos y campos de vista previa.
- [API de mods](api.md) — controladores, migraciones y métodos del navegador de partidas.
- [Versionado y compatibilidad](versioning.md) — comparación de versiones y ranuras inactivas.
