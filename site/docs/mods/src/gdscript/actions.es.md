# Acciones de escenario

Implementa `get_name()` y `run(ctx)` en un script seleccionado por `gd_sources`. El cargador registra la acción con el nombre no vacío que devuelve el script. Cuando el escenario llama a la acción, `run(ctx)` recibe un `GDActionContext`.

## Acción mínima

Guarda el script como `scripts/greet.gd`.

```gdscript
extends RefCounted

func get_name():
    return "my.hello"

func run(ctx):
    ctx.Log("EVENT", "Hello from GDScript!")
```

Llámalo desde un archivo `.scenario`.

```scenario
action my.hello
```

## Acción con parámetros

```gdscript
extends RefCounted

func get_name():
    return "my.announce"

func run(ctx):
    var name = ctx.GetParam("name")
    var count = ctx.GetParam("count")
    if not name:
        name = "Unknown"
    if not count:
        count = "1"
    ctx.Log("EVENT", "Announcing: " + name + " x" + count)
```

```scenario
action my.announce name=Marao count=3
```

## Contexto de la acción

| Miembro | Tipo | Descripción |
| --- | --- | --- |
| `GetParam(name)` | `string` | Leer una variable del escenario, incluido un parámetro `key=value`. Trata los valores vacíos y ausentes como no definidos. |
| `Log(category, msg)` | `void` | Escribir un mensaje de depuración. |
| `LogWarning(category, msg)` | `void` | Escribir un aviso. |
| `Quests` | `GDQuestService` | Consultar misiones y actualizar su estado, progreso y etiquetas. |
| `Character` | `GDCharacterService` | Modificar el grupo y desbloquear habilidades. |
| `Lighting` | `GDLightingService` | Controlar la iluminación y el uso del tiempo del juego. |
| `Scene` | `GDSceneNodeService` | Instanciar y eliminar nodos de la escena. |
| `Inventory` | `GDInventoryService` | Consultar y modificar el inventario. |
| `ModRegistry` | `GDModRegistryService` | Consultar los mods cargados. |
| `PublishEvent(key, data)` | `void` | Enviar un evento al bus global. Consulta [Eventos](../../events/). |

## Métodos de los servicios

### GDQuestService

| Método | Descripción |
| --- | --- |
| `Exists(id)` | Comprobar si la misión está registrada. |
| `SetStatus(id, status)` | Establecer el estado de la misión, por ejemplo `"Progress"` o `"End"`. |
| `SetDataStatus(id, level)` | Establecer el valor numérico del progreso. |
| `AddTag(id, tag)` | Añadir una etiqueta para las condiciones del escenario. |
| `RemoveTag(id, tag)` | Eliminar una etiqueta. |
| `SendNotification(id)` | Mostrar un aviso de actualización de misión. |

```gdscript
func run(ctx):
    var qid = ctx.GetParam("quest_id")
    if ctx.Quests.Exists(qid):
        ctx.Quests.SetStatus(qid, "Progress")
        ctx.Quests.AddTag(qid, "started_by_gd")
        ctx.Quests.SendNotification(qid)
```

### GDCharacterService

| Método | Descripción |
| --- | --- |
| `AddToParty(type)` | Añadir un personaje al grupo del jugador. |
| `SendNotification(type)` | Mostrar un aviso de nuevo integrante. |
| `AddSkill(id)` | Desbloquear una habilidad por ID. |

### GDLightingService

| Método | Descripción |
| --- | --- |
| `ClearDepthMap()` | Restablecer los mapas de profundidad y albedo de la iluminación. |
| `SetUseTime(useTime)` | Activar o desactivar la iluminación según la hora. |

### GDSceneNodeService

| Método | Descripción |
| --- | --- |
| `Instantiate(scenePath, nodeName)` | Cargar un PackedScene y añadir un nodo con nombre al árbol de la escena. |
| `Remove(nodeName)` | Retirar y liberar el nodo con ese nombre. |

### GDInventoryService

| Método | Descripción |
| --- | --- |
| `HasItem(id)` | Comprobar si el inventario contiene el objeto. |
| `CheckCount(id)` | Devolver el total de unidades del objeto en todas las ranuras. |
| `Add(id, count)` | Añadir objetos. La cantidad predeterminada es 1. |
| `Remove(id, count)` | Quitar objetos. Devuelve `true` si se completa. La cantidad predeterminada es 1. |

El servicio de inventario también ofrece `HasItemByItem(item)`, `CheckCountByItem(item)`, `AddByItem(item, count)` y `RemoveByItem(item, count)` para objetos [GDItem](items.md).

### GDModRegistryService

| Método | Descripción |
| --- | --- |
| `IsLoaded(modId)` | Comprobar si un mod está cargado. |
| `GetOrderedModIds()` | Devolver los ID de los mods en orden de carga. |

## Ejemplo completo de acción

```gdscript
extends RefCounted

func get_name():
    return "my.quest_and_char"

func run(ctx):
    var quest = ctx.GetParam("quest_id")
    var hero = ctx.GetParam("hero")

    ctx.Quests.SetStatus(quest, "Progress")
    ctx.Quests.AddTag(quest, "gds_managed")
    ctx.Quests.SendNotification(quest)

    ctx.Character.AddToParty(hero)
    ctx.Character.SendNotification(hero)

    if ctx.ModRegistry.IsLoaded("cthangover_game"):
        ctx.Log("EVENT", "cthangover_game is loaded")
```
