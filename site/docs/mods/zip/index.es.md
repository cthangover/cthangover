# Empaquetar mods en ZIP

Distribuye el mod como archivo `.zip`. Durante el desarrollo usa una carpeta para editar archivos por separado y recargar el mod desde el juego.

## Estructura del archivo

Coloca `manifest.json` y los directorios del mod en la raíz del ZIP. Declara un `id` estable en el manifiesto. En su ausencia, `ZipModLoader` deriva el ID del nombre del archivo, por lo que cambiar su nombre puede cambiar el ID del mod.

```filestree
my_mod.zip/
├── manifest.json
├── src/
│   └── MyCode.cs
├── scenarios/
│   └── my_scene.scenario
├── items/
│   └── rations.json
├── backgrounds/
│   └── my_bg.png
└── locale/
    └── en.properties
```

## Crear el ZIP

Ejecuta este comando desde el directorio que contiene la carpeta del mod. Empaqueta directamente el contenido de `my_mod/`.

```bash
(cd my_mod && zip -r ../my_mod_v0.1.0.zip .)
```

Si usas Python, pasa la carpeta del mod como raíz del archivo.

```python
import shutil

shutil.make_archive("my_mod_v0.1.0", "zip", root_dir="my_mod")
```

## Descubrimiento y carga

`UserDataModScanner` y `GameDirModScanner` encuentran archivos comprimidos y carpetas en las raíces de mods. `ZipModLoader` reconoce los archivos `.zip` y `ZipModFileProvider` indexa las rutas respetando mayúsculas y minúsculas. Las entradas se leen bajo demanda. El núcleo sigue el mismo proceso que con las carpetas para leer el manifiesto, buscar recursos y compilar el código. Consulta [Cargadores de recursos](../../resources/loaders/).

## Probar el mod empaquetado

Pon el ZIP en `mods/`, mueve la carpeta original fuera de las raíces que se examinan, inicia el juego y consulta el registro. Hay un ZIP de ejemplo en `tests/fixtures/mods/test_mod.zip`.

Si varios candidatos tienen el mismo ID, `ModDiscoveryService` compara primero la prioridad de la raíz. A igual prioridad, gana la `version` más alta. Si también coincide la versión, gana el primero que se haya encontrado. El formato del paquete no influye en esta elección.

## Versión del manifiesto

Usa una versión como `1.2.0` para identificar las publicaciones y permitir que el cargador compare mods con el mismo ID.

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "1.2.0",
  "author": "you",
  "description": "..."
}
```

## Recursos dentro del ZIP

Tras hacer cambios, vuelve a empaquetar el mod y reinicia el juego para probarlo. Usa carpetas durante el desarrollo y para la recarga de archivos sueltos. `GetFileSystemPath()` devuelve `null` para las entradas del ZIP. Los resolutores que necesitan rutas de disco, como el de sombreadores, pueden extraer esos recursos en la caché de mods. Indexar archivos con muchas entradas consume más tiempo y memoria.
