# Mod を ZIP にまとめる

Mod は `.zip` ファイルで配布できます。開発時はフォルダーを使うと、個々のファイルを編集してゲームから再読み込みできます。

## アーカイブの構造

`manifest.json` と Mod の各ディレクトリを ZIP の直下に置きます。マニフェストに固定の `id` を指定してください。省略すると `ZipModLoader` がアーカイブ名から ID を決めるため、ファイル名の変更で Mod ID が変わる場合があります。

```filestree
my_mod.zip/
├── manifest.json
├── src/
│   └── MyCode.cs
├── scenarios/
│   └── my_scene.scenario
├── items/
│   └── rations.json
├── backgrounds/
│   └── my_bg.png
└── locale/
    └── en.properties
```

## ZIP を作成する

Mod フォルダーの親ディレクトリで次のコマンドを実行します。`my_mod/` の中身が直接格納されます。

```bash
(cd my_mod && zip -r ../my_mod_v0.1.0.zip .)
```

Python からパッケージ化する場合は、Mod フォルダーをアーカイブのルートとして渡します。

```python
import shutil

shutil.make_archive("my_mod_v0.1.0", "zip", root_dir="my_mod")
```

## 検出とロード

`UserDataModScanner` と `GameDirModScanner` が Mod のルートからアーカイブとフォルダーを検出します。`ZipModLoader` は `.zip` ファイルを認識し、`ZipModFileProvider` は大文字小文字を区別してパスを索引に登録します。各ファイルは必要なときに読み込まれます。マニフェストの読み取り、リソースの検出、コードのコンパイルにはフォルダー形式と同じ処理が使われます。[リソースローダー](../../resources/loaders/)を参照してください。

## パッケージを試す

ZIP を `mods/` に置き、元のフォルダーをスキャン範囲外に移動してゲームを起動し、ログを確認します。リポジトリの `tests/fixtures/mods/test_mod.zip` はサンプルです。

同じ Mod ID の候補が複数あると、`ModDiscoveryService` は最初にルートの優先順位を比較します。同順位なら `version` が新しいものが選ばれ、バージョンも同じなら最初に見つかった候補が選ばれます。パッケージ形式は選択に影響しません。

## マニフェストのバージョン

リリースを管理し、ローダーが同じ ID の Mod を比較できるよう、`1.2.0` のようなバージョンを指定します。

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "1.2.0",
  "author": "you",
  "description": "..."
}
```

## アーカイブ内のリソース

変更後は ZIP を作り直し、ゲームを再起動して確認します。開発や個々のファイルの再読み込みにはフォルダーを使ってください。アーカイブ内のファイルに対する `GetFileSystemPath()` は `null` を返します。シェーダーのリゾルバーなど、ファイルシステム上のパスを必要とするリゾルバーは、対象を Mod キャッシュに展開できます。ファイル数が多いほど索引の作成に時間とメモリがかかります。
