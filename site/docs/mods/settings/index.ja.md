# MOD 設定

MOD はゲーム内の「MOD 設定」タブに操作項目を追加できます。左側に設定を公開する MOD が並び、選択すると右側に項目が表示されます。

## 設定の実装

MOD に `IModSettings` の実装を 1 つ用意し、C# ファイルをマニフェストの `sources` に含めます。エンジンはアセンブリの読み込み時にその実装を検出します。

- `GetDefinitions()` は行の定義を表示順に返します。
- `WriteValues(DataBlob blob)` はメニューが操作項目を埋められるように現在値を書き込みます。
- `ReadValues(DataBlob blob)` は保存ファイルや編集された項目の値を適用します。初回起動に備えて MOD のフィールドを既定値で初期化します。

例ではスライダーと切り替えを追加します。

```csharp
using System.Collections.Generic;
using Cthangover.Core.Mods;
using Cthangover.Core.Settings;

public class MyModSettings : IModSettings
{
    private float _explosionRadius = 1.5f;
    private bool _debugMode;

    public IReadOnlyList<ModSettingDefinition> GetDefinitions()
    {
        return new List<ModSettingDefinition>
        {
            new()
            {
                Key = "explosion_radius",
                Name = "mymod/explosion_radius",
                Type = SettingType.Slider,
                DefaultValue = "1.5",
                Min = 0.5f,
                Max = 10f,
                Step = 0.5f
            },
            new()
            {
                Key = "debug_mode",
                Name = "mymod/debug_mode",
                Type = SettingType.Bool,
                DefaultValue = "false"
            }
        };
    }

    public void WriteValues(DataBlob blob)
    {
        blob.SetFloat("explosion_radius", _explosionRadius);
        blob.SetBool("debug_mode", _debugMode);
    }

    public void ReadValues(DataBlob blob)
    {
        _explosionRadius = blob.GetFloat("explosion_radius", 1.5f);
        _debugMode = blob.GetBool("debug_mode", false);
    }
}
```

![スライダーと切り替えの例](/docs/mods/settings/mod_example.png)

## 操作項目と翻訳

| 型 | Godot のコントロール | 設定 |
|---|---|---|
| `Bool` | `CheckButton` | オンとオフの切り替え。 |
| `Integer` | `SpinBox` | 整数。 |
| `Float` | `SpinBox` | 小数。 |
| `String` | `LineEdit` | テキスト。 |
| `Enum` | `OptionButton` | `Options` は保存値とローカライズキーの対応です。 |
| `Slider` | `HSlider` | `Min`、`Max`、`Step` は範囲と刻み幅です。 |
| `Action` | `Button` | `ActionText` はボタンの文言です。`ConfirmText` を設定すると実行前に確認します。 |

各項目に固定の `Key` と、ローカライズキーの `Name` を指定します。`DefaultValue` は画面表示の予備の値です。`Name`、選択肢、ボタンの文言は MOD の `locale/` で翻訳します。次の例では `normal` が既定の内部値です。

```csharp
new ModSettingDefinition
{
    Key = "difficulty",
    Name = "mymod/difficulty",
    Type = SettingType.Enum,
    DefaultValue = "normal",
    Options = new Dictionary<string, string>
    {
        { "easy",   "mymod/diff_easy" },
        { "normal", "mymod/diff_normal" },
        { "hard",   "mymod/diff_hard" }
    }
}
```

![ドロップダウンの例](/docs/mods/settings/mod_example_enum.png)

`Action` の行には `IModSettingsActions.RunAction(string key)` も実装し、結果メッセージを返します。ボタンは処理を実行し、値の保存は行いません。

## 保存とリセット

- 起動時とコレクションの切り替え時にレジストリが設定を読み込みます。項目を変更すると現在の値を保存し、すぐに `ReadValues` を呼びます。
- 値は `user://mod_settings/{modId}.json` に JSON で保存されます。ファイルに含まれるのはキーと値です。読み込んだ `DataBlob` は `Version = 1` で始まります。既存のキーを維持し、新しいキーの読み取りに予備の値を指定します。
- リセットは設定ファイルを削除し、MOD の現在値でパネルを作り直します。プレイヤーが値を変更するか、MOD が初期値で再読み込みされるまで、実行中のインスタンスは現在値を保持します。

- [MOD のマニフェストとソース](../configs/)
- [ローカライズ](../locale/)
