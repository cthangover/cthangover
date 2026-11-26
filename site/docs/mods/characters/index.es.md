# Personajes y cartas de acción

`characters_base` carga plantillas de personajes, cartas de acción, retratos y datos del grupo. Usa un ID estable para referenciar al personaje desde un guion, mapa o combate.

## Definiciones de personajes

Coloca las plantillas en `Items` de un JSON con `Kind: character`. El cargador encuentra el archivo por tipo y los mods posteriores pueden reemplazar un ID. Este es `wolf_1` de `cthangover_game`.

```json
{
  "Kind": "character",
  "Items": [
    {
      "Id": "wolf_1",
      "Name": "characters/enemies/wolf",
      "Image": "characters/enemies/wolf_1",
      "Behaviour": "base",
      "Level": 1,
      "Point": 1,
      "Health": 15,
      "Defence": 0,
      "Attack": 4,
      "Exp": 5,
      "RecruitmentChance": 0,
      "Actions": [
        "physics/attack",
        "physics/defence"
      ],
      "Loot": [
        {
          "ItemId": "food/wolf_meat",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        },
        {
          "ItemId": "resource/branches",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        }
      ]
    }
  ]
}
```

| Campo | Significado |
|---|---|
| `Id`, `Name` | ID único y clave de localización del nombre. |
| `Image` | ID del retrato en el grupo de texturas `characters`. |
| `Behaviour`, `Level` | ID de comportamiento como `base` y nivel inicial. |
| `Health`, `Defence`, `Attack`, `Point` | Salud, defensa, ataque y puntos de acción iniciales. Salud y puntos tienen un mínimo de 1. |
| `Exp` | Valor de experiencia. En enemigos se concede por la victoria. |
| `RecruitmentChance` | Probabilidad usada por el reclutamiento opcional. |
| `Actions` | ID de las cartas disponibles. Se omiten los desconocidos. |
| `Loot` | Botín con `ItemId`, `MinCount`, `MaxCount` y `Probability`. El ID de objeto es la clave de fusión. |

## Imágenes y datos adicionales

`Image` puede incluir el prefijo `characters/` y omitir la extensión. Los avatares de diálogo tienen sus propias definiciones. Para el sprite de movimiento RPG, indica en `Charset` un ID de `charsets/`. Si falta, el resolutor puede buscar un sprite que coincida con la ruta del retrato.

Los campos desconocidos pasan a `CharacterAttributes.Properties`. Los valores simples conservan el tipo, y las listas u objetos se guardan como texto JSON. `stats_base` puede leer `Stats` y `Traits`, y otros sistemas pueden usar campos propios.

## Cartas de acción

Cada ID en `Actions` apunta a una entidad `Kind: action`. `Type` fija el objetivo: `ToSelf` para quien actúa, `ToAlias` para aliados y `ToEnemy` para rivales. La definición `physics/attack` viene de `characters_base`.

```json
{
  "Kind": "action",
  "Items": [
    {
      "Id": "physics/attack",
      "Name": "characters/action/physics_attack/name",
      "Description": "characters/action/physics_attack/description",
      "Image": "characters/actions/physics_attack",
      "Type": "ToEnemy",
      "Values": [
        "RequiredPoint=1",
        "Attack=1.0",
        "AttackType=Physics"
      ]
    }
  ]
}
```

`Values` contiene cadenas `Key=Value`. La fábrica divide por el primer `=`. Los ejecutores leen sus campos. Una carta `Passive` aporta banderas como `IgnoreArmor=true` a la lógica del juego. Las cartas `Active` se usan desde el panel del personaje. `ActiveCooldown` y `LastUsed` controlan el tiempo de recarga.

## Datos en ejecución y grupo

`CharacterFactory.Get(id)` devuelve nulo para una plantilla desconocida. Si existe, copia el personaje y sus `CharacterAttributes`. `Character.Copy()` comparte las listas de acciones y botín, que conviene tratar como datos de plantilla. `ActionCharacterFactory.Get(id)` devuelve una copia de la carta.

`Attribute.Value` es el valor actual y `BaseValue` el inicial para proporciones como `Percent`. Asignar `Value` dispara `OnChange` incluso si el valor es igual. Los atributos copiados tienen sus propias suscripciones. El ejecutor de combate devuelve éxito y cambios en `ChangedAttributes`.

`CharacterData` guarda el grupo y sus miembros de combate. Usa `action party.add id=Murakami` para añadir a la compañera si su mod está presente. El editor de personajes permite fijar nombre localizado, retrato, sprite, atributos y cartas.

- [Avatares](../avatars/)
- [Mapas RPG](../rpg/)
- [Atributos y equipo](../stats/)
- [Combates](../battle/)
- [Herramientas de desarrollo](../editor_tools/)
