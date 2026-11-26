# Colecciones de mods

Una colección selecciona mods y los organiza en mecánicas como historia, combate y herramientas. El lanzador construye el juego elegido con esa composición. Un mod puede ser obligatorio en una colección y opcional en otra.

## Paquetes y precedencia

Una carpeta o ZIP puede contener `collection.json`, una portada opcional y `locale/<lang>.properties`. Los paquetes incluidos están en `res://collections/` y los del jugador en `user://collections/`. `ModCollectionStore.LoadAll()` reúne por ID con prioridad ascendente: catálogo, incluido y paquete del jugador. Publica la colección en `collections` del catálogo y usa su descarga para distribuir el paquete completo.

`kind` acepta `game`, `component`, `toolset` y `frontend`. Su valor por defecto es `game`. Los juegos aparecen en la galería. Los componentes y herramientas pueden incluirse como bloques. `frontend` aporta el menú común y puede ejecutarse antes de elegir juego.

## Campos de la colección

El ejemplo abrevia Novel Template y añade un bloque opcional de combate con cartas, desactivado por defecto.

```json
{
  "id": "my_novel",
  "kind": "game",
  "name": "My Novel",
  "entry": { "scene": "my_novel_town" },
  "settings": { "battle.core": "card_battle" },
  "locale": [
    { "lang": "ru", "name": "Моя новелла", "description": "Вечер в маленьком городе." }
  ],
  "mechanics": [
    {
      "id": "story",
      "name": "Story",
      "role": "story",
      "mods": ["my_novel_game>=0.1.0", "town_pack>=0.1.0"]
    },
    {
      "id": "cards",
      "name": "Card battles",
      "role": "battle",
      "mods": ["card_battle>=0.1.0"],
      "optional": true,
      "selected": false
    }
  ]
}
```

| Campo | Función |
|---|---|
| `id`, `name`, `description`, `author`, `version`, `cover`, `tags` | ID de colección, nombre visible, descripción, autor, versión, portada y etiquetas de búsqueda. |
| `entry.scene`, `settings` | Escena lógica inicial y ajustes de juego de tipo cadena, como `battle.core` y `tile.renderer`. |
| `mechanics` | Bloques ordenados de ID de mod. Cada mecánica puede declarar `id`, `name`, `description`, `role` y `mods`. |
| `includes` | Referencias a otras colecciones. Admiten `ref`, `role`, `optional`, `selected` y nombre o descripción locales con `label` y `note`. |
| `provides`, `requires` | ID de capacidades. El esquema puede detectar requisitos incumplidos y conflictos de roles obligatorios. |
| `locale` | Entradas `lang`, `name` y `description`. Cada mecánica también puede tener su propia lista `locale`. |

`mechanics[].mods` e `includes[].ref` usan sintaxis de dependencias como `card_battle>=0.1.0`. Marca `optional: true` para permitir desactivar un bloque. Si falta `selected`, queda activado. Un bloque obligatorio sigue activo. Las referencias de `includes` usan el almacén combinado.

## Traducir nombre y descripción

El juego busca el idioma elegido en `locale`. Luego usa el campo directo, el inglés, la primera entrada con texto y por último el ID para el nombre o texto vacío para la descripción. `@key` pide a la localización resolver una clave. Guarda el texto en `locale/<lang>.properties` del paquete. Por ejemplo, `@collections/my_novel/name`.

## Resolver y editar el juego

`ModCollectionResolver` expande las inclusiones de forma recursiva y agrupa los mods por mecánica. Deriva las dependencias directas y transitivas de los manifiestos. El esquema indica bloques ausentes, ciclos, conflictos de rol y capacidades que faltan. Cada mod muestra `Installed`, `Disabled`, `InCatalog`, `VersionMismatch` o `Missing`. `ModCollectionPlan.Build` prepara las descargas y activaciones y registra versiones incompatibles y mods ausentes.

Abre Mods y colecciones → Colecciones y selecciona el juego. En el esquema puedes añadir mecánicas o bloques de catálogo, cambiar selecciones opcionales, ver dependencias y consultar comprobación y plan. Guardar escribe un paquete del jugador. Aplicar descarga los mods disponibles y habilita los instalados. Los mods obligatorios ausentes y los errores del esquema bloquean la acción. El plan muestra las incompatibilidades de versión. Al entrar de nuevo se puede cargar la composición actualizada.

## Crear una colección

Copia `collections/novel_template` a una carpeta nueva y elige un `id` único. Fija `entry.scene`, `cover` y `mechanics` y traduce el nombre y la descripción. Coloca historia y datos en `<game>_game` y reutiliza motores y recursos como dependencias. Cthangover y RPG Plus son colecciones que eligen núcleos distintos. Ejecuta `--game=novel_template --new` para probar la inicial.

- [Catálogo de mods](../catalog/)
- [Orden de carga y dependencias](../load-order/)
- [Módulos incluidos](../modules/)
- [Configuración del juego](../configs/game_config.md)
