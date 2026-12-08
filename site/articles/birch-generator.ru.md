# Берёза из запечённых ветвей

Процедурная берёза прошла путь от 22 тысяч треугольников до 2,6 тысячи и стала выглядеть лучше. Рассказываем, какие варианты пробовали, почему остановились на карточках с запечёнными ветвями, как зерно меняет дерево, как устроены уровни детализации и что держит рощу на дальнем плане.

- Дата: 2026-12-06
- Тема: 3D / Природа и растительность
- Теги: vegetation, procedural, lod, impostors, godot
- Исходники в проекте: vegetation3d_base (приватный), temperate_plants_pack (приватный), terrain_base (приватный), nature_base (приватный)
- Страница: https://cthangover.ru/articles/birch-generator
- Другие языки: [English](https://cthangover.ru/articles/birch-generator.md), [Español](https://cthangover.ru/articles/birch-generator.es.md), [中文](https://cthangover.ru/articles/birch-generator.zh.md), [日本語](https://cthangover.ru/articles/birch-generator.ja.md), [한국어](https://cthangover.ru/articles/birch-generator.ko.md), [Tiếng Việt](https://cthangover.ru/articles/birch-generator.vi.md)

## Задача

Берёза в игре строится генератором по рецепту и зерну: модели на диске нет, есть текстовый файл `.plant` и число.
Первая версия честно рисовала ветви трубками, а листву мелкими карточками, и стоила 22 440 треугольников на дерево
ближнего уровня. Роща из таких деревьев была дорогой и при этом не походила на берёзовую: крона редкая, листья
крупные, свисающих прядей нет.

Нужно было дерево в пределах 3 000 треугольников, которое узнаётся как берёза вблизи и не разваливается вдали, и
чтобы другое зерно давало другое дерево той же породы.

![Три возраста берёзы в долине](https://cthangover.ru/articles/birch-generator/ages.jpg "Молодая, средняя и зрелая берёзы в долине, 15 м до камеры. Полдень, высокая ступень качества.")

## От чего отталкивались

Приёмы взяты из открытых глав GPU Gems о растительности. Общая схема там сформулирована коротко: «The trunk and
primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to
add visual complexity.» [1] Отсюда главное решение: ствол остаётся сеткой, а всё, что тоньше,
уходит в рисунок на карточке.

Из главы о SpeedTree мы взяли три вещи. Края листвы сглаживаются через покрытие выборок MSAA: «Alpha to coverage
works well for antialiasing what would otherwise be 1-bit transparency cutouts.» [2] Лист на просвет
освещается отдельно: «When a leaf is lit from behind, the major contribution is not reflected light; instead, the
major contribution to the illumination is from transmitted light.» [2] И уровни детализации
сменяются не щелчком, а растворением одного в другом.

Ветер устроен по схеме из главы о Crysis: «we divide animation into two parts: (1) the main bending, which
animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves»
[3]. У нас общий изгиб закреплён в корне, а мелкое движение листвы затухает с расстоянием.

![Крона на ветру](https://cthangover.ru/articles/birch-generator/wind.webp "Крона средней берёзы на ветру, сила 1 по шкале 0–2. Ствол гнётся целиком, ветви и листва движутся поверх этого изгиба.")

## Что пробовали

Каждая строка — отдельный рецепт, собранный и снятый в игре. Число треугольников дано для ближнего уровня.

| Вариант | Треугольников | Что получилось |
| --- | ---: | --- |
| Исходная берёза | 22 440 | верхняя крона заполняет 32–34% рамки, листья крупные |
| Сгибаемые карточки на концах веток | 3 821 | первая версия редкая и регулярная; помогли разброс длин и наклонов |
| Поперечный сгиб карточки | 8 на карточку | видимая площадь верхней кроны +6–9% при той же расстановке |
| Густая узкая форма | — | заполнение 52% и 51% в двух ракурсах, выбрана по виду |
| Авторская схема ветвей с допусками | 2 554 | зерно двигает ветви в заданных пределах, силуэт породы сохраняется |
| Фотографическая фактура листа | та же сетка | площадь силуэта +8,5–9,2%, но лист остался крупным |
| Прутики трубками до каждой карточки | 3 922 → 5 956 | карточки перестали висеть в воздухе ценой 2 000 треугольников |
| Ручная разметка атласа | — | брошено: каждая ячейка требовала ручных точек и линий сгиба |
| Запечённые ветви | 2 604 | принято |

```mermaid
xychart-beta
    title "Треугольников на ближнем уровне"
    x-axis ["исходная", "сгибаемые карточки", "схема ветвей", "прутики трубками", "запечённые ветви"]
    y-axis "треугольники" 0 --> 24000
    bar [22440, 3821, 2554, 5956, 2604]
```

![Три версии берёзы с одной камеры](https://cthangover.ru/articles/birch-generator/versions.jpg "Одна камера, один масштаб, один свет, зерно 1207. Слева направо: исходная берёза (22 440 треугольников), схема ветвей с прутиками трубками (5 956), запечённые ветви (2 604).")

Два вывода из этой серии определили дальнейшее.

Первый: рисунок на карточке важнее геометрии. При одной и той же сетке смена атласа меняла крону сильнее, чем
любая правка расстановки. Мы стали мерить дробность края рисунка: число переходов «видимый пиксель → прозрачный»
на видимый пиксель при длинной стороне ячейки 256 px. У процедурного атласа с прямым побегом она была 0,51–0,58,
у фотографического 0,68–0,78.

Второй: прутики трубками — тупик. У 246 карточек из 324 основание отстояло от древесины дальше 7,5 см, и
карточки выглядели висящими. Дорисовка прутиков убрала зазор и подняла дерево с 3 922 до 5 956 треугольников, а
крона осталась набором прямых побегов.

## Карточка: провисание и сгиб

Отдельная история — форма самой карточки. Плоская карточка с рисунком побега выглядит листом фанеры: в лицо она
показывает ветку, с торца исчезает, а побеги торчат из ствола прямыми лучами. Мы прошли три стадии.

**Плоская полоса.** Сужающаяся к концу полоса из трёх отрезков по длине, шесть треугольников, все в одной
плоскости.

**Провисание.** Те же шесть треугольников, но осевая линия опускается к концу по параболе: чем дальше от
основания, тем сильнее. Побег начинает свисать под собственным весом.

**Продольное ребро.** Карточка делится ещё и вдоль, по линии стебля. Середина остаётся на своей траектории, а
два крыла отгибаются вниз. Сетка 3 × 3 вершины, восемь треугольников.

`mods_private/vegetation3d_base/src/Cosmo/CosmoFoldedFoliage.cs` (приватный)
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

![Три стадии карточки сбоку](https://cthangover.ru/articles/birch-generator/strip-side.jpg "Одна и та же карточка сбоку: плоская, с провисанием, с провисанием и продольным ребром. Крепление, направление, размер и рисунок одинаковы.")

![Три стадии карточки с торца](https://cthangover.ru/articles/birch-generator/strip-end.jpg "Та же карточка с торца, со стороны конца побега. Плоская сжата в полосу, провисшая раскрывается за счёт наклона, у карточки с ребром крылья расходятся клином.")

![Облёт трёх стадий](https://cthangover.ru/articles/birch-generator/strip-turn.webp "Облёт трёх стадий одной карточки, шаг 10°. Плоская карточка дважды за оборот схлопывается в линию, карточка с ребром видна под любым углом.")

| Стадия | Треугольников | Сгиб по ребру | Конец ниже плоской |
| --- | ---: | ---: | ---: |
| Плоская полоса | 6 | 0° | 0 |
| Провисание | 6 | 0° | 1,24 м |
| Провисание и ребро | 8 | 53° | 1,24 м |

Показанная карточка длиной 2,5 м. По всем 324 карточкам дерева конец опускается на 0,23–1,57 м (медиана 0,67 м),
сгиб составляет 33–74° (медиана 50°). При заданных в рецепте 56° разброс даёт зерно: одинаковые углы читались бы
как узор.

![Дерево на трёх стадиях карточки, вид снизу](https://cthangover.ru/articles/birch-generator/strip-tree.jpg "Дерево целиком на трёх стадиях, вид снизу в крону. С плоскими карточками (5 308 треугольников) побеги торчат лучами; провисание (те же 5 308) собирает крону в свисающие пряди; ребро (5 956) добавляет объём поверх этого.")

Основную работу делает провисание: крона сразу становится тяжёлой и берёзовой. Ребро добавляет меньше, зато
закрывает худший случай, взгляд вдоль карточки.

## Запечённая ветвь

Решение — рисовать на карточке не побег, а целую ветвь: дугу стебля, развилки, свисающие пряди, кисти мелких
листьев. Такую ветвь строит тот же генератор, которым строится дерево, только подробно: с отдельными листьями и
тонкими прутиками. Затем она снимается сбоку в ячейку атласа.

![Одна запечённая ветвь](https://cthangover.ru/articles/birch-generator/bough.jpg "Свисающая ветвь перед запеканием в ячейку, 460 px на метр. Геометрия в игру не попадает, попадает её снимок.")

```mermaid
flowchart TD
    R[Рецепт .plant и зерно] --> S[Скелет: ствол и точки опоры ветвей]
    L[Изображение одного листа] --> B
    S --> B[Подробная ветвь: стебель, прутики, листья]
    B --> BK[Запекание сбоку в ячейку]
    BK --> A[(Атлас 4096: цвет и прозрачность)]
    BK --> D[(Атлас деталей: нормаль, шероховатость, просвет)]
    BK --> C[Описатель: контур карточки, линия стебля, сгиб]
    S --> K[Сборка кроны: карточки на опорах]
    A --> K
    C --> K
    K --> F[Подгонка ярусов под границы породы]
    F --> M[Сетки LOD0, LOD1, LOD2]
    M --> I[Дальний атлас ракурсов]
```

Запекание даёт то, чего не давала ручная разметка. Точка крепления, линия стебля и линия сгиба известны из
скелета ветви, поэтому карточка подгоняется под силуэт автоматически и рисунок стебля продолжает опору на дереве.
Вместе с цветом пишутся нормали и карта просвета. В главе о Crysis карта просвета рисуется художником: «We
approximate this term by using an artist-made subsurface texture map» [3]; у нас она
получается из той же геометрии, что и цвет, и в шейдере листвы управляет задним светом:

`mods_private/vegetation3d_base/shaders/plant_leaves.gdshader` (приватный)
```glsl
ROUGHNESS = card.b;
// ...
if (plant_bough_transmission_gain >= 0.0) {
    BACKLIGHT = vec3(clamp(card.a * plant_bough_transmission_gain, 0.0, 1.0))
        * (1.0 - nature_withering * 0.7);
}
```

![Крона по свету и против света](https://cthangover.ru/articles/birch-generator/backlight.jpg "Одно дерево и одна камера: слева свет со стороны камеры, справа тот же свет за деревом. Против света крона не чернеет, а светится на просвет; в нейтральной сцене разница умеренная.")

В атласе девять вариантов ветви: свисающая, густой и редкий каскад, плоский веер, длинная и короткая дуга,
восходящая верхушечная и голая. Средняя берёза высотой 12,3 м несёт их на 44 опорах. Видимая древесина у неё —
только ствол: 26 колец, 12 граней у земли и 6 наверху, 468 треугольников.

![Крона средней берёзы крупно](https://cthangover.ru/articles/birch-generator/canopy.jpg "Крона средней берёзы, зерно 1207, ближний уровень: 2 604 треугольника на всё дерево.")

![Облёт средней берёзы](https://cthangover.ru/articles/birch-generator/turntable.webp "Облёт на 360° с шагом 7,5°, ближний уровень. Плоских ракурсов нет: карточки стоят под разными углами и согнуты вдоль стебля.")

### Излом запечённой карточки

Запечённая карточка несёт уже не побег, а целую ветвь длиной около двух метров, и провисание ей досталось
иначе. Плоский прямоугольник и здесь хорош ровно с одной стороны. Поэтому карточка запечённой ветви — веер из шести
треугольников вокруг вершины на середине стебля. Основание и конец лежат на линии стебля, четыре угла отведены
назад, середина выдвинута вперёд:

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughCard.cs` (приватный)
```csharp
_ => new[] { new Vector3(min.X, origin.Y, 0), new Vector3(left, max.Y, -.10f),
             new Vector3(right, max.Y, -.11f), new Vector3(max.X, tip.Y, 0),
             new Vector3(right, min.Y, -.11f), new Vector3(left, min.Y, -.10f),
             new Vector3(ridge.X, ridge.Y, .12f) }
```

![Карточка в лицо: плоская, с изломом, без сетки](https://cthangover.ru/articles/birch-generator/card-face.jpg "Одна и та же ветвь длиной 2,08 м в лицо: плоский прямоугольник из двух треугольников, карточка LOD0 из шести и она же без сетки. Контур карточки подрезан по силуэту рисунка.")

![Та же карточка с торца](https://cthangover.ru/articles/birch-generator/card-end.jpg "Та же ветвь почти с торца (6° от плоскости). Плоская карточка сжимается в полосу, карточка с изломом сохраняет ширину: её половины смотрят в разные стороны.")

![Облёт плоской карточки и карточки с изломом](https://cthangover.ru/articles/birch-generator/card-turn.webp "Облёт двух вариантов одной ветви, шаг 10°: слева плоская, справа с изломом. В момент, когда плоская схлопывается в линию, вторая остаётся видимой.")

Замер по одной карточке и по всему дереву (зерно 1207, LOD0):

| Величина | Значение |
| --- | ---: |
| Излом вдоль стебля у показанной карточки | 27° |
| Вынос середины от плоскости | 14,7 см |
| Смещение конца относительно плоской карточки | 6,5 см, из них 2,7 см вниз |
| Излом по всем карточкам с ребром (311 из 409) | 24–62°, медиана 35° |

Конец карточки почти не опускается, и это не ошибка. Свисание ветви под собственным весом у запечённой карточки
нарисовано: его создаёт генератор подробной ветви до запекания, и в ячейку атласа попадает уже провисшая дуга.
Геометрия добавляет только объём поперёк стебля. На дереве целиком разница между плоскими карточками и
карточками с изломом заметна меньше, чем на одной ветви, потому что карточек 409 и они стоят под разными углами;
сильнее всего она видна снизу, когда смотришь в крону вдоль ветвей.

![Крона снизу: плоские карточки и карточки с изломом](https://cthangover.ru/articles/birch-generator/tree-fold.jpg "Вид снизу в крону: слева все 409 карточек заменены плоскими прямоугольниками, справа штатное дерево.")

### Метрика, которая обманула

Первая запечённая версия прошла все числовые критерии и была отклонена по виду. Крона читалась как равномерная
рябь из отдельных пятнышек: структуры ветвей не было. Виновата оказалась метрика дробности края. Она растёт,
когда рисунок распадается на мелкие точки, и подбор параметров честно её максимизировал.

К дробности добавили покрытие ячейки, размер кистей листьев, долю видимой древесины и толщину основания стебля.
После переделки ячейки дробность восьми лиственных вариантов осталась 0,81–0,86, а в кроне появились тёмные дуги
ветвей. Тогда же нашёлся шов освещения: крона делилась вдоль ствола на тёмную и светлую половины. После правки
разница яркости половин составила 4,9% и 1,9% в двух ракурсах.

## Что меняет зерно

Зерно выбирает варианты ветвей, их поворот, длину и место на опорах, а также изгиб ствола. Одно и то же зерно
обязано давать одну и ту же сетку: у двух независимых импортов зерна 1207 совпадают SHA-256 вершин и индексов,
у зерна 3079 хеш другой.

![Шесть берёз с разными зёрнами](https://cthangover.ru/articles/birch-generator/seeds.jpg "Шесть случайных зёрен средней берёзы, один ракурс. Контур кроны и расположение прядей разные, порода та же.")

![Шестнадцать зёрен подряд](https://cthangover.ru/articles/birch-generator/seeds.webp "Шестнадцать зёрен одного рецепта, камера неподвижна. Меняются изгиб ствола, контур кроны и нижние ветки; высота, ширина и густота остаются в пределах породы.")

Свобода зерна оказалась проблемой. Мы задали породе профиль: допустимую ширину кроны в каждом из десяти ярусов
высоты, в среднем по трём ракурсам. Два зерна, на которых подбирался рецепт, в профиль укладывались. Из двадцати
других укладывались восемь. Промахи собирались в двух местах: в ярусе 30–40% высоты, где начинается полная крона,
и у вершины.

Править все ярусы значило бы сделать деревья одинаковыми. Генератор теперь ограничивает только эти два. Он
собирает точки, занятые листвой на уже расставленных карточках, меряет размах в трёх направлениях и
масштабирует ветви яруса, только если размах вышел за границы рецепта:

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughTierFit.cs` (приватный)
```csharp
internal void Fit()
{
    var upperBase = height * .9f;
    heightScale = Math.Min(1, (height + bounds.LeaderRise - upperBase) / Math.Max(.001f, tip - upperBase));
    lowerScale = TierScale(height * .3f, height * .4f, bounds.LowerWidthMin, bounds.LowerWidthMax);
    upperScale = TierScale(upperBase, height, bounds.UpperWidthMin, bounds.UpperWidthMax);
}
```

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (приватный)
```json
"TierBounds": {
  "LowerWidthMin": 3.395,
  "LowerWidthMax": 3.66,
  "UpperWidthMin": 2.51,
  "UpperWidthMax": 3.12,
  "LeaderRise": 0.35
}
```

| Проверка | До ограничения | После |
| --- | ---: | ---: |
| Зёрен в профиле из 20 контрольных | 8 | 19 |
| Наибольшее изменение ширины яруса у принятого зерна 1207 | — | 2,13% |

![Два зерна без ограничения ярусов и с ним](https://cthangover.ru/articles/birch-generator/tierfit.jpg "Зёрна 1967472521 и 1408719565: в каждой паре слева без ограничения ярусов, справа с ним. Число карточек и высота одинаковы, сдвигается расстановка. Поправка намеренно мала: на глаз деревья почти совпадают, разницу ловит замер ширины яруса.")

Оставшийся промах — зерно 1967472521: ширина в ярусе 60–70% больше допуска (+18,78% при ±15%). Этот ярус
генератор не ограничивает, и мы оставили это как есть.

## Уровни детализации

У дерева три сетки и дальний атлас. Уровни описаны в рецепте, а не выводятся упрощением готовой сетки.

| Уровень | Треугольников | Ствол | Карточки |
| --- | ---: | --- | --- |
| LOD0 | 2 604 | 468 треугольников: 26 колец, 12 и 6 граней | 409, в среднем 5,2 треугольника на карточку |
| LOD1 | 1 114 | 138 треугольников: 11 колец, 8 и 5 граней | 409, в среднем 2,4 на карточку |
| LOD2 | 479 | 44 треугольника: 7 колец, 4 и 3 грани | 304, в среднем 1,4 на карточку |
| Дальний атлас | прямоугольник | — | снимки модели с разных сторон |

В рецепте уровень задаётся долей оставленных карточек, числом граней ствола и пределом треугольников:

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (приватный)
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

Главное здесь — средний уровень. На нём не убрана ни одна карточка: упрощается форма самой карточки и ствол.
Силуэт кроны и её объём остаются прежними, поэтому смена LOD0 → LOD1 почти не видна. Это расходится с привычным
советом уменьшать число карточек с расстоянием: «As a tree recedes into the distance, larger but fewer leaf clump
billboards can be used.» [1] Мы убираем карточки только на третьем уровне: остаются 304 из 409.

![Три уровня детализации](https://cthangover.ru/articles/birch-generator/lods.jpg "LOD0, LOD1 и LOD2 средней берёзы с одного ракурса: 2 604, 1 114 и 479 треугольников.")

![Каркас трёх уровней](https://cthangover.ru/articles/birch-generator/wire.jpg "Каркас LOD0, LOD1 и LOD2. На первых двух число карточек одинаково, реже становится сетка внутри карточки; на третьем карточки крупнее и их меньше.")

![Четыре карточки на двух уровнях](https://cthangover.ru/articles/birch-generator/cards.jpg "Четыре карточки кроны: рисунок, сетка LOD0 поверх рисунка и сетка LOD1. На LOD0 карточка обрезана по силуэту ветви и согнута, на LOD1 это почти плоский четырёхугольник с тем же рисунком.")

На высокой ступени качества на новой карте переходы стоят так (замер в игре 8 декабря 2026, расстояние от камеры
до основания дерева):

| Переход | Середина | Зона смешивания |
| --- | ---: | ---: |
| LOD0 → LOD1 | 26,9 м | 23,3–30,5 м |
| LOD1 → LOD2 | 50,2 м | 46,6–53,8 м |
| LOD2 → дальний атлас | 72,8 м | 58,2–87,3 м |

В зоне смешивания рисуются оба уровня. В SpeedTree это делается так: «To cross-fade between LODs, two LOD models
are drawn simultaneously with differing alpha-test reference values.» [2] Там же названа цена:
в середине перехода дерево прозрачнее, чем нужно. У нас соседние уровни делят пиксели по одному и тому же шуму,
и каждый пиксель достаётся ровно одному из них:

`mods_private/vegetation3d_base/shaders/plant_wind.gdshaderinc` (приватный)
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

Ближний уровень отбрасывает пиксель, когда шум меньше порога; следующий отбрасывает его в противоположном случае.
Суммарное покрытие в переходе остаётся полным, сортировка не нужна.

![Одна берёза на шести расстояниях](https://cthangover.ru/articles/birch-generator/fade.jpg "Одна берёза на карте с 21, 27, 47, 60, 73 и 86 м; объектив сужается так, чтобы дерево занимало один и тот же размер в кадре. 27 и 47 м — внутри зон смешивания сеток, 60–86 м — переход к дальнему атласу. При обычном угле обзора дерево на этих расстояниях в несколько раз меньше.")

## Дальний план

Дальше 73 м дерево — прямоугольник с атласом ракурсов, снятым с той же модели прямо в игре
(`mods_private/terrain_base/src/Scatter/TerrainImpostor.cs`). Здесь нашлись два дефекта, которые не видны в мастерской деревьев.

**Пустой атлас.** После перевода долины на новую берёзу дальние кроны пропали: от дерева оставался ствол. В
атласах ракурсов листва занимала 0,53–0,68% площади. Для сравнения, у дуба в том же прогоне было 19,3%. Снимок
для атласа терял тонкую запечённую листву. После правки съёмки покрытие стало 8,05%, 9,47% и 9,77% для молодой,
средней и зрелой берёз, и крона остаётся видимой дальше 85 м.

**Мушки по краю.** На 15 м край листвы мерцал отдельными пикселями: рисунок мелкий, и на удалении выборка
прозрачности попадает то в лист, то мимо. Смещение уровня мипов для прозрачности уменьшило число одиночных
пикселей на кадре с 132 до 86 у средней берёзы и с 215 до 144 у зрелой.

На стыке сетки и дальнего атласа цвет кроны отличается меньше чем на 3 единицы ΔE в полдень и в сумерки для всех
трёх возрастов. Дальний атлас при этом читается немного темнее и мельче сетки; переход идёт через всю зону
смешивания и рывка не даёт.

![Сетка и дальний атлас на 65 метрах](https://cthangover.ru/articles/birch-generator/impostor.jpg "Одна берёза с 65 м через длиннофокусный объектив: слева принудительно LOD2, справа принудительно дальний атлас. Атлас грубее и темнее, тонкие пряди сливаются в пятна. В игре он начинает проступать с 58 м и полностью заменяет сетку к 87 м, когда дерево при обычном угле обзора занимает малую часть кадра.")

![Роща с 40 метров](https://cthangover.ru/articles/birch-generator/grove-40m.jpg "Роща на холме с 40 м, полдень: 13 берёз трёх возрастов, штатная расстановка долины.")

![Та же роща с 80 метров](https://cthangover.ru/articles/birch-generator/grove-80m.jpg "Та же роща с 80 м. Съёмка на прежней карте, где переход к дальнему атласу заканчивался на 78 м: восемь деревьев в кадре уже нарисованы атласом.")

## Кора

Ствол — единственная видимая сетка дерева, и вблизи его держат три слоя шейдера коры: цвет, карта нормалей и
карта шероховатости с бликом. У земли цвет затемняется, а на развилках фактура проецируется по трём осям, чтобы
не тянуться на стыке.

Четвёртый слой — параллакс: высота рельефа лежит в альфа-канале карты нормалей, и шейдер сдвигает текстурные
координаты вдоль луча взгляда. На высокой ступени это марш из пяти шагов с уточнением точки пересечения,
дальность действия 10 м:

`mods_private/nature_base/src/NatureBarkShader.cs` (приватный)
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

На берёзе этот слой ничего не даёт, и съёмка для статьи это показала. Глубина попадает в шейдер делённой на
размер плитки коры:

`mods_private/vegetation3d_base/src/PlantPrepared.cs` (приватный)
```csharp
animatedBark.SetShaderParameter("bark_parallax_depth", source.Recipe.BarkParallaxDepth / source.Recipe.BarkUvMetres);
```

| Рецепт | Глубина | Плитка коры | Сдвиг в координатах текстуры |
| --- | ---: | ---: | ---: |
| Средняя берёза | 2 мм | 10 м | 0,0002 |
| Зрелая берёза | 2 мм | 20,5 м | 0,0001 |
| Дуб | 8 мм | 1,2 м | 0,0067 |

| Сравнение кадров (1,08 млн пикселей) | Пикселей с разницей больше 8/255 |
| --- | ---: |
| Зрелая берёза, параллакс выключен и включён | 42 |
| Средняя берёза, параллакс выключен и включён | около 340 |
| Зрелая берёза, без карты нормалей и с ней | 87 550 |
| Дуб, параллакс выключен и включён | около 142 000 |

![Кора берёзы и дуба без параллакса и с ним](https://cthangover.ru/articles/birch-generator/bark.jpg "Слева направо: ствол средней берёзы без параллакса и с ним, ствол дуба без параллакса и с ним. У берёзы кадры совпадают, у дуба трещины получают глубину.")

![Комель зрелой берёзы без карты нормалей и с ней](https://cthangover.ru/articles/birch-generator/bark-normal.jpg "Комель зрелой берёзы с 1,2 м: только цвет и цвет с картой нормалей. Рельеф даёт карта нормалей, но сама фактура на таком расстоянии размыта: одна плитка растянута на 20,5 м ствола.")

Вывод простой: рельеф берёзовой коры сейчас целиком на карте нормалей, а параллакс у берёзы включён в рецепте,
но не работает. Чтобы он заработал, сначала нужна кора с мелким шагом хотя бы у комля.

## Три возраста

Одного рецепта на рощу мало: одинаковые по высоте деревья выдают генератор сильнее, чем повторяющиеся ветви. Тем
же механизмом сделаны молодая и зрелая берёзы. В долине они смешаны в долях 25%, 60% и 15%.

| Возраст | Высота | Треугольников LOD0 / LOD1 / LOD2 | Отличия |
| --- | ---: | ---: | --- |
| Молодая | 6,1 м | 1 458 на LOD0 | листва с 1,7 м, светлее средней, кора без тёмных пластин |
| Средняя | 12,3–12,6 м | 2 604 / 1 114 / 479 | узкая крона, тёмный комель короткий |
| Зрелая | 17,3–18,4 м | до 4 820 / 2 010 / 696 | семь скелетных ветвей трубками, крона около 7 м, пряди 1,0–1,6 м |

Зрелую берёзу сначала получили увеличением средней, и это не сработало: большая колонна читалась шестом с
пучком. Старое дерево устроено иначе, поэтому у него свой скелет: семь толстых ветвей сеткой и 28 ветвей второго
порядка, на которых уже сидят карточки. Заполнение кроны выросло с 39,8–42,9% до 60,3–67,9% на пяти зёрнах и
шести ракурсах.

![Три возраста в одном масштабе](https://cthangover.ru/articles/birch-generator/ages-scale.jpg "Молодая, средняя и зрелая берёзы в одном масштабе: 6,1, 12,6 и 18,4 м; 1 458, 2 604 и 4 796 треугольников.")

![Выемка зрелой кроны до и после](https://cthangover.ru/articles/birch-generator/notch.jpg "Участок зрелой кроны с 10 м до и после добавления ветвей второго порядка: просвет у ствола закрылся не полностью.")

## Цена

Замеры на RTX 4070 Ti, Forward+, чередование вариантов A–B–B–A.

| Замер | До | Запечённые ветви |
| --- | ---: | ---: |
| Стенд из 64 деревьев, время GPU, медиана (до — версия со схемой ветвей) | 1,24–1,35 мс | 0,94 мс |
| Вход во двор долины (до — исходная берёза) | 17,11 с | 16,62 с |

На маршруте по долине с новой берёзой вызовов отрисовки стало на 4,1% меньше, время GPU — на 16,3% меньше.

Атлас ветвей — две текстуры 4096 × 4096 на породу, общие для всех возрастов и зёрен.

## Рецепт целиком

Всё дерево описано одним файлом. Ниже рецепт средней берёзы без сокращений: ствол, ярусы кроны, варианты
ветвей, уровни детализации, кора и границы ярусов.

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (приватный) · строк: 354 · 7.5 KB · скачать: https://cthangover.ru/articles/birch-generator/birch_baked_column.plant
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

## Что осталось

- Одно зерно из двадцати выходит из профиля в ярусе, который генератор не ограничивает.
- Дальний атлас темнее и мельче сетки. Переход плавный, но разница есть.
- Кроны в долине на 10 м расходятся по заполнению с мастерской деревьев до 4 процентных пунктов.
- В выемке зрелой кроны неба стало меньше (91% → 48% в контрольном участке), но сама выемка видна.
- Параллакс коры у берёзы не виден, а комель зрелой берёзы вблизи размыт: фактура растянута на 10–20 м ствола.
- Сосна и ель тем же способом пока не дотягивают до берёзы: при 6 тысячах треугольников вблизи не хватает
  детали. Механизм общий, рисунок ветви для хвойных нужен другой.

## Источники

1. David Whatley. [GPU Gems 2, Chapter 1. Toward Photorealism in Virtual Botany](https://developer.nvidia.com/gpugems/gpugems2/part-i-geometric-complexity/chapter-1-toward-photorealism-virtual-botany). NVIDIA Developer. дата обращения 2026-12-08.
   - Цитата: “The trunk and primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to add visual complexity.”
   - Цитата: “As a tree recedes into the distance, larger but fewer leaf clump billboards can be used.”
2. Alexander Kharlamov, Iain Cantlay, Yury Stepanenko. [GPU Gems 3, Chapter 4. Next-Generation SpeedTree Rendering](https://developer.nvidia.com/gpugems/gpugems3/part-i-geometry/chapter-4-next-generation-speedtree-rendering). NVIDIA Developer. дата обращения 2026-12-08.
   - Цитата: “Alpha to coverage works well for antialiasing what would otherwise be 1-bit transparency cutouts.”
   - Цитата: “When a leaf is lit from behind, the major contribution is not reflected light; instead, the major contribution to the illumination is from transmitted light.”
   - Цитата: “To cross-fade between LODs, two LOD models are drawn simultaneously with differing alpha-test reference values.”
   - Подтверждает наш вывод: “at some points during a transition, the overall tree is still more transparent than we would like”
3. Tiago Sousa. [GPU Gems 3, Chapter 16. Vegetation Procedural Animation and Shading in Crysis](https://developer.nvidia.com/gpugems/gpugems3/part-iii-rendering/chapter-16-vegetation-procedural-animation-and-shading-crysis). NVIDIA Developer. дата обращения 2026-12-08.
   - Цитата: “we divide animation into two parts: (1) the main bending, which animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
   - Цитата: “We approximate this term by using an artist-made subsurface texture map”
