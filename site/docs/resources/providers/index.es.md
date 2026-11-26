# Proveedores de archivos — `IModFileProvider`

Un proveedor ofrece acceso a una raíz de almacenamiento con rutas relativas al mod. Los lectores de manifiestos, el compilador y los cargadores de recursos usan la misma interfaz. El núcleo admite proveedores de directorio, ZIP y 7z. `SubdirModFileProvider` limita el acceso a un subárbol de un proveedor existente.

| Miembro | Contrato |
| --- | --- |
| `Mod`, `RootPath` | Identificador del almacenamiento y ruta física si existe |
| `FileExists(path)` | Comprueba si hay un archivo en la ruta relativa |
| `ListFiles(directory)` | Enumera los hijos directos. Los directorios terminan en `/`; se omiten las entradas ocultas |
| `ReadFileText(path)`, `ReadFileBinary(path)` | Lee el archivo completo en UTF-8 o como bytes. Devuelve `null` si falta |
| `OpenStream(path)` | Abre un flujo que debe cerrar quien lo solicita. Un archivo comprimido puede admitir solo lectura hacia delante |
| `GetFileSystemPath(path)` | Devuelve la ruta física cuando existe. Los proveedores de archivos comprimidos devuelven `null` |
| `ResolveIncludePath(includePath, currentPath)` | Resuelve el archivo incluido respecto al archivo de origen |
| `Dispose()` | Libera el proveedor y cualquier archivo comprimido abierto |

Cierra los flujos antes de liberar el proveedor. Para archivos grandes, usa `OpenStream` si el consumidor admite flujos. Los proveedores de archivos comprimidos implementan `IModFileSequence.VisitFiles` para leer varios archivos en secuencia. Si un consumidor necesita una ruta física, debe tener en cuenta los archivos dentro de un paquete.
