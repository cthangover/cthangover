# Parches de entidades

Un parche modifica campos de entidades que carga el resolutor por tipo. Declara una dependencia del mod que aporta la entidad. Para otro dominio, como nodos `.tscn` heredados, consulta [Parches de escenas](scenes.md).

## Ubicación y formato

Usa `patches/<kind>.json` o archivos `.json` directamente en `patches/<kind>/`. El tipo es el `Kind` del archivo de entidad, como `character`, `item`, `action`, `quest` o `recipe`. Por mod se leen primero los archivos del directorio en orden ordinal y luego el archivo único del tipo. `Items` contiene el `Id` y los campos de cada modificación.

`Id` se compara sin distinguir mayúsculas. `Id: "*"` se aplica a todas las entidades del tipo. El ejemplo procede de `patches/character.json` del fixture `test_defaults_and_patches`.

```json
{
  "Items": [
    { "Id": "Marao", "TestPatched": 42, "TestDefault": 100 },
    { "Id": "*", "TestDefault": -20, "TestGlobalPatch": 1 }
  ]
}
```

## Orden de los cambios

El resolutor parte de los datos de la entidad. Con `Extends`, resuelve y parchea primero al padre, luego combina los campos declarados por el hijo. Después aplica parches comodín y luego los dirigidos al ID. Cada grupo sigue el [orden de carga](../load-order/), y en cada archivo se respeta el orden escrito.

En el ejemplo, los demás personajes reciben `TestDefault: -20` y `TestGlobalPatch: 1`. `Marao` conserva `TestGlobalPatch: 1` y recibe `TestDefault: 100` y `TestPatched: 42`. Un parche dirigido prevalece sobre el comodín para un mismo campo.

## Parches de objetos

`ItemInfo` admite propiedades de extensión. Pueden leerse con `IItem.Properties`. El fixture también contiene ejemplos para objetos.

```json
{
  "Items": [
    { "Id": "food/ration", "Durability": 99, "SpecialProp": true },
    { "Id": "*", "Durability": 50, "GlobalItemProp": "patched" }
  ]
}
```

## Sustituir, añadir y quitar

Los objetos se combinan recursivamente. Un escalar o arreglo normal sustituye el valor. Un `null` normal elimina la propiedad. `$set` sustituye todo, `$add` añade o combina por clave declarada, y `$remove` elimina coincidencias. `"$delete": true` borra una entidad identificada específicamente. Consulta [Operaciones de matrices e identidad](arrays-and-identity.md).

`PatchResolver` aplica cada cambio a una copia y comprueba la deserialización. Si falla, el registro identifica mod, archivo, entidad y ruta JSON. Los demás parches válidos se siguen aplicando.

## API y fixture de prueba

`Patches.Collect(kind)` agrupa por ID de destino. `JsonPatchMerger.Apply(JsonObject, JsonObject, Type)` edita el objeto recibido. `JsonPatchMerger.Merge(..., Type targetType = null)` aplica parches comodín y dirigidos. `MergeTypeMap` ofrece metadatos de claves de listas tipadas.

El fixture está en `tests/fixtures/mods/test_defaults_and_patches/`. La prueba `property_patches` lo selecciona y comprueba objetos y personajes. Para elegirlo a mano, usa `--test-fixtures` y `--with-mods=test_defaults_and_patches`.

```text
dotnet run --project tests/Cthangover.TestRunner -- --test property_patches
```
