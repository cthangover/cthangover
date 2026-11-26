# Mod のローカライズ

ゲームの文字列は Mod の `locale/` に UTF-8 の `.properties` ファイルとして保存します。ゲームは選択した言語のファイルをロードします。

## ファイルと優先順位

`locale/` 直下の `<lang>.properties` と `_<lang>.properties` で終わるファイルを読み込みます。`scenarios_en.properties` は会話用の命名規則で、UI のキーとまとめて扱われます。各行に `key=value` を一つ書きます。前後の空白は除かれ、`#` で始まる行はコメントです。最初の `=` で分割します。

ゲーム名と説明など、コレクションパッケージの文字列を先に読みます。続いて有効な Mod の文字列をロード順にマージし、後の値が優先されます。インストール済みでロードしていない Mod についても、未定義であればランチャーが `mod_<id>_name` と `mod_<id>_desc` を読みます。

## キーの付け方

変更しないキーを使います。コンテンツに `characters/`、`items/`、`rooms/`、`quest/`、`settings/`、`ui/` などの接頭辞を付けられます。アイテム名と説明は通常 `name` と `desc` で終わります。クエスト日誌の印には `{quest Name}/tag/{tag}` を使います。翻訳では `{0}` や `{1}` などの書式指定を維持します。

次の行は `menu_base`、`cthangover_game`、`cooking` の言語ファイルからの例です。

```properties
settings/language = Language
settings/volume = Volume
characters/player/marao = Marao
mod_cooking_name = Cooking
```

## 会話のキー

会話は `scenarios_<lang>.properties` に書き、`key=` で参照します。例の Cook は `cooking/locale/scenarios_en.properties` に定義されています。キーがない場合はスクリプト内の文を代替表示に使えます。問いかけのない空の `select ""` にキーは不要です。

```properties
rooms/kitchen/opt_cook = Cook
```

```scenario
option "Cook" key=rooms/kitchen/opt_cook -> :cook
```

## 言語と API

設定画面では `LanguageCode.Supported` の順に並びます。

| 言語 | コード |
| --- | --- |
| ロシア語 | `ru` |
| 英語 | `en` |
| スペイン語 | `es` |
| 中国語 | `zh` |
| 日本語 | `ja` |
| 韓国語 | `ko` |
| ベトナム語 | `vi` |

`LocaleLoader.LoadCurrentLanguage()` は起動中コレクションの `settings.language` または保存された設定を読み、`en-US`、`en_us`、`EN` を `en` に正規化します。非対応値では警告を記録して `ru` を使います。`LoadLocale(locale)` は Godot の `Translation` を作り、その言語のリソースを置き換えて有効化します。直接呼び出すときは正確なコードを渡します。

C# の `GodotTranslationProvider.Instance.Get(key)` は、Godot が未翻訳キーをそのまま返した場合に `null` を返します。呼び出し側で代替テキストを設定できます。代替処理のない UI ではキーが表示される場合があります。

言語を追加するには、`LanguageCode.Supported` と `SettingsMenu` の言語キーを拡張し、`menu_base/locale/languages_<lang>.properties` に表示名を追加して、コンテンツを翻訳します。

## ファイルの検証

`locale_atlas` はインストール済み Mod、シナリオとコードの参照、コレクションの文字列、`.tscn`、ファイルのエンコーディングを調べます。未翻訳は警告です。必須キーの未宣言、不正なエンコーディング、宣言の競合はエラーになることがあります。`report.md` と `report.json` で箇所を確認できます。翻訳エディターは所有 Mod に変更を書き込みます。

```bash
godot --path . -- --locale-atlas --locale-out=res://tests/artifacts/locale_atlas
```
