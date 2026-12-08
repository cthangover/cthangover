# Abedul de ramas horneadas

El abedul procedural pasó de 22 000 triángulos a 2 600 y empezó a verse mejor. Contamos qué variantes probamos, por qué nos quedamos con las tarjetas de ramas horneadas, cómo la semilla cambia el árbol, cómo están organizados los niveles de detalle y qué sostiene la arboleda en la distancia.

- Fecha: 2026-12-06
- Tema: 3D / Nature and vegetation
- Etiquetas: vegetation, procedural, lod, impostors, godot
- Código en el proyecto: vegetation3d_base (privado), temperate_plants_pack (privado), terrain_base (privado), nature_base (privado)
- Página: https://cthangover.ru/articles/birch-generator
- Otros idiomas: [English](https://cthangover.ru/articles/birch-generator.md), [Русский](https://cthangover.ru/articles/birch-generator.ru.md), [中文](https://cthangover.ru/articles/birch-generator.zh.md), [日本語](https://cthangover.ru/articles/birch-generator.ja.md), [한국어](https://cthangover.ru/articles/birch-generator.ko.md), [Tiếng Việt](https://cthangover.ru/articles/birch-generator.vi.md)

## La tarea

El abedul del juego se construye con un generador a partir de una receta y una semilla: no hay modelo en disco, hay un archivo de texto `.plant` y un número.
La primera versión dibujaba las ramas con tubos de verdad y el follaje con tarjetas pequeñas, y costaba 22 440 triángulos por árbol
de nivel cercano. Una arboleda de esos árboles era cara y además no se parecía a un abedul: la copa era rala, las hojas
grandes, no había mechones colgantes.

Hacía falta un árbol de no más de 3 000 triángulos que se reconociera como abedul de cerca y no se desmoronara de lejos, y
que otra semilla diera otro árbol de la misma especie.

![Tres edades del abedul en el valle](https://cthangover.ru/articles/birch-generator/ages.jpg "Abedules jóvenes, medios y maduros en el valle, a 15 m de la cámara. Mediodía, nivel de calidad alto.")

## De dónde partíamos

Las técnicas vienen de capítulos públicos de GPU Gems sobre vegetación. El esquema general se formula allí en pocas palabras: «The trunk and
primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to
add visual complexity.» [1] De ahí surge la decisión principal: el tronco sigue siendo una malla, y todo lo que es más fino
pasa al dibujo de la tarjeta.

Del capítulo sobre SpeedTree tomamos tres cosas. Los bordes del follaje se suavizan mediante la cobertura de muestras de MSAA: «Alpha to coverage
works well for antialiasing what would otherwise be 1-bit transparency cutouts.» [2] La hoja a contraluz
se ilumina aparte: «When a leaf is lit from behind, the major contribution is not reflected light; instead, the
major contribution to the illumination is from transmitted light.» [2] Y los niveles de detalle
no cambian de golpe, sino disolviéndose uno en otro.

El viento sigue el esquema del capítulo sobre Crysis: «we divide animation into two parts: (1) the main bending, which
animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves»
[3]. En nuestro caso la flexión general está fijada en la raíz, y el movimiento fino del follaje se atenúa con la distancia.

![La copa con viento](https://cthangover.ru/articles/birch-generator/wind.webp "La copa de un abedul medio con viento, fuerza 1 en la escala 0–2. El tronco se dobla entero, las ramas y el follaje se mueven por encima de esa flexión.")

## Qué probamos

Cada fila es una receta aparte, montada y filmada en el juego. El número de triángulos se da para el nivel cercano.

| Variante | Triángulos | Qué salió |
| --- | ---: | --- |
| Abedul original | 22 440 | la copa superior llena el 32–34 % del encuadre, hojas grandes |
| Tarjetas que se doblan en los extremos de las ramas | 3 821 | la primera versión era rala y regular; ayudaron la dispersión de longitudes e inclinaciones |
| Doblez transversal de la tarjeta | 8 por tarjeta | la superficie visible de la copa superior +6–9 % con la misma disposición |
| Forma densa y estrecha | — | relleno del 52 % y del 51 % en dos vistas, elegida por su aspecto |
| Esquema de ramas definido a mano con tolerancias | 2 554 | la semilla mueve las ramas dentro de los límites dados, la silueta de la especie se conserva |
| Textura fotográfica de la hoja | la misma malla | área de la silueta +8,5–9,2 %, pero la hoja siguió siendo grande |
| Ramitas como tubos hasta cada tarjeta | 3 922 → 5 956 | las tarjetas dejaron de colgar en el aire a cambio de 2 000 triángulos |
| Marcado manual del atlas | — | abandonado: cada celda exigía puntos y líneas de doblez manuales |
| Ramas horneadas | 2 604 | adoptado |

```mermaid
xychart-beta
    title "Triángulos en el nivel cercano"
    x-axis ["original", "tarjetas dobladas", "esquema de ramas", "ramitas con tubos", "ramas horneadas"]
    y-axis "triángulos" 0 --> 24000
    bar [22440, 3821, 2554, 5956, 2604]
```

![Tres versiones del abedul desde la misma cámara](https://cthangover.ru/articles/birch-generator/versions.jpg "Una cámara, una escala, una luz, semilla 1207. De izquierda a derecha: abedul original (22 440 triángulos), esquema de ramas con ramitas como tubos (5 956), ramas horneadas (2 604).")

De esta serie salieron dos conclusiones que determinaron lo demás.

La primera: el dibujo de la tarjeta importa más que la geometría. Con la misma malla, el cambio de atlas alteraba la copa más que
cualquier ajuste de la disposición. Empezamos a medir la fragmentación del borde del dibujo: el número de transiciones «píxel visible → transparente»
por píxel visible con el lado largo de la celda a 256 px. En el atlas procedural con brote recto era de 0,51–0,58,
en el fotográfico de 0,68–0,78.

La segunda: las ramitas como tubos son un callejón sin salida. En 246 de las 324 tarjetas la base quedaba a más de 7,5 cm de la madera, y
las tarjetas parecían colgadas. Dibujar las ramitas eliminó el hueco y subió el árbol de 3 922 a 5 956 triángulos, pero
la copa siguió siendo un conjunto de brotes rectos.

## La tarjeta: caída y doblez

Otro asunto es la forma de la propia tarjeta. Una tarjeta plana con el dibujo de un brote parece una plancha de contrachapado: de frente
muestra una rama, de canto desaparece, y los brotes salen del tronco en rayos rectos. Pasamos por tres etapas.

**Banda plana.** Una banda que se estrecha hacia el extremo, de tres segmentos a lo largo, seis triángulos, todos en un mismo
plano.

**Caída.** Los mismos seis triángulos, pero la línea axial baja hacia el extremo según una parábola: cuanto más lejos de la
base, más fuerte. El brote empieza a colgar bajo su propio peso.

**Nervio longitudinal.** La tarjeta se divide además a lo largo, por la línea del tallo. El centro sigue su trayectoria y
las dos alas se inclinan hacia abajo. Malla de 3 × 3 vértices, ocho triángulos.

`mods_private/vegetation3d_base/src/Cosmo/CosmoFoldedFoliage.cs` (privado)
```csharp
var fraction = (float)row / segments;
var center = origin + reach * fraction + Vector3.Down * (sag * fraction * fraction);
var width = halfWidth * (1 - .3f * fraction * fraction);
var tangent = reach + Vector3.Down * (2 * sag * fraction);
var foldDepth = width.Length() * foldSlope * (.87f + .13f * Mathf.Sin(Mathf.Pi * fraction));
for (var column = 0; column <= widthSegments; column++)
{
    var u = (float)column / widthSegments;
    var side = 2 * u - 1;
    // Keep the centre of the stem on its original trajectory. Only the wings fold around it.
    vertices.Add(center + width * side - foldAxis * (foldDepth * Mathf.Abs(side)));
```

![Tres etapas de la tarjeta de perfil](https://cthangover.ru/articles/birch-generator/strip-side.jpg "La misma tarjeta vista de perfil: plana, con caída, y con caída y nervio longitudinal. El anclaje, la dirección, el tamaño y el dibujo son iguales.")

![Tres etapas de la tarjeta de canto](https://cthangover.ru/articles/birch-generator/strip-end.jpg "La misma tarjeta de canto, desde el extremo del brote. La plana se comprime en una banda, la que tiene caída se abre gracias a la inclinación, y en la tarjeta con nervio las alas se separan en cuña.")

![Giro de las tres etapas](https://cthangover.ru/articles/birch-generator/strip-turn.webp "Giro de las tres etapas de una misma tarjeta, paso de 10°. La tarjeta plana se colapsa en una línea dos veces por vuelta, la tarjeta con nervio se ve desde cualquier ángulo.")

| Etapa | Triángulos | Doblez por el nervio | Extremo por debajo de la plana |
| --- | ---: | ---: | ---: |
| Banda plana | 6 | 0° | 0 |
| Caída | 6 | 0° | 1,24 m |
| Caída y nervio | 8 | 53° | 1,24 m |

La tarjeta mostrada mide 2,5 m de largo. En las 324 tarjetas del árbol el extremo baja entre 0,23 y 1,57 m (mediana 0,67 m);
el doblez va de 33° a 74° (mediana 50°). Con los 56° fijados en la receta, la dispersión la da la semilla: ángulos iguales se leerían
como un patrón.

![El árbol en las tres etapas de la tarjeta, vista desde abajo](https://cthangover.ru/articles/birch-generator/strip-tree.jpg "El árbol entero en las tres etapas, vista desde abajo hacia la copa. Con tarjetas planas (5 308 triángulos) los brotes salen en rayos; la caída (los mismos 5 308) reúne la copa en mechones colgantes; el nervio (5 956) añade volumen por encima de eso.")

El trabajo principal lo hace la caída: la copa se vuelve de inmediato pesada y con aspecto de abedul. El nervio añade menos, pero
cubre el peor caso, la mirada a lo largo de la tarjeta.

## La rama horneada

La solución es dibujar en la tarjeta no un brote, sino una rama entera: el arco del tallo, las bifurcaciones, los mechones colgantes, los racimos de hojas
pequeñas. Esa rama la construye el mismo generador con el que se construye el árbol, solo que con detalle: con hojas individuales y
ramitas finas. Después se captura de perfil en una celda del atlas.

![Una rama horneada](https://cthangover.ru/articles/birch-generator/bough.jpg "Rama colgante antes de hornearse en una celda, 460 px por metro. La geometría no entra en el juego, entra su captura.")

```mermaid
flowchart TD
    R[Receta .plant y semilla] --> S[Esqueleto: tronco y puntos de soporte de las ramas]
    L[Imagen de una hoja] --> B
    S --> B[Rama detallada: tallo, ramitas, hojas]
    B --> BK[Horneado de perfil en una celda]
    BK --> A[(Atlas 4096: color y transparencia)]
    BK --> D[(Atlas de detalles: normal, rugosidad, transmisión)]
    BK --> C[Descriptor: contorno de la tarjeta, línea del tallo, doblez]
    S --> K[Montaje de la copa: tarjetas sobre los soportes]
    A --> K
    C --> K
    K --> F[Ajuste de los estratos a los límites de la especie]
    F --> M[Mallas LOD0, LOD1, LOD2]
    M --> I[Atlas lejano de vistas]
```

El horneado da lo que no daba el marcado manual. El punto de anclaje, la línea del tallo y la línea de doblez se conocen a partir del
esqueleto de la rama, así que la tarjeta se ajusta automáticamente a la silueta y el dibujo del tallo prolonga el soporte en el árbol.
Junto con el color se escriben las normales y el mapa de transmisión. En el capítulo sobre Crysis el mapa de transmisión lo dibuja el artista: «We
approximate this term by using an artist-made subsurface texture map» [3]; en nuestro caso sale
de la misma geometría que el color, y en el shader del follaje controla el contraluz:

`mods_private/vegetation3d_base/shaders/plant_leaves.gdshader` (privado)
```glsl
ROUGHNESS = card.b;
// ...
if (plant_bough_transmission_gain >= 0.0) {
    BACKLIGHT = vec3(clamp(card.a * plant_bough_transmission_gain, 0.0, 1.0))
        * (1.0 - nature_withering * 0.7);
}
```

![La copa a favor y a contraluz](https://cthangover.ru/articles/birch-generator/backlight.jpg "Un árbol y una cámara: a la izquierda la luz del lado de la cámara, a la derecha la misma luz detrás del árbol. A contraluz la copa no ennegrece, sino que se enciende al trasluz; en una escena neutra la diferencia es moderada.")

El atlas tiene nueve variantes de rama: colgante, cascada densa y rala, abanico plano, arco largo y corto,
apical ascendente y desnuda. Un abedul medio de 12,3 m de alto las lleva sobre 44 soportes. Su madera visible es
solo el tronco: 26 anillos, 12 caras en la base y 6 arriba, 468 triángulos.

![La copa de un abedul medio de cerca](https://cthangover.ru/articles/birch-generator/canopy.jpg "Copa de un abedul medio, semilla 1207, nivel cercano: 2 604 triángulos para todo el árbol.")

![Giro de un abedul medio](https://cthangover.ru/articles/birch-generator/turntable.webp "Giro de 360° con paso de 7,5°, nivel cercano. No hay vistas planas: las tarjetas están en ángulos distintos y dobladas a lo largo del tallo.")

### El pliegue de la tarjeta horneada

La tarjeta horneada ya no lleva un brote, sino una rama entera de unos dos metros de largo, y la caída se resolvió
de otro modo. El rectángulo plano también aquí es bueno solo desde un lado. Por eso la tarjeta de la rama horneada es un abanico de seis
triángulos alrededor de un vértice en la mitad del tallo. La base y el extremo quedan en la línea del tallo, las cuatro esquinas se llevan
hacia atrás y el centro se adelanta:

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughCard.cs` (privado)
```csharp
_ => new[] { new Vector3(min.X, origin.Y, 0), new Vector3(left, max.Y, -.10f),
             new Vector3(right, max.Y, -.11f), new Vector3(max.X, tip.Y, 0),
             new Vector3(right, min.Y, -.11f), new Vector3(left, min.Y, -.10f),
             new Vector3(ridge.X, ridge.Y, .12f) }
```

![La tarjeta de frente: plana, con pliegue, sin malla](https://cthangover.ru/articles/birch-generator/card-face.jpg "La misma rama de 2,08 m de largo de frente: rectángulo plano de dos triángulos, tarjeta LOD0 de seis y ella misma sin malla. El contorno de la tarjeta está recortado según la silueta del dibujo.")

![La misma tarjeta de canto](https://cthangover.ru/articles/birch-generator/card-end.jpg "La misma rama casi de canto (6° respecto al plano). La tarjeta plana se comprime en una banda, la tarjeta con pliegue conserva el ancho: sus mitades miran hacia lados distintos.")

![Giro de la tarjeta plana y de la tarjeta con pliegue](https://cthangover.ru/articles/birch-generator/card-turn.webp "Giro de dos variantes de una misma rama, paso de 10°: a la izquierda la plana, a la derecha la del pliegue. En el momento en que la plana se colapsa en una línea, la segunda sigue visible.")

Medición en una tarjeta y en todo el árbol (semilla 1207, LOD0):

| Magnitud | Valor |
| --- | ---: |
| Pliegue a lo largo del tallo en la tarjeta mostrada | 27° |
| Protrusión del centro respecto al plano | 14,7 cm |
| Desplazamiento del extremo respecto a la tarjeta plana | 6,5 cm, de ellos 2,7 cm hacia abajo |
| Pliegue en todas las tarjetas con nervio (311 de 409) | 24–62°, mediana 35° |

El extremo de la tarjeta casi no baja, y eso no es un error. La caída de la rama bajo su propio peso en la tarjeta horneada está
dibujada: la crea el generador de la rama detallada antes del horneado, y en la celda del atlas entra un arco ya caído.
La geometría solo añade volumen transversal al tallo. En el árbol entero la diferencia entre tarjetas planas y
tarjetas con pliegue se nota menos que en una sola rama, porque hay 409 tarjetas y están en ángulos distintos;
se ve más desde abajo, cuando se mira la copa a lo largo de las ramas.

![La copa desde abajo: tarjetas planas y tarjetas con pliegue](https://cthangover.ru/articles/birch-generator/tree-fold.jpg "Vista desde abajo hacia la copa: a la izquierda las 409 tarjetas sustituidas por rectángulos planos, a la derecha el árbol normal.")

### La métrica que nos engañó

La primera versión horneada pasó todos los criterios numéricos y fue rechazada por su aspecto. La copa se leía como una ondulación
uniforme de manchas sueltas: no había estructura de ramas. La culpable resultó ser la métrica de fragmentación del borde. Crece
cuando el dibujo se descompone en puntos pequeños, y el ajuste de parámetros la maximizaba con toda honestidad.

A la fragmentación le añadimos la cobertura de la celda, el tamaño de los racimos de hojas, la proporción de madera visible y el grosor de la base del tallo.
Después de rehacer la celda, la fragmentación de las ocho variantes frondosas quedó en 0,81–0,86, y en la copa aparecieron arcos
oscuros de ramas. En esa misma pasada dimos con una costura de iluminación: la copa se dividía a lo largo del tronco en una mitad oscura y otra clara. Después del arreglo
la diferencia de brillo de las mitades fue del 4,9 % y del 1,9 % en dos vistas.

## Qué cambia la semilla

La semilla elige las variantes de rama, su giro, su longitud y su lugar en los soportes, y también la curvatura del tronco. Una misma semilla
tiene que dar la misma malla: en dos importaciones independientes de la semilla 1207 coinciden los SHA-256 de vértices e índices,
en la semilla 3079 el hash es otro.

![Seis abedules con semillas distintas](https://cthangover.ru/articles/birch-generator/seeds.jpg "Seis semillas aleatorias de abedul medio, una vista. El contorno de la copa y la posición de los mechones cambian, la especie es la misma.")

![Dieciséis semillas seguidas](https://cthangover.ru/articles/birch-generator/seeds.webp "Dieciséis semillas de una misma receta, cámara fija. Cambian la curvatura del tronco, el contorno de la copa y las ramas bajas; la altura, la anchura y la densidad se mantienen dentro de la especie.")

La libertad de la semilla resultó ser un problema. Definimos un perfil para la especie: la anchura de copa admisible en cada uno de los diez estratos
de altura, promediada en tres vistas. Las dos semillas con las que se ajustó la receta entraban en el perfil. De otras veinte
entraban ocho. Los fallos se concentraban en dos sitios: en el estrato del 30–40 % de la altura, donde empieza la copa completa,
y en la punta.

Corregir todos los estratos habría significado hacer los árboles iguales. Ahora el generador limita solo esos dos. Reúne
los puntos ocupados por el follaje en las tarjetas ya colocadas, mide la extensión en tres direcciones y
escala las ramas del estrato solo si la extensión se salió de los límites de la receta:

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughTierFit.cs` (privado)
```csharp
internal void Fit()
{
    var upperBase = height * .9f;
    heightScale = Math.Min(1, (height + bounds.LeaderRise - upperBase) / Math.Max(.001f, tip - upperBase));
    lowerScale = TierScale(height * .3f, height * .4f, bounds.LowerWidthMin, bounds.LowerWidthMax);
    upperScale = TierScale(upperBase, height, bounds.UpperWidthMin, bounds.UpperWidthMax);
}
```

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (privado)
```json
"TierBounds": {
  "LowerWidthMin": 3.395,
  "LowerWidthMax": 3.66,
  "UpperWidthMin": 2.51,
  "UpperWidthMax": 3.12,
  "LeaderRise": 0.35
}
```

| Comprobación | Antes de la limitación | Después |
| --- | ---: | ---: |
| Semillas dentro del perfil (de 20 de control) | 8 | 19 |
| Mayor cambio de anchura de estrato en la semilla admitida 1207 | — | 2,13 % |

![Dos semillas sin limitación de estratos y con ella](https://cthangover.ru/articles/birch-generator/tierfit.jpg "Semillas 1967472521 y 1408719565: en cada pareja, a la izquierda sin limitación de estratos, a la derecha con ella. El número de tarjetas y la altura son iguales, se desplaza la disposición. La corrección es pequeña a propósito: a ojo los árboles casi coinciden, la diferencia la capta la medición de la anchura del estrato.")

El fallo que queda es la semilla 1967472521: la anchura en el estrato del 60–70 % supera la tolerancia (+18,78 % con ±15 %). Ese estrato
el generador no lo limita, y lo dejamos como está.

## Niveles de detalle

El árbol tiene tres mallas y un atlas lejano. Los niveles están descritos en la receta, no se derivan simplificando la malla terminada.

| Nivel | Triángulos | Tronco | Tarjetas |
| --- | ---: | --- | --- |
| LOD0 | 2 604 | 468 triángulos: 26 anillos, 12 y 6 caras | 409, en promedio 5,2 triángulos por tarjeta |
| LOD1 | 1 114 | 138 triángulos: 11 anillos, 8 y 5 caras | 409, en promedio 2,4 por tarjeta |
| LOD2 | 479 | 44 triángulos: 7 anillos, 4 y 3 caras | 304, en promedio 1,4 por tarjeta |
| Atlas lejano | rectángulo | — | capturas del modelo desde distintos lados |

En la receta el nivel se define por la fracción de tarjetas conservadas, el número de caras del tronco y el límite de triángulos:

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (privado)
```json
"BaseSides": 8,
"UpperSides": 5,
"Keep": 1,
"TriangleLimit": 1300
...
"BaseSides": 4,
"UpperSides": 3,
"Keep": 0.7,
"TriangleLimit": 500
```

Lo importante aquí es el nivel intermedio. En él no se ha quitado ninguna tarjeta: se simplifica la forma de la propia tarjeta y el tronco.
La silueta de la copa y su volumen siguen igual, por eso el cambio LOD0 → LOD1 casi no se ve. Esto se aparta del consejo
habitual de reducir el número de tarjetas con la distancia: «As a tree recedes into the distance, larger but fewer leaf clump
billboards can be used.» [1] Nosotros quitamos tarjetas solo en el tercer nivel: quedan 304 de 409.

![Los tres niveles de detalle](https://cthangover.ru/articles/birch-generator/lods.jpg "LOD0, LOD1 y LOD2 de un abedul medio desde una misma vista: 2 604, 1 114 y 479 triángulos.")

![La malla de los tres niveles](https://cthangover.ru/articles/birch-generator/wire.jpg "Malla de LOD0, LOD1 y LOD2. En los dos primeros el número de tarjetas es el mismo y lo que se vuelve más rala es la malla dentro de la tarjeta; en el tercero, las tarjetas son más grandes y hay menos.")

![Cuatro tarjetas en dos niveles](https://cthangover.ru/articles/birch-generator/cards.jpg "Cuatro tarjetas de copa: el dibujo, la malla LOD0 sobre el dibujo y la malla LOD1. En LOD0 la tarjeta está recortada según la silueta de la rama y doblada, en LOD1 es casi un cuadrilátero plano con el mismo dibujo.")

Con el nivel de calidad alto, en el mapa nuevo las transiciones quedan así (medición en el juego el 8 de diciembre de 2026, distancia de la cámara
a la base del árbol):

| Transición | Punto medio | Zona de mezcla |
| --- | ---: | ---: |
| LOD0 → LOD1 | 26,9 m | 23,3–30,5 m |
| LOD1 → LOD2 | 50,2 m | 46,6–53,8 m |
| LOD2 → atlas lejano | 72,8 m | 58,2–87,3 m |

En la zona de mezcla se dibujan los dos niveles. En SpeedTree se hace así: «To cross-fade between LODs, two LOD models
are drawn simultaneously with differing alpha-test reference values.» [2] Ahí mismo se nombra el precio:
en el centro de la transición el árbol es más transparente de lo necesario. En nuestro caso los niveles vecinos comparten los píxeles con un mismo ruido,
y cada píxel va a parar exactamente a uno de los dos:

`mods_private/vegetation3d_base/shaders/plant_wind.gdshaderinc` (privado)
```glsl
void plant_lod_fragment(vec2 pixel) {
    if (plant_lod_level < 0.0) return;
    float width = plant_lod_ranges.w;
    float first = smoothstep(plant_lod_ranges.x - width, plant_lod_ranges.x + width, plant_lod_distance);
    float second = smoothstep(plant_lod_ranges.y - width, plant_lod_ranges.y + width, plant_lod_distance);
    float noise = fract(52.9829189 * fract(dot(pixel, vec2(0.06711056, 0.00583715))));
    if (plant_lod_level < 0.5 ? noise < first
        : plant_lod_level < 1.5 ? (noise >= first || noise < second)
        : noise >= second) discard;
    // ...
}
```

El nivel cercano descarta el píxel cuando el ruido es menor que el umbral; el siguiente lo descarta en el caso contrario.
La cobertura total en la transición sigue completa, no hace falta ordenar.

![Un abedul a seis distancias](https://cthangover.ru/articles/birch-generator/fade.jpg "Un abedul en el mapa a 21, 27, 47, 60, 73 y 86 m; la focal se alarga de modo que el árbol ocupe el mismo tamaño en el encuadre. 27 y 47 m quedan dentro de las zonas de mezcla de mallas, 60–86 m es la transición al atlas lejano. Con un ángulo de visión normal el árbol a esas distancias es varias veces menor.")

## El plano lejano

Más allá de 73 m el árbol es un rectángulo con un atlas de vistas capturado del mismo modelo directamente en el juego
(`mods_private/terrain_base/src/Scatter/TerrainImpostor.cs`). Aquí aparecieron dos defectos que no se ven en el taller de árboles.

**Atlas vacío.** Tras reemplazar el abedul del valle por el nuevo, las copas lejanas desaparecieron: del árbol quedaba el tronco. En
los atlas de vistas el follaje ocupaba el 0,53–0,68 % del área. Para comparar, el roble en la misma pasada tenía el 19,3 %. La captura
para el atlas perdía el follaje fino horneado. Después de corregir la toma, la cobertura pasó al 8,05 %, 9,47 % y 9,77 % para el abedul joven,
el medio y el maduro, y la copa sigue visible más allá de 85 m.

**Motas en el borde.** A 15 m el borde del follaje parpadeaba en píxeles sueltos: el dibujo es fino, y a esa distancia el muestreo de
transparencia cae unas veces en la hoja y otras fuera. El sesgo del nivel de mip para la transparencia redujo el número de píxeles sueltos
por fotograma de 132 a 86 en el abedul medio y de 215 a 144 en el maduro.

En la unión de la malla y el atlas lejano el color de la copa difiere en menos de 3 unidades ΔE al mediodía y al crepúsculo para las
tres edades. El atlas lejano se lee algo más oscuro y más menudo que la malla; la transición recorre toda la zona
de mezcla y no da tirones.

![Malla y atlas lejano a 65 metros](https://cthangover.ru/articles/birch-generator/impostor.jpg "Un abedul a 65 m con un objetivo de focal larga: a la izquierda LOD2 forzado, a la derecha el atlas lejano forzado. El atlas es más basto y más oscuro, los mechones finos se funden en manchas. En el juego empieza a asomar a partir de 58 m y sustituye por completo la malla hacia 87 m, cuando el árbol con un ángulo de visión normal ocupa una parte pequeña del encuadre.")

![La arboleda a 40 metros](https://cthangover.ru/articles/birch-generator/grove-40m.jpg "Una arboleda en una colina a 40 m, mediodía: 13 abedules de tres edades, la disposición normal del valle.")

![La misma arboleda a 80 metros](https://cthangover.ru/articles/birch-generator/grove-80m.jpg "La misma arboleda a 80 m. Toma en el mapa anterior, donde la transición al atlas lejano terminaba a 78 m: los ocho árboles del encuadre ya están dibujados con el atlas.")

## La corteza

El tronco es la única malla visible del árbol, y de cerca lo sostienen tres capas del shader de corteza: color, mapa de normales y
mapa de rugosidad con brillo. En la base el color se oscurece, y en las bifurcaciones la textura se proyecta por tres ejes para no
estirarse en la unión.

La cuarta capa es el paralaje: la altura del relieve está en el canal alfa del mapa de normales, y el shader desplaza las coordenadas
de textura a lo largo del rayo de vista. En el nivel alto es una marcha de cinco pasos con afinado del punto de intersección,
alcance de 10 m:

`mods_private/nature_base/src/NatureBarkShader.cs` (privado)
```glsl
vec2 bark_depth_offset(sampler2D surface_map, vec2 uv, vec2 dx, vec2 dy, vec2 ray) {
    float above = 1.0 - textureGrad(surface_map, uv, dx, dy).a;
    if (nature_bark_quality == 1) return uv + ray * above;
    const float stride = 0.2;
    vec2 step_uv = ray * stride;
    for (int step_id = 1; step_id <= 5; step_id++) {
        uv += step_uv;
        float below = 1.0 - textureGrad(surface_map, uv, dx, dy).a - float(step_id) * stride;
        if (below <= 0.0) return uv + step_uv * (below / max(above - below, 0.0001));
        above = below;
    }
    return uv;
}
```

En el abedul esta capa no aporta nada, y la toma para el artículo lo mostró. La profundidad entra en el shader dividida por el
tamaño de la loseta de corteza:

`mods_private/vegetation3d_base/src/PlantPrepared.cs` (privado)
```csharp
animatedBark.SetShaderParameter("bark_parallax_depth", source.Recipe.BarkParallaxDepth / source.Recipe.BarkUvMetres);
```

| Receta | Profundidad | Loseta de corteza | Desplazamiento en coordenadas de textura |
| --- | ---: | ---: | ---: |
| Abedul medio | 2 mm | 10 m | 0,0002 |
| Abedul maduro | 2 mm | 20,5 m | 0,0001 |
| Roble | 8 mm | 1,2 m | 0,0067 |

| Comparación de fotogramas (1,08 millones de píxeles) | Píxeles con diferencia mayor que 8/255 |
| --- | ---: |
| Abedul maduro, paralaje desactivado y activado | 42 |
| Abedul medio, paralaje desactivado y activado | unos 340 |
| Abedul maduro, sin mapa de normales y con él | 87 550 |
| Roble, paralaje desactivado y activado | unos 142 000 |

![Corteza de abedul y de roble sin paralaje y con él](https://cthangover.ru/articles/birch-generator/bark.jpg "De izquierda a derecha: tronco de abedul medio sin paralaje y con él, tronco de roble sin paralaje y con él. En el abedul los fotogramas coinciden, en el roble las grietas reciben profundidad.")

![Base de un abedul maduro sin mapa de normales y con él](https://cthangover.ru/articles/birch-generator/bark-normal.jpg "Base de un abedul maduro a 1,2 m: solo color y color con mapa de normales. El relieve lo da el mapa de normales, pero la propia textura a esa distancia está borrosa: una loseta está estirada sobre 20,5 m de tronco.")

La conclusión es simple: el relieve de la corteza de abedul está ahora enteramente en el mapa de normales, y el paralaje del abedul está activado en la receta,
pero no funciona. Para que funcione, primero hace falta una corteza con loseta más fina al menos en la base.

## Tres edades

Una sola receta para la arboleda es poco: árboles iguales en altura delatan el generador más que las ramas repetidas. Con el
mismo mecanismo están hechos el abedul joven y el maduro. En el valle se mezclan en proporciones del 25 %, 60 % y 15 %.

| Edad | Altura | Triángulos LOD0 / LOD1 / LOD2 | Diferencias |
| --- | ---: | ---: | --- |
| Joven | 6,1 m | 1 458 en LOD0 | follaje desde 1,7 m, más claro que el medio, corteza sin placas oscuras |
| Medio | 12,3–12,6 m | 2 604 / 1 114 / 479 | copa estrecha, base del tronco oscura y corta |
| Maduro | 17,3–18,4 m | hasta 4 820 / 2 010 / 696 | siete ramas esqueléticas con tubos, copa de unos 7 m, mechones de 1,0–1,6 m |

El abedul maduro se obtuvo al principio agrandando el medio, y no funcionó: la columna grande se leía como un poste con
un manojo. El árbol viejo está construido de otra manera, por eso tiene su propio esqueleto: siete ramas gruesas en malla y 28 ramas de segundo
orden, en las que ya se apoyan las tarjetas. El relleno de la copa pasó del 39,8–42,9 % al 60,3–67,9 % en cinco semillas y
seis vistas.

![Tres edades a la misma escala](https://cthangover.ru/articles/birch-generator/ages-scale.jpg "Abedules jóvenes, medios y maduros a la misma escala: 6,1, 12,6 y 18,4 m; 1 458, 2 604 y 4 796 triángulos.")

![El hueco de la copa madura antes y después](https://cthangover.ru/articles/birch-generator/notch.jpg "Un tramo de la copa madura a 10 m antes y después de añadir ramas de segundo orden: el claro junto al tronco no se cerró del todo.")

## El coste

Mediciones en una RTX 4070 Ti, Forward+, alternando las variantes A–B–B–A.

| Medición | Antes | Ramas horneadas |
| --- | ---: | ---: |
| Banco de pruebas de 64 árboles, tiempo de GPU, mediana (antes — la versión con esquema de ramas) | 1,24–1,35 ms | 0,94 ms |
| Entrada al patio del valle (antes — el abedul original) | 17,11 s | 16,62 s |

En el recorrido por el valle con el nuevo abedul hubo un 4,1 % menos de llamadas de dibujo y un 16,3 % menos de tiempo de GPU.

El atlas de ramas consta de dos texturas de 4096 × 4096 por especie, comunes para todas las edades y semillas.

## La receta completa

Todo el árbol está descrito en un solo archivo. Abajo, la receta del abedul medio sin recortes: tronco, estratos de la copa, variantes de
ramas, niveles de detalle, corteza y límites de los estratos.

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (privado) · 354 líneas · 7.5 KB · descargar: https://cthangover.ru/articles/birch-generator/birch_baked_column.plant
```json
{
  "Format": "cth.plant.v1",
  "Species": "birch_baked_column",
  "GrowthForm": "branching",
  "AuthoringCategory": "tree",
  "Seed": 1207,
  "Height": 12.33,
  "Radius": 0.066,
  "Trunks": 1,
  "TrunkQuality": 2,
  "Lean": 0.027,
  "Wobble": 0.24,
  "Flare": 0.0,
  "Branches": [],
  "BarkVisible": true,
  "LeafDouble": false,
  "LeafTip": false,
  "LeafTint": [
    1.36,
    1.252,
    1.43
  ],
  "LeafSpecular": 0.02,
  "WindResponse": 0.067,
  "TrunkWindResponse": 0.012,
  "MaxTriangles": 3000,
  "BoughAtlas": "boughs/birch_bough_atlas.json",
  "BoughCrown": {
    "PrimarySupports": 44,
    "RollDegrees": 49,
    "EnvelopeScale": 1.095,
    "Trunk": {
      "RingHeightFractions": [
        0,
        0.004,
        0.009,
        0.017,
        0.029,
        0.042,
        0.054,
        0.068,
        0.084,
        0.101,
        0.117,
        0.134,
        0.15,
        0.161,
        0.185,
        0.225,
        0.28,
        0.34,
        0.408,
        0.47,
        0.54,
        0.615,
        0.69,
        0.748,
        0.78,
        0.797
      ],
      "RadiusMetres": [
        0.112,
        0.105,
        0.094,
        0.084,
        0.075,
        0.066,
        0.063,
        0.061,
        0.06,
        0.0585,
        0.057,
        0.0555,
        0.055,
        0.054,
        0.053,
        0.052,
        0.054,
        0.052,
        0.049,
        0.048,
        0.045,
        0.043,
        0.033,
        0.026,
        0.016,
        0.006
      ],
      "BaseSides": 12,
      "UpperSides": 6,
      "DenseBaseHeight": 2,
      "BaseSweepMetres": 0.091
    },
    "Bands": [
      {
        "Cards": 0,
        "RadiusMin": 0.15,
        "RadiusMax": 0.45,
        "PitchMin": -8,
        "PitchMax": 26,
        "ScaleMin": 0.57,
        "ScaleMax": 0.82,
        "VariantWeights": {
          "bare-lateral": 6,
          "short-tip": 3,
          "sparse-cascade": 2
        }
      },
      {
        "Cards": 3,
        "RadiusMin": 0.55,
        "RadiusMax": 1.2,
        "PitchMin": -5,
        "PitchMax": 9,
        "ScaleMin": 0.59,
        "ScaleMax": 0.76,
        "VariantWeights": {
          "short-tip": 4,
          "sparse-cascade": 3,
          "bare-lateral": 3
        },
        "Basal": {
          "Sectors": 2,
          "HeadingDegrees": 9,
          "SpreadDegrees": 3,
          "ReachMin": 0.81,
          "ReachMax": 0.89
        }
      },
      {
        "Cards": 5,
        "RadiusMin": 0.31,
        "RadiusMax": 0.89,
        "PitchMin": -12,
        "PitchMax": 21,
        "ScaleMin": 0.75,
        "ScaleMax": 0.92,
        "VariantWeights": {
          "short-tip": 4,
          "sparse-cascade": 4,
          "bare-lateral": 6
        },
        "Basal": {
          "Sectors": 4,
          "HeadingDegrees": 13,
          "SpreadDegrees": 6,
          "ReachMin": 1.24,
          "ReachMax": 1.37
        }
      },
      {
        "Cards": 5,
        "RadiusMin": 0.45,
        "RadiusMax": 1.1,
        "PitchMin": -14,
        "PitchMax": 18,
        "ScaleMin": 0.53,
        "ScaleMax": 0.74,
        "VariantWeights": {
          "bare-lateral": 6,
          "short-tip": 3,
          "sparse-cascade": 2
        },
        "Basal": {
          "Sectors": 4,
          "HeadingDegrees": 12,
          "SpreadDegrees": 6,
          "ReachMin": 1.44,
          "ReachMax": 1.62
        }
      },
      {
        "Cards": 27,
        "RadiusMin": 0.55,
        "RadiusMax": 1.52,
        "PitchMin": -10,
        "PitchMax": 50,
        "ScaleMin": 0.5883,
        "ScaleMax": 0.917,
        "VariantWeights": {
          "sparse-cascade": 4,
          "pendulous": 6,
          "long-arch": 3,
          "bare-lateral": 3
        }
      },
      {
        "Cards": 62,
        "RadiusMin": 0.68,
        "RadiusMax": 1.8,
        "PitchMin": -10,
        "PitchMax": 51,
        "ScaleMin": 0.6662,
        "ScaleMax": 1.0036,
        "VariantWeights": {
          "pendulous": 6,
          "long-arch": 4,
          "dense-cascade": 10,
          "flat-fan": 3,
          "bare-lateral": 1
        }
      },
      {
        "Cards": 88,
        "RadiusMin": 0.64,
        "RadiusMax": 1.79,
        "PitchMin": -10,
        "PitchMax": 52,
        "ScaleMin": 0.6575,
        "ScaleMax": 1.0122,
        "VariantWeights": {
          "pendulous": 6,
          "dense-cascade": 10,
          "short-arch": 3,
          "flat-fan": 3,
          "bare-lateral": 1
        }
      },
      {
        "Cards": 87,
        "RadiusMin": 0.6,
        "RadiusMax": 1.68,
        "PitchMin": -7,
        "PitchMax": 61,
        "ScaleMin": 0.6315,
        "ScaleMax": 0.9343,
        "VariantWeights": {
          "pendulous": 6,
          "dense-cascade": 10,
          "short-arch": 4,
          "flat-fan": 3,
          "ascending-leader": 3
        }
      },
      {
        "Cards": 78,
        "RadiusMin": 0.46108999999999994,
        "RadiusMax": 1.62,
        "PitchMin": 20,
        "PitchMax": 69,
        "ScaleMin": 0.5292,
        "ScaleMax": 0.8304,
        "VariantWeights": {
          "ascending-leader": 8,
          "short-tip": 5,
          "short-arch": 5,
          "pendulous": 2
        }
      },
      {
        "Cards": 10,
        "RadiusMin": 0.2,
        "RadiusMax": 0.62,
        "PitchMin": 66,
        "PitchMax": 81,
        "ScaleMin": 0.72,
        "ScaleMax": 0.97,
        "VariantWeights": {
          "ascending-leader": 9,
          "short-tip": 4
        }
      }
    ],
    "Cutout": 0.366,
    "Lods": [
      {
        "RingIndices": [
          0,
          2,
          4,
          6,
          9,
          13,
          16,
          19,
          21,
          23,
          25
        ],
        "BaseSides": 8,
        "UpperSides": 5,
        "Keep": 1,
        "TriangleLimit": 1300
      },
      {
        "RingIndices": [
          0,
          4,
          9,
          14,
          19,
          23,
          25
        ],
        "BaseSides": 4,
        "UpperSides": 3,
        "Keep": 0.7,
        "TriangleLimit": 500
      }
    ],
    "TierBounds": {
      "LowerWidthMin": 3.395,
      "LowerWidthMax": 3.66,
      "UpperWidthMin": 2.51,
      "UpperWidthMax": 3.12,
      "LeaderRise": 0.35
    }
  },
  "BarkTexture": "textures/birch_column_forest_bark.png",
  "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png",
  "BarkRoughnessTexture": "textures/birch_column_dry_roughness.png",
  "BarkUvMetres": 10.0,
  "BarkUvFitTaper": false,
  "BarkParallaxDepth": 0.002,
  "BarkTaperDensityMultiplier": 8,
  "TextureSets": [
    {
      "Id": "forest",
      "Variants": [
        {
          "BarkTexture": "textures/birch_column_forest_bark.png",
          "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png"
        },
        {
          "BarkTexture": "textures/birch_column_field_bark.png",
          "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png"
        },
        {
          "BarkTexture": "textures/birch_column_swamp_bark.png",
          "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png"
        }
      ]
    },
    {
      "Id": "field",
      "Variants": [
        {
          "BarkTexture": "textures/birch_column_field_bark.png",
          "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png"
        }
      ]
    },
    {
      "Id": "swamp",
      "Variants": [
        {
          "BarkTexture": "textures/birch_column_swamp_bark.png",
          "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png"
        }
      ]
    }
  ],
  "BarkSpecular": 0.085
}
```

## Lo que queda

- Una semilla de veinte se sale del perfil en un estrato que el generador no limita.
- El atlas lejano es más oscuro y más menudo que la malla. La transición es suave, pero la diferencia existe.
- En el valle, las copas a 10 m se desvían en relleno hasta 4 puntos porcentuales respecto al taller de árboles.
- En el hueco de la copa madura hay menos cielo (91 % → 48 % en el tramo de control), pero el hueco mismo se ve.
- El paralaje de la corteza del abedul no se ve, y la base de un abedul maduro de cerca está borrosa: la textura está estirada sobre 10–20 m de tronco.
- El pino y la picea todavía no llegan al abedul con el mismo procedimiento: con 6 mil triángulos de cerca falta
  detalle. El mecanismo es el mismo, el dibujo de la rama para las coníferas tiene que ser otro.

## Referencias

1. David Whatley. [GPU Gems 2, Chapter 1. Toward Photorealism in Virtual Botany](https://developer.nvidia.com/gpugems/gpugems2/part-i-geometric-complexity/chapter-1-toward-photorealism-virtual-botany). NVIDIA Developer. consultado el 2026-12-08.
   - Cita: “The trunk and primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to add visual complexity.”
   - Cita: “As a tree recedes into the distance, larger but fewer leaf clump billboards can be used.”
2. Alexander Kharlamov, Iain Cantlay, Yury Stepanenko. [GPU Gems 3, Chapter 4. Next-Generation SpeedTree Rendering](https://developer.nvidia.com/gpugems/gpugems3/part-i-geometry/chapter-4-next-generation-speedtree-rendering). NVIDIA Developer. consultado el 2026-12-08.
   - Cita: “Alpha to coverage works well for antialiasing what would otherwise be 1-bit transparency cutouts.”
   - Cita: “When a leaf is lit from behind, the major contribution is not reflected light; instead, the major contribution to the illumination is from transmitted light.”
   - Cita: “To cross-fade between LODs, two LOD models are drawn simultaneously with differing alpha-test reference values.”
   - Respalda nuestra conclusión: “at some points during a transition, the overall tree is still more transparent than we would like”
3. Tiago Sousa. [GPU Gems 3, Chapter 16. Vegetation Procedural Animation and Shading in Crysis](https://developer.nvidia.com/gpugems/gpugems3/part-iii-rendering/chapter-16-vegetation-procedural-animation-and-shading-crysis). NVIDIA Developer. consultado el 2026-12-08.
   - Cita: “we divide animation into two parts: (1) the main bending, which animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
   - Cita: “We approximate this term by using an artist-made subsurface texture map”
