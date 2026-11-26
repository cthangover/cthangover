# ターン制バトル

`turn_battle_base` は戦闘シーン、状態効果、報酬、拡張機能を提供します。ルールは戦闘コアが決めます。コレクション設定 `battle.core` で Cthangover は `card_battle` を、RPG Plus は `ff_battle` を選びます。

## 戦闘を開始する

読み込み済みのコアを明示するには、`battle.init` の前に `battle.set_core` を呼びます。ID は大文字と小文字を区別します。明示しない場合は `battle.core`、次に最初に登録したコアを使います。戦闘へ背景を引き継ぐには先に背景を設定します。`scene` は帰還先、`enemies` はキャラクター ID のコンマ区切りです。

```scenario
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_1
switch_scene Battle
end
```

`battle.init` は `BattleData` の要求を保存します。`switch_scene Battle` が `scenes/battle/battle.tscn` を読み込み、コアの `Init` と `Start` を呼びます。`quest_id` と `new_tag` は任意です。クエストの統合機能が勝利後にタグを追加します。RPG マップでは `rpg.battle` が遷移と戻るセルをまとめて扱います。

## 戦闘コアとアクション

`turn_battle_base` に依存する C# MOD は `IBattleCore` を実装できます。アセンブリの処理側が `Id` でコアを登録します。`Init(playerChars, enemyChars, ctx)` が準備、`Start()` が戦闘ループ、`ActionProvider` がコア固有の実行処理を担当します。

`IBattleContext` は `RootNode`、`ApplyDamage`、`ScheduleAnimation`、`EndTurn`、`EndBattle` を提供します。共通のダメージ実装は `max(0, rawDamage - defence)` を適用します。コアはターンとアニメーションを独自に処理できます。キャラクターの状態キューは `StatusEffectService.Of(character)` で取得します。

`IActionExecutor.ActionId` はアクション ID と一致させます。`ActionExecutorHub` は有効なコアのプロバイダー、グローバルレジストリの順で探します。`Execute(action, user, target)` は差分と成否を含む `ChangedAttributes` を返し、実行処理がなければ `Result = false` です。GDScript で `get_action_id()` と `execute(action, user, target)` を指定するとグローバルに登録できます。

## 勝利報酬

`WingroundListenerConsumer` は `IWingroundListener` を登録します。勝利画面は経験値付与前の `OnBeforeExpAward`、戦利品受け渡し前の `OnAfterLootGenerated`、表示前の `OnBeforeShow` で同じ `WingroundContext` を共有します。該当段階で `PlayerExpGained` や `GeneratedLoot` を変更できます。`DefeatedEnemies` と `BattleData` で戦闘情報を参照できます。処理で発生した例外はログに出ます。

GDScript は `get_winground_listener_id()` と、必要に応じて `on_winground_before_exp`、`on_winground_after_loot`、`on_winground_before_show` を実装します。ブリッジは辞書を渡します。`exp_gained` と `generated_loot` の変更は反映され、`defeated_enemies` はスナップショットです。

```gdscript
extends RefCounted

func get_winground_listener_id() -> String:
    return "my_mod.double_exp"

func on_winground_before_exp(ctx) -> void:
    for id in ctx["exp_gained"]:
        ctx["exp_gained"][id] *= 2
```

## 演出とマップ上の戦闘

x1、x4、x8 のボタンは `Engine.TimeScale` を設定し、戦闘の設定として保存します。戦闘を離れると x1 に戻ります。コアは `IBattleAnimation` を予約し、`AnimationRegistry` の `IBattleAnimationPlayer` で再生し、完了コールバックで先に進めます。

現在の 2D マップで戦うには `map_battle` の `action map_battle.start id=<encounter>` を使います。そのマップに定義された戦闘を実行します。テストシーンでは `map_battle_practice` を使用します。

- [状態効果](../status_effects/)
- [戦闘の計算式](../stats/)
- [RPG マップと遭遇](../rpg/)
- [GDScript の戦闘拡張](../src/gdscript/battle.md)
