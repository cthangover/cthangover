# 由烘焙枝条构成的桦树

程序化桦树从 22,440 个三角形降到 2,604 个，外观反而更好。我们讲述试过哪些方案、为什么最终停在带烘焙枝条的卡片上、seed 如何改变树木、LOD 层级如何组织，以及远景中的树丛靠什么撑住。

- 日期: 2026-12-06
- 主题: 3D / Nature and vegetation
- 标签: vegetation, procedural, lod, impostors, godot
- 项目中的源代码: vegetation3d_base (私有), temperate_plants_pack (私有), terrain_base (私有), nature_base (私有)
- 页面: https://cthangover.ru/articles/birch-generator
- 其他语言: [English](https://cthangover.ru/articles/birch-generator.md), [Русский](https://cthangover.ru/articles/birch-generator.ru.md), [Español](https://cthangover.ru/articles/birch-generator.es.md), [日本語](https://cthangover.ru/articles/birch-generator.ja.md), [한국어](https://cthangover.ru/articles/birch-generator.ko.md), [Tiếng Việt](https://cthangover.ru/articles/birch-generator.vi.md)

## 任务

游戏中的桦树由生成器按配方和 seed 构建：磁盘上没有模型，只有一个文本文件 `.plant` 和一个数字。
第一个版本老老实实地用管状几何画枝条、用小卡片画树叶，近景层级单棵树要花掉
22,440 个三角形。由这种树组成的树丛开销很高，却不像桦树：树冠稀疏、叶片
偏大，也没有垂枝。

需要一棵在 3,000 个三角形以内的树，近看能认出是桦树，远看不会散架，而且
换一个 seed 应当得到同一树种下的另一棵树。

![山谷中三种树龄的桦树](https://cthangover.ru/articles/birch-generator/ages.jpg "山谷中的幼龄、中龄和成熟桦树，距相机 15 m。正午，高质量档位。")

## 出发点

这些手法取自 GPU Gems 关于植被的公开章节。那里的总体方案写得很简短：“The trunk and
primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to
add visual complexity.” [1] 由此得出了主要决定：树干仍然是网格，而所有更细的东西
都进入卡片上的图画。

从 SpeedTree 那一章我们取了三样东西。树叶边缘靠 MSAA 的采样覆盖率来平滑：“Alpha to coverage
works well for antialiasing what would otherwise be 1-bit transparency cutouts.” [2] 叶片逆光时
单独计算光照：“When a leaf is lit from behind, the major contribution is not reflected light; instead, the
major contribution to the illumination is from transmitted light.” [2] 另外，LOD 层级
不是瞬间切换，而是一个溶解进另一个。

风按照 Crysis 那一章的方案实现：“we divide animation into two parts: (1) the main bending, which
animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
[3]。我们把整体弯曲锚定在根部，树叶的细微运动随距离衰减。

![风中的树冠](https://cthangover.ru/articles/birch-generator/wind.webp "中龄桦树的树冠在风中，风力 1（刻度 0–2）。树干整体弯曲，枝条和树叶在这层弯曲之上运动。")

## 尝试过什么

每一行都是一个独立的配方，在游戏中组装并拍摄。三角形数量按近景层级给出。

| 方案 | 三角形 | 结果 |
| --- | ---: | --- |
| 原始桦树 | 22,440 | 上部树冠填充画面的 32–34%，叶片偏大 |
| 枝端可弯折的卡片 | 3,821 | 第一版稀疏而规整；长度和倾角的分散起了作用 |
| 卡片的横向折弯 | 每张卡片 8 个三角形 | 同样布置下上部树冠可见面积 +6–9% |
| 密集的窄长形态 | — | 两个视角下填充率分别为 52% 和 51%，按外观选定 |
| 带容差的手工枝条方案 | 2,554 | seed 在给定限度内移动枝条，树种的剪影保持不变 |
| 实拍叶片纹理 | 同一网格 | 剪影面积 +8.5–9.2%，但叶片仍然偏大 |
| 补画到每张卡片的管状细枝 | 3,922 → 5,956 | 卡片不再悬在空中，代价是 2,000 个三角形 |
| 图集的手工标注 | — | 放弃：每个单元都需要手工标点和折弯线 |
| 烘焙枝条 | 2,604 | 采用 |

```mermaid
xychart-beta
    title "近景层级的三角形数量"
    x-axis ["原始", "可弯折卡片", "枝条方案", "管状细枝", "烘焙枝条"]
    y-axis "三角形数" 0 --> 24000
    bar [22440, 3821, 2554, 5956, 2604]
```

![同一台相机下的三个版本](https://cthangover.ru/articles/birch-generator/versions.jpg "同一台相机、同一尺度、同一光照，seed 1207。从左到右：原始桦树（22,440 个三角形）、带管状细枝的枝条方案（5,956）、烘焙枝条（2,604）。")

这一轮的两个结论决定了后续方向。

第一：卡片上的图画比几何更重要。在同一个网格下，换图集对树冠的改变超过
任何布置上的调整。我们开始测量图画的边缘破碎度：每个可见像素上“可见像素 → 透明像素”
的跳变次数，单元长边为 256 px。带笔直新梢的程序化图集是 0.51–0.58，
照片图集是 0.68–0.78。

第二：用管状几何做细枝是死路。324 张卡片中有 246 张的基部离木质部超过 7.5 cm，
卡片看起来像是悬在空中。补画细枝消除了间隙，把树从 3,922 提到 5,956 个三角形，而
树冠仍然只是一组笔直的新梢。

## 卡片：下垂与折弯

卡片本身的形状是另一段故事。带新梢图画的平面卡片看起来像一张胶合板：正对它时
看到的是枝条，从端面看就消失，而新梢像一条条直线从树干里射出来。我们走过了三个阶段。

**平面条带。** 沿长度由三段组成、向末端收窄的条带，六个三角形，全部在同一
平面内。

**下垂。** 还是那六个三角形，但中轴线沿抛物线向末端下沉：离基部越远，
下沉越多。新梢开始因自重而下垂。

**纵向折棱。** 卡片还要沿茎干线纵向再分一次。中间保持在原来的轨迹上，而
两翼向下折。3 × 3 个顶点的网格，八个三角形。

`mods_private/vegetation3d_base/src/Cosmo/CosmoFoldedFoliage.cs` (私有)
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

![卡片三个阶段的侧视图](https://cthangover.ru/articles/birch-generator/strip-side.jpg "同一张卡片从侧面看：平面、带下垂、带下垂和纵向折棱。固定方式、朝向、尺寸和图画都相同。")

![卡片三个阶段的端视图](https://cthangover.ru/articles/birch-generator/strip-end.jpg "同一张卡片从端面看，即从新梢末端一侧看。平面卡片压成一条带，下垂的卡片靠倾角张开，带折棱的卡片两翼呈楔形分开。")

![三个阶段的环视](https://cthangover.ru/articles/birch-generator/strip-turn.webp "同一张卡片三个阶段的环视，步长 10°。平面卡片每转一圈有两次塌成一条线，带折棱的卡片在任何角度都可见。")

| 阶段 | 三角形 | 沿折棱的折角 | 末端低于平面卡片 |
| --- | ---: | ---: | ---: |
| 平面条带 | 6 | 0° | 0 |
| 下垂 | 6 | 0° | 1.24 m |
| 下垂加折棱 | 8 | 53° | 1.24 m |

所示的卡片长 2.5 m。树上的全部 324 张卡片中，末端下沉 0.23–1.57 m（中位数 0.67 m），
折角为 33–74°（中位数 50°）。配方给定的是 56°，分散由 seed 引入：
角度全都一样会被读成图案。

![卡片三个阶段下的整棵树，从下方看](https://cthangover.ru/articles/birch-generator/strip-tree.jpg "整棵树在卡片三个阶段下的样子，从下往上看树冠。用平面卡片（5,308 个三角形）时新梢呈射线状伸出；下垂（同为 5,308）把树冠收成一缕缕垂枝；折棱（5,956）在这之上再增加体积。")

主要工作由下垂完成：树冠立刻变得厚重，有了桦树的样子。折棱贡献较小，但
补上了最坏的情况——视线正好沿着卡片看过去。

## 烘焙枝条

解决方案是卡片上不画新梢，而画整根枝条：茎干的弧线、分叉、下垂的枝束、小叶片组成的
叶簇。这样的枝条由构建树木的同一个生成器生成，只是更精细：带一片片独立的叶片和
纤细的枝条。然后它从侧面被拍进图集的一个单元。

![一根烘焙枝条](https://cthangover.ru/articles/birch-generator/bough.jpg "烘焙进图集单元之前的下垂枝条，每米 460 px。几何不会进入游戏，进入游戏的是它的照片。")

```mermaid
flowchart TD
    R[配方 .plant 和 seed] --> S[骨架：树干与枝条支撑点]
    L[单片叶子的图像] --> B
    S --> B[详细枝条：茎干、细枝、叶片]
    B --> BK[从侧面烘焙进图集单元]
    BK --> A[(图集 4096：颜色与透明度)]
    BK --> D[(细节图集：法线、粗糙度、透射)]
    BK --> C[描述数据：卡片轮廓、茎干线、折弯]
    S --> K[树冠组装：支撑点上的卡片]
    A --> K
    C --> K
    K --> F[按树种边界调整各层]
    F --> M[LOD0、LOD1、LOD2 网格]
    M --> I[远景视角图集]
```

烘焙给出了手工标注给不了的东西。固定点、茎干线和折弯线都来自
枝条的骨架，因此卡片会自动贴合剪影，卡片上画出的茎干与树上的支撑点相接。
与颜色一起写入的还有法线和透射贴图。在 Crysis 那一章里，透射贴图由美术人员绘制：“We
approximate this term by using an artist-made subsurface texture map” [3]；我们这里它
是从与颜色相同的几何算出来的，并在树叶 shader 里控制背光：

`mods_private/vegetation3d_base/shaders/plant_leaves.gdshader` (私有)
```glsl
ROUGHNESS = card.b;
// ...
if (plant_bough_transmission_gain >= 0.0) {
    BACKLIGHT = vec3(clamp(card.a * plant_bough_transmission_gain, 0.0, 1.0))
        * (1.0 - nature_withering * 0.7);
}
```

![树冠顺光与逆光](https://cthangover.ru/articles/birch-generator/backlight.jpg "同一棵树、同一台相机：左侧光来自相机一侧，右侧同样的光在树后。逆光时树冠不变黑，而是透光发亮；在中性场景里差别较为有限。")

图集里有九个枝条变体：下垂、浓密与稀疏的瀑布状、平面扇形、长弧与短弧、
上升的顶生枝和光秃枝。高 12.3 m 的中龄桦树把它们分布在 44 个支撑点上。它可见的木质部分
只有树干：26 个环，贴地处 12 个面、顶部 6 个面，468 个三角形。

![中龄桦树树冠特写](https://cthangover.ru/articles/birch-generator/canopy.jpg "中龄桦树的树冠，seed 1207，近景层级：整棵树 2,604 个三角形。")

![中龄桦树的环视](https://cthangover.ru/articles/birch-generator/turntable.webp "360° 环视，步长 7.5°，近景层级。没有会让卡片显得扁平的视角：卡片处在不同角度，并沿茎干弯折。")

### 烘焙卡片的折面

烘焙卡片承载的不再是新梢，而是长约两米的整根枝条，它的下垂另有
来源。平面矩形在这里同样只有一面可用。因此烘焙枝条的卡片是围绕
茎干中点的顶点、由六个三角形组成的扇形。基部和末端落在茎干线上，四个角向后
拉，中间向前推出：

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughCard.cs` (私有)
```csharp
_ => new[] { new Vector3(min.X, origin.Y, 0), new Vector3(left, max.Y, -.10f),
             new Vector3(right, max.Y, -.11f), new Vector3(max.X, tip.Y, 0),
             new Vector3(right, min.Y, -.11f), new Vector3(left, min.Y, -.10f),
             new Vector3(ridge.X, ridge.Y, .12f) }
```

![卡片正面：平面、带折面、不显示网格](https://cthangover.ru/articles/birch-generator/card-face.jpg "同一根长 2.08 m 的枝条从正面看：两个三角形组成的平面矩形、六个三角形的 LOD0 卡片，以及同一张卡片隐藏网格。卡片轮廓按图画的剪影裁剪。")

![同一张卡片从端面看](https://cthangover.ru/articles/birch-generator/card-end.jpg "同一根枝条几乎从端面看（偏离平面 6°）。平面卡片压成一条带，带折面的卡片保持宽度：它的两半朝向不同的方向。")

![平面卡片与带折面卡片的环视](https://cthangover.ru/articles/birch-generator/card-turn.webp "同一根枝条两个变体的环视，步长 10°：左边平面，右边带折面。平面卡片塌成一条线的那一刻，另一张仍然可见。")

单张卡片和整棵树的实测（seed 1207，LOD0）：

| 项目 | 数值 |
| --- | ---: |
| 所示卡片沿茎干的折面角 | 27° |
| 中间相对平面的突出量 | 14.7 cm |
| 末端相对平面卡片的位移 | 6.5 cm，其中 2.7 cm 向下 |
| 所有带折棱卡片的折面角（409 张中的 311 张） | 24–62°，中位数 35° |

卡片末端几乎不下沉，这不是错误。烘焙卡片上枝条在自重下的下垂是
画出来的：它由详细的枝条生成器在烘焙前产生，进入图集单元的已经是下垂的弧线。
几何只增加横跨茎干的体积。在整棵树上，平面卡片和
带折面卡片之间的差别比单根枝条上更不明显，因为卡片有 409 张，而且处在不同角度；
最明显的是从下往上看、视线沿着枝条看进树冠时。

![树冠底部：平面卡片与带折面卡片](https://cthangover.ru/articles/birch-generator/tree-fold.jpg "从下往上看树冠：左边 409 张卡片全部换成平面矩形，右边是默认状态的树。")

### 骗过我们的指标

第一个烘焙版本通过了所有数值标准，却因外观被否掉。树冠看起来像一片均匀的
波纹，由一个个小斑点拼成：看不到枝条结构。问题出在边缘破碎度这个指标上。图画碎成小点时它
反而上升，调参过程也就如实地把它最大化了。

在破碎度之外又加入了单元覆盖率、叶片簇的尺寸、可见木质部分的占比和茎干基部的粗细。
重做单元之后，八个带叶变体的破碎度仍是 0.81–0.86，而树冠里出现了深色的
枝条弧线。也是那时发现了光照接缝：树冠沿树干分成暗和亮的两半。修正之后，
两半的亮度差在两个视角下是 4.9% 和 1.9%。

## seed 改变了什么

seed 选择枝条的变体、它们的旋转、长度和在支撑点上的位置，以及树干的弯曲。同一个 seed
必须给出同一个网格：两次独立导入 seed 1207，顶点和索引的 SHA-256 一致，
seed 3079 的哈希不同。

![六个不同 seed 的桦树](https://cthangover.ru/articles/birch-generator/seeds.jpg "中龄桦树的六个随机 seed，同一视角。树冠轮廓和垂枝的分布不同，树种不变。")

![连续十六个 seed](https://cthangover.ru/articles/birch-generator/seeds.webp "同一配方下的十六个 seed，相机不动。树干弯曲、树冠轮廓和下部分枝在变；高度、宽度和密度仍保持在树种范围内。")

seed 的自由度原来是个问题。我们给树种定了一条宽度包络：十个高度层中每一层允许的树冠宽度，
取三个视角的平均值。挑选配方用的两个 seed 落在包络之内。另外二十个
里有八个也符合。超出集中在两处：30–40% 高度的那一层，也就是完整树冠开始的地方，
以及树梢。

改动所有层就相当于把树都做成一个样。生成器现在只限制这两处。它
收集已经摆好的卡片上被叶子占据的点，测量三个方向上的跨度，并且
只在跨度超出配方边界时缩放该层的枝条：

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughTierFit.cs` (私有)
```csharp
internal void Fit()
{
    var upperBase = height * .9f;
    heightScale = Math.Min(1, (height + bounds.LeaderRise - upperBase) / Math.Max(.001f, tip - upperBase));
    lowerScale = TierScale(height * .3f, height * .4f, bounds.LowerWidthMin, bounds.LowerWidthMax);
    upperScale = TierScale(upperBase, height, bounds.UpperWidthMin, bounds.UpperWidthMax);
}
```

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (私有)
```json
"TierBounds": {
  "LowerWidthMin": 3.395,
  "LowerWidthMax": 3.66,
  "UpperWidthMin": 2.51,
  "UpperWidthMax": 3.12,
  "LeaderRise": 0.35
}
```

| 检查 | 限制前 | 限制后 |
| --- | ---: | ---: |
| 20 个对照 seed 中落在包络内的数量 | 8 | 19 |
| 被采用的 seed 1207 的层宽最大变化 | — | 2.13% |

![两个 seed 在不限制层宽与限制层宽下的对比](https://cthangover.ru/articles/birch-generator/tierfit.jpg "seed 1967472521 和 1408719565：每一对里左边不限制层宽，右边加了限制。卡片数量和高度相同，变的是布置。修正有意做得很小：肉眼看两棵树几乎重合，差别由层宽实测捕捉。")

剩下的一处超出是 seed 1967472521：60–70% 这一层的宽度超出容差（+18.78%，容差 ±15%）。这一层
生成器不做限制，我们也保持原样。

## LOD 层级

树有三套网格和一个远景图集。各层级写在配方里，而不是由成品网格简化得到。

| 层级 | 三角形 | 树干 | 卡片 |
| --- | ---: | --- | --- |
| LOD0 | 2,604 | 468 个三角形：26 个环，12 和 6 个面 | 409 张，平均每张卡片 5.2 个三角形 |
| LOD1 | 1,114 | 138 个三角形：11 个环，8 和 5 个面 | 409 张，平均每张 2.4 |
| LOD2 | 479 | 44 个三角形：7 个环，4 和 3 个面 | 304 张，平均每张 1.4 |
| 远景图集 | 矩形 | — | 模型从不同方向拍下的照片 |

在配方里，层级由保留卡片的比例、树干的面数和三角形上限给定：

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (私有)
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

这里最重要的是中间层级。它没有去掉任何一张卡片：简化的是卡片本身的形状和树干。
树冠的剪影和体积保持原样，因此 LOD0 → LOD1 的切换几乎看不出来。这一点与通常的
建议不同——随距离减少卡片数量：“As a tree recedes into the distance, larger but fewer leaf clump
billboards can be used.” [1] 我们只在第三层级去掉卡片：409 张里只留下 304 张。

![三个 LOD 层级](https://cthangover.ru/articles/birch-generator/lods.jpg "中龄桦树的 LOD0、LOD1 和 LOD2，同一视角：2,604、1,114 和 479 个三角形。")

![三个层级的线框](https://cthangover.ru/articles/birch-generator/wire.jpg "LOD0、LOD1 和 LOD2 的线框。前两个层级卡片数量相同，变疏的是卡片内部的网格；第三个层级卡片更大、数量更少。")

![两个层级上的四张卡片](https://cthangover.ru/articles/birch-generator/cards.jpg "树冠的四张卡片：图画、叠在图画上的 LOD0 网格和 LOD1 网格。LOD0 上卡片按枝条剪影裁剪并弯折，LOD1 上是几乎平面的四边形，图画相同。")

在高质量档位下，新地图上的过渡设置如下（2026 年 12 月 8 日游戏内实测，距离为相机
到树基）：

| 过渡 | 中点 | 混合区 |
| --- | ---: | ---: |
| LOD0 → LOD1 | 26.9 m | 23.3–30.5 m |
| LOD1 → LOD2 | 50.2 m | 46.6–53.8 m |
| LOD2 → 远景图集 | 72.8 m | 58.2–87.3 m |

混合区里两个层级都会被绘制。SpeedTree 是这么做的：“To cross-fade between LODs, two LOD models
are drawn simultaneously with differing alpha-test reference values.” [2] 同一处也点明了代价：
过渡中点处的树比需要的更透明。我们这里相邻层级按同一份噪声分配像素，
每个像素只归其中一个层级：

`mods_private/vegetation3d_base/shaders/plant_wind.gdshaderinc` (私有)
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

近景层级在噪声小于阈值时丢弃像素；下一个层级在相反的情况下丢弃它。
过渡中的总覆盖率保持完整，不需要排序。

![六个距离上的一棵桦树](https://cthangover.ru/articles/birch-generator/fade.jpg "地图上的一棵桦树，距离 21、27、47、60、73 和 86 m；镜头视角收窄，使树在画面中占同样的大小。27 和 47 m 位于网格混合区之内，60–86 m 是向远景图集的过渡。在常规视场角下，这些距离上的树要小好几倍。")

## 远景

超过 73 m 之后，树就是一个带视角图集的矩形，图集是在游戏里直接从同一个模型拍下来的
（`mods_private/terrain_base/src/Scatter/TerrainImpostor.cs`）。这里发现了两个在树木工坊里看不到的缺陷。

**空图集。** 把山谷换成新桦树之后，远处的树冠消失了：树上只剩树干。在各个
视角图集里，叶子只占面积的 0.53–0.68%。作为对比，同一次运行中橡树是 19.3%。用于图集的
照片丢掉了纤细的烘焙叶片。修正拍摄之后，覆盖率变为 8.05%、9.47% 和 9.77%（幼龄、
中龄和成熟桦树），树冠在 85 m 之外仍然可见。

**边缘飞点。** 在 15 m 处，树叶边缘有单个像素在闪烁：图画太细，在远处
采样透明度时有时落在叶片上，有时落在叶片外。对透明度的 mip 层级作偏移之后，
每帧的孤立像素数从中龄桦树的 132 降到 86，成熟桦树从 215 降到 144。

在网格与远景图集的衔接处，树冠颜色的差别小于 3 个 ΔE 单位，正午和黄昏、所有
三个树龄都是如此。远景图集看起来比网格略暗、略粗；过渡贯穿整个
混合区，不会产生跳变。

![65 米处的网格与远景图集](https://cthangover.ru/articles/birch-generator/impostor.jpg "65 m 处的一棵桦树，用长焦镜头拍摄：左边强制 LOD2，右边强制远景图集。图集更粗、更暗，细的垂枝融成斑点。游戏里它从 58 m 开始浮现，到 87 m 完全取代网格，此时在常规视角下树只占画面的一小部分。")

![40 米处的树丛](https://cthangover.ru/articles/birch-generator/grove-40m.jpg "山坡上的树丛，40 m，正午：13 棵分属三种树龄的桦树，山谷的默认布置。")

![同一树丛，80 米](https://cthangover.ru/articles/birch-generator/grove-80m.jpg "同一树丛，80 m。拍摄于旧地图，那里的远景图集过渡在 78 m 结束：画面中的八棵树已经用图集绘制。")

## 树皮

树干是树唯一可见的网格，近处它靠树皮 shader 的三层撑住：颜色、法线贴图和
带高光的粗糙度贴图。贴地处颜色变暗，而在分叉处纹理按三个轴投影，以免
在接缝处被拉伸。

第四层是视差：起伏的高度存放在法线贴图的 alpha 通道里，shader 沿视线方向
偏移纹理坐标。在高质量档位下是五步的射线步进，并对交点做细化，
作用距离 10 m：

`mods_private/nature_base/src/NatureBarkShader.cs` (私有)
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

在桦树上这一层没有任何作用，为文章做的拍摄也说明了这一点。深度送入 shader 之前
已经除以树皮贴图块的尺寸：

`mods_private/vegetation3d_base/src/PlantPrepared.cs` (私有)
```csharp
animatedBark.SetShaderParameter("bark_parallax_depth", source.Recipe.BarkParallaxDepth / source.Recipe.BarkUvMetres);
```

| 配方 | 深度 | 树皮贴图块 | 纹理坐标中的偏移 |
| --- | ---: | ---: | ---: |
| 中龄桦树 | 2 mm | 10 m | 0.0002 |
| 成熟桦树 | 2 mm | 20.5 m | 0.0001 |
| 橡树 | 8 mm | 1.2 m | 0.0067 |

| 帧对比（1.08 百万像素） | 差值大于 8/255 的像素 |
| --- | ---: |
| 成熟桦树，视差关闭与开启 | 42 |
| 中龄桦树，视差关闭与开启 | 约 340 |
| 成熟桦树，无法线贴图与有法线贴图 | 87,550 |
| 橡树，视差关闭与开启 | 约 142,000 |

![桦树和橡树的树皮，无视差与有视差](https://cthangover.ru/articles/birch-generator/bark.jpg "从左到右：中龄桦树的树干无视差与有视差，橡树的树干无视差与有视差。桦树的画面重合，橡树的裂缝获得了深度。")

![成熟桦树的干基，无法线贴图与有法线贴图](https://cthangover.ru/articles/birch-generator/bark-normal.jpg "成熟桦树的干基，1.2 m 处：只有颜色，以及颜色加法线贴图。起伏由法线贴图给出，但在这样的距离上纹理本身是模糊的：一块贴图被拉伸到 20.5 m 的树干上。")

结论很简单：桦树树皮的起伏目前全在法线贴图上，而桦树的视差在配方里是启用的，
却没有起作用。要让它起作用，首先需要至少在干基处有间距更小的树皮。

## 三种树龄

一片树丛只有一个配方是不够的：高度相同的树比重复的枝条更容易暴露生成器。
幼龄和成熟桦树是用同一套机制做的。山谷里它们按 25%、60% 和 15% 的比例混合。

| 树龄 | 高度 | LOD0 / LOD1 / LOD2 三角形 | 差异 |
| --- | ---: | ---: | --- |
| 幼龄 | 6.1 m | 1,458 个（LOD0） | 叶子从 1.7 m 起，比中龄更亮，树皮没有深色斑片 |
| 中龄 | 12.3–12.6 m | 2,604 / 1,114 / 479 | 树冠窄，深色干基短 |
| 成熟 | 17.3–18.4 m | 至 4,820 / 2,010 / 696 | 七根管状骨架枝，树冠约 7 m，垂枝 1.0–1.6 m |

成熟桦树最初是把中龄桦树放大得到的，这没有成功：大的柱状体看起来像一根杆子顶着
一束东西。老树的构造不同，所以它有自己的骨架：七根粗枝的网格和 28 根二级
枝条，卡片已经长在它们上面。树冠填充率从 39.8–42.9% 升到 60.3–67.9%，在五个 seed 和
六个视角上。

![同一尺度下的三个树龄](https://cthangover.ru/articles/birch-generator/ages-scale.jpg "同一尺度下的幼龄、中龄和成熟桦树：6.1、12.6 和 18.4 m；1,458、2,604 和 4,796 个三角形。")

![成熟树冠的缺口，修改前后](https://cthangover.ru/articles/birch-generator/notch.jpg "10 m 处成熟树冠的一块，加入二级枝条前后的对比：树干旁的缝隙没有完全闭合。")

## 代价

在 RTX 4070 Ti、Forward+ 上实测，A–B–B–A 交替切换变体。

| 实测 | 之前 | 烘焙枝条 |
| --- | ---: | ---: |
| 64 棵树的测试场景，GPU 时间中位数（之前为枝条方案版本） | 1.24–1.35 ms | 0.94 ms |
| 进入山谷庭院（之前为原始桦树） | 17.11 s | 16.62 s |

在山谷路线上，新桦树的绘制调用少了 4.1%，GPU 时间少了 16.3%。

枝条图集是每树种两张 4096 × 4096 的纹理，所有树龄和 seed 共用。

## 完整配方

整棵树由一个文件描述。下面是中龄桦树的配方，未作删减：树干、树冠层、枝条
变体、LOD 层级、树皮和层边界。

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (私有) · 354 行 · 7.5 KB · 下载: https://cthangover.ru/articles/birch-generator/birch_baked_column.plant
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

## 遗留问题

- 二十个 seed 里有一个在生成器不限制的那一层超出了包络。
- 远景图集比网格更暗、更粗。过渡是平滑的，但差别存在。
- 山谷里的树冠在 10 m 处与树木工坊的填充率相差最多 4 个百分点。
- 成熟树冠的缺口处天空变少了（对照区域 91% → 48%），但缺口本身仍然可见。
- 桦树的树皮视差看不见，而成熟桦树的干基在近处是模糊的：纹理被拉伸到 10–20 m 的树干上。
- 松树和云杉用同样方法目前还达不到桦树的水平：6 千个三角形时近处缺少
  细节。机制是共通的，针叶树需要另外的枝条图画。

## 参考文献

1. David Whatley. [GPU Gems 2, Chapter 1. Toward Photorealism in Virtual Botany](https://developer.nvidia.com/gpugems/gpugems2/part-i-geometric-complexity/chapter-1-toward-photorealism-virtual-botany). NVIDIA Developer. 访问日期 2026-12-08.
   - 引用: “The trunk and primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to add visual complexity.”
   - 引用: “As a tree recedes into the distance, larger but fewer leaf clump billboards can be used.”
2. Alexander Kharlamov, Iain Cantlay, Yury Stepanenko. [GPU Gems 3, Chapter 4. Next-Generation SpeedTree Rendering](https://developer.nvidia.com/gpugems/gpugems3/part-i-geometry/chapter-4-next-generation-speedtree-rendering). NVIDIA Developer. 访问日期 2026-12-08.
   - 引用: “Alpha to coverage works well for antialiasing what would otherwise be 1-bit transparency cutouts.”
   - 引用: “When a leaf is lit from behind, the major contribution is not reflected light; instead, the major contribution to the illumination is from transmitted light.”
   - 引用: “To cross-fade between LODs, two LOD models are drawn simultaneously with differing alpha-test reference values.”
   - 支持我们的结论: “at some points during a transition, the overall tree is still more transparent than we would like”
3. Tiago Sousa. [GPU Gems 3, Chapter 16. Vegetation Procedural Animation and Shading in Crysis](https://developer.nvidia.com/gpugems/gpugems3/part-iii-rendering/chapter-16-vegetation-procedural-animation-and-shading-crysis). NVIDIA Developer. 访问日期 2026-12-08.
   - 引用: “we divide animation into two parts: (1) the main bending, which animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
   - 引用: “We approximate this term by using an artist-made subsurface texture map”
