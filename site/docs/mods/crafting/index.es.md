# Estaciones de fabricación

`crafting` añade bancos de trabajo que convierten materiales en productos. Usa el tipo `recipe` de `items_base` y añade `craft_station`. Todas las recetas de una estación están disponibles de entrada. La cocina tiene su propia interfaz y reglas para acceder a las recetas.

```json
{
  "Kind": "craft_station",
  "Items": [{
    "Id": "my_game/workbench", "Name": "my_game/workbench/name",
    "Recipes": ["my_game/salve"]
  }]
}
```

Coloca la estación en `stations/` y define la receta en `recipes/`.

```json
{
  "Kind": "recipe",
  "Items": [{
    "Id": "my_game/salve", "Name": "my_game/salve/name",
    "Description": "my_game/salve/description", "Time": 5,
    "Input": [{"Id": "rpg_plus/mushroom", "Count": 2}],
    "Output": [{"Id": "rpg_plus/salve", "Count": 1}]
  }]
}
```

El ejemplo depende de `crafting` y de `rpg_plus_game`, que define los ingredientes y los productos. Los nombres y las descripciones son claves de localización. `Time` adelanta el reloj del juego en minutos.

```scenario
action craft.open station=my_game/workbench
end
```

La ventana muestra recetas, materiales disponibles y necesarios, y productos. Puedes fabricar si la receta completa es válida y tienes los ingredientes. El servicio valida todos los objetos y las cantidades positivas antes de cambiarlos. Los materiales se consumen al pulsar Fabricar. La ventana bloquea el movimiento y se cierra con Esc.

Los productos son entradas normales del inventario guardadas por `items_base`. El banco de trabajo carece de inventario y ranura propios. El Editor de datos modifica estaciones y recetas con los esquemas de `crafting`.

La implementación está en `mods/crafting/src/` y el esquema en `mods/crafting/schemas/crafting.json`. La suite `woodland` prueba el proceso de recolección y fabricación.
