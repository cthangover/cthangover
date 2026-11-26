# 状態効果

`turn_battle_base` は強化、弱体化、スタンなどの戦闘効果をキャラクターごとのキューで管理します。戦闘コードは `StatusEffectService.Of(character)` からキューを取得します。

## JSON 定義

この定義は `mods/turn_battle_base/status_effects/status_effects.json` に収録されています。`Kind: status_effect` を指定し、定義を `Items` に入れます。

```json
{
  "Kind": "status_effect",
  "Items": [
    {
      "Id": "effect/physics/stun",
      "Name": "status/",
      "Description": "",
      "Icon": "characters/effects/stun",
      "Type": "Stun",
      "Duration": 3,
      "Actions": "basic/stun"
    }
  ]
}
```

| フィールド | 意味 |
|---|---|
| `Id` | 定義の一意の ID。 |
| `Name`, `Description` | 表示名と説明。翻訳には MOD のローカライズファイルにあるキーを使います。 |
| `Icon` | `characters` リソースグループにある効果のアイコン。 |
| `Type` | `Buff`、`Debuff`、`Stun` のいずれか。戦闘コアは `HasStun()` でスタン中のキャラクターのターンを飛ばせます。 |
| `Duration` | ターン開始時に減るカウントの初期値。ゼロ以下なら明示的に解除されるまで効果が続きます。 |
| `Actions` | 登録済みの `IStatusActions` 実装の ID。 |

## キューと持続時間

- `Add(id, duration)` は定義を取得して `OnApply` を呼び、インスタンスを追加します。正の引数は `Duration` と `RemainingTurns` を上書きします。未知の ID は `false` を返します。
- `OnTurnStart()` は各効果のターン開始時の処理を呼びます。カウントが正の時限効果では `RemainingTurns` を 1 減らします。ゼロになると `OnFinalAction` を呼び、効果を取り除きます。
- `OnTurnEnd()` はターン終了時の処理を呼びます。カウントはターン開始時に減ります。
- `Remove(id)` は最初に一致した効果の `OnRemove` を呼んで取り除きます。`ClearAll()` はすべての効果の `OnRemove` を呼んでキューを空にします。
- `OnDealDamage` と `OnTakeDamage` は、与えるダメージと受けるダメージをキュー順に参照で各処理へ渡します。
- `ActiveStatusEffects` はリストのコピーを返します。`Copy(newOwner)` はカウントを含めて効果を複製し、ハンドラーを共有して、新しい所有者の `OnApply` を呼びます。

## 独自の処理

`turn_battle_base` に依存する MOD で `IStatusActions` を実装します。ランタイムの `StatusActionsConsumer` は MOD の読み込み時に実装を登録し、アンロード時に登録を解除します。クラスの `ID` と定義の `Actions` をそろえてください。同じ ID では最初に登録した実装が使われます。

```csharp
using Cthangover.Core.Cards.StatusEffect;
using Cthangover.Core.Characters;

public sealed class GuardStatusActions : IStatusActions
{
    public string ID => "example/guard";

    public void OnApply(Character target) { }
    public void OnTurnStart(Character target) { }
    public void OnTurnEnd(Character target) { }
    public void OnDealDamage(Character source, Character target, ref int damage) { }
    public void OnTakeDamage(Character target, Character source, ref int damage)
    {
        damage /= 2;
    }

    public void OnRemove(Character target) { }
    public void OnFinalAction(Character target) { }
    public void ModifyAttributes(CharacterAttributes attributes) { }
}
```

組み込みの `basic/stun` のコールバックは空です。戦闘コアが `HasStun()` で `Stun` のカテゴリを判定します。能力値を変える効果は、それを利用する戦闘システム側に適用処理を追加します。
