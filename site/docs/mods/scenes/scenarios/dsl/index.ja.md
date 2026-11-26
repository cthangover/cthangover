# シナリオ DSL のコマンド

シナリオはコマンドを順番に実行します。読み込んだ MOD で使えるコマンドが決まります。次のコマンドは `dialog_base` に含まれます。ほかの MOD は `stat_checks` の `check` などを追加できます。

## 選択肢、ラベル、分岐

`select` の直後に `option` を並べます。空行やコメントで選択肢のブロックを閉じます。`key=` はローカライズキーで、引用符の中の文は予備表示です。`select` は `first=` と `second=` のアバターも指定できます。`if=` が偽なら項目を隠します。空白がある場合は `if=...` 全体を引用符で囲みます。すべて非表示なら次へ進みます。

```scenario
select "What now?" key=choice/prompt
option "Go home" key=choice/home -> :home
option "Explore" key=choice/explore -> :explore
:home
switch_scene home_vestibule
end
:explore
goto target=next
:next
end
```

ローカルな `:label` へ移動します。選択肢の行き先は `-> :label`、`goto=label`、位置引数 `:label` の優先順です。`goto` は矢印か `target=label` を使います。`when` は条件が真なら矢印、偽なら `else=` へ進みます。`wait=true timeout=8` では成立を待ち、時間切れで `else=` に進みます。`end` で終了し、`empty` は何もしません。

## 会話と一時変数

`text` と `ptext` は `key=`、`first=character/expression`、`second=character/expression`、`hide_color=true`、`wait=false` を使えます。`ptext` は実行時に `${var}` を置換します。`title` はテキストか `key=` で大きなタイトルを出します。`show_dialog` と `hide_dialog` は会話欄を切り替えます。バックグラウンド会話では `who=`、`duration=`、`cue=` も使えます。

`set name value` は現在の会話にリテラルを保存します。`set name=expression`、`cset name expression`、`cset name=expression` は `expressions_base` で数値を計算します。`flag name value` はゲーム状態を保存します。オブジェクト操作やマップイベントでの `flag self.done 1` はそのインスタンスのスコープに書きます。フラグはセーブに残り、変化を待つ別のシナリオも起動できます。

## シーン、音声、エフェクト

| コマンド | 使い方 |
|---|---|
| `background` | `backgrounds/` の画像を拡張子なしのパスで選びます。 |
| `background_color` | 16 進値または対応する色名で背景を単色にします。 |
| `background_show_hide` | `show` / `hide` でフェードします。`duration=` は秒（既定 1）で、`wait=true` は任意です。 |
| `switch_scene` | 論理シーンや `Battle` などの登録ルートへ移ります。`speed=` は既定 4、`hidden=true` では背景だけを表示します。 |
| `foreground` | 前景画像を表示します。空文字列で消します。 |
| `effect` | `effects/` のシーン効果を ID で再生します。`EffectFactory` はフォルダ型 MOD から読み込みます。 |
| `music`, `music_pause`, `music_play` | `playlists/tavern` などのプレイリストを選び、曲を停止または再開します。 |
| `sound` | 拡張子なしのリソース ID で効果音を一度再生します。 |
| `light_set` | 1 行の JSON 配列で最大 10 個の固定ライトを設定します。画面基準の `x`、`y`、ピクセル単位の `radius`、`influence`、`color` を指定できます。引数を省くと消去します。 |
| `light_use_time` | `true` / `false` で時刻の影響を切り替えます。 |
| `delay` | 秒数（既定 1）を待ちます。非表示にするには `hidden` か `hidden=true`、文を出すには 2 番目の引数と任意の `key=` を使います。 |
| `animation` | 基準画像から `start=`（既定 0）、`count=`（既定 1）のコマを再生するか、`sprites=` のコンマ区切り ID を使います。`speed=` は既定 1、`loop=` は `true` です。 |

```scenario
background "prolog/villa"
background_show_hide show duration=0.5 wait=true
light_set [{"x":0.43,"y":0.58,"radius":500,"influence":1,"color":"#ffff00"}]
delay 1.5 hidden=true
```

## 操作対象と通知

`interactive_add id` で操作対象を追加し、`interactive_remove id` で削除し、`interactive_clear` で全削除します。`interactive_set id enabled=false` はクリックを止め、`interactive_set id visible=false` は非表示にします。どちらも `true` を指定できます。

`notify "テキスト"` は通知をキューに入れます。`key=` で翻訳を指定できます。同時に最大 4 件、1 件につき 10 秒表示します。

## ファイルの取り込み

`#` で始まる行はコメント、単独の `---` はヘッダーと本文の区切りです。新しいシナリオではルートのヘッダーに `include_syntax: explicit-v1` を指定し、解析前に `$include{path}` で断片を取り込みます。パスは現在のファイルからの相対です。必要なら `.json` も探し、不足や循環はエラーになります。古いシナリオの取り込みは `${path}` を使います。明示構文なら `${var}` を実行時置換まで残せます。

```scenario
scene: home_kitchen
include_syntax: explicit-v1
---
$include{common/ambience.txt}
set player_name Marao
ptext "Welcome, ${player_name}!"
end
```

- [条件](conditions/)
- [式](../expressions.md)
- [シナリオアクション](../actions/)
- [NPC の並行シナリオ](../background.md)
- [インタラクティブオブジェクト](../../../interactives/)
- [効果音](../../../sounds/)
