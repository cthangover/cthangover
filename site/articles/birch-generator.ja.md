# ベイクした枝でつくるシラカバ

プロシージャルなシラカバは 22,000 三角形から 2,600 三角形へと減り、しかも見た目は良くなりました。どの案を試し、なぜベイクした枝のカードに落ち着いたのか、シードが木をどう変えるのか、LOD がどう構成されているのか、そして遠景で林を保っているものは何かを説明します。

- 日付: 2026-12-06
- トピック: 3D / Nature and vegetation
- タグ: vegetation, procedural, lod, impostors, godot
- プロジェクト内のソース: vegetation3d_base (非公開), temperate_plants_pack (非公開), terrain_base (非公開), nature_base (非公開)
- ページ: https://cthangover.ru/articles/birch-generator
- 他の言語: [English](https://cthangover.ru/articles/birch-generator.md), [Русский](https://cthangover.ru/articles/birch-generator.ru.md), [Español](https://cthangover.ru/articles/birch-generator.es.md), [中文](https://cthangover.ru/articles/birch-generator.zh.md), [한국어](https://cthangover.ru/articles/birch-generator.ko.md), [Tiếng Việt](https://cthangover.ru/articles/birch-generator.vi.md)

## 課題

ゲーム内のシラカバは、レシピとシードに従ってジェネレーターが組み立てます。ディスク上にモデルはなく、テキストファイル `.plant` と数値があるだけです。
最初のバージョンは枝をチューブで、葉を小さなカードで素直に描いていましたが、近景 LOD の木一本あたり 22,440 三角形を費やしていました。
そうした木を並べた林はコストが高く、しかもシラカバらしくありませんでした。
樹冠は疎で、葉は大きく、垂れ下がる房はありませんでした。

必要だったのは 3,000 三角形以内に収まり、近くではシラカバと分かり、遠くでは崩れず、
別のシードでは同じ樹種の別の木になる、そういう木でした。

![谷に立つ三つの樹齢のシラカバ](https://cthangover.ru/articles/birch-generator/ages.jpg "谷に立つ若いシラカバ、中間、成熟したシラカバ。カメラまで 15 m。正午、高い品質段階。")

## 出発点

手法は植生に関する GPU Gems の公開章から取っています。全体の枠組みはそこで短くこう述べられています。「The trunk and
primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to
add visual complexity.」 [1] ここから主要な判断が導かれます。幹はメッシュのまま残し、それより細いものは
カード上の絵に移す、というものです。

SpeedTree の章からは三つのことを取りました。葉の輪郭は MSAA のサンプルカバレッジで滑らかにします。「Alpha to coverage
works well for antialiasing what would otherwise be 1-bit transparency cutouts.」 [2] 葉は逆光の照明を別に
計算します。「When a leaf is lit from behind, the major contribution is not reflected light; instead, the
major contribution to the illumination is from transmitted light.」 [2] そして LOD は切り替えの一瞬ではなく、
一方が他方に溶けることで移行します。

風は Crysis の章の方式に従っています。「we divide animation into two parts: (1) the main bending, which
animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves」
[3]。全体の曲げは根元に固定し、葉の細かな動きは距離とともに減衰させています。

![風の中の樹冠](https://cthangover.ru/articles/birch-generator/wind.webp "風の中のシラカバ（中間）の樹冠、強さは 1（0–2 の目盛り）。幹は全体がしなり、枝と葉はその曲げの上で動きます。")

## 試したこと

各行は個別のレシピで、実際に組み立ててゲーム内で撮影したものです。三角形の数は近景 LOD の値です。

| 案 | 三角形 | 結果 |
| --- | ---: | --- |
| 初期のシラカバ | 22,440 | 上部の樹冠がフレームの 32–34% を占め、葉が大きい |
| 枝先の折り曲げカード | 3,821 | 最初の版は疎で規則的だったが、長さと傾きのばらつきが効いた |
| カードの横方向の折り | カード一枚あたり 8 | 同じ配置のまま上部樹冠の可視面積が +6–9% |
| 密集した細い形 | — | 二つのアングルで充填率 52% と 51%、見た目で選んだ |
| 許容差つきの手組み枝配置 | 2,554 | シードが枝を所定の範囲で動かし、樹種のシルエットは保たれる |
| 葉の写真テクスチャ | 同じメッシュ | シルエット面積は +8.5–9.2% だが、葉は大きいまま |
| 各カードまでのチューブ状の小枝 | 3,922 → 5,956 | カードは宙に浮かなくなったが、2,000 三角形の代償 |
| アトラスの手作業マーキング | — | 中止。各セルに手作業の点と折り線が必要だった |
| ベイクした枝 | 2,604 | 採用 |

```mermaid
xychart-beta
    title "近景 LOD の三角形数"
    x-axis ["初期", "曲げるカード", "枝の配置", "チューブの小枝", "ベイクした枝"]
    y-axis "三角形" 0 --> 24000
    bar [22440, 3821, 2554, 5956, 2604]
```

![同じカメラから見た三つのバージョン](https://cthangover.ru/articles/birch-generator/versions.jpg "同じカメラ、同じ縮尺、同じ光、シード 1207。左から順に、初期のシラカバ（22,440 三角形）、チューブの小枝つきの枝配置（5,956）、ベイクした枝（2,604）。")

この一連の試作から二つの結論が出て、その後の方針が決まりました。

一つ目は、カード上の絵のほうがジオメトリより重要だということです。同じメッシュのままアトラスを替えると、
配置をどう直すよりも大きく樹冠が変わりました。そこで絵のエッジ断片化度を測ることにしました。これはセルの
長辺を 256 px としたときの、可視ピクセルあたりの「可視ピクセル → 透明」の遷移の数です。まっすぐなシュートを
持つ手続き型アトラスでは 0.51–0.58、写真のアトラスでは 0.68–0.78 でした。

二つ目は、チューブの小枝は行き止まりだということです。246 枚のカード（全 324 枚）で根元が木材から
7.5 cm 以上離れており、カードは宙に浮いて見えました。小枝を描き足すと隙間は消え、木は 3,922 から
5,956 三角形に増えましたが、樹冠はまっすぐなシュートの集まりのままでした。

## カード：たわみと折り

カード自体の形も別の話です。シュートの絵を貼った平らなカードはベニヤ板のように見えます。正面では枝が見え、
端からは消え、シュートは幹からまっすぐ放射状に突き出します。ここでは三つの段階を踏みました。

**平らな帯。** 先細りの三つの線分を長さ方向につないだ帯で、
六つの三角形がすべて同一平面上にあります。

**たわみ。** 同じ六つの三角形ですが、中心線が先端に向かって放物線で下がります。根元から離れるほど
下がり方が大きくなり、シュートは自重で垂れ下がり始めます。

**縦の稜線。** カードは茎の線に沿ってさらに分割されます。中央は元の軌道にとどまり、
二つの翼が下へ折れます。頂点 3 × 3 のメッシュで、八つの三角形です。

`mods_private/vegetation3d_base/src/Cosmo/CosmoFoldedFoliage.cs` (非公開)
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

![側面から見たカードの三つの段階](https://cthangover.ru/articles/birch-generator/strip-side.jpg "同じカードを横から見たもの。平ら、たわみあり、たわみと縦の稜線あり。取り付け位置、向き、寸法、絵は同じです。")

![端から見たカードの三つの段階](https://cthangover.ru/articles/birch-generator/strip-end.jpg "同じカードを端から、シュートの先端側から見たもの。平らなカードは帯に潰れ、たわんだカードは傾きで開き、稜線のあるカードは翼がくさび状に開きます。")

![三つの段階のターンテーブル](https://cthangover.ru/articles/birch-generator/strip-turn.webp "一枚のカードの三つの段階を 10° ずつ回したターンテーブル。平らなカードは一周で二度線に潰れ、稜線のあるカードはどの角度でも見えます。")

| 段階 | 三角形 | 稜線による折れ | 平らより下がる先端 |
| --- | ---: | ---: | ---: |
| 平らな帯 | 6 | 0° | 0 |
| たわみ | 6 | 0° | 1.24 m |
| たわみと稜線 | 8 | 53° | 1.24 m |

示したカードの長さは 2.5 m です。木の 324 枚のカード全体では、先端の下がりは 0.23–1.57 m（中央値 0.67 m）、
折れ角は 33–74°（中央値 50°）です。レシピで指定した 56° に対してばらつきを与えるのがシードで、
同じ角度ばかりでは模様のように読めてしまいます。

![カードの三つの段階の木を下から見たところ](https://cthangover.ru/articles/birch-generator/strip-tree.jpg "木全体を三つの段階で、樹冠を下から見上げたもの。平らなカード（5,308 三角形）ではシュートが放射状に突き出し、たわみ（同じ 5,308）で樹冠が垂れ下がる房にまとまり、稜線（5,956）がその上にボリュームを加えます。")

主な仕事をしているのはたわみです。樹冠はすぐに重く、シラカバらしくなります。稜線の寄与は小さいものの、
最悪のケースであるカードを真横から見る角度を補います。

## ベイクした枝

解決策は、カードにシュートではなく枝全体を描くことでした。茎の弧、分岐、垂れ下がる房、小さな葉のクラスタまでです。
そうした枝を、木を組み立てるのと同じジェネレーターで、ただし詳細に、個々の葉と細い小枝まで作ります。
そして横からアトラスのセルに撮影します。

![ベイクした枝一本](https://cthangover.ru/articles/birch-generator/bough.jpg "セルにベイクする前の垂れ下がる枝、メートルあたり 460 px。ジオメトリはゲームに入らず、その写真が入ります。")

```mermaid
flowchart TD
    R[レシピ .plant とシード] --> S[骨格：幹と枝の支持点]
    L[一枚の葉の画像] --> B
    S --> B[詳細な枝：茎、小枝、葉]
    B --> BK[側面からセルへベイク]
    BK --> A[(アトラス 4096：色と透過)]
    BK --> D[(ディテールアトラス：ノーマル、ラフネス、透過)]
    BK --> C[ディスクリプタ：カードの輪郭、茎の線、折り]
    S --> K[樹冠の組み立て：支持点上のカード]
    A --> K
    C --> K
    K --> F[樹種の境界に合わせた層の調整]
    F --> M[LOD0、LOD1、LOD2 のメッシュ]
    M --> I[遠景の視点アトラス]
```

ベイクは手作業のマーキングでは得られなかったものを与えます。取り付け点、茎の線、折り線は枝の骨格から分かるので、
カードはシルエットに自動で合わせられ、茎の絵は木の支持点から連続して見えます。色と一緒にノーマルと
透過マップも書き出します。Crysis の章では透過マップをアーティストが描いています。「We
approximate this term by using an artist-made subsurface texture map」 [3]。こちらでは色と同じジオメトリから得て、
葉のシェーダーで逆光を制御します。

`mods_private/vegetation3d_base/shaders/plant_leaves.gdshader` (非公開)
```glsl
ROUGHNESS = card.b;
// ...
if (plant_bough_transmission_gain >= 0.0) {
    BACKLIGHT = vec3(clamp(card.a * plant_bough_transmission_gain, 0.0, 1.0))
        * (1.0 - nature_withering * 0.7);
}
```

![光の向きに対する樹冠](https://cthangover.ru/articles/birch-generator/backlight.jpg "同じ木と同じカメラで、左はカメラ側からの光、右は同じ光を木の後ろから当てたもの。逆光でも樹冠は黒くならず、透過して光ります。ニュートラルなシーンでは差は控えめです。")

アトラスには九つの枝のバリエーションがあります。垂れ下がるもの、密なカスケードと疎なカスケード、平らな扇、
長い弧と短い弧、立ち上がる頂部のもの、裸のもの。高さ 12.3 m のシラカバ（中間）はそれを 44 の支持点に載せています。
見える木材は幹だけで、26 リング、根元で 12 面、上部で 6 面、468 三角形です。

![中間のシラカバの樹冠のアップ](https://cthangover.ru/articles/birch-generator/canopy.jpg "中間のシラカバの樹冠、シード 1207、近景 LOD。木全体で 2,604 三角形。")

![中間のシラカバのターンテーブル](https://cthangover.ru/articles/birch-generator/turntable.webp "360° のターンテーブル、7.5° 刻み、近景 LOD。平らに見えるアングルはありません。カードはさまざまな角度に立ち、茎に沿って折れています。")

### ベイク済みカードの折れ

ベイク済みカードはもうシュートではなく、長さ二メートルほどの枝全体を載せており、たわみも別の形で与えられています。
平らな長方形はここでも一方向からしか通用しません。そこでベイクした枝のカードは、
茎の中央の頂点を中心とした六つの三角形の扇にしています。根元と先端は茎の線上にあり、
四つの角は奥へ引き、中央は手前へ押し出します。

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughCard.cs` (非公開)
```csharp
_ => new[] { new Vector3(min.X, origin.Y, 0), new Vector3(left, max.Y, -.10f),
             new Vector3(right, max.Y, -.11f), new Vector3(max.X, tip.Y, 0),
             new Vector3(right, min.Y, -.11f), new Vector3(left, min.Y, -.10f),
             new Vector3(ridge.X, ridge.Y, .12f) }
```

![正面から見たカード：平ら、折れあり、メッシュなし](https://cthangover.ru/articles/birch-generator/card-face.jpg "同じ長さ 2.08 m の枝を正面から。二つの三角形の平らな長方形、六つの三角形の LOD0 カード、そしてメッシュを消した同じカード。カードの輪郭は絵のシルエットに合わせて切り取られています。")

![同じカードを端から見たところ](https://cthangover.ru/articles/birch-generator/card-end.jpg "同じ枝をほぼ端から（平面から 6°）。平らなカードは帯に潰れ、折れのあるカードは幅を保ちます。二つの半分が別々の方向を向くからです。")

![平らなカードと折れのあるカードのターンテーブル](https://cthangover.ru/articles/birch-generator/card-turn.webp "同じ枝の二つの案を 10° 刻みで回したターンテーブル。左が平ら、右が折れあり。平らなカードが線に潰れる瞬間でも、もう一方は見えたままです。")

一枚のカードと木全体での計測です（シード 1207、LOD0）。

| 量 | 値 |
| --- | ---: |
| 示したカードの茎に沿った折れ角 | 27° |
| 中央の面からの押し出し | 14.7 cm |
| 平らなカードに対する先端のずれ | 6.5 cm、うち下方向へ 2.7 cm |
| 稜線のあるカード全体での折れ角（409 枚中 311 枚） | 24–62°、中央値 35° |

カードの先端はほとんど下がりませんが、これは誤りではありません。ベイク済みカードでは枝が自重で垂れる様子が
描かれています。ベイク前に詳細な枝のジェネレーターがそれを作り、アトラスのセルにはすでにたわんだ弧が入るからです。
ジオメトリが加えるのは茎を横切る方向のボリュームだけです。木全体では、平らなカードと折れのあるカードの差は
一本の枝より目立ちません。カードが 409 枚あり、それぞれ違う角度に立っているからです。最も強く見えるのは
下から樹冠を枝に沿って見上げたときです。

![下から見た樹冠：平らなカードと折れのあるカード](https://cthangover.ru/articles/birch-generator/tree-fold.jpg "樹冠を下から見たところ。左は 409 枚すべてを平らな長方形に置き換えたもの、右は通常の木です。")

### 指標に騙された

最初のベイク版はすべての数値基準を通過しながら、見た目で却下されました。樹冠は小さな斑点が均一に並んだ波紋の
ように読め、枝の構造がありませんでした。原因はエッジ断片化度という指標でした。絵が細かな点に崩れるほど
この値は上がるので、パラメーター調整は忠実にそれを最大化していたのです。

断片化度に加えて、セルの被覆率、葉のクラスタの大きさ、見える木材の割合、茎の根元の太さも見るようにしました。
セルを作り直したあと、八つの葉のバリエーションの断片化度は 0.81–0.86 のままでしたが、樹冠には暗い枝の弧が
現れました。そのときライティングの継ぎ目も見つかりました。樹冠が幹に沿って暗い半分と明るい半分に
分かれていたのです。修正後、二つのアングルで半分どうしの輝度差は 4.9% と 1.9% になりました。

## シードが変えるもの

シードは枝のバリエーション、その回転、長さ、支持点上の位置、そして幹の曲がりを選びます。
同じシードは同じメッシュを与えなければなりません。シード 1207 では二つの独立したインポートで頂点と
インデックスの SHA-256 が一致し、シード 3079 ではハッシュが異なります。

![異なるシードの六本のシラカバ](https://cthangover.ru/articles/birch-generator/seeds.jpg "中間のシラカバの六つのランダムなシード、同じアングル。樹冠の輪郭と房の配置は違いますが、樹種は同じです。")

![十六のシードを並べたもの](https://cthangover.ru/articles/birch-generator/seeds.webp "同じレシピの十六のシード、カメラは固定。幹の曲がり、樹冠の輪郭、下の枝が変わり、高さ、幅、密度は樹種の範囲に収まります。")

シードの自由度は問題になりました。樹種にプロファイルを設定しました。高さの十の層それぞれについて、
三つのアングルで平均した許容樹冠幅です。レシピを調整した二つのシードはプロファイルに収まっていました。
他の二十のうち収まったのは八つでした。外れるのは二か所に集中しました。完全な樹冠が始まる
高さ 30–40% の層と、頂部です。

すべての層を補正すると木が同じになってしまいます。そこでジェネレーターはいま、この二つだけを制限します。
配置済みのカードで葉が占める点を集め、三方向の広がりを測り、広がりがレシピの境界を出たときにだけ
その層の枝を拡大縮小します。

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughTierFit.cs` (非公開)
```csharp
internal void Fit()
{
    var upperBase = height * .9f;
    heightScale = Math.Min(1, (height + bounds.LeaderRise - upperBase) / Math.Max(.001f, tip - upperBase));
    lowerScale = TierScale(height * .3f, height * .4f, bounds.LowerWidthMin, bounds.LowerWidthMax);
    upperScale = TierScale(upperBase, height, bounds.UpperWidthMin, bounds.UpperWidthMax);
}
```

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (非公開)
```json
"TierBounds": {
  "LowerWidthMin": 3.395,
  "LowerWidthMax": 3.66,
  "UpperWidthMin": 2.51,
  "UpperWidthMax": 3.12,
  "LeaderRise": 0.35
}
```

| 確認 | 制限前 | 制限後 |
| --- | ---: | ---: |
| 対照の 20 シードでプロファイルに収まった数 | 8 | 19 |
| 採用したシード 1207 の層幅の最大変化 | — | 2.13% |

![層の制限なしと制限ありの二つのシード](https://cthangover.ru/articles/birch-generator/tierfit.jpg "シード 1967472521 と 1408719565。各ペアの左が層の制限なし、右が制限あり。カードの数と高さは同じで、配置がずれます。補正は意図的に小さく、目ではほぼ同じに見え、差は層幅の計測が捉えます。")

残った外れはシード 1967472521 です。60–70% の層の幅が許容を超えています（+18.78%、許容は ±15%）。
この層はジェネレーターが制限しておらず、そのままにしています。

## LOD

木には三つのメッシュと遠景アトラスがあります。LOD はレシピに記述され、完成したメッシュを単純化して作るのではありません。

| LOD | 三角形 | 幹 | カード |
| --- | ---: | --- | --- |
| LOD0 | 2,604 | 468 三角形：26 リング、12 と 6 面 | 409 枚、一枚あたり平均 5.2 三角形 |
| LOD1 | 1,114 | 138 三角形：11 リング、8 と 5 面 | 409 枚、一枚あたり平均 2.4 |
| LOD2 | 479 | 44 三角形：7 リング、4 と 3 面 | 304 枚、一枚あたり平均 1.4 |
| 遠景アトラス | 長方形 | — | さまざまな方向から撮ったモデルの写真 |

レシピでは、LOD は残すカードの割合、幹の面数、三角形の上限で指定します。

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (非公開)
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

ここで重要なのは中間の LOD です。ここではカードは一枚も削られておらず、単純化されるのはカード自体の形と幹です。
樹冠のシルエットとボリュームはそのままなので、LOD0 → LOD1 の切り替えはほとんど見えません。これは距離に応じて
カードを減らすという一般的な助言とは異なります。「As a tree recedes into the distance, larger but fewer leaf clump
billboards can be used.」 [1] カードを削るのは三番目の LOD だけで、全 409 枚のうち 304 枚が残ります。

![三つの LOD](https://cthangover.ru/articles/birch-generator/lods.jpg "同じアングルから見た中間のシラカバの LOD0、LOD1、LOD2。2,604、1,114、479 三角形。")

![三つの LOD のワイヤーフレーム](https://cthangover.ru/articles/birch-generator/wire.jpg "LOD0、LOD1、LOD2 のワイヤーフレーム。最初の二つはカードの枚数が同じで、カード内部のメッシュが粗くなります。三つ目はカードが大きく、枚数も少なくなります。")

![二つの LOD の四枚のカード](https://cthangover.ru/articles/birch-generator/cards.jpg "樹冠の四枚のカード。絵、絵の上に重ねた LOD0 のメッシュ、LOD1 のメッシュ。LOD0 ではカードが枝のシルエットに合わせて切り取られ、折られています。LOD1 では同じ絵の、ほぼ平らな四角形です。")

高い品質段階の新しいマップでは、切り替え位置は次のとおりです（ゲーム内での計測、2026年12月8日、
カメラから木の根元までの距離）。

| 切り替え | 中央 | 混合ゾーン |
| --- | ---: | ---: |
| LOD0 → LOD1 | 26.9 m | 23.3–30.5 m |
| LOD1 → LOD2 | 50.2 m | 46.6–53.8 m |
| LOD2 → 遠景アトラス | 72.8 m | 58.2–87.3 m |

混合ゾーンでは両方の LOD が描かれます。SpeedTree ではこうしています。「To cross-fade between LODs, two LOD
models are drawn simultaneously with differing alpha-test reference values.」 [2] そこにはコストも
書かれています。切り替えの途中では木が必要以上に透けるのです。こちらでは隣り合う LOD が同じノイズで
ピクセルを分け合い、各ピクセルは必ずどちらか一方に割り当てられます。

`mods_private/vegetation3d_base/shaders/plant_wind.gdshaderinc` (非公開)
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

近い側の LOD は、ノイズがしきい値より小さいときにピクセルを捨てます。次の LOD はその反対の場合に捨てます。
切り替え中の合計の被覆率は完全なままで、ソートは不要です。

![六つの距離にある一本のシラカバ](https://cthangover.ru/articles/birch-generator/fade.jpg "マップ上の 21、27、47、60、73、86 m にある一本のシラカバ。レンズの画角を狭めて、木が同じ大きさでフレームに収まるようにしています。27 と 47 m はメッシュの混合ゾーンの内側、60–86 m は遠景アトラスへの切り替えです。通常の画角では、この距離の木はずっと小さく見えます。")

## 遠景

73 m より遠い木は、同じモデルをゲーム内で撮影した視点アトラスを貼った長方形です
（`mods_private/terrain_base/src/Scatter/TerrainImpostor.cs`）。ここでツリー工房では見えない二つの不具合が見つかりました。

**中身が空のアトラス。** 谷を新しいシラカバに切り替えたあと、遠くの樹冠が消え、木から残ったのは幹だけでした。
視点アトラスでは葉が面積の 0.53–0.68% を占めていました。比較として、同じ撮影でのオークは 19.3% でした。
アトラス用の撮影が細かいベイク済みの葉を落としていたのです。撮影を修正すると、若い木、中間、成熟した木で
被覆率は 8.05%、9.47%、9.77% になり、樹冠は 85 m より遠くでも見えたままになりました。

**エッジの点ノイズ。** 15 m では葉の輪郭が個別のピクセルでちらつきました。絵が細かく、離れると
透明度のサンプリングが葉に当たったり外れたりするためです。透明度のミップレベルをずらすことで、
フレームあたりの孤立ピクセルは中間の木で 132 から 86 に、成熟した木で 215 から 144 に減りました。

メッシュと遠景アトラスの継ぎ目では、三つの樹齢すべてについて、正午でも夕暮れでも樹冠の色の差は
ΔE で 3 未満です。ただし遠景アトラスはメッシュより少し暗く、細かく見えます。切り替えは混合ゾーン全体を
通って進むので、引っかかりはありません。

![65 m でのメッシュと遠景アトラス](https://cthangover.ru/articles/birch-generator/impostor.jpg "65 m の一本のシラカバを望遠レンズで。左は強制的に LOD2、右は強制的に遠景アトラス。アトラスは粗く暗く、細い房はしみに溶けます。ゲーム内では 58 m から現れ始め、87 m までにメッシュを完全に置き換えます。そのとき通常の画角では木はフレームのごく一部を占めます。")

![40 m からの林](https://cthangover.ru/articles/birch-generator/grove-40m.jpg "丘の上の林を 40 m から、正午。三つの樹齢の 13 本のシラカバ、谷の標準の配置です。")

![同じ林を 80 m から](https://cthangover.ru/articles/birch-generator/grove-80m.jpg "同じ林を 80 m から。遠景アトラスへの切り替えが 78 m で終わっていた以前のマップでの撮影で、フレーム内の八本の木はすでにアトラスで描かれています。")

## 樹皮

幹は木で唯一見えるメッシュで、近くでは樹皮シェーダーの三つのレイヤーがそれを支えます。色、ノーマルマップ、
ハイライト付きのラフネスマップです。根元では色を暗くし、分岐ではテクスチャを三つの軸に沿って投影して、
継ぎ目で伸びないようにしています。

四つ目のレイヤーはパララックスです。レリーフの高さはノーマルマップのアルファチャンネルに入っており、
シェーダーは視線の方向にテクスチャ座標をずらします。高い品質段階では、交点を絞り込む五つのステップの
マーチで、作用距離は 10 m です。

`mods_private/nature_base/src/NatureBarkShader.cs` (非公開)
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

シラカバではこのレイヤーは何ももたらさず、記事用の撮影がそれを示しました。
深さは樹皮タイルのサイズで割った値としてシェーダーに入ります。

`mods_private/vegetation3d_base/src/PlantPrepared.cs` (非公開)
```csharp
animatedBark.SetShaderParameter("bark_parallax_depth", source.Recipe.BarkParallaxDepth / source.Recipe.BarkUvMetres);
```

| レシピ | 深さ | 樹皮タイル | テクスチャ座標でのずれ |
| --- | ---: | ---: | ---: |
| 中間のシラカバ | 2 mm | 10 m | 0.0002 |
| 成熟したシラカバ | 2 mm | 20.5 m | 0.0001 |
| オーク | 8 mm | 1.2 m | 0.0067 |

| フレームの比較（1.08 メガピクセル） | 差が 8/255 を超えるピクセル |
| --- | ---: |
| 成熟したシラカバ、パララックス切と入 | 42 |
| 中間のシラカバ、パララックス切と入 | 約 340 |
| 成熟したシラカバ、ノーマルマップなしとあり | 87,550 |
| オーク、パララックス切と入 | 約 142,000 |

![パララックスなしとありのシラカバとオークの樹皮](https://cthangover.ru/articles/birch-generator/bark.jpg "左から順に、中間のシラカバの幹のパララックスなしとあり、オークの幹のパララックスなしとあり。シラカバではフレームが一致し、オークでは亀裂に深さが出ます。")

![ノーマルマップなしとありの成熟したシラカバの根張り](https://cthangover.ru/articles/birch-generator/bark-normal.jpg "1.2 m からの成熟したシラカバの根張り。色だけのものと、色にノーマルマップを加えたもの。レリーフはノーマルマップが与えますが、その距離ではテクスチャ自体がぼやけています。一つのタイルが幹の 20.5 m に引き伸ばされているからです。")

結論は単純です。シラカバの樹皮のレリーフはいまのところ完全にノーマルマップに載っており、パララックスは
レシピで有効になっているものの効いていません。効かせるには、少なくとも根張りで細かい刻みの樹皮がまず必要です。

## 三つの樹齢

林には一つのレシピでは足りません。高さのそろった木は、枝の繰り返しよりもジェネレーターを使っていることが
強く分かってしまいます。同じ仕組みで若い木と成熟した木を作りました。谷では 25%、60%、15% の割合で混ぜています。

| 樹齢 | 高さ | LOD0 / LOD1 / LOD2 の三角形 | 違い |
| --- | ---: | ---: | --- |
| 若い | 6.1 m | 1,458（LOD0） | 葉は 1.7 m から、中間より明るく、樹皮に暗い板がない |
| 中間 | 12.3–12.6 m | 2,604 / 1,114 / 479 | 細い樹冠、暗い根張りは短い |
| 成熟した | 17.3–18.4 m | 最大 4,820 / 2,010 / 696 | 七本の骨格枝をチューブで、樹冠は約 7 m、房は 1.0–1.6 m |

成熟したシラカバは最初、中間の木を拡大して作りましたが、うまくいきませんでした。大きな柱は束をつけた棒に
見えたのです。老木は構造が違うので、専用の骨格を持たせました。七本の太い枝をメッシュで、そしてカードが載る
28 本の二次枝です。樹冠の充填率は五つのシードと六つのアングルで 39.8–42.9% から
60.3–67.9% に上がりました。

![同じ縮尺の三つの樹齢](https://cthangover.ru/articles/birch-generator/ages-scale.jpg "同じ縮尺の若い、中間、成熟したシラカバ。6.1、12.6、18.4 m、1,458、2,604、4,796 三角形。")

![成熟した樹冠のくぼみの前後](https://cthangover.ru/articles/birch-generator/notch.jpg "10 m からの成熟した樹冠の一部、二次枝を加える前と後。幹のそばの隙間は完全には閉じていません。")

## コスト

計測は RTX 4070 Ti、Forward+、A–B–B–A の交互配置で行いました。

| 計測 | 変更前 | ベイクした枝 |
| --- | ---: | ---: |
| 64 本の木のベンチ、GPU 時間、中央値（変更前は枝配置の版） | 1.24–1.35 ms | 0.94 ms |
| 谷の中庭への入場（変更前は初期のシラカバ） | 17.11 s | 16.62 s |

新しいシラカバでの谷のルートでは、ドローコールが 4.1% 減り、GPU 時間は 16.3% 減りました。

枝のアトラスは樹種あたり二枚の 4096 × 4096 テクスチャで、すべての樹齢とシードで共通です。

## レシピ全体

木はすべて一つのファイルに記述されています。以下は中間のシラカバのレシピを省略なしで載せたものです。幹、
樹冠の層、枝のバリエーション、LOD、樹皮、層の境界です。

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (非公開) · 354 行 · 7.5 KB · ダウンロード: https://cthangover.ru/articles/birch-generator/birch_baked_column.plant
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

## 残っていること

- 二十のうち一つのシードは、ジェネレーターが制限していない層でプロファイルから外れます。
- 遠景アトラスはメッシュより暗く、細かいです。切り替えは滑らかですが、差はあります。
- 谷の 10 m 地点では、樹冠の充填率がツリー工房と最大 4 パーセントポイントずれます。
- 成熟した樹冠のくぼみでは空が減りました（対照区間で 91% → 48%）が、くぼみ自体は見えます。
- シラカバの樹皮のパララックスは見えず、成熟したシラカバの根張りは近くでぼやけています。テクスチャが幹の 10–20 m に引き伸ばされているためです。
- マツとトウヒは同じ方法ではまだシラカバに届きません。6 千三角形では近くでディテールが足りません。
  仕組みは共通で、針葉樹には別の枝の絵が必要です。

## 参考文献

1. David Whatley. [GPU Gems 2, Chapter 1. Toward Photorealism in Virtual Botany](https://developer.nvidia.com/gpugems/gpugems2/part-i-geometric-complexity/chapter-1-toward-photorealism-virtual-botany). NVIDIA Developer. 閲覧日 2026-12-08.
   - 引用: “The trunk and primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to add visual complexity.”
   - 引用: “As a tree recedes into the distance, larger but fewer leaf clump billboards can be used.”
2. Alexander Kharlamov, Iain Cantlay, Yury Stepanenko. [GPU Gems 3, Chapter 4. Next-Generation SpeedTree Rendering](https://developer.nvidia.com/gpugems/gpugems3/part-i-geometry/chapter-4-next-generation-speedtree-rendering). NVIDIA Developer. 閲覧日 2026-12-08.
   - 引用: “Alpha to coverage works well for antialiasing what would otherwise be 1-bit transparency cutouts.”
   - 引用: “When a leaf is lit from behind, the major contribution is not reflected light; instead, the major contribution to the illumination is from transmitted light.”
   - 引用: “To cross-fade between LODs, two LOD models are drawn simultaneously with differing alpha-test reference values.”
   - 結論を裏付ける: “at some points during a transition, the overall tree is still more transparent than we would like”
3. Tiago Sousa. [GPU Gems 3, Chapter 16. Vegetation Procedural Animation and Shading in Crysis](https://developer.nvidia.com/gpugems/gpugems3/part-iii-rendering/chapter-16-vegetation-procedural-animation-and-shading-crysis). NVIDIA Developer. 閲覧日 2026-12-08.
   - 引用: “we divide animation into two parts: (1) the main bending, which animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
   - 引用: “We approximate this term by using an artist-made subsurface texture map”
