# エフェクトと環境プロファイル

`effects_base` はシーン効果と持続する環境効果を提供します。シナリオの `effect <id>` は `effects/` のエフェクトシーンを読み込みます。環境効果はエミッターのデータを持つ `atmosphere` エンティティで定義し、マップ全体か塗ったマスに適用します。

## プロファイルの例

```json
{
  "Kind": "atmosphere",
  "Items": [{
    "Id": "my_game/ash", "Name": "my_game/ash/name",
    "Emitters": [{
      "Type": "particles", "Shape": "flake", "Count": 80,
      "Color": "#a0a0a070", "Velocity": [0.1, 0.02, -0.4],
      "Height": [0.1, 5], "Size": [0.5, 1.2], "Sway": 0.2, "Seed": 17
    }]
  }]
}
```

プロファイルは `atmospheres/` に置きます。マップの `Atmosphere` が全体用のプロファイルを選び、`Effects` に `Cells` マスク付きの追加プロファイルを指定できます。RPGマップエディターのエフェクトツールでマスクを塗ったり消したりできます。エフェクトエディターではパラメーターを編集し、プロファイルを選んだ状態でマップエディターを開けます。最後のマスを消すと配置自体が消えます。マスクはモデルv2で使えます。

`particles` は `flake`、`leaf`、`glow`、`dust`、`streak` に対応します。`Velocity` はXYZ方向の秒速でZ正方向は上です。`Height` はワールド単位、`Size` はピクセル半径の範囲です。`Pulse` は周期的なフェード、`Trail` は軌跡の長さを制御します。エミッターごとに0～512粒子、プロファイル全体で最大2048粒子です。`ripples` は指定した `Region` に投影した円を描きます。タイルホストの領域は `water` です。領域がなければ何も描画しません。見た目の乱数はゲームの乱数と独立しています。

## 拡張と組み込み

`effects_base` に依存するModで `IAtmosphereEmitterFactory` を実装します。`Id` はJSONの `Type` に対応します。`Create` は追加の `ExtraFields` を含む `AtmosphereEmitterInfo` を受け取り、`IAtmosphereEmitter` を返します。`Advance` はフレームごとに一度更新し、`Draw` はコンテキストの投影で描画します。`Dispose` は所有リソースを解放します。パイプラインがファクトリーを登録・解除し、重複、不明な型、無効な範囲を診断します。

RPGマップ外では `AtmosphereView` を作り、範囲と `Func<Vector3, Vector2>` の投影で `Configure(profileId, context)` を呼び、フレームごとに `Advance(delta)` を呼びます。手動で解放する前に `Release()` を呼びます。ツリーから出る場合も自動で解放されます。環境効果はRPGから独立して使えます。シーンから出たり、レンダラーやプロファイルを変えたりするとエミッターを解放します。互換性のある形状変更ではアニメーション状態を維持します。

実装は `mods/effects_base/src/Atmosphere/`、`mods/effects_editor/`、環境効果スキーマ、`mods/rpg/src/Model/RpgMap.cs` にあります。
