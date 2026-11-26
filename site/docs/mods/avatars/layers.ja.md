# 論理アバターと PNG レイヤー

`avatar_base` はアバター定義、プリセットグループ、インスタンスごとの状態を提供します。`avatar_layers` は透過 PNG を使う `layers` レンダラーを実装します。これらの API は C# から使います。会話の `first=` と `second=` は引き続き画像パスを受け取ります。アバターの描画と保存は明示的に組み込んでください。

## 定義と画像

`avatar_layers>=0.1.0` に依存させます。画像を `avatar_layers/<prefix>/` に入れ、`Kind: avatar` のエンティティを作ります。ファイルの例は `avatars/hero.json` です。

```json
{
  "Kind": "avatar",
  "Items": [{
    "Id": "my_game/hero", "Renderer": "layers",
    "BaseValues": {
      "canvas": {"Width": 512, "Height": 1024},
      "layers/body": {"Image": "hero/body.png", "Order": 0}
    },
    "Groups": {
      "eyes": {
        "Default": "open", "Priority": 100,
        "Presets": {
          "open": {"Values": {"layers/eyes": {"Image": "hero/eyes_open.png", "Order": 10}}},
          "closed": {"Values": {"layers/eyes": {"Image": "hero/eyes_closed.png", "Order": 10}}}
        }
      }
    }
  }]
}
```

画像には `avatar_layers/` を基準とする `.png` 付きの正確なパスを指定します。Mod のファイルプロバイダーが ZIP 内も含めて解決します。コンテンツ固有の接頭辞を使ってください。

## プリセットの合成

各グループから一つを選びます。`BaseValues` に対し、`Priority` の昇順、同値ならグループ名の序数順で適用します。後から適用される値がキー全体を置き換えます。名前は大文字小文字を区別します。空のプリセットは値を追加せず、`auto` は通常の名前です。

`ApplyPresets` は変更前にすべての名前の組み合わせを確認します。未知の名前はエラーとなり、指定のないグループの選択は維持されます。各インスタンスが定義のコピーと選択状態を保持します。`Resolve()` は全体を返すため、更新時に含まれなくなったレイヤーは消えます。

## レイヤーの項目

| キーまたは項目 | 意味 |
| --- | --- |
| `canvas` | 有限で正の `Width` と `Height`。既定は 512×1024。 |
| `layers/<id>` `string` | キャンバス全体に表示する PNG のパス。順序は 0。 |
| `layers/<id>` `object` | 次の行にある設定。 |
| `layers/<id>` `null` | レイヤーを非表示にします。ここでの `null` はレンダラーが解釈するリテラル値です。 |
| `Image` | 表示するレイヤーで必須。 |
| `Order` | 昇順で描画し、同値ならキー ID の序数順。 |
| `X`, `Y`, `Width`, `Height` | キャンバス上のピクセル。幅または高さが 0 の場合はキャンバスの寸法を使います。 |
| `Visible`, `Opacity` | 既定は `true` と `1`。アルファ値は 0〜1。 |
| `FlipH`, `FlipV` | 矩形内で画像を反転します。 |

未知のキーやプロパティ、無効な寸法はエラーになります。遷移時間が正でも PNG は即座に切り替わります。まばたき、骨格変形、マスク、レイヤー別アニメーションは組み込まれていません。

## 表示と保存

```csharp
IAvatar avatar = AvatarCatalog.Create("my_game/hero");
IAvatarRenderer renderer = AvatarRenderers.Create(avatar);
host.AddChild(renderer.View);
avatar.ApplyPresets(new Dictionary<string, string> { ["eyes"] = "closed" });
renderer.Apply(avatar.Resolve(), transitionSeconds: 0.15);
AvatarState state = avatar.CaptureState();
// Before freeing the host or unloading the renderer mod:
renderer.Dispose();
```

`Cthangover.Mods.Avatars` を使います。`AvatarRenderers.Create(avatar)` は初期フレームを適用します。所有する機能が `AvatarState` を自分の保存データに書き、`AvatarCatalog.Create(state.AvatarId, state)` で復元します。保存にないグループは既定値を使い、アバター ID が一致しない場合や未知の選択はエラーになります。削除したプリセットは明示的に移行してください。

描画操作は Godot のメインスレッドで行います。レンダラーがノードとテクスチャを所有するため、親ノードより先に破棄してください。描画の検証に失敗すると直前のフレームが残り、すでに行った論理状態の変更は所有者が処理します。`IAvatarRendererFactory` は Mod のロード時に登録され、アンロード時に解除されます。

実装は `mods/avatar_base/src/` と `mods/avatar_layers/src/` にあります。`avatar_layers__contracts` は描画とリソースの所有関係を検証します。
