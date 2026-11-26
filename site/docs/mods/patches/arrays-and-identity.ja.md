# 配列操作と識別キーの宣言

パッチは JSON のどの深さにも適用できます。オブジェクトは再帰的にマージし、スカラーと通常の配列は元の値を置き換えます。演算子なしの `null` はプロパティを削除し、デシリアライズ時に既定値が使われます。`Key$set` はオブジェクトも含めて値全体を明示的に置き換えます。

| パッチのキー | 動作 |
| --- | --- |
| `Skills` / `Skills$set` | 配列を置き換えます。 |
| `Skills$add` | 要素を追加します。キーが宣言され、同じキーの要素があればフィールドをマージします。 |
| `Skills$remove` | 宣言されたキーで削除します。キーがなければ JSON の値の意味的等価性で判定します。 |

```json
{"Items": [{"Id": "Marao", "Skills$add": ["cook"], "Skills$remove": ["block"]}]}
```

キーなしの追加では重複を許します。JSON のプロパティ順は比較に影響しません。`$add` は存在しない配列を作れます。存在しない配列からの削除は何もしません。適用できない操作ではエンティティ内のパスがエラーに表示されます。

## 識別キーの宣言

エンジンは次の順にキーを探します。

1. 操作値に明示した `{"$key": ..., "$items": [...]}`。
2. DTO のリストプロパティの `[MergeKey("Id")]` 属性。
3. 型付きリスト要素の `IMergeable.MergeKeyProperty`。

`Id`、`ItemId`、`Name` という名前だけでキーを推測することはありません。ネストしたオブジェクト、リスト、辞書をたどるときは JSON のプロパティ名を使います。DTO メタデータのない拡張フィールドには `$key` を指定します。キーは一つ以上のプロパティで構成でき、キー名と文字列値の比較では大文字小文字を区別しません。

次の例は `Id` で報酬 `gold` を更新し、`exp` を削除します。

```json
{
  "Items": [{
    "Id": "daily_hunt",
    "Rewards$add": {"$key": "Id", "$items": [{"Id": "gold", "Count": 200}]},
    "Rewards$remove": {"$key": "Id", "$items": ["exp"]}
  }]
}
```

`$add` は渡されたフィールドだけを一致する要素にマージし、該当がなければ要素を追加します。`$remove` はキー項目を含むオブジェクトを受け取ります。一項目のキーなら値そのものも渡せます。複合キーは、例えば `"$key": ["Layer", "X", "Y"]` とし、各要素に全項目を指定します。

RPG の `Parts`、`States`、`Strokes`、`Events` は `Id`、`Lights` は `id` を使います。`LootEntry` は `IMergeable` で `ItemId` を指定します。店の商品にはキーの宣言がありません。価格の更新には `"Sells$add": {"$key": "Item", "$items": [...]}` を使います。

## 後から適用するレイヤー

`Variants`、配置の上書き、状態コンポーネントは、最終オブジェクトの構築までパッチを保持できます。`[PatchLayer(typeof(...))]` はレイヤーを合成し、操作を後で適用するよう指示します。例えば配置パッチによる `Interact.Commands` への追加は、その配置の解決時に実行します。フィールドパッチエディターを使うか、保存レイヤーの構造を保ってください。

## 削除、失敗の分離、API

個別 ID のパッチは `"$delete": true` でエンティティを削除できます。ワイルドカード `*` では削除できません。通常の `null` はプロパティだけを削除します。`*`、個別 ID の順に、それぞれのグループ内で Mod のロード順に適用します。リゾルバーはコピーに適用してデシリアライズを確認します。失敗時は Mod、ファイル、エンティティ、JSON パスを記録し、残りのパッチを処理します。

`JsonPatchMerger.Apply(JsonObject target, JsonObject patch, Type targetType)` はオブジェクトを直接変更します。直接呼び出す場合、呼び出し側でロールバックしてください。`JsonPatchMerger.Merge(...)` はパッチをグループごとに適用し、任意の DTO 型を受け取ります。`MergeTypeMap` はネストした型とキーの情報を解決します。

実装ファイル

- `Core/Mods/Patches/JsonPatchMerger.cs`
- `Core/Mods/Patches/MergeTypeMap.cs`
- `Core/Mods/Patches/PatchLayerComposer.cs`
- `Core/Mods/Resolvers/Impls/PatchResolver.cs`
