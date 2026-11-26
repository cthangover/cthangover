# Acciones de escenario

`action` invoca mecánicas desde un escenario. El núcleo y los mods activos aportan acciones. En C# se implementa `IScenarioAction`. En GDScript se usan `get_name()` y `run(ctx)`.

## Llamar a una acción

```scenario
action namespace.action_name param1=value1 param2=value2
```

Escribe `key=value` sin espacios alrededor de `=`. El comando deja los argumentos con nombre como variables de diálogo, que la acción lee con `GetParam`. El DSL reserva `name` y `key`. Si la acción espera uno de ellos, asigna la variable por separado. Una acción ausente o una excepción se registra y el escenario continúa.

## Preparar un combate

```scenario
background "town/meetingmurakami/00031-3535505844"
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

`turn_battle_base` proporciona estas acciones. Configura el fondo primero. `battle.set_core` elige un núcleo cargado por ID exacto, como `card_battle` o `ff_battle`. `battle.init` prepara el encuentro y `switch_scene Battle` entra en él. `scene` indica adónde se vuelve y `enemies` enumera los ID enemigos separados por comas.

`quest_id` y `new_tag` son opcionales. Con la integración de misiones, la etiqueta se añade al ganar.

## Acciones comunes

| Acción | Variables de diálogo | Uso |
| --- | --- | --- |
| `party.add` | `id` | Añadir una plantilla de personaje al grupo. |
| `character.send_notification` | `type` | Mostrar un aviso de nuevo integrante. |
| `character.add_skill` | `skill_id` | Conceder una habilidad y, si tiene `GrantsAction`, añadir la carta a la reserva de acciones. |
| `quest.set_status` | `quest_id`, `status` | Establecer el estado. Usa `NotStarted`, `Progress` o `End`. Las mayúsculas son indiferentes. |
| `quest.set_data_status` | `quest_id`, `level` | Establecer el progreso numérico. |
| `quest.add_tag` | `quest_id`, `tag` | Añadir una etiqueta de misión. |
| `quest.remove_tag` | `quest_id`, `tag` | Quitar una etiqueta de misión. |
| `quest.send_notification` | `quest_id` | Mostrar un aviso de misión actualizada. |
| `scene.instantiate` | `path`, `name` | Instanciar un `PackedScene` de Godot como nodo con nombre. |
| `scene.remove_object` | `name` | Eliminar un nodo con nombre. |
| `ui.toggle_panel` | `name` | Alternar un `Control` por nombre o una entrada `ui` por ID. Consulta el ejemplo de Cooking. |
| `lighting.clear_map` | — | Limpiar los mapas de profundidad y albedo de la iluminación. |
| `map.open_zone` / `map.close_zone` | `zone_id` | Permitir o bloquear el viaje a una zona del mapa. |
| `map.show_zone` / `map.hide_zone` | `zone_id` | Mostrar u ocultar una zona del mapa. Los cambios se guardan. |

```scenario
set name cooking_workbench
action ui.toggle_panel
```

Cooking también ofrece `action toggle_cooking_workbench`. El [catálogo de parámetros](catalog.md) incluye todos los esquemas.

## Escribir una acción

El consumidor de ensamblados registra las acciones C# automáticamente. Una integración explícita puede llamar a `ScenarioActionFactory.Instance.RegisterAssembly(assembly, modId)`. Si dos acciones tienen el mismo nombre, gana el mod que carga después, aunque la otra acción GDScript se registre más tarde. Usa un prefijo propio para nombres nuevos.

`IActionContext` ofrece servicios y registro. `GetParam` devuelve texto, así que convierte los números y contempla argumentos ausentes. Declara las fuentes C# en `manifest.json`. Para scripts usa `gd_sources` y consulta el [contexto de acción GDScript](../../../src/gdscript/actions.md).

```csharp
using Cthangover.Core.Actions;

public class TreasureAction : IScenarioAction
{
    public string Name => "my_mod.treasure";

    public void Run(IActionContext ctx)
    {
        var itemId = ctx.GetParam("item");
        if (string.IsNullOrEmpty(itemId) ||
            !int.TryParse(ctx.GetParam("count"), out var count) || count <= 0)
            return;

        ctx.Inventory.Add(itemId, count);
    }
}
```

```scenario
action my_mod.treasure item=food/ration count=5
```
