# 起動引数

アプリの引数はGodotの区切り `--` の後ろに置きます。スイッチは `--key`、値付きの引数は `--key=value` と書きます。空白を含む値は引用符で囲み、シェルがそれぞれを1つの引数として渡すようにします。

```shell
godot --path . -- --game=my_game --new --log-file="logs/dev run.log"
```

| 引数 | 用途 |
|---|---|
| `--game=<id>`, `--new`, `--load=<slot>` | コレクションを選び、新規ゲームを開始するかセーブスロットを読み込む |
| `--with-mods=<id,id>`, `--all-mods` | 指定IDを選択に加えるか、インストールされた通常のModをすべて読み込む |
| `--scene=<name>`, `--frontend` | 論理シーンへ移動するか、ランチャーを表示したままにする |
| `--hot-reload`, `--no-hot-reload` | ファイル監視を有効または無効にする。明示的な無効指定が優先される |
| `--development-control`, `--no-development-control`, `--allow-debug-scripts` | 起動時の [DebugHost](debug-host.md) の機能を制御する |
| `--run-tests`, `--mod=<id>`, `--test-filter=<pattern>`, `--itest=<id,id>` | 自動テストや統合スイートを選ぶ。`--itest` は複数回指定できる |
| `--with-test-suites`, `--choices=<id,id>`, `--timeout=<seconds>` | テストスイートをマウントする、自動選択の順序を指定する、またはドライバーのタイムアウトを設定する |
| `--test-fixtures` | 手動実行で `tests/fixtures/mods/` をソースに含める。対象のフィクスチャーは `--with-mods=<id>` で選ぶ |
| `--resource-atlas`, `--locale-atlas`, `--atlas-out=<path>` | リソースやローカライズのレポートを作成する |
| `--log-file=<path>`, `--wait-for-debugger` | ログのパスを変更するか、起動前にデバッガーの接続を案内する |

## C#から引数を読む

`GameLaunchArgs.Startup` はエンジン引数とユーザー引数の起動時スナップショットです。`GameLaunchArgs.Current` は現在有効なスナップショットです。`Get<T>()` は型付きパラメーターまたは既定値を返し、`Contains<T>()` は有効な指定の有無を確認し、`GetAll<T>()` は繰り返し指定されたユーザー引数を順に読みます。`--log-file` はエンジン引数よりユーザー引数が優先されます。

```csharp
using Cthangover.Core.Games;
using Cthangover.Core.Games.LaunchParameters;

var launch = GameLaunchArgs.Current;
var extraMods = launch.Get<WithModsParameter>().Value;
var startFresh = launch.Contains<NewGameParameter>();
```

`Core/Games/LaunchParameters` の各定義には `Key`、`Documentation`、`Format` があります。引数なしの公開コンストラクターが既定値を用意します。`string` を受け取る公開コンストラクターは `=` の後ろの値を解析し、スイッチのみなら `null` を受け取ります。値の形式と妥当性は型が決めます。`--all-mods` のようなフラグも型付きパラメーターです。

## 有効なスナップショットを読み書きする

`args.read` は起動時のエンジン・ユーザー引数と現在のユーザー引数を返します。`args.catalog` はキー、形式、所有者、起動時と現在の値を一覧にします。`key` を指定すると定義を1つに絞れます。`args.set` は新しいユーザー引数の全配列 `arguments` を受け取り、既知の項目を検証してから現在のスナップショットを置き換えます。残したい引数も配列に含めてください。起動時のスナップショットやエンジン引数は最初の状態のままです。`Current` を参照する処理には次回の参照時に新しい値が反映されます。スクリプトの許可など起動時にしか確認しない変更には、新しいプロセスが必要です。
