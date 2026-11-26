# Recursos e infraestructura de mods extensible

El núcleo separa el descubrimiento del acceso a los archivos. Un escáner encuentra entradas en una fuente, un cargador abre cada entrada y un proveedor expone sus archivos al resto del núcleo.

```text
ModBootPipeline → IModScanner → IModLoader → IModFileProvider → ModRegistry
```

| Capa | Contrato | Incluido en el núcleo |
|---|---|---|
| [Escáneres](scanners/) | `IModScanner` | Directorio de usuario y directorios del juego |
| [Cargadores](loaders/) | `IModLoader` | Directorios, ZIP y 7z |
| [Proveedores](providers/) | `IModFileProvider` | Acceso a directorios y archivos comprimidos, con una vista de subdirectorios |
| [Registro de descubrimiento](discovery-registry/) | `ModDiscoveryRegistry` | Registro y búsqueda de estrategias |

## Cómo se determina la prioridad

`ModDiscoveryRegistry.FindLoader` prueba primero el último cargador registrado que acepta la entrada. Esto determina cómo se abre. Cuando dos entradas tienen el mismo ID, se usa la prioridad de la fuente. Gana el número menor. Si coinciden las prioridades, gana la versión más reciente. Si también coincide la versión, se conserva la primera entrada.

El proceso comprueba que cada entrada tenga un `manifest.json` legible. Si un manifiesto válido omite `id`, puede obtenerlo del nombre de la entrada. Los manifiestos inválidos y los candidatos descartados o reemplazados se registran en `MODS_REGISTRY`.
