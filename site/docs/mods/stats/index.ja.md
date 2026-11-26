# 能力値、クラス、判定、装備

`stats_base` はキャラクターの能力値を管理します。`stat_checks` はシナリオで、`battle_formulas` は戦闘で能力値を使い、`equipment` は装備の補正を加えます。RPG Plus のサンプルルールは `classic_rpg_pack` にあります。

## 能力値

JSON に `Kind: stat` と `Items` 配列を指定します。例では基本能力の筋力、式で求める体力、アクションで消費できるマナを定義します。

```json
{
  "Kind": "stat",
  "Items": [
    { "Id": "str", "Name": "classic/stat/str", "Default": 5, "Min": 1 },
    { "Id": "hp", "Name": "classic/stat/hp", "Formula": "12 + vit * 3 + level * 2", "Min": 1, "Binds": "health" },
    { "Id": "mp", "Name": "classic/stat/mp", "Formula": "int * 2 + level * 2", "Min": 0, "Pool": true }
  ]
}
```

`Binds` は計算値を戦闘属性の `health`、`attack`、`defence`、`point` に反映します。`Group` と `Order` はキャラクターシートの並び順を決め、`Hidden` は行を非表示にします。

## クラスと特性

`archetype` は初期能力値や計算式、特性、レベルアップで覚えるアクションを定義します。例は `classic_rpg_pack` の戦士を簡略化したものです。

```json
{
  "Kind": "archetype",
  "Items": [
    {
      "Id": "classic/warrior",
      "Name": "classic/archetype/warrior",
      "Stats": { "str": "7 + level * 2", "vit": "6 + level * 2" },
      "Traits": [{ "Stat": "hp", "Percent": 10 }],
      "Learnings": [{ "Level": 1, "Action": "classic/power_strike" }]
    }
  ]
}
```

キャラクターの `Stats`、クラスの `Stats`、能力値の `Formula`、`Default` の順で値を探します。恒久的な補正を足し、特性を `(値 + Add と Formula の合計) × (1 + Percent の合計 / 100)` で適用します。最後に `Min` と `Max` の範囲に収めます。特性はキャラクター、クラス、装備で指定でき、MOD は `ITraitSource` でも追加できます。

式では算術、比較、`&&`、`||`、`!`、`cond ? a : b`、`min`、`max`、`floor`、`ceil`、`round`、`abs`、`sqrt`、`clamp`、`rand(lo, hi)`、`chance(p)`、`if(c, a, b)` が使えます。ゼロ除算や未定義の変数はゼロになります。検証ツールは不明な名前を報告できます。

## 装備

`equip_slot` の `Accepts` に装備できる種類を並べます。`Kind: item` の項目では `Equip` で種類、`Traits` で装備中の補正、`Archetypes` で装備可能なクラスを指定します。アイテム欄から装備させるには `ItemAction: action/equip` を使います。

```json
{
  "Kind": "equip_slot",
  "Items": [{ "Id": "weapon", "Name": "classic/slot/weapon", "Accepts": ["sword", "staff", "dagger"] }]
}
```

薬の効果を `ItemAction: action/stat_up` と `"StatUp": { "str": 1 }` で定義すると、恒久的な補正を付けられます。

## 戦闘アクション

以下は `Kind: action` 項目の抜粋です。計算式の `a.*` は行動するキャラクター、`b.*` は対象を指します。それぞれの能力値と `hp`、`hp_max`、`attack`、`defence`、`point` などの戦闘値を参照できます。

```json
{
  "Id": "classic/fireball",
  "Type": "ToEnemy",
  "Values": ["RequiredPoint=1", "Cost=mp:4", "Pierce=1", "Formula=a.mag * 2 + rand(1, 6)"]
}
```

`RequiredPoint=1` は行動ポイントを 1、`Cost=mp:4` はマナを 4 消費します。`Pierce=1` は消費型の防御を無視し、`Effect=heal` は回復に切り替えます。`State`、`StateTurns`、`StateChance` で状態効果、その持続時間、適用確率をパーセントで指定します。同じ定義を `card_battle` と `ff_battle` で使えます。

## シナリオ

以下の例では RPG Plus のクラシックルールと `rpg_hero` を使います。`stat.exp` は既定でパーティー全員に経験値を与えます。`give=1` を指定すると、`equip.put` はアイテムを付与してから装備します。

```scenario
action stat.archetype id=classic/rogue who=rpg_hero
action stat.add stat=cha value=1 who=rpg_hero
action stat.exp value=20
action equip.put item=classic/dagger who=rpg_hero give=1

check cha 10 who=rpg_hero else=snub -> :gift
when "level(rpg_hero) >= 3" -> :veteran else=rookie
select "choice/prompt"
option "choice/bluff" "if=stat(rpg_hero, cha) >= 6" -> :bluff
option "choice/dagger" "if=equipped(rpg_hero, 'classic/dagger')" -> :threat
option "choice/leave" -> :leave
```

`check` は能力値に出目と補正を足し、難易度に従って分岐します。`check_value`、`check_roll`、`check_bonus`、`check_total`、`check_dc`、`check_stat`、`check_result` を設定します。`quiet=1` で既定の表示を隠し、`dice=none` で固定値と比較します。`option` は `if` が偽なら項目を隠し、すべて非表示なら選択をスキップします。`stat(...)`、`level(...)`、`archetype(...)`、`equipped(...)` は他の条件でも使えます。

## コレクション設定とキャラクターシート

`collection.json` の `settings` で、`stats.player` は `player` が指すキャラクターを指定します。クラスに `ExpCurve` がない場合は `stats.exp_curve` を使います。`stats.leveling: all` はクラスのないキャラクターのレベルアップも許可します。`checks.dice` は `check` の既定のダイスを変えます。未指定なら `d20` です。

本のボタンでキャラクターシートを開くと、パーティー、レベル、経験値、能力値、装備を確認できます。C# の MOD は `ISheetSection` でセクションを追加できます。`--game=rpg_plus --new` で始めると、プロローグでクラス選択と魅力判定を試し、同じキャラクターでマップや戦闘に進めます。ゲームの内容は `mods/rpg_plus_game` にあります。
