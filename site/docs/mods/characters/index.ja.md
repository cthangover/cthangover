# キャラクターとアクションカード

`characters_base` はキャラクターテンプレート、アクションカード、肖像、パーティーデータを読み込みます。シナリオ、マップ、戦闘から参照する ID は固定します。

## キャラクター定義

`Kind: character` の JSON の `Items` にテンプレートを書きます。ローダーは種類でファイルを見つけ、後から読み込む MOD は同じ ID を上書きできます。例は `cthangover_game` の `wolf_1` です。

```json
{
  "Kind": "character",
  "Items": [
    {
      "Id": "wolf_1",
      "Name": "characters/enemies/wolf",
      "Image": "characters/enemies/wolf_1",
      "Behaviour": "base",
      "Level": 1,
      "Point": 1,
      "Health": 15,
      "Defence": 0,
      "Attack": 4,
      "Exp": 5,
      "RecruitmentChance": 0,
      "Actions": [
        "physics/attack",
        "physics/defence"
      ],
      "Loot": [
        {
          "ItemId": "food/wolf_meat",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        },
        {
          "ItemId": "resource/branches",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        }
      ]
    }
  ]
}
```

| フィールド | 意味 |
|---|---|
| `Id`, `Name` | 一意の ID と表示名のローカライズキー。 |
| `Image` | `characters` テクスチャグループの肖像 ID。 |
| `Behaviour`, `Level` | `base` などの行動 ID と初期レベル。 |
| `Health`, `Defence`, `Attack`, `Point` | 初期の体力、防御、攻撃、行動ポイント。体力とポイントの最小値は 1。 |
| `Exp` | 経験値。敵の場合は勝利報酬に使われます。 |
| `RecruitmentChance` | オプションの勧誘で使う確率。 |
| `Actions` | 使えるアクションカードの ID。解決できない ID は飛ばします。 |
| `Loot` | ドロップの `ItemId`、`MinCount`、`MaxCount`、`Probability`。配列はアイテム ID でマージします。 |

## 画像と追加データ

`Image` には `characters/` を含められ、拡張子は省略できます。会話アバターは別の定義を使います。RPG の歩行画像は `Charset` に `charsets/` の ID を指定します。省略すると肖像のパスから対応する画像を探せます。

テンプレートの追加フィールドは `CharacterAttributes.Properties` に入ります。単一値は型を保ち、配列とオブジェクトは JSON テキストです。`stats_base` は `Stats` と `Traits` を活用でき、他のシステムでも独自のフィールドを使えます。

## アクションカード

`Actions` の各 ID は別の `Kind: action` エンティティを参照します。`Type` は対象を決めます。`ToSelf` は自分、`ToAlias` は味方、`ToEnemy` は敵です。組み込みの `physics/attack` は `characters_base` にあります。

```json
{
  "Kind": "action",
  "Items": [
    {
      "Id": "physics/attack",
      "Name": "characters/action/physics_attack/name",
      "Description": "characters/action/physics_attack/description",
      "Image": "characters/actions/physics_attack",
      "Type": "ToEnemy",
      "Values": [
        "RequiredPoint=1",
        "Attack=1.0",
        "AttackType=Physics"
      ]
    }
  ]
}
```

`Values` は `Key=Value` の文字列です。ファクトリは最初の `=` で分け、実行側は対応する項目を読みます。`Passive` は `IgnoreArmor=true` などのフラグを提供します。`Active` はキャラクターパネルで使えます。待ち時間は `ActiveCooldown` と `LastUsed` に記録します。

## 実行時データとパーティー

`CharacterFactory.Get(id)` はテンプレートがなければ null を返し、見つかればキャラクターと `CharacterAttributes` を複製します。`Character.Copy()` はアクションとドロップのリストを共有するので、テンプレートデータとして扱います。`ActionCharacterFactory.Get(id)` を直接呼ぶとカードのコピーを取得できます。

`Attribute.Value` は現在値、`BaseValue` は `Percent` などの比率に使う初期値です。同じ `Value` を代入しても `OnChange` を発行します。コピーした属性の購読は独立しています。戦闘の実行結果と差分は `ChangedAttributes` で返ります。

`CharacterData` はパーティーの記録と戦闘メンバーを保持します。対象 MOD があれば `action party.add id=Murakami` で物語の仲間を追加できます。キャラクターエディターは名前の翻訳、肖像、歩行画像、戦闘能力値、アクションカードを設定できます。

- [アバター](../avatars/)
- [RPG マップ](../rpg/)
- [能力値と装備](../stats/)
- [戦闘](../battle/)
- [開発ツール](../editor_tools/)
