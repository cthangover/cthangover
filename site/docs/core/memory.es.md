# Memoria y cachés

`ModMemoryService.Shared` informa de las métricas del montón de .NET de todo el proceso y de los almacenes registrados explícitamente por nombre. Cada almacén pertenece a una generación de carga. Los almacenes del núcleo usan el ID `__core__`. El registro conserva referencias débiles y elimina el ámbito al descargarlo. Cada propietario conserva sus referencias fuertes, invalida sus datos y libera los recursos que posee.

| API | Uso |
|---|---|
| `IStorageMetrics` | Métricas de recuento y estimaciones opcionales de coste. `ReadPreview` permite presentar las entradas como texto independiente |
| `ICache` | Amplía las métricas con `Clear()` para datos que se pueden reconstruir |
| `ModMemoryScope`: `CreateList`, `CreateHashSet`, `CreateDictionary` | Registra colecciones observables para conservar datos |
| `ModMemoryScope`: `CreateCache` | Registra una caché de diccionario con aciertos y fallos. El propietario decide cuándo invalidarla o vaciarla |
| `BoundedCache<TKey, TValue>` | Limita la caché por número de entradas y descarta primero la usada menos recientemente. Una función opcional permite liberar los recursos propios |
| `Track`, `Untrack` | Registra o retira un almacén personalizado o adaptador que implementa `IStorageMetrics` |

Usa `ModMemoryService.Shared.For(assembly)` para obtener el ámbito de un ensamblado cargado por el sistema de mods. En herramientas autónomas o pruebas en las que el ensamblado pueda carecer de ámbito, usa `TryFor(assembly)`. Una caché acotada o colección personalizada puede publicar métricas registrándose con `Track`.

## Consultar mediante DebugHost

```json
{"command":"memory.stats","mod":"__core__","offset":0,"limit":20}
```

Sin `mod`, `memory.stats` lista almacenes de todos los propietarios. `managed_heap_process` abarca todo el montón administrado incluso si se filtran los almacenes por propietario. Los bytes de cada almacén son estimaciones propias. Una colección .NET sin registrar solo figura en el total del proceso. El propietario debe estimar el uso nativo o de GPU, y el total del montón abarca solo memoria administrada.

```json
{"command":"memory.inspect","mod":"__core__","name":"<name from memory.stats>","limit":10}
```

Usa `next_offset` para paginar y el `generation` de `memory.stats` para consultar una generación concreta. Cada página admite hasta 100 entradas. `entries: null` significa que el almacén no ofrece vista previa. La vista previa tiene un límite y puede truncarse. Estos comandos son de solo lectura y usan las métricas y la representación del propio almacén.
