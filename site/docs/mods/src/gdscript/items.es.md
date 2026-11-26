# Acciones de objetos

Un GDScript con `get_item_action_id()` y `use(item)` se registra como acción de objeto. Su ID debe coincidir con `ItemAction` en el JSON del objeto.

`use(item)` recibe una instantánea `GDItem`. Devuelve `true` si la acción tiene éxito. Con `false`, el objeto se conserva.

```gdscript
extends RefCounted

func get_item_action_id():
    return "my.heal_potion"

func use(item):
    print("[ITEM] Using: " + item.Name + " (id=" + item.Id + ")")
    # Perform healing logic here
    return true
```

## Campos de GDItem

| Campo | Tipo | Descripción |
| --- | --- | --- |
| `Id` | `string` | Identificador del objeto |
| `Name` | `string` | Nombre visible |
| `Description` | `string` | Texto de información |
| `Cost` | `int` | Precio de compra |
| `ItemType` | `int` | Indicadores de categoría del objeto |
