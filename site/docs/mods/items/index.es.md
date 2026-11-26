# Objetos y recetas

`items_base` carga las definiciones de objetos y recetas y proporciona el inventario. El ID de la definición enlaza JSON, guiones y partidas guardadas. El inventario admite varias pilas del mismo objeto.

## Definición de objetos

Coloca las definiciones en `Items` de un archivo JSON con `Kind: item`. Los ejemplos son la ración y la carne de lobo de `mods/cthangover_game/items/food/`.

```json
{
  "Kind": "item",
  "Items": [
    {
      "Id": "food/ration",
      "Name": "items/food/ration/name",
      "Description": "items/food/ration/desc",
      "Cost": 5,
      "Sprite": "food/ration",
      "ItemType": "Food",
      "ItemAction": "null"
    },
    {
      "Id": "food/wolf_meat",
      "Name": "items/food/wolf_meat/name",
      "Description": "items/food/wolf_meat/desc",
      "Cost": 1,
      "Sprite": "food/wolf_meat",
      "ItemType": "Resource,Food",
      "ItemAction": "null"
    }
  ]
}
```

| Campo | Uso |
|---|---|
| `Id` | ID único de la definición del objeto. |
| `Name`, `Description` | Claves para nombre y descripción. Tradúcelas en los archivos `locale/` del mod. |
| `Cost`, `Sprite` | Precio base e ID del icono en el grupo de texturas `items`. |
| `ItemType` | Indicadores separados por comas. Puedes combinar `Quest`, `Used`, `TargetUsed`, `Food`, `Resource`, `Recipe` y `CantDrop`. |
| `ItemAction` | ID de la acción de uso. Un valor vacío o `"null"` deja el objeto sin acción de uso. |

Los campos adicionales de JSON pasan a `Item.Properties`. Se mantienen los valores simples y se guardan las listas y objetos como texto JSON. Otros mods pueden leerlos. Por ejemplo, `equipment` consulta `Equip` y `Traits`, y el inventario usa el tamaño del objeto al colocarlo.

## Acciones de uso

Implementa `IItemAction` con el mismo `ID` que `ItemAction` en JSON. Para elegir un personaje objetivo, implementa `ITargetedItemAction` si corresponde. `UseAction` devuelve si se realizó la acción. Si devuelve `false`, el objeto permanece en el inventario.

```csharp
public interface IItemAction
{
    string ID { get; }
    bool UseAction(IItem item);
}
```

`ItemActionConsumer` registra implementaciones al cargar el ensamblado y las retira al descargarlo. Para un ID prevalece el primer registro. Un GDScript puede definir `get_item_action_id()` y `use(item)` para recibir un `GDItem`.

## Recetas y objetos de receta

Una receta es una entidad `Kind: recipe`. `Type` admite `Cooking` y `Time` se expresa en minutos de juego. `Input` y `Output` indican el `Id` de cada objeto y su cantidad en `Count`. El ejemplo procede de `mods/cooking/recipes/cooking.json`.

```json
{
  "Kind": "recipe",
  "Items": [
    {
      "Id": "recipe/wolf_meat_to_ration",
      "Name": "recipe/wolf_meat_to_ration/name",
      "Description": "recipe/wolf_meat_to_ration/desc",
      "Type": "Cooking",
      "Time": 15,
      "Input": [
        {
          "Id": "food/wolf_meat",
          "Count": 1
        },
        {
          "Id": "resource/branches",
          "Count": 2
        }
      ],
      "Output": [
        {
          "Id": "food/ration",
          "Count": 1
        }
      ]
    }
  ]
}
```

Una receta puede tener su propio objeto de inventario. En `cooking`, la receta de carne de lobo usa `ItemType: Recipe,Used` e `ItemAction: action/recipe/wolf_meat_to_ration`. Usar el objeto enseña la receta.

## Inventario y disposiciones

`IInventory.HasItem(id)` comprueba existencias accesibles, `TryGet(id)` encuentra la primera pila accesible y `CheckCount(id)` suma todas las pilas disponibles. `Add(id, count)` añade toda la cantidad si cabe. `Remove(id, count)` consume de varias pilas y devuelve `false` sin cambios si falla la transacción. GDScript usa `GDInventoryService` con un ID o un `GDItem`.

Configura `inventory.profile` en la colección como `inventory/grid`, `inventory/slots`, `inventory/list` o el ID de un `Kind: inventory_profile` propio. `Layout`, `Width` y `Height` determinan la vista y el espacio. La cuadrícula incluida es de 10×6. Todas las vistas comparten los mismos ID de pila.

Cambiar cantidades publica `inventory_changed` con `item_id`, `delta` con signo y `new_count`, la cantidad accesible. Una actualización de posición también puede publicar el evento con `delta` cero.

- [Acciones de objetos en GDScript](../src/gdscript/items.md)
- [Herramientas y editor de objetos](../editor_tools/)
- [Atributos y equipo](../stats/)
- [Bus de eventos](../events/)
