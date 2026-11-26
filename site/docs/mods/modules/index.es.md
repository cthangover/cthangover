# Módulos incluidos y sus referencias

La tabla recoge los mods de nivel superior del catálogo público. Cada colección activa los mods que selecciona y sus dependencias. Instalar un mod permite añadirlo a las colecciones.

Abre la pestaña Documentación en Mods y colecciones para consultar `docs/<language>.md` si el mod lo incluye. La última columna lleva a documentación relacionada en el sitio.

| Mod | Propósito | Referencia |
|---|---|---|
| `audio_base` | Motor de audio: música de escena, efectos de sonido y ambiente en buses separados con su propio volumen, y un reproductor que sigue la escena actual. | [Guía](../musics/) |
| `avatar_base` | Avatares reutilizables controlados mediante ajustes predefinidos con nombre, independientes de la tecnología de renderizado. | [Guía](../avatars/layers.md) |
| `avatar_layers` | Muestra avatares compuestos por capas PNG y controlados mediante ajustes predefinidos. | [Guía](../avatars/layers.md) |
| `battle_formulas` | Habilidades de combate escritas como datos: fórmulas de daño y curación sobre las estadísticas de los participantes, costes de recursos, perforar escudos y aturdimiento — sin código, y la misma habilidad funciona en cualquier núcleo de combate. | [Guía](../stats/) |
| `card_battle` | Un sistema de combate con cartas: elige la carta de un personaje y arrastra sus cartas de acción sobre los objetivos. Construido sobre Turn Battle Base; el combate de Cthangover. | [Guía](../battle/) |
| `catalog_export` | Exportar entrada del catálogo | [Guía](../editor_tools/) |
| `characters_base` | Motor de personajes: héroes, compañeros y enemigos con sus atributos de combate y cartas de acción, el panel de acciones de personajes y los retratos de diálogo. | [Guía](../characters/) |
| `characters_editor` | Edita los personajes de un mod con el juego en marcha: nombres en todos los idiomas, retrato, sprite de paseo para el mapa RPG, cifras de combate y acciones. Un guardado llega al juego en marcha al instante. | [Guía](../editor_tools/) |
| `classic_rpg_pack` | Un set listo de reglas clásicas de fantasía como datos: seis atributos, tres clases, ranuras de equipo, equipo y cuatro habilidades con fórmulas. RPG Plus está construido sobre él. | [Guía](../stats/) |
| `cooking` | La cocina de Cthangover: aprende recetas, cocina en el banco de home_kitchen y vigila las raciones del grupo. | [Guía](../items/) |
| `crafting` | Estaciones de trabajo que convierten materiales en objetos: las estaciones y las recetas son datos sencillos, y cualquier escenario abre una estación con un solo comando. | [Guía](../crafting/) |
| `cthangover_game` | El contenido narrativo de Cthangover: escenas, escenarios, personajes, objetos, misiones y el mapa del mundo de la pésima noche de Marao. La maquinaria vive en los mods de motor. | [Guía](../collections/) |
| `cthangover_murakami` | Una línea argumental de Cthangover: sigue a la bestia que merodea por el pueblo hasta llegar a Murakami. Incluye escenarios, su personaje con expresiones, una misión en el diario y combates. | [Guía](../collections/) |
| `debug_client` | Conecta un cliente MCP a esta sesión de juego para inspeccionar su estado y ejecutar comandos de desarrollo. | [Guía](../../core/debug-host.md) |
| `dialog_base` | Motor de diálogos: la caja de diálogo con retratos y respuestas, y el lenguaje .scenario con el que cada juego de la colección cuenta su historia. | [Guía](../scenes/scenarios/) |
| `editor_tools` | Paquete compatible de editores de escenas, escenarios, mapas, interactivos, luces, escenas Godot y exportación. | [Guía](../editor_tools/) |
| `effects_base` | Efectos de escena y ambiente continuo: perfiles editables de partículas y emisores extensibles para hojas, luciérnagas, nieve, lluvia y polvo. | [Guía](../effects/) |
| `effects_editor` | Crea efectos de ambiente con vista previa en directo y colócalos en el mapa. | [Guía](../effects/) |
| `equipment` | Equipo que se lleva puesto para cualquier juego con estadísticas: ranuras como datos, los objetos se vuelven equipo con sus claves JSON, y los bonos de lo equipado pasan de inmediato a hojas, combates, pruebas y condiciones. | [Guía](../stats/) |
| `exploration_base` | Comparte las casillas exploradas entre mapas 2D y 3D. Cada vista calcula la visibilidad y dibuja el mapa. | [Guía](../rpg/) |
| `expressions_base` | Expresiones numéricas reutilizables con funciones y operadores definidos por los mods. | [Guía](../scenes/scenarios/expressions.md) |
| `ff_battle` | Un sistema de combate al estilo de las consolas RPG clásicas: el grupo, los enemigos y un menú de comandos — Attack, Items, Defend, Escape. El combate de RPG Plus. | [Guía](../battle/) |
| `fog2d_base` | Calcula la línea de visión teniendo en cuenta las paredes y recuerda el terreno explorado. | [Guía](../rpg/) |
| `fog2d_editor` | Ajusta la visibilidad, la opacidad y qué zonas aparecen exploradas al inicio mediante formularios y pinceles. | [Guía](../editor_tools/) |
| `interactive_base` | Objetos clicables para escenas de imagen: una imagen propia sobre el fondo, un brillo bajo el ratón y un clic que lanza un escenario. | [Guía](../interactives/) |
| `interactive_editor` | Editor de interactivos | [Guía](../editor_tools/) |
| `items_base` | Objetos e inventario: qué es un objeto, el panel de la bolsa, qué se guarda, y órdenes de escenario para dar, quitar y comprobar objetos. | [Guía](../items/) |
| `items_editor` | Edita los objetos de un mod con el juego en marcha: nombres y descripciones en todos los idiomas, precio, imagen, tipos y la acción de uso. El juego muestra el guardado al instante. | [Guía](../editor_tools/) |
| `junior_reaper_paper_grief` | Una investigación de un gerente subalterno de reanimación: inspecciona el molino, reinicia el mundo y descubre por qué el guardia muere una y otra vez. | [Guía](../collections/) |
| `light_editor` | Editor de luces | [Guía](../time/) |
| `live2d_base` | Runtime de Live2D Cubism para C#: personajes dibujados que respiran, parpadean y se mueven con física, reproduciendo los movimientos y expresiones que hizo su artista. | [Guía](../scenes/scenarios/actions/catalog.md) |
| `locale_atlas` | Mapea cada clave de traducción de cada mod: qué declara cada idioma, dónde se usan las claves y qué está mal — claves ausentes, vacías, no declaradas o duplicadas y problemas de codificación. | [Guía](../locale/) |
| `locale_editor` | Ventana de traducciones: todos los textos que le faltan a un idioma, escritos y guardados en el archivo de localización del mod. | [Guía](../locale/) |
| `map2d_base` | Mapas de terreno preparados con regiones exploradas, rumbo del jugador y marcadores. | [Guía](../scenes/) |
| `map2d_editor` | Edita las capas preparadas, los puntos con nombre y las zonas exploradas desde formularios. | [Guía](../editor_tools/) |
| `map_base` | Motor del mapa del mundo: una imagen a pantalla completa del mundo con lugares entre los que viajar; los escenarios los abren, cierran, ocultan y revelan a medida que avanza la historia. | [Guía](../map/) |
| `map_battle` | Encuentros por turnos en el mapa 2D actual. | [Guía](../battle/) |
| `map_battle_editor` | Configura participantes, casillas y habilidades de un encuentro 2D por turnos y pruébalo de forma reversible. | [Guía](../editor_tools/) |
| `map_editor` | Editor de mapas | [Guía](../map/) |
| `menu_base` | El menú principal: empezar o continuar una partida, elegir uno de los juegos instalados, cargar una partida guardada y cambiar el idioma, el sonido y los ajustes de pantalla. | [Guía](../collections/) |
| `mod_manager` | La pantalla Mods y colecciones: qué hay instalado, qué hace cada mod, instalación y actualización desde el catálogo en línea, y de qué mods está hecho cada juego ya preparado. | [Guía](../collections/) |
| `music_pack` | Música compartida para cualquier juego: 22 pistas con listas de exploración, combate y menú principal; un juego puede sustituir las playlists conservando los nombres de las pistas. | [Guía](../musics/) |
| `my_novel_game` | El contenido de la plantilla de novela: un pueblo al atardecer, un bar y una casa unidos por decisiones. Cópialo, renómbralo y haz crecer tu propia historia desde estos tres lugares. | [Guía](../collections/) |
| `npc_barks_base` | Escenas de fondo simultáneas, bocadillos de diálogo y reacciones a frases que oyen los personajes. | [Guía](../scenes/scenarios/background.md) |
| `perf_overlay` | Muestra el tiempo por fotograma, los contadores de recursos y el diagnóstico de la prueba en curso. | [Guía](../testing/) |
| `quests_base` | Motor de misiones: misiones con pasos numerados que los escenarios inician, avanzan y completan, y el panel del diario que las muestra. | [Guía](../quests/) |
| `recruiting` | Los enemigos derrotados pueden capturarse tras una victoria y más tarde luchan del lado del jugador; mientras esperan en la lista de reclutas, viven según sus propias reglas. | [Guía](../recruiting/) |
| `resource_atlas` | Muestra qué mod usa los recursos de cuál y si cada enlace está respaldado por depends: detecta dependencias no declaradas y proveedores duplicados que ningún orden de depends puede decidir. | [Guía](../testing/) |
| `rpg` | Un mundo de tiles que se recorre a pie, al estilo de RPG Maker: movimiento por cuadrícula con WASD, eventos con E/F, teletransportes, encuentros aleatorios; un mapa es una escena cualquiera del juego. | [Guía](../rpg/) |
| `rpg_editor` | Edita los mapas RPG del motor rpg mientras el juego corre: paleta por forma, el mapa en ambas proyecciones, colocaciones (las de otros mods como parches), colisiones, punto de aparición, enlaces de teletransporte y encuentros. Guardar actualiza el mundo al instante. | [Guía](../editor_tools/) |
| `rpg_object_editor` | Edita objetos RPG (superficies, muros, objetos, personajes) mientras corre el juego: formulario según la forma, imagen, celdas, ancla, interacción y herencia. Vista previa cenital e isométrica, dibujada por el propio juego. Un objeto ajeno se edita como parche en tu mod. | [Guía](../editor_tools/) |
| `rpg_plus_game` | Un RPG pequeño y completo: un prólogo que elige la clase, el misterio de la aldea y el bosque, crafteo, comercio, un desierto y combates por turnos. Solo datos y escenarios. | [Guía](../collections/) |
| `scenario_editor` | Editor de escenarios | [Guía](../editor_tools/) |
| `scenario_studio` | Un panel junto al juego en marcha que pausa, avanza paso a paso y edita el escenario en reproducción: puntos de ruptura, reinicios revirtiendo el estado y ediciones en vivo en un mod o en la capa propia de cada juego. | [Guía](../editor_tools/) |
| `scenario_tools_base` | Archivos, sintaxis y modelos de grafos compartidos para escenarios. Sin ventanas. | [Guía](../editor_tools/) |
| `scene_builder` | Constructor de escenas | [Guía](../editor_tools/) |
| `scene_editor` | Editor de escenas | [Guía](../editor_tools/) |
| `schema_base` | Permite a cada mod describir como datos sus acciones de escenario, comandos DSL y campos de datos; las herramientas construyen a partir de estas descripciones formularios, selectores y comprobaciones. | [Guía](../schemas/) |
| `schema_tools` | La ventana Editor de datos y la paleta de comandos: edita con formularios cualquier entidad descrita y arma líneas de escenario comprobadas a partir de los esquemas de los mods. | [Guía](../schemas/) |
| `shell2d_base` | El marco donde se dibuja cualquier juego 2D: el visor de fondos, la barra de herramientas, los slots para paneles y las notificaciones que rellenan los mods de contenido. | [Guía](../editor_tools/) |
| `skills_base` | La colección de cartas de habilidad del jugador: habilidades que abren posibilidades en otras mecánicas, conceden cartas de acción de combate y se suman en el efecto de colección. | [Guía](../skills/) |
| `stat_checks` | Un comando de escenario, check: tira la estadística de un personaje más dados contra una dificultad y ramifica la historia según salga bien o mal. | [Guía](../stats/) |
| `stats_base` | Un motor de estadísticas para cualquier género: estadísticas, arquetipos y rasgos como datos, fórmulas para los números derivados, hojas de personaje, niveles y reservas — se entregan a los combates sin cambios. | [Guía](../stats/) |
| `tile_isometric_base` | Dibuja los mapas de tiles en ángulo, como una cuadrícula de rombos 2:1, de modo que los edificios y los árboles se levantan del suelo. Una de las dos vistas de Tile Rendering. | [Guía](../rpg/) |
| `tile_render_base` | El motor común detrás de los mapas de tiles: convierte la descripción preparada de un mapa en una imagen; el ángulo de visión lo elige un pequeño mod de renderizado por encima. | [Guía](../rpg/) |
| `tile_topdown_base` | Dibuja los mapas de tiles directamente desde arriba, sobre una cuadrícula cuadrada, al estilo de los RPG clásicos en 2D. Una de las dos vistas de Tile Rendering; la usa RPG Plus. | [Guía](../rpg/) |
| `time_base` | El reloj del juego, el día y la noche: las escenas cambian de aspecto con la hora, lámparas y ventanas las iluminan, y una lámpara portátil ayuda al caer la noche. | [Guía](../time/) |
| `tools_base` | Formularios, archivos, traducciones y UI compartidos por los editores. Sin ventanas propias. | [Guía](../editor_tools/) |
| `town_pack` | Escenografía lista para usar en una historia de ciudad pequeña: como fondos, la entrada de la ciudad, el recibidor de una casa y un bar nocturno, junto con el ambiente sonoro del bar. Sin historia dentro. | [Guía](../collections/) |
| `trading` | Tiendas como datos y una ventana de comercio con dos inventarios: los artículos del mercader a un lado, la bolsa del jugador al otro, y el dinero como un objeto corriente. | [Guía](../trading/) |
| `turn_battle_base` | La plataforma bajo cada combate por turnos: inicio desde un escenario, la escena de batalla, victoria y derrota, experiencia y botín; cómo lucha el jugador es cosa de un sistema de combate aparte. | [Guía](../battle/) |
| `ui_base` | La capa de interfaz que comparten todos los juegos: la barra de herramientas, el menú del juego, el indicador de guardado, las notificaciones y el aspecto común de paneles, botones y listas. | [Guía](../editor_tools/) |
| `validator` | Comprueba cada mod sin ejecutar el juego: referencias rotas, comandos de escenario desconocidos, parámetros incorrectos, dependencias ausentes — un informe en cada arranque del juego. | [Guía](../testing/) |
| `village_pack` | Objetos RPG e imágenes individuales: superficies, vegetación, edificios, interiores, contenedores, sprites, arte de combate, enemigos de nieve y perfiles de ambiente editables. | [Guía](../rpg/) |

## Juegos y conjuntos de herramientas

Las siguientes colecciones declaran `kind: game` en `collections/<id>/collection.json`.

- `aquatic_demo`
- `cthangover`
- `gloom_demo`
- `junior_reaper_paper_grief`
- `nature_biomes_demo`
- `nature_demo`
- `novel_template`
- `ognishchanin`
- `rpg_plus`

`frontend` proporciona el menú principal y `dev_tools` agrupa herramientas de creación. `editor_tools` es un paquete de compatibilidad sin código fuente que reúne siete herramientas, disponibles también por separado. `tools_base` suministra interfaz y servicios de archivos comunes. `scenario_tools_base` añade modelos de archivos y grafos de guion.

`rpg__battles` y `turn_battle_base__quests` son integraciones que se cargan cuando están presentes los mods necesarios. Los mods de prueba `test_defaults_and_patches` y `test_integrations` están en `tests/fixtures/mods/` y necesitan activación de pruebas explícita.

- [Colecciones](../collections/)
- [Integraciones](../src/integrations.md)
- [Pruebas](../testing/)
