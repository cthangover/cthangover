# GDScript en los mods

Un mod puede incluir GDScript por separado o junto con C#. Godot compila los archivos `.gd` directamente. El cargador reconoce acciones de escenario, condiciones, acciones de objetos, inicialización de mods y eventos globales. `turn_battle_base` añade ejecutores de combate y eventos de victoria.

## Seleccionar scripts

Añade `gd_sources` a `manifest.json`. En `depends` declara los mods que aportan las funciones que necesitas. Por ejemplo, este mod usa comandos de escenario de `dialog_base`.

```json
{
  "id": "my_mod",
  "name": "My GDScript Mod",
  "version": "0.1.0",
  "gd_sources": ["scripts/*.gd"],
  "depends": ["dialog_base"]
}
```

El patrón `scripts/*.gd` busca en `scripts/` y en sus subdirectorios. También puedes usar un directorio como `scripts` o el sufijo `/*` para cargar todos sus archivos `.gd`. Usa directorios distintos para separar conjuntos. El patrón compara el directorio y la extensión, así que `scripts/greet.gd` no selecciona un archivo individual.

## Cómo funciona el registro

Los ensamblados C# se registran antes de compilar GDScript. El cargador lee cada script seleccionado, lo compila con `GDScript.Reload()`, crea una instancia y detecta sus métodos. Una instancia puede registrarse para varias funciones. Devuelve un identificador no vacío cuando la función lo pida.

| Métodos | Se registra como |
| --- | --- |
| `get_name()` + `run(ctx)` | Acción de escenario |
| `get_condition_name()` + `evaluate(flags, args)` | Condición personalizada. Tiene prioridad sobre el analizador general de misiones. |
| `get_item_action_id()` + `use(item)` | Acción de objeto |
| `on_mod_loaded(mod_id)` / `on_mod_resources_ready()` | Inicializador de mod. Basta con uno de los métodos. |
| `on_mod_event_*` | Suscriptor de eventos globales. Lo que sigue a `on_mod_event_` es la clave del evento. |
| `get_action_id()` + `execute(action, user, target)` | Ejecutor de combate. Requiere `turn_battle_base`. |
| `get_winground_listener_id()` + `on_winground_before_exp(ctx)` / `on_winground_after_loot(ctx)` / `on_winground_before_show(ctx)` | Receptor de victoria. Requiere `turn_battle_base`, un ID no vacío y al menos un método `on_winground_*`. |

## Referencias de API

- [Acciones de escenario y contexto](actions.md)
- [Condiciones personalizadas](conditions.md)
- [Ejecutores de combate y eventos de victoria](battle.md)
- [Acciones de objetos](items.md)
- [Inicialización y eventos](lifecycle.md)
