# シーンイベントと MOD のメタデータ

論理シーンのイベントチェーンにコードを加えるには `[SceneEvent]` を使います。MOD の識別子、依存関係、ライブラリ、UI はマニフェストに書きます。

## シーンイベントのクラス

`IExecutableEvent` を実装するクラスに `[SceneEvent]` を付けます。`dialog_base` の基底クラス `ExecutableEvent` は実装済みです。必須の引数はシーン名です。イベント ID には完全修飾型名が登録され、別のイベントの `After` から参照できます。

```csharp
using Cthangover.Core.Scenes;
using Cthangover.Mods.Dialog;
using Cthangover.Mods.Dialog.Executable;

namespace ExampleMod
{
    [SceneEvent("home_kitchen", Priority = 5)]
    public partial class KitchenWelcome : ExecutableEvent
    {
        protected override void CreateDialog(DialogQueue dialog)
        {
            dialog.PText("Welcome to the kitchen.");
        }
    }
}
```

`Priority` は小さい値が先で、既定値は 0 です。`After` は先に実行するイベント ID です。`Condition` はシナリオ条件の構文を使います。`SceneManager` は C# イベントと `.scenario` を同じチェーンにまとめ、登録前に `scene_entered` を発行します。退出には `scene_exited` を購読します。

マニフェストの `ui` はパネルやオーバーレイを名前付きスロットに入れます。優先度はスロット内の順番です。`scene` は特定の論理シーンに限定します。

## マニフェスト項目と MOD ID

小文字の `snake_case` で固定の `id` を付けます。エンジンなら `dialog_base`、仕組みなら `cooking`、ゲームの内容なら `cthangover_game`、章なら `cthangover_murakami`、素材なら `town_pack`、ツールなら `map_editor` といった例があります。起動するゲームはこれらのコレクションです。

```json
{
  "id": "example_mod",
  "name": "Example Mod",
  "version": "0.1.0",
  "depends": ["dialog_base>=0.1.0", "cthangover_game>=0.1.0"],
  "sources": ["src/**/*.cs"],
  "categories": ["gameplay", "RPG"]
}
```

| フィールド | 役割 |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `legacy_save_id` | 識別子、表示名、版、作者、概要。`legacy_save_id` は古いセーブスロット ID を対応づけます。 |
| `sources`, `gd_sources`, `references` | C#・GDScript のファイルパターンと同梱マネージドアセンブリへの参照。 |
| `depends`, `depends_native`, `conflicts_with` | 依存 MOD、ネイティブライブラリのパターン、カタログの競合情報。 |
| `test_sources`, `test_suites`, `fixture` | テスト専用 C# ファイル、スイート、フィクスチャ。 |
| `integrations` | 必要な MOD があるときに読み込む仮想 MOD。 |
| `ui`, `main_menu` | ゲーム内パネル、オーバーレイ、タイトル画面の項目。 |
| `categories` | カタログの分類とフィルター。 |

## 依存関係とライブラリ

ID だけならどの版でも使えます。`>=`、`<=`、`>`、`<` はドット区切りの項目を比較し、足りない部分を 0 で補います。`=` は全体を、`^` は指定した先頭部分を比較します。末尾の `?` は未導入でも許容し、選択済みなら版を検証します。依存先は先に読み込まれます。`conflicts_with` はカタログの情報で、選択済み MOD の解決はローダーが行います。

`depends_native` はネイティブな `.dll`、`.so`、`.dylib` を指定します。ローダーは対象プラットフォームのファイルを `user://mod_cache/native/` に展開し、P/Invoke リゾルバを設定します。`dll/` には事前コンパイルした .NET アセンブリを同梱できます。`sources` のコンパイル前に読み込み、通常の経路で登録します。ソースが使うマネージドライブラリには `references` を指定します。

## カタログのカテゴリ

`categories` は文字列配列です。前後の空白と空欄を除き、大文字小文字を無視して重複をまとめ、最初の表記と順番を残します。先頭が主カテゴリで、空なら `other` と表示します。フィルターには導入済み MOD とカタログのカテゴリが出ます。

エディターは自由入力と主カテゴリの選択に対応します。保存すると開発フォルダのマニフェストを編集します。導入済みパッケージとアーカイブでは読み取り専用です。`locale/` の `mod_category/<名前>` で翻訳します。小文字のキーも探し、訳がなければ作者の表記を使います。

カテゴリの型が不正な場合、マニフェストは拒否され、カタログでは該当項目を飛ばします。Keyserver の入力上限は 32 個、各 64 Unicode 文字で、制御文字は使えません。

- [設定とマニフェスト](../configs/)
- [読み込み順](../load-order/)
- [UI ラッパー](../wrappers/)
- [イベントバス](../events/)
