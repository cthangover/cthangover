# ゲーム内時間

ゲーム内時計は時間を進め、`light_use_time` で昼夜のライティングを変えます。Modは `TimeTickEvent` に反応できます。

## 時刻のデータ

`TimeData` は分単位のカウンターから各値を求めます。1か月は30日、1年は12か月で360日です。

| プロパティ | 型 | 内容 |
| --- | --- | --- |
| `Tick` | `long` | 開始から経過したゲーム内の分数 |
| `Years` | `int` | 年 |
| `Months` | `int` | 月（0～11） |
| `Days` | `int` | 日（0～29） |
| `Hours` | `int` | 時（0～23） |
| `Minutes` | `int` | 分（0～59） |
| `Text` | `string` | `"HH:MM"` 形式の表示文字列 |

### 時間帯のプロパティ

| プロパティ | 内容 |
| --- | --- |
| `IsMorning` | 06:00～09:59に真 |
| `IsDay` | 10:00～17:59に真 |
| `IsEvening` | 18:00～21:59に真 |
| `IsNight` | 22:00～05:59に真 |
| `Phase` | `PhaseType` の `Morning`、`Day`、`Evening`、`Night` |
| `Normalized` | 小数の時刻 `Hours + Minutes / 60f`。範囲は0～約23.983で、照明シェーダーで使います。 |

## 時間帯

| 時間帯 | 時刻 | 内容 |
| --- | --- | --- |
| `Morning` | 06:00–09:59 | 夜明けの光 |
| `Day` | 10:00–17:59 | 昼の明かり |
| `Evening` | 18:00–21:59 | 夕暮れの光 |
| `Night` | 22:00–05:59 | 夜の暗さをランプで照らす |

## 時間を進める

- 有効なときは `TimeTickController` が実時間タイマーで時計を進めます。
- Modのコードは `GameData.Instance.Runtime.Time.SetTime(minutes)` で経過分数を設定できます。料理とクラフトのパネルは `AddTime` でレシピにかかる時間だけ時計を進めます。
- `TimeData.AddTick()` は1分進め、各値を再計算します。
- `TimeData.AddTime(years, months, days, hours, minutes)` は指定した時間を加えます。

## ライティングへの反映

DSLコマンドとメタデータの `light_use_time` でゲーム内時刻に応じた照明を設定します。

```scenario
light_use_time true
```

シェーダーは `TimeData.Normalized` で色温度とランプの強さを調整します。プレイヤーのランプ（`LampData`）は夜間の光源の半径と影響度を提供します。

シナリオのメタデータ例。

```yaml
scene: home_kitchen
priority: 10
light_use_time: true
---
# scenario body
```

## セーブ

経過分数を `long` で保存します。読み込み時に時刻や時間帯を再計算します。
