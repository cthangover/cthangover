# エディターと検証用のスキーマ

Mod の `schemas/` に JSON スキーマを置きます。`schema_base` はシナリオアクション、コマンド、エンティティ種別の記述をマージします。`schema_tools` は記述から編集コントロールを作ります。検証ツールとリソースアトラスも使います。

## エンジン Mod の例

`stats_base` の `stat.add`、`stat_checks` の `check`、`equipment` が `item` に追加する項目の抜粋です。コードで通常どおり登録し、スキーマでも同じ ID を使います。

```json
{
  "Actions": [{
    "Id": "stat.add",
    "Name": "stats/schema/stats/add",
    "Params": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "value", "Type": "number", "Default": "1" },
      { "Key": "who", "Type": "who" }
    ]
  }],
  "Commands": [{
    "Id": "check",
    "Arrow": "checks/schema/checks/arrow_success",
    "Positional": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "difficulty", "Type": "int", "Required": true }
    ],
    "Params": [{ "Key": "else", "Type": "label" }, { "Key": "dice", "Type": "text" }]
  }],
  "Kinds": [{
    "Kind": "item",
    "Fields": [
      { "Key": "Equip", "Type": "pick", "Kind": "equip_slot", "From": "Accepts" },
      { "Key": "Traits", "Type": "list", "Of": [
        { "Key": "Stat", "Type": "ref", "Kind": "stat", "Required": true },
        { "Key": "Add", "Type": "number" }
      ] }
    ]
  }]
}
```

## 項目とマージ

`Actions` と `Commands` で同じ `Id` があれば、ロード順で後の定義が全体を置き換えます。`Kinds` は大文字小文字を区別せず `Key` で `Fields` をマージします。他の Mod の種別に項目を追加できます。

`Name` と `Description` は翻訳キーです。`Required` は検証上の必須項目を示します。`Default` はフォームの既定値なので、実行時ハンドラーと同じ値にします。

| 型 | 設定または用途 |
| --- | --- |
| `text`, `locale` | 通常の文字列と翻訳付きロケールキー。 |
| `int`, `number`, `bool` | 整数、数値、真偽値。 |
| `choice` | `Options` に候補を列挙します。検証時は 0 始まりの番号も使えます。 |
| `ref`, `ref_list` | `Kind` の参照または参照リスト。 |
| `who`, `scene`, `picture`, `flag`, `label` | キャラクター、シーン、`Group` の画像、フラグ、スクリプトのラベル。 |
| `formula`, `condition` | 数式または共通条件式。 |
| `list`, `map` | `Of` の項目定義、または `Kind` のキーを持つマップ。 |
| `pick` | `Kind` のエンティティから `From` の値を集めます。例は装備スロットの `Accepts` です。選択値はエンティティ ID とは独立しています。 |
| `stages`, `json` | 翻訳付きの番号付きクエスト段階と任意の JSON。 |

未知の型はテキストで開きます。

## スキーマを使うツール

データエディター（`schema_data_editor`）は種別と Mod の項目を一覧表示し、入力欄や実リソースの選択を提供します。保存すると変更した JSON と言語ファイルを書き、キャッシュを消して索引を更新します。

パレット（`schema_palette`）はフォームから DSL の行を作成し、検証してシナリオに挿入します。アイテムとキャラクターのエディターは他の Mod の追加項目を表示します。検証ツールは不足や未知の引数、値、参照、条件を調べます。

## 依存 Mod のデータを編集する

データエディターは依存 Mod の項目を表示できます。変更した項目は `patches/<kind>/<mod>.json` に書きます。項目単位またはレコード全体を継承値へ戻せます。フォームにない項目は維持されます。[エンティティパッチ](../patches/)を参照してください。

改名では選択した Mod の変更と、他の Mod にある参照を確認できます。確定で書き込むのは選択中の Mod だけです。元に戻すと以前のファイルを復元します。既存セーブと RPG 配置 ID には独自の移行ルールがあります。
