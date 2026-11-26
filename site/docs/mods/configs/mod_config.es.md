# Configuración de mods — mod_config.json

`ModConfig` lee `res://config/mod_config.json` en ejecución. Configura la reutilización de ensamblados, el diagnóstico, los catálogos y la búsqueda de recursos.

## Ejemplo de configuración

```json
{
  "use_assembly_cache": true,
  "development_control": false,
  "development_discovery": null,
  "catalog_ignore_patterns": [".*", "bin", "obj"],
  "catalog_urls": [],
  "catalog_token_files": {},
  "run_mod_tests": false,
  "mod_test_exclude": [],
  "texture_extensions": [".png", ".jpg", ".jpeg"],
  "shader_extensions": [".gdshader", ".gdshaderinclude"],
  "texture_groups": ["ui", "backgrounds", "avatars", "icons", "items", "cards", "effects", "skills"],
  "cache": {
    "root": "user://mod_cache/",
    "max_sizes": {
      "avatars": 64, "backgrounds": 64, "items": 64, "ui/icons": 64,
      "ui": 64, "music": 64, "sounds": 64, "effects": 64,
      "actions": 128, "characters": 128, "recipes": 128
    }
  }
}
```

## Compilación, diagnóstico y pruebas

| Campo | Significado |
| --- | --- |
| `use_assembly_cache` | Reutiliza ensamblados coincidentes entre ejecuciones. El valor inicial es `true`. Con `false`, el proceso actual aún puede reutilizar un artefacto ya cargado. |
| `development_control` | Activa DebugHost local para el mismo usuario. Consulta [Argumentos de inicio](/docs/core/launch-arguments) para cambiarlo desde la línea de comandos. |
| `development_discovery` | Ruta del documento de descubrimiento. Usa `user://` o `res://`. Si el valor falta o está vacío, se omite la publicación. Una ruta no vacía pero inválida usa `res://dev_host.json`. La instalación en ejecución debe permitir escribir ahí. Consulta [DebugHost](/docs/core/debug-host). |
| `run_mod_tests` | Activa las pruebas unitarias de mods desde la configuración. El valor inicial es `false`. `--run-tests` activa el modo para una ejecución. |
| `mod_test_exclude` | ID de mods excluidos de las pruebas unitarias. |

## Fuentes del catálogo

| Campo | Significado |
| --- | --- |
| `catalog_ignore_patterns` | Patrones sobre los componentes de la ruta al calcular `install_sha256`. El código excluye por defecto nombres que empiezan por punto (`.*`). El archivo distribuido excluye además `bin` y `obj`. |
| `catalog_urls` | URL de catálogos JSON. Se fusionan por ID de mod, con los metadatos de la versión mayor y las descargas combinadas. |
| `catalog_token_files` | Asocia URL exactas con rutas a archivos de token. Consulta [Fuentes privadas](../catalog/). |

Al guardar por primera vez la lista de fuentes, el gestor crea `user://catalog_servers.json`. A partir de ahí, el perfil indica las URL activadas y rutas de tokens, incluso si se guarda una lista vacía.

## Recursos y cachés

| Campo | Significado |
| --- | --- |
| `texture_extensions` | Extensiones de archivos de textura. |
| `texture_groups` | Directorios de primer nivel que inspecciona `TextureResolver`. El archivo distribuido incluye `cards`, mientras que el código tiene `characters` en su lugar. |
| `shader_extensions` | Extensiones de sombreadores y archivos incluidos. |
| `audio_extensions` | La propiedad existe en JSON y el `ModConfig.Load` actual conserva el orden interno `.ogg`, `.wav`. |
| `cache.root` | Caché en disco para recursos como sombreadores extraídos e iconos. La caché de ensamblados tiene su propia ruta. |
| `cache.max_sizes` | Capacidad LRU por fábrica, en número de entradas. Los valores ausentes o negativos usan el valor de la fábrica. El diccionario del código es vacío. El ejemplo muestra los valores distribuidos. |

`TextureResolver` usa los archivos de los proveedores de mods, tanto en carpetas como en paquetes comprimidos. Las fábricas cargan los archivos con sus propias cachés. Consulta [Proveedores de recursos](/docs/resources/providers/).
