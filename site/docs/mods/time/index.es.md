# Tiempo de juego

El reloj hace avanzar el tiempo y controla el ciclo de luz con `light_use_time`. Los mods pueden reaccionar a `TimeTickEvent`.

## Datos del reloj

`TimeData` deriva los valores de un contador de minutos. El calendario usa meses de 30 días y años de 12 meses, es decir, 360 días.

| Propiedad | Tipo | Valor |
| --- | --- | --- |
| `Tick` | `long` | Minutos desde el inicio |
| `Years` | `int` | Año |
| `Months` | `int` | Mes (0–11) |
| `Days` | `int` | Día (0–29) |
| `Hours` | `int` | Hora (0–23) |
| `Minutes` | `int` | Minuto (0–59) |
| `Text` | `string` | Hora visible con formato `"HH:MM"` |

### Propiedades de la hora del día

| Propiedad | Valor |
| --- | --- |
| `IsMorning` | Verdadero de 06:00 a 09:59 |
| `IsDay` | Verdadero de 10:00 a 17:59 |
| `IsEvening` | Verdadero de 18:00 a 21:59 |
| `IsNight` | Verdadero de 22:00 a 05:59 |
| `Phase` | Fase de `PhaseType`: `Morning`, `Day`, `Evening` o `Night` |
| `Normalized` | Hora decimal `Hours + Minutes / 60f`, de 0 a aproximadamente 23.983. La usan los shaders de iluminación. |

## Fases del día

| Fase | Horario | Valor |
| --- | --- | --- |
| `Morning` | 06:00–09:59 | Luz del amanecer |
| `Day` | 10:00–17:59 | Plena luz del día |
| `Evening` | 18:00–21:59 | Luz del atardecer |
| `Night` | 22:00–05:59 | Oscuridad, con ayuda de la lámpara |

## Avance del reloj

- Si está activado, `TimeTickController` usa un temporizador en tiempo real.
- El código de un mod puede fijar el minuto absoluto con `GameData.Instance.Runtime.Time.SetTime(minutes)`. Los paneles de cocina y fabricación usan `AddTime` para avanzar el reloj según la duración de la receta.
- `TimeData.AddTick()` suma un minuto y recalcula los valores derivados.
- `TimeData.AddTime(years, months, days, hours, minutes)` añade un intervalo.

## Integración de iluminación

El comando y campo de metadatos `light_use_time` activan la iluminación según la hora del juego.

```scenario
light_use_time true
```

El shader usa `TimeData.Normalized` para ajustar la temperatura de color y la intensidad de la lámpara. La lámpara del jugador (`LampData`) define el radio y la influencia de la luz durante la noche.

Ejemplo de metadatos del guion.

```yaml
scene: home_kitchen
priority: 10
light_use_time: true
---
# scenario body
```

## Guardado

La partida guarda los ticks como `long`. Al cargar se recalculan los valores derivados.
