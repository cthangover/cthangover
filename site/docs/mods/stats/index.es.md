# Atributos, clases, pruebas y equipo

`stats_base` guarda los atributos del personaje. `stat_checks` los usa en los guiones, `equipment` añade bonificaciones de equipo y `battle_formulas` los utiliza en combate. `classic_rpg_pack` incluye las reglas de ejemplo que usa RPG Plus.

## Atributos

En el JSON indica `Kind: stat` y una lista `Items`. Estas entradas definen la fuerza básica, la salud calculada y una reserva de maná que pueden consumir las acciones.

```json
{
  "Kind": "stat",
  "Items": [
    { "Id": "str", "Name": "classic/stat/str", "Default": 5, "Min": 1 },
    { "Id": "hp", "Name": "classic/stat/hp", "Formula": "12 + vit * 3 + level * 2", "Min": 1, "Binds": "health" },
    { "Id": "mp", "Name": "classic/stat/mp", "Formula": "int * 2 + level * 2", "Min": 0, "Pool": true }
  ]
}
```

`Binds` copia el valor final a un atributo de combate: `health`, `attack`, `defence` o `point`. `Group` y `Order` organizan las filas de la ficha. `Hidden` oculta una fila.

## Clases y rasgos

Un `archetype` puede definir valores iniciales o fórmulas, rasgos y acciones que se aprenden al subir de nivel. El ejemplo abrevia la clase guerrera de `classic_rpg_pack`.

```json
{
  "Kind": "archetype",
  "Items": [
    {
      "Id": "classic/warrior",
      "Name": "classic/archetype/warrior",
      "Stats": { "str": "7 + level * 2", "vit": "6 + level * 2" },
      "Traits": [{ "Stat": "hp", "Percent": 10 }],
      "Learnings": [{ "Level": 1, "Action": "classic/power_strike" }]
    }
  ]
}
```

Para calcular un atributo, el juego busca primero en `Stats` del personaje, luego en `Stats` de su clase, en `Formula` y en `Default`. Suma las bonificaciones permanentes y aplica los rasgos mediante `(valor + suma de Add y Formula) × (1 + suma de Percent / 100)`. Al final aplica `Min` y `Max`. Los rasgos pueden venir del personaje, la clase o el equipo. Otros mods pueden aportar rasgos con `ITraitSource`.

Las fórmulas admiten aritmética, comparaciones, `&&`, `||`, `!`, `cond ? a : b` y funciones como `min`, `max`, `floor`, `ceil`, `round`, `abs`, `sqrt`, `clamp`, `rand(lo, hi)`, `chance(p)` e `if(c, a, b)`. Dividir por cero o leer una variable desconocida da cero. El validador puede señalar nombres desconocidos.

## Equipo

Una entidad `equip_slot` enumera los tipos admitidos en `Accepts`. En una entrada `Kind: item`, `Equip` fija el tipo, `Traits` concede bonificaciones mientras se lleva el objeto y `Archetypes` puede limitarlo a ciertas clases. Usa `ItemAction: action/equip` para equipar el objeto desde el inventario.

```json
{
  "Kind": "equip_slot",
  "Items": [{ "Id": "weapon", "Name": "classic/slot/weapon", "Accepts": ["sword", "staff", "dagger"] }]
}
```

Una poción puede usar `ItemAction: action/stat_up` con `"StatUp": { "str": 1 }` para conceder una bonificación permanente.

## Acciones de combate

Estos fragmentos pertenecen a entradas `Kind: action`. En las fórmulas, `a.*` es el personaje que actúa y `b.*` es su objetivo. Puedes consultar sus atributos y valores de combate como `hp`, `hp_max`, `attack`, `defence` y `point`.

```json
{
  "Id": "classic/fireball",
  "Type": "ToEnemy",
  "Values": ["RequiredPoint=1", "Cost=mp:4", "Pierce=1", "Formula=a.mag * 2 + rand(1, 6)"]
}
```

`RequiredPoint=1` gasta un punto de acción. `Cost=mp:4` gasta cuatro de maná, `Pierce=1` evita la defensa que se consume y `Effect=heal` activa la curación. `State`, `StateTurns` y `StateChance` fijan el efecto de estado, su duración y su probabilidad en porcentaje. Las mismas definiciones funcionan con `card_battle` y `ff_battle`.

## Guiones

Estos fragmentos usan las reglas clásicas y el personaje `rpg_hero` de RPG Plus. Por defecto, `stat.exp` da experiencia al grupo. Con `give=1`, `equip.put` entrega el objeto antes de equiparlo.

```scenario
action stat.archetype id=classic/rogue who=rpg_hero
action stat.add stat=cha value=1 who=rpg_hero
action stat.exp value=20
action equip.put item=classic/dagger who=rpg_hero give=1

check cha 10 who=rpg_hero else=snub -> :gift
when "level(rpg_hero) >= 3" -> :veteran else=rookie
select "choice/prompt"
option "choice/bluff" "if=stat(rpg_hero, cha) >= 6" -> :bluff
option "choice/dagger" "if=equipped(rpg_hero, 'classic/dagger')" -> :threat
option "choice/leave" -> :leave
```

`check` añade la tirada y la bonificación al atributo y elige la rama según la dificultad. Guarda `check_value`, `check_roll`, `check_bonus`, `check_total`, `check_dc`, `check_stat` y `check_result`. Usa `quiet=1` para ocultar la línea habitual y `dice=none` para comprobar un umbral fijo. `option` oculta una entrada cuyo `if` sea falso y omite la elección si todas quedan ocultas. `stat(...)`, `level(...)`, `archetype(...)` y `equipped(...)` también funcionan en otras condiciones.

## Ajustes de colección y ficha de personaje

En `settings` de `collection.json`, `stats.player` define a quién se refiere `player`. `stats.exp_curve` se usa si la clase carece de `ExpCurve`. `stats.leveling: all` permite que los personajes sin clase suban de nivel. `checks.dice` fija el dado de `check`, que por defecto usa `d20`.

El botón del libro abre la ficha con el grupo, el nivel, la experiencia, los atributos y el equipo. Un mod en C# puede añadir una sección mediante `ISheetSection`. Ejecuta `--game=rpg_plus --new` para escoger clase y superar una prueba de carisma en el prólogo antes de llevar al mismo personaje al mapa y al combate. El contenido está en `mods/rpg_plus_game`.
