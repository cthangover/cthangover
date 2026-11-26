# MOD コレクション

コレクションは MOD を選び、物語、戦闘、制作ツールといった仕組みにまとめます。ランチャーはその構成でゲームを組み立てます。同じ MOD をあるゲームでは必須に、別のゲームでは任意にできます。

## パッケージと優先順

フォルダまたは ZIP に `collection.json`、任意の表紙と `locale/<lang>.properties` を置きます。同梱は `res://collections/`、ユーザー用は `user://collections/` にあります。`ModCollectionStore.LoadAll()` は ID で統合し、優先順はカタログ、同梱、ユーザーの順で上がります。公開するコレクションはカタログのルート `collections` に記載し、素材付きの完全なパッケージはダウンロード項目で提供できます。

`kind` は `game`、`component`、`toolset`、`frontend` が使え、既定値は `game` です。ゲームは一覧から起動できます。コンポーネントとツールセットはブロックとして取り込めます。`frontend` は共有メニューを提供し、ゲームを選ぶ前にも動きます。

## コレクションの項目

例は Novel Template を簡略化し、既定でオフのカードバトルブロックを加えたものです。

```json
{
  "id": "my_novel",
  "kind": "game",
  "name": "My Novel",
  "entry": { "scene": "my_novel_town" },
  "settings": { "battle.core": "card_battle" },
  "locale": [
    { "lang": "ru", "name": "Моя новелла", "description": "Вечер в маленьком городе." }
  ],
  "mechanics": [
    {
      "id": "story",
      "name": "Story",
      "role": "story",
      "mods": ["my_novel_game>=0.1.0", "town_pack>=0.1.0"]
    },
    {
      "id": "cards",
      "name": "Card battles",
      "role": "battle",
      "mods": ["card_battle>=0.1.0"],
      "optional": true,
      "selected": false
    }
  ]
}
```

| 項目 | 役割 |
|---|---|
| `id`, `name`, `description`, `author`, `version`, `cover`, `tags` | コレクション ID、表示名、説明、作者、版、表紙パス、検索タグ。 |
| `entry.scene`, `settings` | 開始する論理シーンと `battle.core`、`tile.renderer` などの文字列設定。 |
| `mechanics` | MOD ID の順序付きブロック。必要に応じて `id`、`name`、`description`、`role`、`mods` を指定します。 |
| `includes` | 他のコレクションを参照します。`ref`、`role`、`optional`、`selected` と、`label`、`note` で個別の名前と説明を持てます。 |
| `provides`, `requires` | 機能の ID。構成図は満たされない要求や必須の役割が重複する問題を表示できます。 |
| `locale` | `lang`、`name`、`description` の翻訳です。各仕組みも独自の `locale` を持てます。 |

`mechanics[].mods` と `includes[].ref` には `card_battle>=0.1.0` などの依存構文を使います。`optional: true` でプレイヤーが無効にできます。`selected` を省くと有効です。必須ブロックは常に有効です。`includes` は統合済みのストアから探します。

## 名前と説明を翻訳する

まず `locale` の選択言語を探し、通常フィールド、英語、最初の有効な項目、名前なら ID、説明なら空文字の順に使います。表示フィールドの `@key` はローカライズサービスに渡します。パッケージの `locale/<lang>.properties` に翻訳を書きます。例は `@collections/my_novel/name` です。

## ゲームの解決と編集

`ModCollectionResolver` は取り込みを再帰的に展開し、MOD を仕組みごとにまとめます。マニフェストから依存と推移的な依存を求めます。構成図は不足ブロック、循環、必須役割の衝突、未充足の機能を表示します。各 MOD は `Installed`、`Disabled`、`InCatalog`、`VersionMismatch`、`Missing` の状態を持ちます。`ModCollectionPlan.Build` はダウンロードと有効化の計画を作り、不一致や不足を記録します。

「MOD とコレクション → コレクション」でゲームを選びます。構成の編集で仕組みやカタログのブロックを追加し、任意項目、依存、チェック、計画を調べられます。保存はユーザーパッケージを書き、適用はダウンロードと有効化を行います。必須 MOD の不足や構成エラーがあれば適用を止めます。版の不一致は計画に表示されます。次にゲームへ入ると更新後の MOD 構成を読み込めます。

## 独自コレクションを作る

`collections/novel_template` を新しいフォルダにコピーし、一意の `id`、`entry.scene`、`cover`、`mechanics` を設定して名前と説明を翻訳します。ストーリーやデータは `<game>_game` などに置き、エンジンや素材は依存で再利用します。Cthangover と RPG Plus は別々の戦闘コアを選ぶ実例です。`--game=novel_template --new` でテンプレートを試せます。

- [MOD カタログ](../catalog/)
- [読み込み順と依存関係](../load-order/)
- [同梱モジュール](../modules/)
- [ゲームの設定](../configs/game_config.md)
