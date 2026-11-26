![cthangoverのロゴ](/img/logo.png)

# ドキュメント

カーネルやModを開発するための解説、コード例、設定リファレンスをまとめています。

## カーネル

`Core/` のC#カーネルは、起動、実行時のアセンブリコンパイル、リソース解決、シーン、セーブ、イベント、UIの基盤を提供します。Godot 4.6.3 .NET と .NET 10 を使います。ゲームで使用するシステムと開始シーンはコレクションが指定します。

| 項目 | 内容 |
| --- | --- |
| [カーネル概要](core/) | ビルド、起動、再読み込み、コンパイルキャッシュ |
| [起動引数](core/launch-arguments.md) | 型付きパラメーターと実行時の有効値 |
| [DebugHost](core/debug-host.md) | ローカルコマンド、診断、実行結果 |
| [メモリとキャッシュ](core/memory.md) | 監視可能なストアとヒープ指標 |
| [表示設定](core/display-settings.md) | 画面プロファイルと3D描画スケール |
| [リソースの検出](resources/) | スキャナー、ローダー、プロバイダー |

## エンジンModとゲーム

ゲームはエンジンMod（`*_base`）から必要な部品を選びます。2Dシェル `shell2d_base`、会話とシナリオDSL `dialog_base`、キャラクター、アイテム、クエスト、スキル、世界地図、時間と照明、`card_battle` と `ff_battle` のターン制戦闘、タイルワールド `rpg`、UIとメニューが含まれます。

1つのゲームは固有のコンテンツと選んだ仕組みを組み合わせた[コレクション](mods/collections/)です。ランチャーは同じプロセス内でゲームのコレクションを切り替えられます。表では4つの例を紹介します。

| ゲーム | コンテンツMod | ゲーム内容 |
| --- | --- | --- |
| `cthangover` | `cthangover_game`, `cthangover_murakami` | キャラクター、クエスト、アイテム、料理、ターン制戦闘のあるビジュアルノベル |
| `rpg_plus` | `rpg_plus_game`, `village_pack`, `classic_rpg_pack` | RPG Maker風のゲーム。プロローグでクラスを選び、WASDで移動し、E/Fで操作します。[能力値、判定、装備](mods/stats/)、数式で定義したスキル、マップエディターと[データエディター](mods/schemas/)も備えます |
| `junior_reaper_paper_grief` | `junior_reaper_paper_grief` | 室内のマウス操作、マップ固有イベント、同時に進むNPC会話があるアイソメトリックの捜査ゲーム |
| `novel_template` | `my_novel_game`, `town_pack` | 新しい物語の出発点にできる、短く遊べるノベル |

| 層 | 場所 | 役割 |
| --- | --- | --- |
| カーネル | `Core/` | Mod、データ、シーン、セーブ、イベント、UIの共通サービス |
| エンジンMod | `mods/<subject>_base` と各仕組み | シェル、会話、キャラクター、戦闘、タイルワールド、メニュー |
| ゲーム | `collections/<game>` | 1つのゲームの仕組みと開始シーン |
| コンテンツMod | `mods/<game>_game`、`mods/<theme>_pack` | シーン、マップ、シナリオ、キャラクター、画像、テキスト |

カーネルはジャンルを問わず使えるサービスを提供します。他のModが必要な場合は `depends` に宣言してください。[Modマニフェスト](mods/configs/)を参照できます。

## Modのリソースとデータ

| 項目 | 内容 |
| --- | --- |
| [アバター](mods/avatars/) | 会話用の肖像と[PNGレイヤー式アバター](mods/avatars/layers.md) |
| [背景](mods/backgrounds/) | シーンの背景画像と深度マップ |
| [キャラクター](mods/characters/) | キャラクターのJSON定義と能力値 |
| [操作対象](mods/interactives/) | クリック範囲とアクションを持つシーン内オブジェクト |
| [アイテム](mods/items/) | 消耗品、素材、レシピ |
| [プロパティパッチ](mods/patches/) | 他のModのエンティティをパッチで拡張 |
| [スキル](mods/skills/) | カード式のスキルシステム |
| [効果音](mods/sounds/) | 効果音の定義 |
| [シェーダー](mods/shaders/) | カスタムシェーダー効果 |

## Modの設定

| 項目 | 内容 |
| --- | --- |
| [Modマニフェスト](mods/configs/) | `manifest.json` のリファレンス |
| [ゲーム設定](mods/configs/game_config) | ゲーム設定の既定値 |
| [Mod設定](mods/configs/mod_config) | キャッシュとファイルの検出 |
| [カタログとネットワーク](mods/catalog/) | オンラインカタログの形式、統合、出力 |
| [コレクション](mods/collections/) | ゲーム、ツールセット、仕組み、依存関係 |

## シナリオとDSL

| 項目 | 内容 |
| --- | --- |
| [シーン](mods/scenes/) | シーンの定義とライフサイクル |
| [実行時TSCNシーン](mods/scenes/tscn-runtime/) | 実行時にModからGodotの `.tscn` を読み込む |
| [シナリオ](mods/scenes/scenarios/) | `.scenario` の形式とメタデータ |
| [シナリオアクション](mods/scenes/scenarios/actions/) | `action` コマンドの仕様 |
| [DSLコマンド](mods/scenes/scenarios/dsl/) | 組み込みとMod提供のコマンド |
| [条件](mods/scenes/scenarios/dsl/conditions/) | フラグ、クエスト、追加の仕組みで共有する条件言語 |
| [式](mods/scenes/scenarios/expressions.md) | 数値代入、乱数関数、厳密な会話変数 |
| [背景シナリオ](mods/scenes/scenarios/background.md) | 並行NPC会話、空間条件、反応、パッチ、デバッグ |

## ゲームシステム

| 項目 | 内容 |
| --- | --- |
| [RPGワールド](mods/rpg/) | マップ、オブジェクト、配置、投影、同行者、任意の戦闘 |
| [マップイベント](mods/rpg/events.md) | 見えない操作範囲、インラインスクリプト、局所フラグ |
| [能力値と装備](mods/stats/) | クラス、判定、装備、数式、キャラクターシート |
| [クラフト](mods/crafting/) | 作業台、レシピ、素材の交換 |
| [取引](mods/trading/) | 店、通貨、売買 |
| [エフェクト](mods/effects/) | シーン効果、環境エミッター、マップのマスク |
| [戦闘](mods/battle/) | 戦闘の設計と独自の戦闘Mod |
| [クエスト](mods/quests/) | 定義と進行 |
| [状態効果](mods/status_effects/) | 強化、弱体化、気絶 |
| [時間](mods/time/) | ゲーム内時計、昼夜、照明 |
| [地図と移動ゾーン](mods/map/) | 世界地図、移動、コマンド、エディター |
| [仲間の勧誘](mods/recruiting/) | キャラクターを仲間にする仕組み |
| [セーブ](mods/save/) | データモデルと保存・読み込み |
| [Mod設定](mods/settings/) | ゲーム内メニューのMod別設定 |

## 音声

| 項目 | 内容 |
| --- | --- |
| [音楽とプレイリスト](mods/musics/) | 背景音楽とプレイリストの構成 |
| [プレイリスト形式](mods/musics/playlists/) | JSONスキーマ |

## Mod開発

| 項目 | 内容 |
| --- | --- |
| [実行とテスト](mods/testing/) | ゲーム選択、開発用フラグ、テスト、診断アトラス |
| [連携と再読み込み](mods/src/integrations.md) | 条件付きMod連携、アセンブリの処理、ホットリロード |
| [付属モジュール](mods/modules/) | サブシステム、仕組み、ツール、コンテンツ |
| [C#ソース](mods/src/) | Roslynコンパイルとインターフェース |
| [ModのGDScript](mods/src/gdscript/) | アクション、条件、戦闘、アイテム、ライフサイクル |
| [開発ツール](mods/editor_tools/) | 編集ウィンドウとツールバー |
| [ローカライズ](mods/locale/) | 言語リソース |
| [UIテンプレート](mods/wrappers/) | インターフェースのラッパー |
| [シーンイベント](mods/metadata/) | `[SceneEvent]` 属性 |
| [ZIP配布](mods/zip/) | Modのパッケージ化と公開 |

## Modの検出元

| 項目 | 内容 |
| --- | --- |
| [リソースの概要](resources/) | スキャナー → ローダー → プロバイダー |
| [プロバイダー](resources/providers/) | ディレクトリとアーカイブ用 `IModFileProvider` |
| [スキャナー](resources/scanners/) | ユーザー、ゲーム、その他のソース用 `IModScanner` |
| [ローダー](resources/loaders/) | ディレクトリ、ZIP、7z用 `IModLoader` |
| [検出レジストリ](resources/discovery-registry/) | `ModDiscoveryRegistry` の登録と逆順検索 |
