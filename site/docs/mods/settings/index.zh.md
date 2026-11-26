# 模组设置

模组可以在游戏的模组设置选项卡中添加控件。左侧列出提供设置的模组，选择一个后，右侧会显示它的设置。

## 实现设置

在模组中加入一个 `IModSettings` 实现，将对应的 C# 文件列入清单的 `sources`。引擎在加载程序集时发现这个类。

- `GetDefinitions()` 按显示顺序提供各行定义。
- `WriteValues(DataBlob blob)` 写入当前值，以便菜单填充控件。
- `ReadValues(DataBlob blob)` 应用磁盘或已编辑控件中的值。为模组字段设置初始默认值，供首次启动使用。

本例提供一个滑块和一个开关。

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

![滑块与开关示例](/docs/mods/settings/mod_example.png)

## 控件与翻译

| 类型 | Godot 控件 | 设置 |
|---|---|---|
| `Bool` | `CheckButton` | 开关。 |
| `Integer` | `SpinBox` | 整数。 |
| `Float` | `SpinBox` | 小数。 |
| `String` | `LineEdit` | 文本。 |
| `Enum` | `OptionButton` | `Options` 将保存的值映射到本地化键。 |
| `Slider` | `HSlider` | `Min`、`Max` 和 `Step` 设置范围和步长。 |
| `Action` | `Button` | `ActionText` 指定按钮文案。`ConfirmText` 可添加确认提示。 |

每项设置都有稳定的 `Key` 和用作本地化键的 `Name`。`DefaultValue` 是界面的备用值。请在模组的 `locale/` 文件中翻译 `Name`、下拉列表标签和操作文案。示例将内部值 `normal` 设为默认项。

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

![下拉列表示例](/docs/mods/settings/mod_example_enum.png)

对于 `Action` 行，还要实现 `IModSettingsActions.RunAction(string key)` 并返回结果提示。按钮执行命令，无需保存值。

## 保存与重置

- 启动游戏或切换合集时，注册表读取已保存的设置。编辑后，菜单保存当前控件的值并立即调用 `ReadValues`。
- 设置以 JSON 写入 `user://mod_settings/{modId}.json`。文件保存键值数据。载入后的 `DataBlob` 的 `Version` 为 `1`。保留已有键，读取新增键时提供备用值。
- 重置会删除设置文件，并以模组实例的当前值重新生成面板。当前值保留到玩家修改它们，或模组重新加载并使用初始值。

- [模组清单与源文件](../configs/)
- [本地化](../locale/)
