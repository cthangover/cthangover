# Condiciones personalizadas

Un GDScript con `get_condition_name()` y `evaluate(flags, args)` se registra como analizador de una condición elemental. Puede usarse en el campo `condition:` de archivos `.scenario`.

## Condición mínima

`scripts/weather_check.gd`

```gdscript
extends RefCounted

func get_condition_name():
    return "gds.is_rain"

func evaluate(flags, args):
    return flags.get("weather", "") == "rain"
```

Ejemplo de uso

```scenario
scene: town_entry
priority: 5
condition: gds.is_rain
---
text "It's pouring outside."
end
```

## Condición con argumentos

Los argumentos entre paréntesis se guardan en `args` con índices de cadena como `"0"` y `"1"`.

```gdscript
extends RefCounted

func get_condition_name():
    return "gds.flag_equals"

func evaluate(flags, args):
    var expected = args.get("0", "")
    if expected == "":
        return false
    return flags.get("custom_flag", "") == expected
```

```scenario
condition: gds.flag_equals("victory")
```

## Parámetros de la condición

| Parámetro | Tipo | Descripción |
| --- | --- | --- |
| `flags` | `Dictionary` | Diccionario de indicadores de escena (cadena → cadena). Lo rellenan los comandos `set` y el código de acciones. |
| `args` | `Dictionary` | Argumentos posicionales (índice de cadena → valor de cadena). Si no hay paréntesis, queda vacío. |
