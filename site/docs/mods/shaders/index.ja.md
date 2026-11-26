# シェーダー

Godot の `.gdshader` と `.gdshaderinclude` を Mod の `shaders/` に置きます。ID は `shaders/` からの相対パスから拡張子を除いたものです。例えば `shaders/pixel_art.gdshader` は `pixel_art` です。

## `ui_base` の例

| シェーダー | 用途 |
| --- | --- |
| `pixel_art.gdshader` | マテリアル用のピクセルアート向けサンプリング。 |
| `pixel_art_post_process.gdshader` | ビューポート全体のピクセル化。 |
| `scene_transition.gdshader` | ノイズと歪みを伴うアニメーション遷移。 |
| `timed_sprite.gdshader` | 時刻による照明と局所光源。深度マップとアルベドマップを追加できます。 |
| `interactive_highlight.gdshader` | インタラクティブオブジェクトの強調表示。 |
| `avatar.gdshader` | ポートレートの輪郭とシルエット。 |
| `default.gdshader` | 2D 要素向けの既定のシェーダー。 |
| `effect_anim.gdshader` | 視覚エフェクトのアニメーション。 |
| `noise_simplex.gdshaderinclude` | シンプレックスノイズ関数 `snoise(vec3)`。 |

## C# からロードする

`Shaders` を使うには `Cthangover.Core.Mods.Resolvers` をインポートします。`Collect()` は `.gdshader` を ID ごとに列挙し、`Resolve(name)` はロードするか `null` を返します。`TryGetCached(name)` は Godot でまだ有効なロード済みシェーダーを返します。

```csharp
if (node.Material is ShaderMaterial material && Shaders.Resolve("pixel_art") is Shader shader)
{
    material.Shader = shader;
}
```

## 上書きと実例

同じ ID のシェーダーを複数の Mod が提供する場合、[Mod のロード順](../load-order/)で決まります。`ShaderModReplacer.PatchScene` は `CanvasItem` のマテリアルの元シェーダーのファイル名で Mod リソースを検索します。`TextureRect` と `Sprite2D` のテクスチャも確認します。置き換えには同じファイル名を使ってください。

`PixelArtPostProcess` はビューポート全体の `ColorRect` に `pixel_art_post_process` を適用します。公開プロパティ `PixelSize` は `pixel_size` を設定します。`cthangover_game` の `2d_cubism_*.gdshader` はマスクや合成に使われます。規約は `mods/cthangover_game/shaders/SHADER_CONTRACT.md` にあります。

## シェーダーを書く

例を `shaders/my_grayscale.gdshader` として保存し、Godot のマテリアルに割り当てるか、C# で `my_grayscale` をロードします。

```glsl
shader_type canvas_item;

uniform float intensity : hint_range(0.0, 1.0) = 1.0;

void fragment() {
    vec4 color = texture(TEXTURE, UV);
    float gray = dot(color.rgb, vec3(0.299, 0.587, 0.114));
    COLOR = mix(color, vec4(gray, gray, gray, color.a), intensity);
}
```

## 関数を共有する

`.gdshaderinclude` はシェーダーと同じ場所に置き、相対パスで参照します。アーカイブの Mod では、ローダーがシェーダーとインクルードを同じキャッシュディレクトリに展開します。この例では `ui_base` の `noise_simplex.gdshaderinclude` を自分の Mod の `shaders/` にコピーします。

```glsl
shader_type canvas_item;
#include "noise_simplex.gdshaderinclude"

void fragment() {
    float noise = snoise(vec3(UV * 10.0, 0.0)) * 0.5 + 0.5;
    COLOR = vec4(vec3(noise), 1.0);
}
```
