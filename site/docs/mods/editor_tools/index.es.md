# Herramientas de desarrollo

Un mod puede registrar un editor y abrirlo desde el menú Herramientas del juego. `dev_tools` agrupa las herramientas de creación y `editor_tools` mantiene compatibilidad con las siete originales. `tools_base` aporta formularios y servicios de archivos. `scenario_tools_base` aporta archivos, sintaxis y grafos de guion.

## Registrar una herramienta

Implementa `IToolProvider` con un `Id` único, `LocaleKey` traducible y `CreateWindow()` que devuelva un `Window` de Godot. Implementa `IToolBoxButton` con `ToolId` igual al ID, `LocaleKey` para el texto y `IsVisible()` para la visibilidad. También se declara `IconPath`. El menú actual usa entradas de texto y un icono común.

Los consumidores detectan proveedores y botones al cargar el mod y los retiran al descargarlo. `ToolFactory.Instance.Get(id)` busca un proveedor y `GetAll()` los lista. `ToolBoxButtonFactory.GetVisible()` proporciona los visibles, que `ToolBox` ordena por traducción. La selección abre `ToolWindow.ShowWindow(...)`. Los paneles del manifiesto, como Scenario Studio, tienen sus propios botones.

## Ventanas y borradores

`ToolWindow` amplía `Window` con barra de título arrastrable, controles de tamaño, maximizar y cerrar. Ofrece `CreateFillContainer()`, `CreateToolbar()` y `CreateSidebar(...)`. `SetDirty()` y `MarkClean()` marcan cambios pendientes. Al cerrar pregunta por los cambios sin guardar. Sobrescribe `Cleanup()` para liberar recursos al salir del árbol.

Una herramienta con documento puede implementar `IToolDraftState` para capturar un borrador JSON y restaurarlo al reemplazar una ventana. Usa el directorio de caché para adjuntos y guarda valores sin referencias vivas al editor. Debug Host describe ese flujo.

## Qué herramienta usar

| Mod | Uso |
|---|---|
| `scenario_editor` | Escribir .scenario y grafos, editar cabeceras y reproducir guiones. Detener vuelve a la ruta anterior salvo que el guion de prueba ya haya cambiado de escena. |
| `scene_editor` | Editar escenas lógicas, fondos, ambiente y guiones asociados. |
| `scenario_studio` | Pausar, avanzar, poner puntos de interrupción, retroceder y editar diálogos activos. Background gestiona conversaciones simultáneas de NPC. |
| `scene_builder` | Inspeccionar y editar nodos de Godot con vista previa en vivo. |
| `light_editor`, `interactive_editor`, `map_editor` | Editar luces, zonas interactivas y zonas de viaje. |
| `items_editor`, `characters_editor` | Editar objetos y personajes, traducciones, imágenes y datos de juego. |
| `rpg_editor`, `rpg_object_editor` | Pintar cuadrículas, colisiones y efectos, colocar objetos, editar eventos y probar desde una celda. El editor de objetos modifica partes, estados y variantes. |
| `map2d_editor`, `fog2d_editor`, `map_battle_editor` | Crear mapas de terreno preparado, perfiles de niebla y encuentros por turnos en el mapa. |
| `schema_tools` | Editar entidades con esquemas y componer líneas de guion comprobadas. |
| `locale_editor`, `effects_editor` | Completar traducciones y previsualizar efectos ambientales. |
| `catalog_export` | Construir metadatos de catálogo y paquetes instalables. |

## Editar y guardar

Elige un mod editable y guarda la entidad o escena modificada. Los editores de objetos y personajes guardan cambios sobre dependencias como parches mínimos en el mod elegido. Restablecer un campo recupera el valor de su dueño. Conservan campos ajenos al formulario y guardan nombres en archivos de localización. El editor de personajes puede añadir órdenes de incorporación al grupo tras un guion compartido, y el de objetos puede delegar la colocación de recogibles al editor RPG instalado.

- [Crear una herramienta](tutorial.md)
- [Mapas RPG](../rpg/)
- [Eventos del mapa](../rpg/events.md)
- [Esquemas](../schemas/)
- [Guiones de fondo](../scenes/scenarios/background.md)
- [Debug Host](../../core/debug-host.md)
