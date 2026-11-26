# Mod で GDScript を使う

Mod は GDScript だけでも、C# と組み合わせても作れます。Godot が `.gd` ファイルを直接コンパイルします。ローダーはシナリオアクション、条件、アイテムアクション、Mod の初期化、グローバルイベントのハンドラーを認識します。`turn_battle_base` は戦闘アクションと勝利時のコールバックを追加します。

## スクリプトを選ぶ

`manifest.json` に `gd_sources` を追加します。スクリプトが使う機能を提供する Mod を `depends` に指定します。以下の例では `dialog_base` のシナリオコマンドを使います。

```json
{
  "id": "my_mod",
  "name": "My GDScript Mod",
  "version": "0.1.0",
  "gd_sources": ["scripts/*.gd"],
  "depends": ["dialog_base"]
}
```

`scripts/*.gd` を指定すると、`scripts/` とその下の全ディレクトリを検索します。`scripts` のようなディレクトリ名や `/*` を使って、ディレクトリ以下の全 `.gd` ファイルを指定することもできます。スクリプトを分けるにはディレクトリを分けてください。照合するのはディレクトリと拡張子なので、`scripts/greet.gd` で一つのファイルを選ぶことはできません。

## 登録の仕組み

GDScript のコンパイル前に C# アセンブリが登録されます。ローダーは対象スクリプトを読み、`GDScript.Reload()` でコンパイルし、インスタンスを作ってメソッドを検出します。一つのインスタンスを複数の用途に登録できます。ID が必要な場合は空でない値を返してください。

| メソッド | 登録先 |
| --- | --- |
| `get_name()` + `run(ctx)` | シナリオアクション |
| `get_condition_name()` + `evaluate(flags, args)` | カスタム条件。共通のクエストパーサーより先に処理されます。 |
| `get_item_action_id()` + `use(item)` | アイテムアクション |
| `on_mod_loaded(mod_id)` / `on_mod_resources_ready()` | Mod の初期化処理。いずれか一方のメソッドがあれば登録されます。 |
| `on_mod_event_*` | グローバルイベントの購読。`on_mod_event_` に続く部分がイベントキーです。 |
| `get_action_id()` + `execute(action, user, target)` | 戦闘アクションの実行処理。`turn_battle_base` が必要です。 |
| `get_winground_listener_id()` + `on_winground_before_exp(ctx)` / `on_winground_after_loot(ctx)` / `on_winground_before_show(ctx)` | 勝利リスナー。`turn_battle_base`、空でない ID、少なくとも一つの `on_winground_*` コールバックが必要です。 |

## API ガイド

- [シナリオアクションとコンテキスト](actions.md)
- [カスタム条件](conditions.md)
- [戦闘アクションと勝利リスナー](battle.md)
- [アイテムアクション](items.md)
- [初期化とイベント](lifecycle.md)
