# Metadatos de eventos y mods

Usa `[SceneEvent]` para ejecutar código en la cadena de una escena lógica. El manifiesto fija la identidad, dependencias, bibliotecas e interfaz del mod.

## Clases de eventos de escena

Aplica `[SceneEvent]` a una clase que implemente `IExecutableEvent`. La clase base `ExecutableEvent` de `dialog_base` ya lo implementa. El argumento obligatorio es el nombre de escena. El evento se registra por el nombre completo del tipo, que otro evento puede usar en `After`.

```csharp
using Cthangover.Core.Scenes;
using Cthangover.Mods.Dialog;
using Cthangover.Mods.Dialog.Executable;

namespace ExampleMod
{
    [SceneEvent("home_kitchen", Priority = 5)]
    public partial class KitchenWelcome : ExecutableEvent
    {
        protected override void CreateDialog(DialogQueue dialog)
        {
            dialog.PText("Welcome to the kitchen.");
        }
    }
}
```

Un `Priority` menor se ejecuta antes y su valor inicial es 0. `After` nombra el ID de un evento que debe precederlo. `Condition` usa la gramática de condiciones de guion. `SceneManager` combina eventos C# y archivos `.scenario` en una cadena. Publica `scene_entered` antes de ponerla en cola. Para la salida, suscríbete a `scene_exited`.

Las entradas `ui` montan escenas de paneles o superposiciones en ranuras con nombre. Su prioridad ordena la ranura. El filtro `scene` limita la disponibilidad a una escena lógica.

## Campos del manifiesto e ID

Usa un `id` estable en `snake_case` minúscula. Son ejemplos `dialog_base` para un motor, `cooking` para una mecánica, `cthangover_game` para contenido de juego, `cthangover_murakami` para un capítulo, `town_pack` para recursos y `map_editor` para una herramienta. El juego que se inicia es una colección de paquetes.

```json
{
  "id": "example_mod",
  "name": "Example Mod",
  "version": "0.1.0",
  "depends": ["dialog_base>=0.1.0", "cthangover_game>=0.1.0"],
  "sources": ["src/**/*.cs"],
  "categories": ["gameplay", "RPG"]
}
```

| Campos | Función |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `legacy_save_id` | Identidad, nombre visible, versión, autor y resumen. `legacy_save_id` enlaza ID antiguos de ranuras de guardado. |
| `sources`, `gd_sources`, `references` | Patrones de C# y GDScript y referencias a ensamblados gestionados incluidos. |
| `depends`, `depends_native`, `conflicts_with` | Dependencias de mods, patrones de bibliotecas nativas e indicaciones de conflictos. |
| `test_sources`, `test_suites`, `fixture` | C# de pruebas, conjuntos y datos de prueba. |
| `integrations` | Mods virtuales que se montan con sus socios. |
| `ui`, `main_menu` | Paneles o superposiciones y entradas del menú principal. |
| `categories` | Agrupación y filtros del catálogo. |

## Dependencias y bibliotecas

El ID por sí solo permite cualquier versión. `>=`, `<=`, `>` y `<` comparan segmentos separados por puntos y rellenados con ceros. `=` compara la versión entera y `^` comprueba el prefijo requerido. Un `?` final permite que falte la dependencia. Si está seleccionada, se comprueba su versión. Se cargan primero las dependencias. `conflicts_with` informa al catálogo y la selección se resuelve aparte.

`depends_native` indica archivos `.dll`, `.so` o `.dylib` nativos. El cargador extrae los archivos de plataforma a `user://mod_cache/native/` e instala un resolutor P/Invoke. Puedes incluir ensamblados .NET en `dll/`. Se cargan antes de compilar `sources` y siguen el registro habitual. Usa `references` para bibliotecas gestionadas que usa el código fuente.

## Categorías del catálogo

`categories` es una lista de cadenas. El cliente recorta espacios, omite entradas vacías y agrupa duplicados sin distinguir mayúsculas, conservando la primera grafía y el orden. La primera es la principal. Una lista vacía muestra `other`. Los filtros incluyen categorías de mods instalados y catálogos.

El editor admite nombres libres y selección de categoría principal. Guardar categorías modifica el manifiesto local de desarrollo. Los paquetes instalados y archivos se muestran en modo lectura. Traduce con `mod_category/<nombre>` en `locale/`. También se prueba la clave en minúsculas. Una categoría sin traducción muestra la grafía del autor.

Un campo de categorías mal formado rechaza el manifiesto u omite el registro de catálogo. Keyserver admite hasta 32 cadenas de 64 caracteres Unicode cada una, sin caracteres de control.

- [Configuración y manifiestos](../configs/)
- [Orden de carga](../load-order/)
- [Envoltorios de interfaz](../wrappers/)
- [Bus de eventos](../events/)
