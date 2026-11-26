# スキル

`skills_base` は収集できるスキルを定義します。スキルパネルにはスキルカード、コレクションの効果、獲得時にもらえるアクションカードが表示されます。

## スキルの定義

例は `mods/cthangover_game/characters/skills/slave_master.json` に収録されています。エンティティローダーは `Kind: skill` と `Items` 配列を持つ JSON を読み込みます。

```json
{
  "Kind": "skill",
  "Items": [
    {
      "Id": "slave_master",
      "Name": "characters/skills/slave_master_name",
      "Description": "characters/skills/slave_master",
      "Image": "characters/skills/slave_master",
      "Type": 1,
      "Rare": 3,
      "Effects": [
        { "Key": "characters/skills/effects/recruit", "Value": 10, "Percent": true }
      ]
    }
  ]
}
```

| フィールド | 意味 |
|---|---|
| `Id` | 検索やセーブデータに使う一意の ID。 |
| `Name`, `Description` | 名前と説明のローカライズキー。 |
| `Image` | `characters/skills` グループから読み込むイラスト。 |
| `Type` | カードの分類。`Active`（`0`）、`Passive`（`1`）、`ForCharacter`（`2`）を指定します。パネルはこの値でカードを分類します。 |
| `Rare` | 枠の見た目を決めるレアリティ。`Common`（`0`）、`Uncommon`（`1`）、`Rare`（`2`）、`Epic`（`3`）、`Legendary`（`4`）を指定します。 |
| `GrantsAction` | スキルとともに付与するアクションカードの ID。省略できます。 |
| `Effects` | スキル所有時の数値効果。省略できます。 |

## コレクション効果

`SkillEffectAggregator` は、所有するスキルの `Value` を `Key` ごとに合計します。`Key` は翻訳ファイルのラベルにも使います。同じキーの単位をそろえてください。`Percent: true` を指定すると `%` が表示されます。例のスキルでは勧誘率 `+10%` が表示されます。ゲーム側のシステムは合計値を取得して適用できます。

## スキルを付与する

`SkillService.GrantSkill(id)` は定義を検索し、スキルを `SkillData` に記録します。`GrantsAction` が設定されていれば、そのカードをアクションのプールに追加します。プレイヤーはキャラクターのアクションパネルでカードを割り当てられます。同じスキルを再度付与してもプールは変わりません。未知の ID はログに警告を記録します。

シナリオでは次のアクションで例のスキルを付与できます。

```scenario
action character.add_skill skill_id=slave_master
```
