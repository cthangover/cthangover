# エンティティのパッチ

パッチは種別リゾルバーで読み込むエンティティの項目を変更します。対象を提供する Mod を依存先に指定してください。`.tscn` の継承ノードなどは[シーンパッチ](scenes.md)を参照してください。

## 配置と形式

`patches/<kind>.json` または `patches/<kind>/` 直下の `.json` を使います。種別は対象の `Kind` で、`character`、`item`、`action`、`quest`、`recipe` などです。Mod ごとに、ディレクトリ内をファイル名の序数順に読み、その後で種別の単独ファイルを読みます。`Items` の各項目に `Id` と変更項目を書きます。

`Id` は大文字小文字を区別しません。`Id: "*"` はその種別すべてに適用されます。例は `test_defaults_and_patches` の `patches/character.json` です。

```json
{
  "Items": [
    { "Id": "Marao", "TestPatched": 42, "TestDefault": 100 },
    { "Id": "*", "TestDefault": -20, "TestGlobalPatch": 1 }
  ]
}
```

## 適用順

リゾルバーはエンティティの内容から開始します。`Extends` があれば親の解決とパッチを先に行い、子が記述した項目を重ねます。その後、ワイルドカード、指定 ID の順に適用します。各グループは [Mod のロード順](../load-order/)で、ファイル内は記載順です。

例では他のキャラクターに `TestDefault: -20` と `TestGlobalPatch: 1` が付きます。`Marao` は `TestGlobalPatch: 1` を保持し、`TestDefault: 100` と `TestPatched: 42` が付きます。同じ項目には指定 ID のパッチが優先されます。

## アイテムパッチ

`ItemInfo` は拡張プロパティを受け取り、`IItem.Properties` から読めます。フィクスチャにはアイテム例もあります。

```json
{
  "Items": [
    { "Id": "food/ration", "Durability": 99, "SpecialProp": true },
    { "Id": "*", "Durability": 50, "GlobalItemProp": "patched" }
  ]
}
```

## 置き換え、追加、削除

オブジェクトは再帰的にマージされ、スカラーや普通の配列は値を置き換えます。通常の `null` はプロパティを削除します。`$set` は全体を置き換え、`$add` は追加か宣言済みキーでのマージ、`$remove` は一致要素の削除です。`"$delete": true` は特定 ID のエンティティを削除します。[配列操作と識別キー](arrays-and-identity.md)を参照してください。

`PatchResolver` はコピーを変更し、デシリアライズを検証します。失敗時は Mod、ファイル、エンティティ、JSON パスを記録します。他の有効なパッチは続けて適用されます。

## API とテストフィクスチャ

`Patches.Collect(kind)` は対象 ID ごとのパッチを返します。`JsonPatchMerger.Apply(JsonObject, JsonObject, Type)` は渡したオブジェクトを編集します。`JsonPatchMerger.Merge(..., Type targetType = null)` はワイルドカードと指定 ID のパッチを適用します。型付きリストのキー情報は `MergeTypeMap` を使います。

フィクスチャは `tests/fixtures/mods/test_defaults_and_patches/` にあります。ランナーの `property_patches` がロードし、アイテムとキャラクターの結果を確認します。手動では `--test-fixtures` と `--with-mods=test_defaults_and_patches` を使います。

```text
dotnet run --project tests/Cthangover.TestRunner -- --test property_patches
```
