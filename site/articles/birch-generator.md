# A Birch from Baked Boughs

The procedural birch went from 22,000 triangles to 2,600 and started to look better. We describe the options we tried, why we settled on cards with baked boughs, how the seed changes the tree, how the levels of detail are built and what holds the grove together in the background.

- Date: 2026-12-06
- Topic: 3D / Nature and vegetation
- Tags: vegetation, procedural, lod, impostors, godot
- Sources in the project: vegetation3d_base (private), temperate_plants_pack (private), terrain_base (private), nature_base (private)
- Page: https://cthangover.ru/articles/birch-generator
- Other languages: [Русский](https://cthangover.ru/articles/birch-generator.ru.md), [Español](https://cthangover.ru/articles/birch-generator.es.md), [中文](https://cthangover.ru/articles/birch-generator.zh.md), [日本語](https://cthangover.ru/articles/birch-generator.ja.md), [한국어](https://cthangover.ru/articles/birch-generator.ko.md), [Tiếng Việt](https://cthangover.ru/articles/birch-generator.vi.md)

## The task

The birch in the game is generated from a recipe and a seed: there is no model on disk, only a `.plant` text file and a number.
The first version modelled the branches as actual tubes and the foliage as small cards, and it cost 22,440 triangles per tree at the near level.
A grove of such trees was expensive and still did not look like birch: the crown was sparse, the leaves were large, and there
were no hanging strands.

We needed a tree within 3,000 triangles that still reads as a birch up close and does not fall apart at a distance, and
one where a different seed gives a different tree of the same species.

![Three ages of birch in the valley](https://cthangover.ru/articles/birch-generator/ages.jpg "Young, middle-aged and mature birches in the valley, 15 m from the camera. Noon, high quality tier.")

## Starting point

The techniques come from the public GPU Gems chapters on vegetation. The general scheme is stated there in one sentence: “The trunk and
primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to
add visual complexity.” [1] That gave the main decision: the trunk stays a mesh, and everything thinner
goes into the drawing on a card.

From the SpeedTree chapter we took three things. Foliage edges are smoothed by MSAA sample coverage: “Alpha to coverage
works well for antialiasing what would otherwise be 1-bit transparency cutouts.” [2] A leaf lit from behind
gets a term of its own: “When a leaf is lit from behind, the major contribution is not reflected light; instead, the
major contribution to the illumination is from transmitted light.” [2] And the levels of detail do not
switch with a pop but dissolve one into the other.

The wind follows the scheme from the Crysis chapter: “we divide animation into two parts: (1) the main bending, which
animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
[3]. Our main bending is anchored at the root, and the fine foliage motion decays with distance.

![Crown in the wind](https://cthangover.ru/articles/birch-generator/wind.webp "The crown of a middle-aged birch in the wind, strength 1 on a scale of 0–2. The whole trunk bends, and the branches and foliage move on top of that bend.")

## What we tried

Each row is a separate recipe, built and captured in the game. The triangle count is given for the near level.

| Variant | Triangles | Result |
| --- | ---: | --- |
| Original birch | 22,440 | the upper crown fills 32–34% of the frame, the leaves are large |
| Bendable cards at the ends of the branches | 3,821 | the first version was sparse and regular; the spread of lengths and tilts helped |
| Fold across the card | 8 per card | the visible area of the upper crown grows by 6–9% at the same placement |
| Dense narrow form | — | crown fill 52% and 51% in two views, chosen by eye |
| Authored branch layout with tolerances | 2,554 | the seed moves the branches within the given limits, and the species silhouette is preserved |
| Photographic leaf texture | the same mesh | silhouette area +8.5–9.2%, but the leaf stayed large |
| Tube twigs to every card | 3,922 → 5,956 | the cards stopped floating in mid-air, at the cost of 2,000 triangles |
| Manual atlas markup | — | abandoned: every cell required hand-placed points and fold lines |
| Baked boughs | 2,604 | adopted |

```mermaid
xychart-beta
    title "Triangles at the near level"
    x-axis ["original", "bendable cards", "branch layout", "tube twigs", "baked boughs"]
    y-axis "triangles" 0 --> 24000
    bar [22440, 3821, 2554, 5956, 2604]
```

![Three versions of the birch from one camera](https://cthangover.ru/articles/birch-generator/versions.jpg "One camera, one scale, one light, seed 1207. From left to right: the original birch (22,440 triangles), the branch layout with tube twigs (5,956), baked boughs (2,604).")

Two conclusions from this series shaped what came next.

First: the drawing on the card matters more than the geometry. With the same mesh, swapping the atlas changed the crown more
than any adjustment to the placement. We started measuring the edge fragmentation of the drawing: the number of “visible pixel → transparent”
transitions per visible pixel, with the long side of the cell at 256 px. For the procedural atlas with a straight shoot it was 0.51–0.58,
and for the photographic one 0.68–0.78.

Second: tube twigs are a dead end. In 246 of the 324 cards the base sat more than 7.5 cm away from the wood, and the cards
looked as if they were hanging. Drawing the twigs closed the gap and took the tree from 3,922 to 5,956 triangles, while
the crown still read as a set of straight shoots.

## The card: sag and fold

The shape of the card itself is a story of its own. A flat card with a shoot drawing looks like a sheet of plywood: face-on it
shows a branch, end-on it vanishes, and the shoots stick out of the trunk as straight rays. We went through three stages.

**Flat strip.** A strip that narrows towards the tip, three segments along its length, six triangles, all in one
plane.

**Sag.** The same six triangles, but the centre line drops towards the tip along a parabola: the further from the
base, the stronger the drop. The shoot starts to hang under its own weight.

**Longitudinal ridge.** The card is split lengthwise as well, along the stem line. The centre stays on its trajectory and the
two wings fold down. The mesh is 3 × 3 vertices, eight triangles.

`mods_private/vegetation3d_base/src/Cosmo/CosmoFoldedFoliage.cs` (private)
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

![Three stages of the card from the side](https://cthangover.ru/articles/birch-generator/strip-side.jpg "The same card from the side: flat, with sag, with sag and a longitudinal ridge. The attachment, direction, size and drawing are identical.")

![Three stages of the card from the end](https://cthangover.ru/articles/birch-generator/strip-end.jpg "The same card end-on, seen from the shoot tip. The flat one is compressed into a strip, the sagging one opens up because of the tilt, and on the ridged card the wings spread as a wedge.")

![Turntable of the three stages](https://cthangover.ru/articles/birch-generator/strip-turn.webp "Turntable of the three stages of one card, 10° steps. The flat card collapses into a line twice per revolution; the ridged card is visible from any angle.")

| Stage | Triangles | Fold along the ridge | End below the flat card |
| --- | ---: | ---: | ---: |
| Flat strip | 6 | 0° | 0 |
| Sag | 6 | 0° | 1.24 m |
| Sag and ridge | 8 | 53° | 1.24 m |

The card shown is 2.5 m long. Across all 324 cards of the tree the tip drops by 0.23–1.57 m (median 0.67 m), and the fold
is 33–74° (median 50°). The recipe sets 56°; the spread around it comes from the seed, because identical angles would read as a
pattern.

![The tree at the three stages of the card, seen from below](https://cthangover.ru/articles/birch-generator/strip-tree.jpg "The whole tree at the three stages, looking up into the crown. With flat cards (5,308 triangles) the shoots stick out as rays; sag (the same 5,308) gathers the crown into hanging strands; the ridge (5,956) adds volume on top of that.")

The sag does most of the work: the crown at once becomes heavy and reads as birch. The ridge adds less, but it
covers the worst case, looking along the card.

## The baked bough

The solution is to draw on the card not a shoot but a whole bough: the arc of the stem, the forks, the hanging strands, the
clusters of small leaves. Such a bough is built by the same generator that builds the tree, only in full detail: with individual
leaves and thin twigs. It is then captured from the side into an atlas cell.

![One baked bough](https://cthangover.ru/articles/birch-generator/bough.jpg "A hanging bough before baking into a cell, 460 px/m. The geometry never reaches the game; its capture does.")

```mermaid
flowchart TD
    R[Recipe .plant and seed] --> S[Skeleton: trunk and bough attachment points]
    L[Image of a single leaf] --> B
    S --> B[Detailed bough: stem, twigs, leaves]
    B --> BK[Baking from the side into a cell]
    BK --> A[(Atlas 4096: colour and transparency)]
    BK --> D[(Detail atlas: normal, roughness, transmission)]
    BK --> C[Descriptor: card outline, stem line, fold]
    S --> K[Crown assembly: cards on supports]
    A --> K
    C --> K
    K --> F[Fitting the tiers to the species bounds]
    F --> M[LOD0, LOD1, LOD2 meshes]
    M --> I[Distant atlas of views]
```

Baking gives what manual markup could not. The attachment point, the stem line and the fold line are known from the bough
skeleton, so the card is fitted to the silhouette automatically and the drawn stem continues the support on the tree.
Normals and the transmission map are written together with the colour. In the Crysis chapter the transmission map is drawn
by an artist: “We approximate this term by using an artist-made subsurface texture map” [3]; here
it comes from the same geometry as the colour and drives the backlight term in the foliage shader:

`mods_private/vegetation3d_base/shaders/plant_leaves.gdshader` (private)
```glsl
ROUGHNESS = card.b;
// ...
if (plant_bough_transmission_gain >= 0.0) {
    BACKLIGHT = vec3(clamp(card.a * plant_bough_transmission_gain, 0.0, 1.0))
        * (1.0 - nature_withering * 0.7);
}
```

![Crown with the light and against it](https://cthangover.ru/articles/birch-generator/backlight.jpg "One tree and one camera: on the left the light is on the camera side, on the right the same light is behind the tree. Against the light the crown does not go black but glows through; in a neutral scene the difference is moderate.")

The atlas holds nine variants of a bough: hanging, dense cascade, sparse cascade, flat fan, long arc, short arc,
the ascending terminal one and the bare one. The middle-aged birch 12.3 m high carries them on 44 supports. Its only visible
wood is the trunk: 26 rings, 12 sides at the ground and 6 at the top, 468 triangles.

![Crown of the middle-aged birch, close up](https://cthangover.ru/articles/birch-generator/canopy.jpg "The crown of the middle-aged birch, seed 1207, near level: 2,604 triangles for the whole tree.")

![Turntable of the middle-aged birch](https://cthangover.ru/articles/birch-generator/turntable.webp "A 360° turntable in 7.5° steps, near level. There are no flat views: the cards stand at different angles and are bent along the stem.")

### The crease of the baked card

The baked card no longer carries a shoot but a whole bough about two metres long, so sag works out differently for it. A flat
rectangle is again good from exactly one side. So the card of a baked bough is a fan of six triangles around an apex at
the middle of the stem. The base and the tip lie on the stem line, the four corners are pulled back and the middle is pushed
forward:

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughCard.cs` (private)
```csharp
_ => new[] { new Vector3(min.X, origin.Y, 0), new Vector3(left, max.Y, -.10f),
             new Vector3(right, max.Y, -.11f), new Vector3(max.X, tip.Y, 0),
             new Vector3(right, min.Y, -.11f), new Vector3(left, min.Y, -.10f),
             new Vector3(ridge.X, ridge.Y, .12f) }
```

![The card face-on: flat, creased, without a mesh](https://cthangover.ru/articles/birch-generator/card-face.jpg "The same 2.08 m bough face-on: a flat rectangle of two triangles, the LOD0 card of six triangles, and the same card with the mesh hidden. The card outline is trimmed to the silhouette of the drawing.")

![The same card from the end](https://cthangover.ru/articles/birch-generator/card-end.jpg "The same bough almost end-on (6° from the plane). The flat card is compressed into a strip, the creased card keeps its width: its halves face in different directions.")

![Turntable of the flat card and the creased card](https://cthangover.ru/articles/birch-generator/card-turn.webp "Turntable of two variants of one bough, 10° steps: flat on the left, creased on the right. At the moment the flat one collapses into a line, the creased one stays visible.")

Measurement on one card and on the whole tree (seed 1207, LOD0):

| Quantity | Value |
| --- | ---: |
| Crease along the stem on the card shown | 27° |
| Displacement of the middle out of the plane | 14.7 cm |
| Tip displacement relative to the flat card | 6.5 cm, of which 2.7 cm downwards |
| Crease across all ridged cards (311 of 409) | 24–62°, median 35° |

The tip of the card hardly drops, and that is not a bug. The droop of a bough under its own weight is already in the
drawing on the baked card: the detailed bough generator creates it before baking, and an already sagging arc goes into the
atlas cell. The geometry adds only volume across the stem. On the whole tree the difference between flat cards and creased
cards is less noticeable than on a single bough, because there are 409 cards and they stand at different angles; it shows
most strongly from below, when you look into the crown along the boughs.

![Crown from below: flat cards and creased cards](https://cthangover.ru/articles/birch-generator/tree-fold.jpg "Looking up into the crown: on the left all 409 cards are replaced by flat rectangles, on the right the regular tree.")

### The metric that misled us

The first baked version passed every numeric criterion and was rejected on appearance. The crown read as a uniform ripple of
separate specks with no structure of boughs. The edge fragmentation metric was to blame. It grows when
the drawing breaks up into small dots, and the parameter search dutifully maximised it.

To the fragmentation metric we added cell coverage, the size of the leaf clusters, the share of visible wood and the thickness of the
stem base. After the cell was redone, the fragmentation of the eight leafy variants stayed at 0.81–0.86, and dark arcs
of boughs appeared in the crown. A lighting seam turned up at the same time: the crown was split along the trunk into a
dark and a light half. After the fix the brightness difference between the halves was 4.9% and 1.9% in two views.

## What the seed changes

The seed picks the bough variants, their rotation, length and place on the supports, and the bend of the trunk. The
same seed must give the same mesh: two independent imports of seed 1207 have identical SHA-256 of vertices and
indices, while seed 3079 has a different hash.

![Six birches with different seeds](https://cthangover.ru/articles/birch-generator/seeds.jpg "Six random seeds of the middle-aged birch, one view. The crown outline and the arrangement of the strands differ, the species is the same.")

![Sixteen seeds in a row](https://cthangover.ru/articles/birch-generator/seeds.webp "Sixteen seeds of one recipe, the camera is fixed. The bend of the trunk, the crown outline and the lower branches change; the height, width and density stay within the species.")

The seed's freedom turned out to be a problem. We gave the species a profile: the admissible crown width in each of ten
height tiers, averaged over three views. The two seeds the recipe was tuned on fitted the profile. Of twenty other
seeds eight fitted. The misses gathered in two places: in the 30–40% height tier, where the full crown begins,
and at the top.

To correct every tier would make the trees identical. The generator now constrains only these two. It collects the
points occupied by foliage on the cards already placed, measures the extent in three directions and scales the boughs of
the tier only if that extent goes beyond the recipe bounds:

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughTierFit.cs` (private)
```csharp
internal void Fit()
{
    var upperBase = height * .9f;
    heightScale = Math.Min(1, (height + bounds.LeaderRise - upperBase) / Math.Max(.001f, tip - upperBase));
    lowerScale = TierScale(height * .3f, height * .4f, bounds.LowerWidthMin, bounds.LowerWidthMax);
    upperScale = TierScale(upperBase, height, bounds.UpperWidthMin, bounds.UpperWidthMax);
}
```

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (private)
```json
"TierBounds": {
  "LowerWidthMin": 3.395,
  "LowerWidthMax": 3.66,
  "UpperWidthMin": 2.51,
  "UpperWidthMax": 3.12,
  "LeaderRise": 0.35
}
```

| Check | Before the constraint | After |
| --- | ---: | ---: |
| Seeds within the profile out of 20 control seeds | 8 | 19 |
| Largest tier width change for the accepted seed 1207 | — | 2.13% |

![Two seeds without the tier constraint and with it](https://cthangover.ru/articles/birch-generator/tierfit.jpg "Seeds 1967472521 and 1408719565: in each pair the left one is without the tier constraint and the right one with it. The number of cards and the height are the same, only the placement shifts. The correction is deliberately small: by eye the trees almost coincide, and the difference is caught by measuring the tier width.")

The remaining miss is seed 1967472521: the width in the 60–70% tier exceeds the tolerance (+18.78% against ±15%). The
generator does not constrain that tier, and we left it as it is.

## Levels of detail

The tree has three meshes and a distant atlas. The levels are described in the recipe, not produced by simplifying the finished mesh.

| Level | Triangles | Trunk | Cards |
| --- | ---: | --- | --- |
| LOD0 | 2,604 | 468 triangles: 26 rings, 12 and 6 sides | 409, on average 5.2 triangles per card |
| LOD1 | 1,114 | 138 triangles: 11 rings, 8 and 5 sides | 409, on average 2.4 per card |
| LOD2 | 479 | 44 triangles: 7 rings, 4 and 3 sides | 304, on average 1.4 per card |
| Distant atlas | a rectangle | — | captures of the model from different sides |

In the recipe a level is defined by the share of cards kept, the number of trunk sides and a triangle limit:

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (private)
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

The level that matters here is the middle one. Not a single card is removed on it: what is simplified is the shape of the card
itself and the trunk. The crown silhouette and its volume stay the same, so the LOD0 → LOD1 switch is almost invisible. This
goes against the usual advice to reduce the number of cards with distance: “As a tree recedes into the distance, larger but fewer leaf
clump billboards can be used.” [1] We remove cards only at the third level: 304 of 409 remain.

![Three levels of detail](https://cthangover.ru/articles/birch-generator/lods.jpg "LOD0, LOD1 and LOD2 of the middle-aged birch from one view: 2,604, 1,114 and 479 triangles.")

![Wireframe of the three levels](https://cthangover.ru/articles/birch-generator/wire.jpg "Wireframe of LOD0, LOD1 and LOD2. On the first two the number of cards is the same, the mesh inside the card becomes sparser; on the third the cards are larger and there are fewer of them.")

![Four cards at two levels](https://cthangover.ru/articles/birch-generator/cards.jpg "Four crown cards: the drawing, the LOD0 mesh over the drawing and the LOD1 mesh. On LOD0 the card is cut to the bough silhouette and bent, on LOD1 it is an almost flat quad with the same drawing.")

On the high quality tier of the new map the transitions land at these distances (measured in the game on December 8, 2026; distance
from the camera to the base of the tree):

| Transition | Midpoint | Blend zone |
| --- | ---: | ---: |
| LOD0 → LOD1 | 26.9 m | 23.3–30.5 m |
| LOD1 → LOD2 | 50.2 m | 46.6–53.8 m |
| LOD2 → distant atlas | 72.8 m | 58.2–87.3 m |

In the blend zone both levels are drawn. SpeedTree does it like this: “To cross-fade between LODs, two LOD models
are drawn simultaneously with differing alpha-test reference values.” [2] The same chapter names the cost: in
the middle of the transition the tree is more transparent than it should be. Here neighbouring levels share pixels
through the same noise, and every pixel goes to exactly one of them:

`mods_private/vegetation3d_base/shaders/plant_wind.gdshaderinc` (private)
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

The near level discards a pixel when the noise is below the threshold, and the next level discards it in the opposite case. The
total coverage across the transition stays full, and no sorting is needed.

![One birch at six distances](https://cthangover.ru/articles/birch-generator/fade.jpg "One birch on the map at 21, 27, 47, 60, 73 and 86 m; the lens narrows so that the tree occupies the same size in the frame. 27 and 47 m are inside the mesh blend zones, 60–86 m is the transition to the distant atlas. At a normal field of view the tree at these distances is several times smaller.")

## The far distance

Beyond 73 m the tree is a rectangle with a view atlas captured from the same model directly in the game
(`mods_private/terrain_base/src/Scatter/TerrainImpostor.cs`). Here we found two defects that are invisible in the tree workshop.

**Empty atlas.** After the valley was switched to the new birch, the distant crowns disappeared and only the trunk was left of
the tree. In the view atlases the foliage occupied 0.53–0.68% of the area. For comparison, the oak in the same run had
19.3%. The capture for the atlas was losing the thin baked foliage. Once the capture was fixed the coverage became 8.05%,
9.47% and 9.77% for the young, middle-aged and mature birches, and the crown stays visible beyond 85 m.

**Specks along the edge.** At 15 m the edge of the foliage flickered with individual pixels: the drawing is fine, so at a
distance the transparency sample lands either on a leaf or past it. Offsetting the mip level for transparency reduced the
number of single pixels per frame from 132 to 86 for the middle-aged birch and from 215 to 144 for the mature one.

At the junction of the mesh and the distant atlas the colour of the crown differs by less than 3 ΔE units at noon and at
dusk for all three ages. The distant atlas still reads slightly darker and coarser than the mesh; the transition runs across
the whole blend zone and produces no pop.

![Mesh and distant atlas at 65 m](https://cthangover.ru/articles/birch-generator/impostor.jpg "One birch from 65 m through a long-focus lens: on the left LOD2 is forced, on the right the distant atlas is forced. The atlas is coarser and darker, thin strands merge into patches. In the game it starts to appear from 58 m and fully replaces the mesh by 87 m, when at a normal field of view the tree occupies a small part of the frame.")

![A grove from 40 m](https://cthangover.ru/articles/birch-generator/grove-40m.jpg "A grove on a hill from 40 m, noon: 13 birches of three ages, the regular valley layout.")

![The same grove from 80 m](https://cthangover.ru/articles/birch-generator/grove-80m.jpg "The same grove from 80 m. Captured on the previous map, where the transition to the distant atlas ended at 78 m: eight trees in the frame are already drawn with the atlas.")

## Bark

The trunk is the only visible mesh of the tree, and up close it is carried by three layers of the bark shader: colour, normal
map and roughness map with a highlight. Near the ground the colour is darkened, and at the forks the texture is projected
along three axes so that it does not stretch at the seam.

The fourth layer is parallax: the relief height sits in the alpha channel of the normal map, and the shader shifts the
texture coordinates along the view ray. On the high tier this is a five-step march with refinement of the intersection
point and a range of 10 m:

`mods_private/nature_base/src/NatureBarkShader.cs` (private)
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

On the birch this layer does nothing, and the capture for the article showed it. The depth goes into the shader divided by
the size of the bark tile:

`mods_private/vegetation3d_base/src/PlantPrepared.cs` (private)
```csharp
animatedBark.SetShaderParameter("bark_parallax_depth", source.Recipe.BarkParallaxDepth / source.Recipe.BarkUvMetres);
```

| Recipe | Depth | Bark tile | Shift in texture coordinates |
| --- | ---: | ---: | ---: |
| Middle-aged birch | 2 mm | 10 m | 0.0002 |
| Mature birch | 2 mm | 20.5 m | 0.0001 |
| Oak | 8 mm | 1.2 m | 0.0067 |

| Frame comparison (1.08 million pixels) | Pixels with a difference above 8/255 |
| --- | ---: |
| Mature birch, parallax off and on | 42 |
| Middle-aged birch, parallax off and on | about 340 |
| Mature birch, without the normal map and with it | 87,550 |
| Oak, parallax off and on | about 142,000 |

![Birch and oak bark without and with parallax](https://cthangover.ru/articles/birch-generator/bark.jpg "From left to right: the trunk of the middle-aged birch without parallax and with it, the trunk of the oak without parallax and with it. On the birch the frames coincide, on the oak the cracks gain depth.")

![Root flare of a mature birch without the normal map and with it](https://cthangover.ru/articles/birch-generator/bark-normal.jpg "The root flare of a mature birch from 1.2 m: colour only, and colour with the normal map. The relief comes from the normal map, but the texture itself is blurred at such a distance: one tile is stretched over 20.5 m of trunk.")

The conclusion is simple: the relief of birch bark currently lives entirely in the normal map, and parallax is enabled for
the birch in the recipe but does not work. To make it work we first need bark with a finer tile, at least at the root flare.

## Three ages

One recipe per grove is not enough: trees of equal height give the generator away more than repeated branches do. The young
and the mature birch are made by the same mechanism. In the valley they are mixed in the proportions 25%, 60% and 15%.

| Age | Height | LOD0 / LOD1 / LOD2 triangles | Differences |
| --- | ---: | ---: | --- |
| Young | 6.1 m | 1,458 at LOD0 | foliage from 1.7 m, lighter than the middle-aged one, bark without dark plates |
| Middle-aged | 12.3–12.6 m | 2,604 / 1,114 / 479 | narrow crown, short dark root flare |
| Mature | 17.3–18.4 m | up to 4,820 / 2,010 / 696 | seven skeletal branches modelled as tubes, a crown of about 7 m, strands 1.0–1.6 m |

The mature birch was first obtained by scaling up the middle-aged one, and that did not work: the large column read as a pole
with a bunch. An old tree is built differently, so it has a skeleton of its own: seven thick branches as a mesh and 28
second-order branches that already carry the cards. The crown fill grew from 39.8–42.9% to 60.3–67.9% on five seeds and six
views.

![Three ages at one scale](https://cthangover.ru/articles/birch-generator/ages-scale.jpg "Young, middle-aged and mature birches at one scale: 6.1, 12.6 and 18.4 m; 1,458, 2,604 and 4,796 triangles.")

![Notch of the mature crown before and after](https://cthangover.ru/articles/birch-generator/notch.jpg "A section of the mature crown from 10 m before and after adding second-order branches: the gap at the trunk has not closed completely.")

## The cost

Measurements on an RTX 4070 Ti, Forward+, with variants interleaved A–B–B–A.

| Measurement | Before | Baked boughs |
| --- | ---: | ---: |
| Stand of 64 trees, GPU time, median (before is the branch-layout version) | 1.24–1.35 ms | 0.94 ms |
| Entry into the valley courtyard (before is the original birch) | 17.11 s | 16.62 s |

On the route through the valley with the new birch there were 4.1% fewer draw calls and 16.3% less GPU time.

The bough atlas is two 4096 × 4096 textures per species, shared by all ages and seeds.

## The whole recipe

The whole tree is described by a single file. Below is the recipe of the middle-aged birch in full: trunk, crown
tiers, bough variants, levels of detail, bark and tier bounds.

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (private) · 354 lines · 7.5 KB · download: https://cthangover.ru/articles/birch-generator/birch_baked_column.plant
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

## What remains

- One seed out of twenty falls outside the profile in a tier the generator does not constrain.
- The distant atlas is darker and coarser than the mesh. The transition is smooth, but the difference is there.
- Crowns in the valley at 10 m differ in fill from the tree workshop by up to 4 percentage points.
- In the notch of the mature crown there is less sky (91% → 48% in the control area), but the notch itself is visible.
- Bark parallax is invisible on the birch, and the root flare of a mature birch is blurred up close: the texture is stretched over 10–20 m of trunk.
- Pine and spruce do not yet reach the birch with the same method: at 6 thousand triangles there is not enough detail
  up close. The mechanism is common, but conifers need a different bough drawing.

## References

1. David Whatley. [GPU Gems 2, Chapter 1. Toward Photorealism in Virtual Botany](https://developer.nvidia.com/gpugems/gpugems2/part-i-geometric-complexity/chapter-1-toward-photorealism-virtual-botany). NVIDIA Developer. accessed 2026-12-08.
   - Quoted: “The trunk and primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to add visual complexity.”
   - Quoted: “As a tree recedes into the distance, larger but fewer leaf clump billboards can be used.”
2. Alexander Kharlamov, Iain Cantlay, Yury Stepanenko. [GPU Gems 3, Chapter 4. Next-Generation SpeedTree Rendering](https://developer.nvidia.com/gpugems/gpugems3/part-i-geometry/chapter-4-next-generation-speedtree-rendering). NVIDIA Developer. accessed 2026-12-08.
   - Quoted: “Alpha to coverage works well for antialiasing what would otherwise be 1-bit transparency cutouts.”
   - Quoted: “When a leaf is lit from behind, the major contribution is not reflected light; instead, the major contribution to the illumination is from transmitted light.”
   - Quoted: “To cross-fade between LODs, two LOD models are drawn simultaneously with differing alpha-test reference values.”
   - Supports our conclusion: “at some points during a transition, the overall tree is still more transparent than we would like”
3. Tiago Sousa. [GPU Gems 3, Chapter 16. Vegetation Procedural Animation and Shading in Crysis](https://developer.nvidia.com/gpugems/gpugems3/part-iii-rendering/chapter-16-vegetation-procedural-animation-and-shading-crysis). NVIDIA Developer. accessed 2026-12-08.
   - Quoted: “we divide animation into two parts: (1) the main bending, which animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
   - Quoted: “We approximate this term by using an artist-made subsurface texture map”
