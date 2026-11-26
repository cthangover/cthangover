# マップ内イベント

見えない操作範囲はRPGマップの `Events` に直接記録します。画像、`rpg_object`、`rpg_placement` は不要です。見える宝箱や人物には配置を使い、通路、物語の範囲、キー操作のトリガーにはマップイベントを使います。

```json
{
  "Id": "greeting", "X": 1, "Y": 1, "Width": 2, "Height": 1,
  "Trigger": "Step", "When": "self.done != 1", "Solid": false,
  "Commands": ["text \"Welcome to the meadow.\"", "flag self.done 1", "end"]
}
```

これは `rpg_map` の `Events` に入る1件です。`Width` と `Height` の既定値は1、`Trigger` は `Use`（E/F）、`Solid` は `false` です。`When` はイベント自身のスコープで評価されます。`Name` は操作の案内用の翻訳キーです。共通 `Scenario` を `Commands` の前に実行でき、`Teleport` は単独で指定できます。

`my_meadow` の `greeting` のスコープは `my_meadow/greeting` です。`flag self.done 1` は `my_meadow/greeting:done` に書き込みます。IDはマップ内のイベントと配置を通じて一意にします。旧式の見えない配置を `Events` に移すときはIDを維持し、既存のフラグを引き継ぎます。

## マウスで編集する

RPGマップエディターでイベントを選び、矩形をドラッグして通過時またはE/Fでの起動を指定します。コマンドを入力し、イベントを適用して保存します。条件、共通シナリオ、テレポートも指定できます。選択で矩形を移動し、角をドラッグするとどちらの投影でもサイズが変わります。取り消しは1回のドラッグ全体を元に戻します。

イベントは `X`、`Y`、`Width`、`Height` をマップに保存します。旧式の画像なし配置も利用でき、`Footprint.Size` を使います。衝突ペイントには両方が表示され、`o` と `#` で通行可否を上書きできます。

## 他のModのマップを拡張する

マップを持つModへの依存を宣言し、`patches/rpg_map/<your_mod>.json` でパッチを適用します。

```json
{
  "Items": [{
    "Id": "my_meadow",
    "Events$add": [{
      "Id": "my_mod_exit", "X": 3, "Y": 1,
      "Trigger": "Step", "Teleport": {"Map": "rpg_village", "X": 1, "Y": 8, "Dir": "Right"}
    }]
  }]
}
```

`Events` のマージキーは `Id` です。`$add` は同じIDを更新し、なければ追加します。`"Events$remove": ["my_mod_exit"]` はIDで削除します。イベントはマップのパッチに含まれます。エディター、バリデーター、リソースアトラスは条件、インラインコマンド、共通シナリオ、テレポート先を確認します。

実装は `RpgMap.Events`、`RpgMapEvent`、RPG操作処理と `mods/rpg_editor/src/Document/RpgMapDocument.Events.cs` にあります。
