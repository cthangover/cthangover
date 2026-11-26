# MOD カタログとリポジトリ

ゲームはオンライン JSON カタログから MOD とコレクションを見つけ、ローカル環境と比較してダウンロードを案内します。複数のカタログサーバーを有効にできます。

## カタログ文書

カタログには `catalog` ヘッダー、`mods` 配列、任意の `collections` 配列があります。MOD ID は `manifest.json` に合わせます。コレクション形式は別の資料にあります。

```json
{
  "catalog": { "version": 1, "updated_at": "2026-11-26T00:00:00Z" },
  "mods": [
    {
      "id": "example_mod",
      "name": "Example Mod",
      "version": "0.1.0",
      "categories": ["gameplay", "RPG"],
      "locale": [
        { "lang": "ru", "name": "Мод-пример", "description": "Пример записи каталога." }
      ],
      "downloads": [
        { "version": "0.1.0", "urls": ["https://example.com/mods/example_mod.zip"] }
      ]
    }
  ],
  "collections": []
}
```

| フィールド | 用途 |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `tags` | リリース情報と検索タグ。 |
| `locale` | `locale` の各項目は `lang`、`name`、`description` です。選択言語、英語、最初の項目を確認し、通常フィールドへ戻ります。 |
| `categories`, `depends`, `conflicts_with` | カテゴリ、依存バージョン、競合情報。先頭が主カテゴリです。 |
| `icon_url`, `status`, `min_game_version`, `max_game_version` | アイコン URL、公開状態、互換バージョン範囲。 |
| `downloads` | バージョンごとにミラーの `urls`、`size_bytes`、`changelog`、`archive_sha256`、`install_sha256` を指定できます。 |

## バージョンと整合性

同じ ID では通常、最新の情報を使い、バージョンごとにミラーをまとめます。同じバージョンの既知ハッシュが異なると、候補を分けて競合を表示します。新しいバージョンは更新です。同一バージョンでインストール済みハッシュが異なる場合はローカル変更として表示できます。

`archive_sha256` は ZIP のバイト列を、`install_sha256` は展開済みのパスと内容を検証します。各ファイルのハッシュを、大小文字を区別しないパス順で結合します。同梱の `catalog_ignore_patterns` は `.*`、`bin`、`obj`、コードの既定は `.*` です。

## カタログサーバーの設定

「MOD とコレクション」のカタログからソースを追加、編集、無効化します。パスのないサーバーアドレスには `/v1/catalog` が付きます。初期一覧は `config/mod_config.json` の `catalog_urls` と `catalog_token_files` です。保存後は `user://catalog_servers.json` を使います。更新は有効なソースだけを取得します。

非公開ソースでは発行されたアクセスキーをマネージャーに入力します。キーは Base64URL の 1024 文字です。HTTPS またはリテラルのループバック HTTP を使い、リダイレクトは無効です。Bearer は設定したカタログ URL に送信します。新しいキーは `user://catalog_keys/` に保存され、サーバー一覧にはパスが入ります。非公開項目と一時 URL はメモリに保持し、公開キャッシュは `user://catalog_cache.json` です。

## エクスポートと公開

カタログへのエクスポートで、インストール済み MOD のアーカイブと項目を作れます。MOD やコレクションの公開は、権限を持つ非公開サーバーのセクションにスナップショットを送ります。宛先を選び、同意が表示された場合は確認します。開発フォルダのカテゴリは事前にマニフェストへ保存できます。

ローカルのリリースビルドは `python3 build_mod_releases.py --no-git --only=audio_base` で行えます。再現可能な ZIP、各 MOD の項目、`catalog.json` を `releases/` に書きます。`--skip`、`--hosts`、`--out` で対象、ミラー、出力を調整します。`sync_mods.py` は設定されたリモートへ公開する機能もあります。

- [コレクションパッケージ](../collections/)
- [MOD のメタデータとカテゴリ](../metadata/)
- [カタログ設定](../configs/mod_config.md)
- [検出スキャナー](../../resources/scanners/)
