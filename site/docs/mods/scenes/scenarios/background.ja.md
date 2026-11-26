# NPC のバックグラウンドシナリオ

`npc_barks_base` は RPG マップで複数の `.scenario` を並行して実行します。NPC の頭上に吹き出しが出る間もプレイヤーは歩けます。各実行には個別の `DialogRuntime`、変数、待機、デバッガーがあり、解析には `dialog_base` を使います。

![Junior Reaper & Paper Grief の街門で並行する二つの会話](/img/docs/npc-concurrent.png)

## 会話を作る

コレクションに `npc_barks_base` を加え、指定したアクターを配置し、`scenarios/ambient/greeting.scenario` に保存します。このシナリオの ID は `ambient/greeting` です。台詞の翻訳には `key=` と MOD のローカライズファイルを使います。

```scenario
scene: my_meadow
channel: ambient
actor.guard: my_meadow/guard
anchor: guard
condition: near("guard", "player", 4)
cooldown: 30
once: false
priority: 0
---
:greet
action npc.look who=guard target=player
text "Good evening." who=guard duration=3 cue=guard_greeting
end
```

| ヘッダー | 意味 |
|---|---|
| `channel: ambient` | バックグラウンドで実行します。省略時は通常のモーダル会話になります。 |
| `scene` | 論理シーン ID。 |
| `actor.<role>` | 必須の参加者。配置 ID の先頭は `<scene>/` です。 |
| `anchor` | 既定の話者と `self.` のスコープ。省略時は先頭に宣言した役です。 |
| `condition` | 実行前に判定する条件。 |
| `cooldown` | 完了後に待つ秒数。有限の非負値で、既定値は 30 です。 |
| `once` | `true` なら正常に完了した後は再実行されません。既定値は `false` です。 |
| `priority` | 値が小さいものから判定し、同じ値では ID 順です。 |
| `variation` | 同じシーンにある会話の選択肢をグループ化します。省略できます。 |
| `on`, `cue`, `source_actor` | 発言の段階、必須のキュー、任意の話者配置 ID フィルターです。 |

アクターは表示されていて、静止しており、確保できる必要があります。実行は全参加者をまとめて確保し、移動ルートを一時停止します。参加者が重ならない会話は最大 32 件まで並行できます。E/F で参加者に話しかけるとバックグラウンド会話を中断し、プレイヤーとのやりとりを始めます。

複数のファイルで同じ `variation` を指定します。実行側は ID をシャッフルし、実際に始まった候補を現在の順番から取り除きます。グループはクールダウンを共有し、中断後も短く待ちます。例は `junior_reaper_paper_grief` の `market_prices` です。

## コマンドと条件

使えるコマンドは `text`、`ptext`、`when`、`goto`、`delay`、`flag`、`set`、`cset`、`end`、`action npc.look` です。台詞は読む時間だけ待機し、`wait=false` は拒否されます。`who=` は確保済みの役を指定します。`duration=` は正の秒数で、省略時は 2～8 秒を見積もります。`npc.look` は指定した参加者を対象に向けます。

RPG マップの `near("guard", "player", 4)` は 4 セル以内かを調べます。半径は 0～1000 の整数です。`visible("guard")` は論理上の表示、`moving("player")` は移動中か、`can_hear("guard", "source")` は 8 セル以内で聞こえるかを調べます。`player` と `source` は予約済みで、`source` は反応を起こした話者を指します。他の空間ホストは `BarkSpatialWorld` で独自の距離や聴取ルールを指定できます。

`when` は `wait=true` と有限で正の `timeout` を使えます。条件が成立すると矢印の行き先へ移り、時間切れなら `else=` を使います。対応する行き先を省略すると次の行に進みます。通常のモーダル会話でも同じ書き方を使えます。

```scenario
when "!near(\"guard\", \"player\", 5)" wait=true timeout=8 else=still_here -> :left
:still_here
text "Still here?" who=guard
end
:left
text "There they go." who=guard
end
```

## 発言に反応する

台詞に `cue=` を付けるとイベントが発行されます。別のシナリオは `speech.started` または `speech.finished` を購読し、必要なら `source_actor` で絞り込めます。

```scenario
scene: my_meadow
channel: ambient
actor.vendor: my_meadow/vendor
on: speech.finished
cue: guard_greeting
source_actor: my_meadow/guard
condition: can_hear("vendor", "source")
cooldown: 30
---
:reply
action npc.look who=vendor target=source
text "Evening!" who=vendor duration=2
end
```

反応は後続のワールド更新で処理されます。重複、別セッション、シミュレーションで 2 秒を超えたイベント、深さ 8 を超える反応は破棄されます。`speech.interrupted` は別の段階として発行されます。反応には先に挙げた二つの段階を使います。

## ラベル付きブロックのパッチ

パッチを `patches/scenarios/` に置き、元の MOD を依存に指定します。`replace` はラベルを残し、次のラベルの手前まで本文を差し替えます。`remove: greet` はブロックを削除します。`append_blocks: true` は `end` で終わる本文の後にラベル付きのブロックを追加します。重複ラベルと存在しないラベルへのジャンプはコンパイルで拒否されます。

```scenario
patch_of: ambient/greeting
replace: greet
---
text "The market closes soon." who=guard duration=3
end
```

## 編集とセーブ

Scenario Editor はバックグラウンド実行を検証してプレビューできます。保存した編集は次回以降の実行に使われます。Scenario Studio の Background タブには定義と実行中の一覧があり、一時停止、ステップ、再開、時計の早送り、停止、再起動を選べます。ブレークポイントはソース ID を使い、実行の選択には実行 ID を使います。

![Scenario Studio に表示されたバックグラウンド実行](/img/docs/npc-studio.png)

操作をブロックするメニューはシミュレーションと読み時間を止めます。編集ツールは停止せずに観察でき、Studio ではワールドを明示的に停止できます。シーン退出やワールド、MOD の再読み込みで参加者は解放されます。`npc_barks_base` のセーブスロットにある `History` は完了 ID、クールダウン、バリエーションの状態を保持します。実行中の会話や発言イベントは一時的です。中断した会話には完了の印が付きません。物語フラグは通常どおり保存されます。
