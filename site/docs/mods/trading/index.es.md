# Tiendas y comercio

`trading` añade la entidad `shop` y la acción `trade.open`. La moneda es un objeto normal del inventario. Por defecto se usa `money/coin`, que define este mod. El stock es ilimitado y no se guarda por separado. Los artículos vendidos no pasan a formar parte de las ofertas.

Guarda la tienda en `shops/` y declara dependencias de `trading` y los mods que definen sus productos.

```json
{
  "Kind": "shop",
  "Items": [{
    "Id": "my_game/merchant", "Name": "my_game/merchant/name",
    "Currency": "money/coin",
    "Sells": [{"Item": "rpg_plus/elixir", "Price": 10}],
    "Buys": [{"Item": "rpg_plus/branches", "Price": 1}]
  }]
}
```

`Name` es una clave de localización. `Sells` enumera lo que el jugador puede comprar y `Buys` lo que acepta el comerciante. Los precios por unidad son enteros positivos. Se ignoran los precios menores que 1. Los objetos del ejemplo pertenecen a `rpg_plus_game`.

```scenario
action trade.open shop=my_game/merchant
end
```

La ventana muestra las ofertas a la izquierda y la bolsa a la derecha. Elige un artículo, ajusta la cantidad con el deslizador, −/+, o Todo, y pulsa Comprar o Vender. La compra está limitada por la moneda disponible y la venta por la cantidad en la bolsa. El comerciante solo acepta los artículos de su lista. La ventana bloquea el movimiento y se cierra con Esc.

RPG Plus define `rpg_plus/village_merchant` en `mods/rpg_plus_game/shops/village_merchant.json`. Para ampliar una tienda, usa `patches/shop/<your_mod>.json` y una dependencia de su mod propietario. Las ofertas carecen de una clave de combinación declarada. Para cambiar una oferta, indica una operación explícita como `"Sells$add": {"$key": "Item", "$items": [{"Item": "rpg_plus/elixir", "Price": 12}]}`. Un `$add` simple agrega la entrada al final. Consulta [Parches de arrays](../patches/arrays-and-identity.md).

Los cambios se guardan en el inventario, en la ranura `items_base`. El Editor de datos y la paleta de comandos usan `mods/trading/schemas/trading.json`. La implementación está en `mods/trading/src/`.
