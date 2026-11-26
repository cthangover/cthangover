# Operaciones con matrices e identidad declarada

El motor aplica parches a cualquier profundidad del JSON. Los objetos se combinan de forma recursiva. Los escalares y matrices completas sustituyen el valor anterior. Un `null` sin operador elimina la propiedad y la deserialización usa el valor inicial. `Key$set` sustituye explícitamente el valor completo, incluso si es un objeto.

| Clave en el parche | Comportamiento |
| --- | --- |
| `Skills` / `Skills$set` | Sustituye la matriz. |
| `Skills$add` | Añade elementos. Si hay una clave declarada y coincide un elemento, combina sus campos. |
| `Skills$remove` | Elimina por identidad declarada o, si no hay clave, por igualdad semántica de JSON. |

```json
{"Items": [{"Id": "Marao", "Skills$add": ["cook"], "Skills$remove": ["block"]}]}
```

Las adiciones sin clave permiten duplicados. El orden de propiedades JSON no afecta a la igualdad. `$add` puede crear una matriz ausente. Eliminar de una matriz ausente no hace nada. Los errores indican la ruta dentro de la entidad.

## Cómo se declara la identidad

El motor busca las claves en este orden.

1. Valor explícito de la operación `{"$key": ..., "$items": [...]}`.
2. Atributo `[MergeKey("Id")]` en la propiedad de lista del DTO.
3. Propiedad `IMergeable.MergeKeyProperty` del elemento de la lista tipada.

Los nombres `Id`, `ItemId` y `Name` por sí solos no identifican un elemento. Al recorrer objetos, listas y diccionarios, el motor respeta los nombres JSON. Usa `$key` explícita para campos adicionales sin metadatos DTO. La clave puede tener una o varias propiedades. Los nombres de las claves y los valores de texto se comparan sin distinguir mayúsculas.

El siguiente ejemplo actualiza la recompensa `gold` y elimina `exp` por su campo `Id`.

```json
{
  "Items": [{
    "Id": "daily_hunt",
    "Rewards$add": {"$key": "Id", "$items": [{"Id": "gold", "Count": 200}]},
    "Rewards$remove": {"$key": "Id", "$items": ["exp"]}
  }]
}
```

`$add` solo combina los campos suministrados en el elemento que coincide. Si no hay coincidencia, añade un elemento. `$remove` acepta un objeto con los campos de la clave o el valor mismo si la clave tiene una sola propiedad. Para una clave compuesta usa, por ejemplo, `"$key": ["Layer", "X", "Y"]` e incluye los tres campos en cada elemento.

En RPG, `Parts`, `States`, `Strokes` y `Events` declaran `Id`, y `Lights` declara `id`. `LootEntry` usa `ItemId` mediante `IMergeable`. Las ofertas de tienda no declaran clave. Usa `"Sells$add": {"$key": "Item", "$items": [...]}` para actualizar un precio.

## Capas diferidas

`Variants`, las modificaciones de colocaciones y los componentes de estado pueden almacenar parches hasta componer el objeto final. `[PatchLayer(typeof(...))]` indica que se combinan las capas y se conservan sus operaciones. Por ejemplo, una adición a `Interact.Commands` desde una colocación se aplica al resolver esa colocación. Usa los editores de parches de campo o conserva la estructura de la capa.

## Eliminación, aislamiento y API

`"$delete": true` elimina la entidad si el parche apunta a un ID concreto. El comodín `*` no puede eliminar entidades. Un `null` simple solo elimina la propiedad. Primero se aplican los parches `*` y luego los específicos, cada grupo en orden de carga. El resolutor aplica cada parche a una copia y comprueba la deserialización. Si falla registra mod, archivo, entidad y ruta JSON. Los demás parches siguen aplicándose.

`JsonPatchMerger.Apply(JsonObject target, JsonObject patch, Type targetType)` modifica el objeto. Un llamador directo debe encargarse de revertirlo si falla. `JsonPatchMerger.Merge(...)` aplica los grupos de parches y acepta un tipo DTO opcional. `MergeTypeMap` aporta los tipos y claves de los niveles anidados.

La implementación se encuentra en

- `Core/Mods/Patches/JsonPatchMerger.cs`
- `Core/Mods/Patches/MergeTypeMap.cs`
- `Core/Mods/Patches/PatchLayerComposer.cs`
- `Core/Mods/Resolvers/Impls/PatchResolver.cs`
