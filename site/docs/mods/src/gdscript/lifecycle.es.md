# Ciclo de vida del mod

Un GDScript con `on_mod_loaded(modId)` u `on_mod_resources_ready()` se registra como inicializador de mod. El núcleo llama a los métodos que estén definidos.

```gdscript
extends RefCounted

func on_mod_loaded(mod_id):
    print("[MY_MOD] on_mod_loaded: " + mod_id)

func on_mod_resources_ready():
    print("[MY_MOD] All mod resources are ready")
```

| Método | Momento de llamada |
|---|---|
| `on_mod_loaded(modId)` | Al registrarse recibe los IDs que ya conoce el registro de inicializadores. Los registros de ensamblados C# posteriores también avisan a los inicializadores registrados. |
| `on_mod_resources_ready()` | Se llama tras cargar los recursos, incluida una recarga. Una recarga selectiva avisa a los inicializadores afectados. |

## Suscripción automática a eventos (`on_mod_event_*`)

El núcleo suscribe los métodos que empiezan por `on_mod_event_` al bus de eventos por cadena. La clave es la parte del nombre que sigue al prefijo.

```gdscript
# scripts/quest_watcher.gd
func on_mod_event_quest_status_changed(data: Dictionary) -> void:
    if data.quest_id == "main_quest" and str(data.get("new_status", "")).to_lower() == "end":
        print("Quest completed!")

func on_mod_event_battle_ended(data: Dictionary) -> void:
    if data.result == "victory":
        heal_party()
```

El método recibe un `Dictionary` cuyas claves en `snake_case` corresponden a las propiedades tipadas de C#. Consulta [Eventos](../../events/) para ver eventos y campos.

## Publicar eventos desde acciones de guion

Una acción de guion puede publicar eventos con `ctx.PublishEvent()`.

```gdscript
func get_name() -> String:
    return "cooking.meal_cooked"

func run(ctx) -> void:
    ctx.PublishEvent("cooking_meal_ready", {
        "dish": ctx.GetParam("dish"),
        "quality": ctx.GetParam("quality")
    })
```

Otros mods en C# o GDScript pueden suscribirse usando la clave de cadena. La API completa está en [Eventos](../../events/).
