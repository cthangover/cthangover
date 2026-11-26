# Registro de descubrimiento — `ModDiscoveryRegistry`

El registro encuentra implementaciones concretas de `IModScanner` e `IModLoader` por reflexión. `Initialize()` examina las clases de los ensamblados disponibles y admite llamadas repetidas. El ciclo de vida de los ensamblados añade las contribuciones nuevas con `RegisterAssembly(assembly)` y las retira con `UnregisterAssembly(assembly)`.

| API | Comportamiento |
| --- | --- |
| `Scanners`, `Loaders` | Devuelve instantáneas seguras para subprocesos en orden de registro |
| `FindScanner(url)`, `FindLoader(url)` | Recorre la instantánea correspondiente en orden inverso al de registro. Devuelve la primera estrategia cuyo `IsCanProvide` acepta la URL, o `null` |
| `RegisterAssembly(assembly)` | Descubre los escáneres y cargadores del ensamblado |
| `UnregisterAssembly(assembly)` | Retira las estrategias de ese ensamblado |

## Búsqueda durante el arranque

`ModBootPipeline.PreparePaths` obtiene las raíces y conserva una referencia al escáner que proporcionó cada una. El arranque usa ese escáner para su raíz y llama a `FindLoader` para cada entrada. Las estrategias registradas más tarde aparecen en búsquedas posteriores. El conjunto de raíces de arranque queda fijado durante la preparación de las rutas.

El orden de los cargadores determina cómo se abre una entrada. La prioridad de la fuente y la versión determinan el candidato que conserva un ID compartido. Consulta [Recursos](/docs/resources/) para ver las reglas.
