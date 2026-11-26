# シーン背景

シーンローダーと `background` コマンドは、背景画像と任意の `_depth`、`_albedo` 画像を探します。時刻による照明を有効にすると、2D照明シェーダーが両方の画像を使います。

## ディレクトリ構成

```filestree
backgrounds/
└── {scene_name}/
    ├── {image_name}.png
    └── {image_name}_depth.png   # optional depth map
```

## ゲーム内の例：ムラカミとの出会い

`mods/cthangover_murakami/backgrounds/town/meetingmurakami/` のファイルです。

```filestree
meetingmurakami/
├── 00002-1920617752.png       # wolf tracks at the door
├── 00002-1920617752_depth.png
├── 00014-1724512349.png       # Murakami at her door
├── 00014-1724512349_depth.png
├── 00024-3950100873.png
├── 00024-3950100873_depth.png
├── 00031-3535505844.png       # werewolf reveal
├── 00031-3535505844_depth.png
├── 00055-1920617752.png
├── 00055-1920617752_depth.png
├── 00078-2783395178.png       # inside, different angle
├── 00078-2783395178_depth.png
├── 00079-2783395178.png       # inside the house
├── 00079-2783395178_depth.png
├── 00136-3647329618.png       # dark room
└── 00136-3647329618_depth.png
```

この例の各背景にはグレースケールの `_depth.png` があります。2D照明シェーダーは各ピクセルへの光の影響をこの値で調整します。`light_set` は光源の位置、半径、色、影響度を設定します。

## シナリオで使う

```scenario
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks

background "town/meetingmurakami/00014-1724512349"
text "- Dear lady!" key=meeting/after_wolf/greeting first=marao/think
```

パスは `backgrounds/` からの相対パスで、`.png` は省略します。

## シーンの既定背景

シーン定義で、そのシーンに入るときに読み込む背景を指定できます。

```jsonc
{
  "name": "home_kitchen",                                  // Scene identifier
  "defaultBackground": "home/kitchen",                     // Background image loaded when entering the scene
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario" // Fallback when the scene has no candidates
}
```

`priority` は条件を満たすシーンイベントの実行順を決めます。背景を変えるには `defaultBackground` や `background` を使います。画像IDが重複する場合は[Modの読み込み順](../load-order/)に従います。

## 背景を追加する

1. Modに `backgrounds/{scene}/{name}.png` を作成します。
2. 必要に応じてグレースケールの `{name}_depth.png` を追加します。
3. シナリオに `background "scene/name"` と書きます。
4. 既定の背景にするならシーンJSONの `defaultBackground` を設定します。

## 背景を生成する

プロジェクトでは背景の生成にStable DiffusionやFluxを使うことがあります。

1. シーンの説明文を作ります。
2. 元のPNGを生成します。
3. 深度推定モデルやControlNetで深度マップを作ります。
4. 2つのファイルを背景のディレクトリに配置します。
