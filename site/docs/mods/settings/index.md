# Mod settings

Mods can add controls to the in-game Mod Settings tab. The left column lists mods that expose settings. Select a mod to see its controls on the right.

## Implementing settings

Put one `IModSettings` implementation in your mod and include its C# file in the manifest’s `sources`. The engine discovers it when the assembly loads.

- `GetDefinitions()` supplies the rows in display order.
- `WriteValues(DataBlob blob)` writes the current values so the menu can populate the controls.
- `ReadValues(DataBlob blob)` applies values from disk or from an edited control. Initialise the mod’s fields with defaults for a first launch.

This example provides a slider and a toggle.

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

![Example of a slider and toggle](/docs/mods/settings/mod_example.png)

## Controls and translation

| Type | Godot control | Options |
|---|---|---|
| `Bool` | `CheckButton` | Toggle. |
| `Integer` | `SpinBox` | Whole numbers. |
| `Float` | `SpinBox` | Decimals. |
| `String` | `LineEdit` | Text. |
| `Enum` | `OptionButton` | `Options` maps the stored value to a locale key. |
| `Slider` | `HSlider` | `Min`, `Max`, and `Step` set the range and increment. |
| `Action` | `Button` | `ActionText` supplies the button caption. `ConfirmText` adds an optional confirmation. |

Every definition has a stable `Key` and a `Name` locale key. Use `DefaultValue` for the UI fallback. Translate `Name`, enum labels, and action strings in the mod’s `locale/` files. For example, the following enum uses the internal value `normal` as its default.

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

![Example of a drop-down list](/docs/mods/settings/mod_example_enum.png)

For an `Action` row, also implement `IModSettingsActions.RunAction(string key)` and return the result message. This button runs code and has no saved value.

## Saving and reset

- At startup and on a collection switch, the registry loads persisted settings. An edit saves the current controls and calls `ReadValues` immediately.
- Values are saved as JSON under `user://mod_settings/{modId}.json`. Mod settings persist the key-value payload. A loaded `DataBlob` starts with `Version = 1`. Keep existing keys stable and read new keys with fallback values.
- Reset removes the settings file and rebuilds the panel from the mod’s current values. The running instance keeps its values until they are changed or the mod is loaded again with its initial defaults.

- [Mod manifest and source files](../configs/)
- [Localisation](../locale/)
