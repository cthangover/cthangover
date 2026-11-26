# Combates por turnos

`turn_battle_base` ofrece la escena de combate, efectos de estado, recompensas y puntos de extensión. Un núcleo aporta las reglas. Cthangover selecciona `card_battle` y RPG Plus selecciona `ff_battle` mediante el ajuste de colección `battle.core`.

## Iniciar un combate

Usa `battle.set_core` antes de `battle.init` para elegir un núcleo cargado. El ID distingue mayúsculas. Sin selección explícita se usa `battle.core` y luego el primer núcleo registrado. Configura primero el fondo si quieres capturarlo para el combate. `scene` es la escena de retorno y `enemies` es una lista de ID de personajes separados por comas.

```scenario
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_1
switch_scene Battle
end
```

`battle.init` guarda una solicitud `BattleData`. `switch_scene Battle` carga `scenes/battle/battle.tscn`, que llama a `Init` y `Start`. `quest_id` y `new_tag` son opcionales. La integración de misiones aplica la etiqueta al ganar. En un mapa RPG, `rpg.battle` se encarga de la transición y de guardar la celda de retorno.

## Núcleos y acciones

Un mod C# que dependa de `turn_battle_base` puede implementar `IBattleCore`. El consumidor del ensamblado lo registra por `Id`. Implementa `Init(playerChars, enemyChars, ctx)` para preparar el combate, `Start()` para el ciclo y `ActionProvider` para los ejecutores del núcleo.

`IBattleContext` expone `RootNode`, `ApplyDamage`, `ScheduleAnimation`, `EndTurn` y `EndBattle`. La implementación común del daño aplica `max(0, rawDamage - defence)`. El núcleo puede definir su lógica de turnos y animaciones. `StatusEffectService.Of(character)` proporciona la cola del personaje.

`IActionExecutor.ActionId` coincide con el ID de acción. `ActionExecutorHub` busca primero en el proveedor activo y luego en el registro global. `Execute(action, user, target)` devuelve `ChangedAttributes` con cambios y éxito. Si no hay ejecutor, devuelve `Result = false`. GDScript puede registrar un ejecutor con `get_action_id()` y `execute(action, user, target)`.

## Recompensas de victoria

`WingroundListenerConsumer` registra implementaciones de `IWingroundListener`. La pantalla de victoria comparte `WingroundContext` entre `OnBeforeExpAward` antes de conceder experiencia, `OnAfterLootGenerated` antes de entregar botín y `OnBeforeShow` antes del informe. Modifica `PlayerExpGained` o `GeneratedLoot` en la fase correspondiente. `DefeatedEnemies` y `BattleData` dan contexto. Los errores de un manejador se registran.

Un oyente GDScript declara `get_winground_listener_id()` y puede ofrecer `on_winground_before_exp`, `on_winground_after_loot` o `on_winground_before_show`. El puente pasa un diccionario. Copia los cambios en `exp_gained` y `generated_loot`, mientras que `defeated_enemies` es una instantánea.

```gdscript
extends RefCounted

func get_winground_listener_id() -> String:
    return "my_mod.double_exp"

func on_winground_before_exp(ctx) -> void:
    for id in ctx["exp_gained"]:
        ctx["exp_gained"][id] *= 2
```

## Presentación y batallas en el mapa

Los botones x1, x4 y x8 cambian `Engine.TimeScale` y guardan la preferencia. Al salir del combate se restablece x1. Un núcleo que programa `IBattleAnimation` puede reproducirla con `IBattleAnimationPlayer` de `AnimationRegistry` y avanzar desde la llamada de finalización.

Para encuentros por turnos en el mapa 2D actual, `map_battle` ofrece `action map_battle.start id=<encounter>`. Usa el encuentro definido en ese mapa. La escena de prueba usa `map_battle_practice`.

- [Efectos de estado](../status_effects/)
- [Fórmulas de combate](../stats/)
- [Mapas RPG y encuentros](../rpg/)
- [Extensiones de combate en GDScript](../src/gdscript/battle.md)
