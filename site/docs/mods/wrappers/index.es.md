# Paneles, capas y plantillas de interfaz

Declara la interfaz en `ui` de `manifest.json`. `UiHost` construye una escena `.tscn` con raíz `Control`. Un `panel` tiene botón en la barra. Un `overlay` puede aparecer al entrar en una escena o activarse desde código o una acción.

## Ejemplos de panel y capas

El panel es de `mods/map_base/manifest.json`. El botón usa icono y texto de ayuda localizado. Consulta [Mapa y zonas de viaje](../map/).

```json
{
  "ui": [
    {
      "id": "map",
      "kind": "panel",
      "slot": "ModBeforeUIPanel",
      "scene_path": "scenes/ui/map_widget.tscn",
      "button": {
        "icon": "map",
        "locale": "ui/map/title",
        "index": 10
      },
      "priority": 10
    }
  ]
}
```

Las capas proceden de `mods/cooking/manifest.json`. El banco se conserva tras el primer uso y empieza oculto. El panel de raciones se abre al entrar en la cocina y se destruye al salir.

```json
{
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

## Campos

| Campo | Significado |
| --- | --- |
| `id` | Usa un ID único en la colección activa. Sirve para buscar y conservar la instancia. |
| `kind` | `panel` para un botón de barra. `overlay` para un elemento sin botón. |
| `scene` | ID opcional de escena lógica. El elemento se muestra en esa escena y se oculta o libera al salir. |
| `slot` | Nombre del anclaje, obligatorio. Las capas transitorias se añaden a este nodo. Los paneles y capas `once` usan una capa persistente. |
| `scene_path` | Ruta relativa al mod de una escena `.tscn` con raíz `Control`. Consulta [TSCN en ejecución](../scenes/tscn-runtime/). |
| `once` | Conserva una capa en el host actual. Con `false`, una capa ligada a escena se libera al salir. Los paneles siempre se conservan. |
| `show_on_start` | Muestra la capa al entrar en su escena, o al preparar la interfaz si no tiene escena asignada. |
| `priority` | Orden interno del mod. Predeterminado 10, con ID para desempatar. |
| `button` | Obligatorio en paneles y prohibido en capas. Indica `icon`, `locale` e `index` opcional. Se ordena por índice, orden de mod e ID. |

`UiRegistry` registra y omite las declaraciones inválidas. Para alternar `cooking_workbench` desde un escenario, asigna primero la variable `name`. Consulta [Acciones](../scenes/scenarios/actions/).

```scenario
set name cooking_workbench
action ui.toggle_panel
```

## Eventos de escena

Añade un `.scenario` o una clase C# con `[SceneEvent]` para la cola. Suscríbete al [bus de eventos](../events/) para recibir eventos de ciclo de vida. Consulta [Escenas](../scenes/) y [Metadatos de eventos](../metadata/).

## Archivos antiguos `.wrappertmpl`

`WrapperTemplateResolver` lee `wrappers/` de cada mod de forma recursiva. `WrapperTemplates.Collect()` devuelve `ModId`, `Name` como nombre sin extensión y `Content` como texto original. Un mod puede consumir los registros. La antigua propiedad `subscriptions` ya no vincula plantillas a escenas.

## Construir un widget en C#

Hereda de `Cthangover.Mods.Interface.Base.Lists.ModWidget` de `ui_base` y sobrescribe `Construct()`. `UiHost` llama a `EnsureConstructed()` en `IUiLazyConstruct`. Si creas el control, llama antes de mostrarlo. El control evita la construcción repetida y llama a `Destruct()` al salir del árbol si se construyó.

```csharp
using Cthangover.Mods.Interface.Base.Lists;
using Godot;

public partial class MyPanel : ModWidget
{
    protected override void Construct()
    {
        AddChild(new Label { Text = "Hello from mod!" });
    }
}
```
