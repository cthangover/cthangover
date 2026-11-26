# アイテムとレシピ

`items_base` はアイテムとレシピの定義を読み込み、インベントリを提供します。定義 ID で JSON、スクリプト、セーブデータを結びます。同じアイテムを複数のスタックに分けて持てます。

## アイテム定義

`Kind: item` を持つ JSON の `Items` 配列に定義を書きます。例は `mods/cthangover_game/items/food/` の携帯食料とオオカミ肉です。

```json
{
  "Kind": "item",
  "Items": [
    {
      "Id": "food/ration",
      "Name": "items/food/ration/name",
      "Description": "items/food/ration/desc",
      "Cost": 5,
      "Sprite": "food/ration",
      "ItemType": "Food",
      "ItemAction": "null"
    },
    {
      "Id": "food/wolf_meat",
      "Name": "items/food/wolf_meat/name",
      "Description": "items/food/wolf_meat/desc",
      "Cost": 1,
      "Sprite": "food/wolf_meat",
      "ItemType": "Resource,Food",
      "ItemAction": "null"
    }
  ]
}
```

| フィールド | 用途 |
|---|---|
| `Id` | アイテム定義の一意の ID。 |
| `Name`, `Description` | 名前と説明に使うキー。MOD の `locale/` で翻訳します。 |
| `Cost`, `Sprite` | 基準価格と `items` テクスチャグループにあるアイコン ID。 |
| `ItemType` | コンマ区切りのフラグ。`Quest`、`Used`、`TargetUsed`、`Food`、`Resource`、`Recipe`、`CantDrop` を組み合わせられます。 |
| `ItemAction` | 使用アクションの ID。空欄または `"null"` の場合は使用アクションがありません。 |

追加の JSON フィールドは `Item.Properties` に入ります。単一の値はそのまま、配列やオブジェクトは JSON テキストとして保持します。他の MOD はこれを利用できます。例えば `equipment` は `Equip` と `Traits` を読み、インベントリは配置にアイテムサイズを使います。

## 使用アクション

`IItemAction` を実装し、`ID` を JSON の `ItemAction` に合わせます。キャラクターを対象にする処理には必要に応じて `ITargetedItemAction` を実装します。`UseAction` は成否を返します。`false` ならアイテムは消費されません。

```csharp
public interface IItemAction
{
    string ID { get; }
    bool UseAction(IItem item);
}
```

`ItemActionConsumer` は MOD アセンブリの読み込み時に実装を登録し、アンロード時に解除します。同一 ID では最初の実装が使われます。GDScript で `get_item_action_id()` と `use(item)` を定義すれば `GDItem` を受け取れます。

## レシピとレシピアイテム

レシピは `Kind: recipe` のエンティティです。`Type` は現在 `Cooking` に対応し、`Time` はゲーム内の分です。`Input` と `Output` はアイテムの `Id` と個数の `Count` を指定します。例は `mods/cooking/recipes/cooking.json` からです。

```json
{
  "Kind": "recipe",
  "Items": [
    {
      "Id": "recipe/wolf_meat_to_ration",
      "Name": "recipe/wolf_meat_to_ration/name",
      "Description": "recipe/wolf_meat_to_ration/desc",
      "Type": "Cooking",
      "Time": 15,
      "Input": [
        {
          "Id": "food/wolf_meat",
          "Count": 1
        },
        {
          "Id": "resource/branches",
          "Count": 2
        }
      ],
      "Output": [
        {
          "Id": "food/ration",
          "Count": 1
        }
      ]
    }
  ]
}
```

レシピは別のインベントリアイテムとしても配布できます。`cooking` のオオカミ肉のレシピアイテムは `ItemType: Recipe,Used` と `ItemAction: action/recipe/wolf_meat_to_ration` を使い、使用するとレシピを覚えます。

## インベントリとレイアウト

`IInventory.HasItem(id)` は利用可能な在庫を調べ、`TryGet(id)` は最初のスタックを返し、`CheckCount(id)` は全利用可能スタックの個数を合計します。`Add(id, count)` は収容できれば指定数全体を追加します。`Remove(id, count)` は複数スタックから消費し、失敗時は在庫を変えず `false` を返します。GDScript は ID または `GDItem` で `GDInventoryService` を使います。

コレクションの `inventory.profile` に `inventory/grid`、`inventory/slots`、`inventory/list`、または独自の `Kind: inventory_profile` の ID を設定します。`Layout`、`Width`、`Height` で表示と空き領域を指定します。同梱のグリッドは 10×6 で、各レイアウトのスタック ID は共通です。

個数の変更は `inventory_changed` を発行します。内容は `item_id`、増減の `delta`、利用可能数の `new_count` です。配置を変える場合にも `delta` を 0 として発行することがあります。

- [GDScript のアイテムアクション](../src/gdscript/items.md)
- [開発ツールとアイテムエディター](../editor_tools/)
- [能力値と装備](../stats/)
- [イベントバス](../events/)
