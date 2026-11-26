![Logotipo de cthangover](/img/logo.png)

# Documentación

Guías, ejemplos de código y referencias de configuración para desarrollar el núcleo y los mods.

## Núcleo

El núcleo C# (`Core/`) arranca el juego, compila ensamblados en ejecución, resuelve recursos y gestiona escenas, partidas guardadas, eventos y la interfaz. Usa .NET 10 sobre Godot 4.6.3 .NET. Las colecciones aportan los sistemas de juego seleccionados y sus escenas iniciales.

| Tema | Contenido |
| --- | --- |
| [Introducción al núcleo](core/) | Compilación, arranque, recarga y caché de compilación |
| [Argumentos de inicio](core/launch-arguments.md) | Parámetros tipados y valores efectivos |
| [DebugHost](core/debug-host.md) | Comandos locales, diagnóstico y resultados |
| [Memoria y cachés](core/memory.md) | Almacenes observables y métricas del montón |
| [Ajustes de pantalla](core/display-settings.md) | Perfil de pantalla y escala 3D |
| [Descubrimiento de recursos](resources/) | Escáneres, cargadores y proveedores |

## Mods del motor y juegos

Los mods de motor (`*_base`) aportan los componentes del juego. Incluyen el entorno 2D `shell2d_base`, el diálogo y el DSL `dialog_base`, personajes, objetos, misiones, habilidades, mapa del mundo, tiempo e iluminación, combate por turnos con `card_battle` y `ff_battle`, mundo de teselas `rpg`, interfaz y menú.

Cada juego es una [colección](mods/collections/) que reúne su contenido y las mecánicas elegidas. El lanzador puede cambiar de colección dentro del mismo proceso. La tabla muestra cuatro ejemplos.

| Juego | Mods de contenido | Jugabilidad |
| --- | --- | --- |
| `cthangover` | `cthangover_game`, `cthangover_murakami` | Novela visual con personajes, misiones, inventario, cocina y combates por turnos |
| `rpg_plus` | `rpg_plus_game`, `village_pack`, `classic_rpg_pack` | Juego al estilo RPG Maker. El prólogo elige la clase. Los mapas se recorren con WASD y se interactúa con E/F. Incluye [estadísticas, pruebas y equipo](mods/stats/), habilidades con fórmulas, editor de mapas y [Editor de datos](mods/schemas/) |
| `junior_reaper_paper_grief` | `junior_reaper_paper_grief` | Investigación isométrica con interiores controlados por ratón, eventos en los mapas y diálogos simultáneos de PNJ |
| `novel_template` | `my_novel_game`, `town_pack` | Novela jugable pequeña para empezar otra historia |

| Capa | Ubicación | Responsabilidad |
| --- | --- | --- |
| Núcleo | `Core/` | Servicios comunes de mods, datos, escenas, guardado, eventos e interfaz |
| Mods del motor | `mods/<subject>_base` y mecánicas | Entorno, diálogos, personajes, combate, mundo de teselas y menú |
| Juego | `collections/<game>` | Mecánicas y escena inicial del juego |
| Mods de contenido | `mods/<game>_game`, `mods/<theme>_pack` | Escenas, mapas, guiones, personajes, arte y textos |

El núcleo ofrece servicios comunes a juegos de distintos géneros. Si un mod necesita otro, decláralo en `depends`. Consulta el [manifiesto del mod](mods/configs/).

## Recursos y datos de mods

| Tema | Contenido |
| --- | --- |
| [Avatares](mods/avatars/) | Retratos de diálogos y [avatares por capas PNG](mods/avatars/layers.md) |
| [Fondos](mods/backgrounds/) | Imágenes de fondo de escena y mapas de profundidad |
| [Personajes](mods/characters/) | Definiciones JSON y atributos |
| [Objetos interactivos](mods/interactives/) | Zonas de clic y acciones |
| [Objetos](mods/items/) | Consumibles, recursos y recetas |
| [Parches de propiedades](mods/patches/) | Amplía entidades de otro mod mediante parches |
| [Habilidades](mods/skills/) | Colección de cartas de habilidad |
| [Efectos de sonido](mods/sounds/) | Definiciones de sonidos |
| [Shaders](mods/shaders/) | Efectos personalizados |

## Configuración de mods

| Tema | Contenido |
| --- | --- |
| [Manifiesto del mod](mods/configs/) | Referencia de `manifest.json` |
| [Configuración del juego](mods/configs/game_config) | Valores predeterminados |
| [Configuración de mods](mods/configs/mod_config) | Caché y búsqueda de archivos |
| [Catálogo y red](mods/catalog/) | Esquema, combinación y exportación del catálogo en línea |
| [Colecciones](mods/collections/) | Juegos, herramientas, mecánicas y dependencias |

## Guiones y DSL

| Tema | Contenido |
| --- | --- |
| [Escenas](mods/scenes/) | Definiciones y ciclo de vida |
| [Escenas TSCN](mods/scenes/tscn-runtime/) | Carga escenas Godot `.tscn` de mods en ejecución |
| [Guiones](mods/scenes/scenarios/) | Formato `.scenario` y metadatos |
| [Acciones](mods/scenes/scenarios/actions/) | Comando `action` |
| [Comandos DSL](mods/scenes/scenarios/dsl/) | Comandos integrados y de mods |
| [Condiciones](mods/scenes/scenarios/dsl/conditions/) | Lenguaje compartido para banderas, misiones y mecánicas |
| [Expresiones](mods/scenes/scenarios/expressions.md) | Asignaciones numéricas, aleatoriedad y variables de diálogo estrictas |
| [Guiones de fondo](mods/scenes/scenarios/background.md) | Conversaciones de PNJ, condiciones espaciales, reacciones, parches y depuración |

## Sistemas de juego

| Tema | Contenido |
| --- | --- |
| [Mundo RPG](mods/rpg/) | Mapas, objetos, colocación, proyecciones, acompañantes y combates opcionales |
| [Eventos de mapas](mods/rpg/events.md) | Zonas de interacción invisibles, guiones en línea y banderas locales |
| [Estadísticas y equipo](mods/stats/) | Clases, pruebas, equipo, fórmulas y ficha de personaje |
| [Fabricación](mods/crafting/) | Bancos de trabajo, recetas e intercambio de materiales |
| [Comercio](mods/trading/) | Tiendas, monedas, compra y venta |
| [Efectos](mods/effects/) | Efectos de escena, emisores ambientales y máscaras de mapas |
| [Combate](mods/battle/) | Arquitectura y mods de combate personalizados |
| [Misiones](mods/quests/) | Definición y progreso |
| [Efectos de estado](mods/status_effects/) | Mejoras, penalizaciones y aturdimiento |
| [Tiempo](mods/time/) | Reloj, ciclo día y noche e iluminación |
| [Mapa y zonas de viaje](mods/map/) | Mapa del mundo, viajes, comandos y editor |
| [Reclutamiento](mods/recruiting/) | Cómo se unen los personajes |
| [Guardado](mods/save/) | Modelo de datos y persistencia |
| [Ajustes de mods](mods/settings/) | Configuración por mod dentro del juego |

## Audio

| Tema | Contenido |
| --- | --- |
| [Música y listas](mods/musics/) | Música de fondo y listas de reproducción |
| [Formato de listas](mods/musics/playlists/) | Esquema JSON |

## Desarrollo de mods

| Tema | Contenido |
| --- | --- |
| [Inicio y pruebas](mods/testing/) | Selección de juegos, opciones, pruebas y atlas de diagnóstico |
| [Integraciones y recarga](mods/src/integrations.md) | Enlaces condicionales entre mods y registro de ensamblados |
| [Módulos incluidos](mods/modules/) | Subsistemas, mecánicas, herramientas y contenido |
| [Código C#](mods/src/) | Compilación con Roslyn e interfaces |
| [GDScript en mods](mods/src/gdscript/) | Acciones, condiciones, combate, objetos y ciclo de vida |
| [Herramientas de desarrollo](mods/editor_tools/) | Ventanas de edición e integración con la barra |
| [Localización](mods/locale/) | Recursos de idiomas |
| [Plantillas de interfaz](mods/wrappers/) | Sistema de envoltorios de UI |
| [Eventos de escenas](mods/metadata/) | Atributo `[SceneEvent]` |
| [Distribución ZIP](mods/zip/) | Empaquetado y publicación de mods |

## Fuentes de mods

| Tema | Contenido |
| --- | --- |
| [Resumen de recursos](resources/) | Escáner → cargador → proveedor |
| [Proveedores](resources/providers/) | Contrato `IModFileProvider` para directorios y archivos comprimidos |
| [Escáneres](resources/scanners/) | Contrato `IModScanner` para directorios del usuario, del juego y otras fuentes |
| [Cargadores](resources/loaders/) | Contrato `IModLoader` para directorios, ZIP y 7z |
| [Registro de descubrimiento](resources/discovery-registry/) | Registro y búsqueda en orden inverso en `ModDiscoveryRegistry` |
