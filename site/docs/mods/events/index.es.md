# Bus de eventos

`ModEventBus` permite a los mods cargados publicar eventos y suscribirse a cambios del juego. C# usa subclases de `ModEvent`. Los scripts usan claves de texto y diccionarios. La capa de texto la proporciona el autoload de Godot.

## Suscripciones en C#

```csharp
using Cthangover.Core.Events;
using Cthangover.Core.Utils;

ModEventBus.Subscribe<SceneEnteredEvent>(e =>
{
    GameLogger.Log("MY_MOD", $"Entered {e.SceneName}");
}, priority: 0, modId: "my_mod");
```

Llama a `ModEventBus.Subscribe<T>(handler, priority, modId)` y conserva el delegado para poder cancelar la suscripción. En un `[LifecycleEvent]`, los números de prioridad menores van primero. Los empates y eventos tipados ordinarios mantienen el orden de suscripción. Los controladores se ejecutan de forma síncrona en el hilo emisor. Las excepciones se registran en `EVENT_BUS` y el resto continúa.

Indica el ID del mod para que `ClearForMod(modId)` pueda quitar sus suscripciones al descargarlo. La descarga del ensamblado también retira suscripciones tipadas de su código. `Unsubscribe<T>(handler)` retira una suscripción concreta.

## GDScript y eventos propios

`Publish` tipado llama primero a C#. En el hilo principal, con el autoload presente, `[EventKey]` envía además un diccionario a la capa de texto. Las propiedades públicas no nulas, incluidas las heredadas, se convierten a `snake_case`. Por ejemplo, `SceneName` pasa a `scene_name`. Los objetos de Godot pasan por referencia. El emisor asigna `SenderModId` y `Tick`, cuyos valores iniciales son `null` y `0`.

```csharp
using Cthangover.Core.Events;

[EventKey("my_mod_ready")]
public sealed class MyReadyEvent : ModEvent
{
    public string Message { get; init; }

    public static void Send(string message)
    {
        ModEventBus.Publish(new MyReadyEvent { SenderModId = "my_mod", Message = message });
    }
}
```

```gdscript
func on_mod_event_my_mod_ready(data: Dictionary) -> void:
    print(data.get("message", ""))
```

Un método GDScript `on_mod_event_<key>(data)` se suscribe automáticamente a esa clave. La capa de texto llama en orden de registro. `ctx.PublishEvent(key, data)` envía solo a suscriptores de texto. Desde C# se puede usar `ModEventBus.Instance.Subscribe(key, callable, modId: ...)`. Consulta [Ciclo de vida GDScript](../src/gdscript/lifecycle.md).

## Eventos del juego

| Evento tipado y clave | Cuándo se emite |
| --- | --- |
| `SceneExitedEvent`, `SceneEnteredEvent`<br>`scene_exited`, `scene_entered` | Al salir o entrar en una escena lógica. La entrada incluye `scene_name` y `root`. |
| `ShellReadyEvent`<br>`shell_ready` | La interfaz está lista e incluye `root`. |
| `BattleStartedEvent`, `BattleEndedEvent`<br>`battle_started`, `battle_ended` | Inicio o fin de combate desde `turn_battle_base`. El fin indica `result`, como `victory` o `defeat`. |
| `CharacterDiedEvent`, `CharactersDefeatedEvent`<br>`character_died`, `characters_defeated` | Muere un personaje de combate o se derrota un grupo. El reclutamiento usa el evento de grupo. |
| `QuestStatusChangedEvent`, `QuestTagChangedEvent`, `QuestDataStatusChangedEvent`, `QuestStateRestoredEvent`<br>`quest_status_changed`, `quest_tag_changed`, `quest_data_status_changed`, `quest_state_restored` | Cambia el estado, etiquetas o progreso numérico de misión. El evento numérico incluye `old` y `new`. Al restaurar misiones se publica `QuestStateRestoredEvent`. |
| `FlagChangedEvent`, `InteractiveStateChangedEvent`, `MapZoneChangedEvent`<br>`flag_changed`, `interactive_state_changed`, `map_zone_changed` | Cambia una marca de historia o zona, o se elimina un objeto interactivo. |
| `ConditionStateChangedEvent`<br>`condition_state_changed` | Cambia un dato que usan las condiciones. Puede llegar antes de que termine el cambio. Aplaza la lectura. |
| `InventoryChangedEvent`, `TimeTickEvent`<br>`inventory_changed`, `time_tick` | Cambian el inventario o el tiempo del juego. |
| `NewGameStartedEvent`<br>`new_game_started` | Se reinició el estado para una partida nueva. |
| `DialogEndedEvent`<br>`dialog_ended` | Termina un diálogo. `locker_id` identifica al evento que lo inició, si existe. `dialog_id` queda vacío. |
| `NotificationRequestedEvent`<br>`notification_requested` | Se pide una notificación. |
| `ModLoadedEvent`, `ModResourcesReadyEvent`<br>`mod_loaded`, `mod_resources_ready` | Carga del mod o disponibilidad de recursos. |
| `ScenarioContentChangedEvent`, `ModSetReloadedEvent`<br>`scenario_content_changed`, `mod_set_reloaded` | Cambian las definiciones o termina una recarga. Comprueba `applied` antes de reconstruir. |
| `BarkSpeechEvent`<br>`npc_speech` | Empieza, termina o se interrumpe una frase. Consulta [Escenarios ambientales](../scenes/scenarios/background.md). |

En `scene_entered`, el fondo y sonido ambiental usan prioridades 0 y 5. `audio_base` elige música en 10 y `UiHost` gestiona la interfaz de escena en 30. `SceneManager` forma la cola al cambiar de escena. `SceneComposedEvent` indica el resultado de la selección.

`DialogStartedEvent`, `RecruitJoinedEvent` y `RecruitLeftEvent` se declaran en el código. El motor actual no los publica.
