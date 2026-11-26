# Ejecutores de acciones de combate

Un GDScript con `get_action_id()` y `execute(action, user, target)` se registra como ejecutor. Su ID debe coincidir con el `ActionCharacter.ID` de los datos del personaje.

`ModGDScriptLoader` pasa los objetos por `GDScriptHookRegistry`. `TurnBattleGDScriptHook` busca ambos métodos y un ID no vacío, crea un adaptador `GDBattleActionExecutor` y lo registra en `ActionExecutorHub`. El resultado se comprueba al ejecutar.

## Contrato del ejecutor

Los tres argumentos son diccionarios de Godot que representan la acción y ambos personajes.

```gdscript
extends RefCounted

func get_action_id():
    return "my.custom_attack"

func execute(action, user, target):
    var damage = user["attack_value"] * 2 - target["defence_value"]
    if damage < 1:
        damage = 1

    return {
        "target_damage": damage,
        "target_defence": target["defence_value"],
        "result": true,
    }
```

## Parámetros

| Parámetro | Tipo | Descripción |
| --- | --- | --- |
| `action` | `Dictionary` | Datos de `ActionCharacter` con `id`, `name`, `description`, `type` y `properties` |
| `user` | `Dictionary` | Personaje que ejecuta la acción |
| `target` | `Dictionary` | Personaje objetivo |

## Campos de la acción

| Campo | Tipo |
| --- | --- |
| `id` | `String` |
| `name` | `String` |
| `description` | `String` |
| `type` | `int` |
| `properties` | `Dictionary` / Propiedades de texto de `PropertyData` |

## Campos del personaje

| Campo | Tipo | Descripción |
| --- | --- | --- |
| `id` | `String` | Identificador |
| `name` | `String` | Nombre visible |
| `level` | `int` | Nivel actual |
| `exp` | `int` | Puntos de experiencia |
| `recruitment_chance` | `int` | Probabilidad de reclutamiento (0–100) |
| `health_value` / `health_max` | `int` | Salud actual y base |
| `defence_value` / `defence_max` | `int` | Defensa actual y base |
| `attack_value` / `attack_max` | `int` | Ataque actual y base |
| `point_value` / `point_max` | `int` | Puntos de acción actuales y base |
| `properties` | `Dictionary` | Propiedades de texto como `Speed` y `StunImmune` |

## Valor de retorno

`execute` devuelve un `Dictionary`. Los valores numéricos ausentes son cero y `result` es `true`. Basta con devolver los valores que cambian.

| Clave | Tipo | Descripción |
| --- | --- | --- |
| `source_damage` | `int` | Valor de daño para el ejecutor |
| `source_defence` | `int` | Cambio de defensa del ejecutor |
| `target_damage` | `int` | Daño al objetivo |
| `target_defence` | `int` | Cambio de defensa del objetivo |
| `result` | `bool` | Éxito de la acción. Por defecto `true` |

Si el script devuelve otro tipo, el adaptador devuelve `Result = false`.
