# 勝利後の勧誘

オプションの `recruiting` は、倒した敵のうちパーティーに参加できるキャラクターを名簿で管理します。勧誘パネルとセーブデータを提供し、イベントバスの `CharactersDefeatedEvent` を処理します。

## 勧誘の条件

`turn_battle_base` の勝利画面は `characters_defeated` を発行します。`source` に `battle`、`character_ids` に倒したテンプレート ID を入れます。他のシステムも同じ型付きイベントを発行できます。処理はまずパーティーの勧誘キャラクターの戦闘後の体力を名簿へ反映します。

見つからないテンプレート、`RecruitmentChance` がゼロ以下の敵、すでに名簿にいるテンプレートは飛ばします。全条件を満たすと 1～100 を抽選し、結果が `RecruitmentChance` 以下なら成功です。`cthangover_game` の `werewolf_girl_1` は 50 に設定されています。

組み込み条件 `enslave` は現在のゲームにある共通の `SkillData` を調べ、プレイヤーが `slave_master` を持つか確認します。抽選はテンプレートに設定した確率を使います。

## 名簿とパーティー

`Recruit` は個体の `ID`、テンプレートの `CharacterID`、`Properties` を持ちます。すでにテンプレートが存在する場合、`RecruitingData.Instance.Add(id, characterID)` は既存の項目を返します。新規項目は `Health = 10` で開始して `ConfigureRecruit` を呼び出します。

勧誘パネルからパーティーに追加すると、標準のキャラクター記録を作成または再利用し、戦闘メンバーに加えます。`RecruitPartyBridge` が記録と名簿の体力を同期します。戦闘メンバーから外しても記録と進捗は残り、名簿から削除するとパーティー項目と記録も消えます。

`NutritionBehaviour` は `FullnessTime` を保存します。食事なしで `24 * 4 * 60` ゲームティックを超えると、体力が正の間は毎ティック 1 減らします。

## 独自の条件と挙動

別の MOD では `depends` に `recruiting>=0.1.0` を指定します。条件を増やすには `IRecruitCondition`、初期化、定期更新、片付けには `IRecruitBehaviour` を実装します。`RecruitConditionConsumer` と `RecruitBehaviourConsumer` が読み込み時に登録し、アンロード時に解除します。全条件を満たす必要があり、各挙動はすべての勧誘キャラクターを受け取ります。

```csharp
public interface IRecruitCondition
{
    string Id { get; }
    bool CanRecruit(Character enemy, RuntimeData runtime);
}

public interface IRecruitBehaviour
{
    string Id { get; }
    void ConfigureRecruit(Recruit recruit, RuntimeData runtime);
    void OnTick(Recruit recruit, RuntimeData runtime, long currentTick);
    void OnRemove(Recruit recruit, RuntimeData runtime);
}
```

## セーブと物語のキャラクター

MOD は `recruiting` のスロットに `Recruits` を保存します。読み込み時は保存済みの名簿とプロパティで置き換え、`ConfigureRecruit` を再実行しません。ニューゲームで名簿を空にします。

物語で仲間を加えるときは `characters_base` の `party.add` を使います。例はムラカミのシナリオです。通知はメッセージだけを表示します。これらのコマンドは物語のパーティーデータに作用します。

```scenario
action party.add id=Murakami
action character.send_notification type=Murakami
```

- [キャラクター](../characters/)
- [スキル](../skills/)
- [MOD イベント](../events/)
- [セーブデータ](../save/data-model.md)
