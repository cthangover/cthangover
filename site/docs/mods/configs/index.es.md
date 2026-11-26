# Manifiesto de mod — manifest.json

Cada mod necesita `manifest.json` en su raíz. Define identidad, dependencias, fuentes, pruebas, integraciones y puntos de entrada. Puedes incluir el mod en una colección o usar `--with-mods=my_first_mod` para una ejecución. El juego descubre recursos en directorios convencionales aunque el mod no tenga código.

## Mod mínimo

Guarda el ejemplo como `mods/my_first_mod/manifest.json`.

```json
{
  "id": "my_first_mod",
  "name": "My First Mod",
  "version": "0.1.0"
}
```

## Referencia de campos

| Campo | Significado |
| --- | --- |
| `id` | ID estable para dependencias y catálogo. Si falta, se usa el nombre de carpeta o archivo comprimido. |
| `name`, `author`, `description` | Nombre visible, autor y descripción. Las claves de catálogo se describen en [Localización](../locale/). |
| `version` | Versión para comparaciones, compatibilidad de guardados y selección entre ID duplicados. |
| `legacy_save_id` | ID anterior del dueño de un guardado tras un cambio de nombre. Consulta [Compatibilidad de guardados](../save/versioning.md). |
| `categories` | Lista de cadenas, con la categoría principal primero. Se recortan espacios y se eliminan duplicados sin distinguir mayúsculas, conservando la primera grafía. Vacío significa `other`. Traduce con `mod_category/<name>`. Consulta [Catálogo](../catalog/). |
| `sources` | Patrones de fuentes C# para Roslyn. |
| `gd_sources` | Patrones de fuentes GDScript para Godot. Consulta [GDScript en mods](../src/gdscript/). |
| `references` | DLL administradas, por ejemplo `lib/*.dll`. Se usan en compilación en ejecución y en proyectos IDE generados. El antiguo directorio `dll/` sigue siendo implícito. |
| `depends_native` | Patrones de bibliotecas nativas (`.dll`, `.so`, `.dylib`) para `ModNativeLoader`. |
| `depends` | ID de dependencias con comparación de versión opcional y posible sufijo `?`. Consulta [Orden de carga](../load-order/). |
| `conflicts_with` | ID incompatibles mostrados en los detalles y el catálogo. El motor no impone esta lista al cargar. |
| `ui` | Paneles y capas en puntos del contenedor. Consulta [Contenedores de interfaz](../wrappers/). |
| `main_menu` | Botones del menú de inicio que abren escenas de mods. Los recoge `MenuRegistry`. |
| `integrations` | Integraciones condicionales con `id`, `with` y `path` opcional. Consulta [Integraciones](../src/integrations.md). |
| `test_sources` | Fuentes C# de pruebas compiladas aparte en el modo de pruebas de mods. |
| `test_suites` | Mods virtuales optativos. Cada entrada lleva `id`, `path` opcional y prefijos `activate`. |
| `fixture` | Un fixture de pruebas requiere selección explícita, por ejemplo `--with-mods=<id>`. Consulta [Pruebas](../testing/). |

## Fuentes de C# y GDScript

La compilación C# recorre directorios de forma recursiva. `src/*.cs` y `src/**/*.cs` incluyen archivos `.cs` anidados. Si ningún patrón coincide, se buscan archivos `.cs` visibles en todo el mod. Guarda las pruebas fuera de las fuentes normales y verifica que los patrones de producción coincidan. Sin `sources` no se inicia la compilación. `scripts/*.gd` también incluye subdirectorios.

## Dependencias y eventos de escena

El núcleo ordena los mods seleccionados por dependencias. `ui_base>=0.1.0` requiere esa versión o posterior. `stats_base?` es opcional. La compilación C# ve las dependencias declaradas y sus dependencias. No se admiten ciclos. `cthangover_game` es contenido y se carga al seleccionarlo o requerirlo.

Usa una cabecera `.scenario` o una clase C# con `[SceneEvent]` para eventos de escena. Suscríbete al [bus de eventos](../events/) para eventos globales de entrada y salida. Para adjuntar interfaz, indica `scene` y `slot` en `ui`. Consulta [Escenas](../scenes/), [Escenarios](../scenes/scenarios/) y [Metadatos de eventos](../metadata/).

## Ejemplo de Cooking

Este fragmento de `mods/cooking/manifest.json` muestra dos capas para `home_kitchen`. El banco de cocina se crea una vez y empieza oculto. El panel de raciones se crea al entrar y se muestra de inmediato.

```json
{
  "id": "cooking",
  "depends": [
    "cthangover_game>=0.1.0",
    "ui_base>=0.1.0",
    "items_base>=0.1.0",
    "time_base>=0.1.0",
    "crafting>=0.1.0"
  ],
  "ui": [
    {
      "id": "cooking_workbench",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "ModLastPanel",
      "scene_path": "scenes/cooking_panel.tscn",
      "once": true,
      "show_on_start": false,
      "priority": 10
    },
    {
      "id": "ration_stats",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "Lastground",
      "scene_path": "scenes/ration_statistics_panel.tscn",
      "once": false,
      "show_on_start": true,
      "priority": 20
    }
  ]
}
```

## Suites de pruebas

Pon un `manifest.json` normal en `test_suites/<id>/` o en `path`. Con un prefijo de activación o `--with-test-suites`, se monta como `<host>__<id>`. La suite depende implícitamente del mod anfitrión y puede declarar más dependencias. Los controladores y datos de prueba quedan fuera de ejecuciones normales y de `--all-mods`.

Por ejemplo, el manifiesto de `interactive_base` activa `interactives` con `--itest=interactives`.

```json
{
  "test_suites": [
    {
      "id": "interactives",
      "activate": [
        "--itest=interactives"
      ]
    }
  ]
}
```
