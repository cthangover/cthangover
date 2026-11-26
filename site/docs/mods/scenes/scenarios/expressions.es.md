# Expresiones numéricas y variables de diálogo

`expressions_base` proporciona el analizador compartido por diálogos, esquemas y estadísticas. Los cálculos funcionan en una novela visual.

```scenario
include_syntax: explicit-v1
---
set money=rnd(3,5)
cset total "1+2+${money}"
ptext "You found ${money} coins."
action item.add id=money/coin count=${money}
end
```

En un archivo `.scenario`, `include_syntax: explicit-v1` conserva `${money}` como variable de ejecución. La última acción también requiere `items_base` y contenido que defina el objeto. El valor aleatorio se calcula una vez y se reutiliza en los textos traducidos de `ptext` y en los parámetros de acciones.

| Asignación | Resultado |
| --- | --- |
| `set name value` | Texto literal |
| `set name=expression` | Número calculado |
| `cset name expression` / `cset name=expression` | Número calculado |
| `set name = value` | Usa `set name=value` para calcular |

Pon entre comillas las expresiones con espacios. Las variables distinguen mayúsculas de minúsculas y pertenecen a la ejecución actual. Usa `flag` para el estado persistente que consultan las condiciones. Cada ejecución de fondo tiene su propio diccionario.

## Gramática y errores

Usa el punto decimal. La aritmética admite `+ - * / % ^`, paréntesis y signos unarios. Las comparaciones usan `< <= > >= == !=`. Los valores booleanos son 0 y 1 y se combinan con `! && ||`. En asignaciones estrictas, `condition ? yes : no` e `if(condition, yes, no)` evalúan solo la rama elegida. La multiplicación precede a la suma, las potencias se asocian a la derecha y `-2^2` vale −4.

Las funciones son `min`, `max`, `abs`, `floor`, `ceil`, `round`, `sqrt`, `clamp`, `rnd`, `rand` y `chance`. `rnd(a,b)` requiere límites enteros `Int32` ordenados e incluye los extremos. `rand` conserva el comportamiento anterior de reordenar y redondear los límites hacia dentro. `chance(p)` usa porcentajes. Redondea los resultados fraccionarios antes de pasarlos a acciones que requieran enteros.

Las variables indefinidas o no numéricas, la división por cero, los argumentos inválidos y los resultados no finitos detienen el diálogo antes de acciones dependientes. Se conserva el valor anterior y se informa del archivo y la línea. `${name}` lee un valor numérico sin insertar sintaxis. Las comprobaciones del validador y la paleta no consumen números aleatorios.

Las fórmulas de estadísticas conservan su comportamiento. Una variable desconocida o una división por cero da cero. El diálogo aplica comprobaciones más estrictas a la misma sintaxis.

## Ampliar el lenguaje

Un mod que dependa de `expressions_base` puede declarar implementaciones públicas sin argumentos para `IExpressionFunctionStrategy`, `IExpressionBinaryStrategy` e `IExpressionUnaryStrategy`. Las funciones definen nombre y número de argumentos (`MaxArguments = -1` para no limitarlo) y usan `context.Value` y `context.Random`. Los operadores definen símbolo, precedencia 1–100 y asociatividad derecha opcional en binarios. Prevalece el primer registro. Al descargar se retiran estrategias y la caché del analizador se invalida.

Se mantienen las API de `Cthangover.Mods.Stats.Formulas`. Consulta `mods/expressions_base/src/` y la guía incluida con el mod.
