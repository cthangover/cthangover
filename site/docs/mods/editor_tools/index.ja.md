# 開発者ツール

MOD はエディターウィンドウを登録してゲーム内ツールメニューから開けます。`dev_tools` は制作機能のコレクション、`editor_tools` は従来の 7 ツール向けの互換パッケージです。`tools_base` は共通フォームとファイルサービス、`scenario_tools_base` はシナリオファイル、構文、グラフモデルを提供します。

## ツールを登録する

`IToolProvider` に一意の `Id`、翻訳用の `LocaleKey`、Godot の `Window` を返す `CreateWindow()` を実装します。`IToolBoxButton` では `ToolId` を同じ ID にそろえ、`LocaleKey` でラベル、`IsVisible()` で表示を指定します。契約には `IconPath` もあります。現在のメニューはテキスト項目と共通アイコンを表示します。

アセンブリのコンシューマーが MOD の読み込み時にプロバイダーとボタンを登録し、アンロード時に解除します。`ToolFactory.Instance.Get(id)` は検索、`GetAll()` は一覧取得です。`ToolBoxButtonFactory.GetVisible()` が項目を返し、`ToolBox` が翻訳名で並べます。選択すると `ToolWindow.ShowWindow(...)` で開きます。Scenario Studio などのマニフェストパネルには専用ボタンがあります。

## ウィンドウと下書き

`ToolWindow` はドラッグ可能なタイトルバー、サイズ変更、最大化、閉じる機能を `Window` に追加します。レイアウトには `CreateFillContainer()`、`CreateToolbar()`、`CreateSidebar(...)` を使えます。`SetDirty()` と `MarkClean()` は未保存表示を管理します。保存していない状態で閉じる場合は確認します。ツリーから外れる時の解放は `Cleanup()` に書きます。

文書を扱うツールは `IToolDraftState` で JSON の下書きを取得し、ウィンドウの交換時に復元できます。添付は指定キャッシュに置き、動作中のエディターへの参照を残さないデータにします。交換方法は Debug Host を参照してください。

## ツールを選ぶ

| MOD | 用途 |
|---|---|
| `scenario_editor` | .scenario とグラフを作り、ヘッダーを編集し、試遊します。試遊が自分でシーンを変えた場合を除き、停止すると元のルートへ戻ります。 |
| `scene_editor` | 論理シーン、背景、環境音、シナリオの紐づけを編集します。 |
| `scenario_studio` | 実行中の会話を停止、ステップ、ブレークポイント、巻き戻し、編集できます。Background タブで NPC の並行実行を扱います。 |
| `scene_builder` | Godot シーンのノードをライブプレビューで調べて編集します。 |
| `light_editor`, `interactive_editor`, `map_editor` | 背景ライト、クリック領域、移動ゾーンを編集します。 |
| `items_editor`, `characters_editor` | アイテムとキャラクターの翻訳、画像、ゲームデータを編集します。 |
| `rpg_editor`, `rpg_object_editor` | RPG マップのグリッド、衝突、効果、配置、イベントを編集してセルから試遊します。オブジェクトエディターは部品、状態、バリエーションを扱います。 |
| `map2d_editor`, `fog2d_editor`, `map_battle_editor` | 用意した地形マップ、霧のプロファイル、マップ上のターン制戦闘を作ります。 |
| `schema_tools` | スキーマからエンティティを編集し、パレットで検証済みのシナリオ行を作ります。 |
| `locale_editor`, `effects_editor` | 抜けた翻訳を入力し、環境エフェクトをプレビューします。 |
| `catalog_export` | カタログメタデータとインストール用パッケージを作ります。 |

## データを編集して保存する

書き込める MOD を選び、編集したエンティティやシーンを保存します。アイテムとキャラクターのエディターは依存先への変更を選択した MOD に最小のパッチで保存します。フィールドを戻すと定義元の値になります。フォーム外の項目は保持し、名前はローカライズファイルにも書き込めます。キャラクターエディターは共通シナリオの後に加入コマンドを追加でき、アイテムエディターは RPG マップエディターがあれば拾えるアイテムの配置を引き渡せます。

- [カスタムツールの作成](tutorial.md)
- [RPG マップ](../rpg/)
- [マップイベント](../rpg/events.md)
- [スキーマ](../schemas/)
- [並行シナリオ](../scenes/scenarios/background.md)
- [Debug Host](../../core/debug-host.md)
