# C# source in mods

Cthangover compiles C# mod code at runtime with Roslyn. A collection can use it to provide game mechanics, UI, battle cores and scenario commands. Mods can also consist entirely of data and assets.

## A minimal C# mod

Add `src/ExampleMod.cs` in your mod and use this `manifest.json`. A `sources` glob such as `src/**/*.cs` includes files below `src`. Use `depends` for mod APIs your code calls and `references` for managed DLLs shipped with your mod.

```json
{
  "id": "example_mod",
  "name": "Example Mod",
  "version": "0.1.0",
  "sources": ["src/ExampleMod.cs"]
}
```

```csharp
using Cthangover.Core.Mods;
using Cthangover.Core.Utils;

public sealed class ExampleMod : IModInitializer
{
    public void OnModLoaded(string modId) { }

    public void OnModResourcesReady()
    {
        GameLogger.Log("EXAMPLE_MOD", "Resources ready", LogLevel.Message);
    }
}
```

`OnModLoaded(modId)` is a notification about a loaded mod, including other mods in the collection. Use `OnModResourcesReady()` for work that needs the completed resource set. If the mod keeps resources or subscriptions, implement the unload hooks described in the integration guide.

## Compilation and registration

The loader collects source files, resolves references, runs Roslyn and loads the resulting assembly. `ModAssemblyLoader.RegisterAssembly` dispatches through `AssemblyConsumerRegistry`. The kernel and installed mods supply consumers. Common registrations include the following.

| Contract | What it adds |
|---|---|
| `IScenarioAction`, `IScenarioCommandStrategy` | A scenario `action` or a dedicated DSL command. |
| `[SceneEvent]` | Registers a scene event that implements `IExecutableEvent`. |
| `IModInitializer`, `IModSaveable`, `IModSettings` | Mod load callbacks, save data and settings. |
| `IToolProvider`, `IToolBoxButton` | A tool window or game toolbar button. |
| `IModAssetResolver`, `ISectionParser`, `IPropertyResolver` | A mod asset resolver or a component of the TSCN loader. |
| `IItemAction`, `IBattleCore` | An item-use handler or a turn-based battle core, when the corresponding engine mods are present. |

For example, `mods/card_battle/src/CardBattleCore.cs` exposes `IBattleCore.Id` as `card_battle`. The `BattleCoreConsumer` in `turn_battle_base` registers it. A mod-owned registry can use `ModTypeConsumer<T>` to receive already loaded assemblies and unload notifications.

## Scripts in Godot scenes

`ScriptTypeRegistry` maps `.tscn` script paths to concrete `Godot.Node` subclasses in registered assemblies. Match the file name to the class name. Lookups use normalized, case-insensitive paths in mod order and can fall back to a class name. The boot and reload pipelines register the mappings from each compiled assembly and its source files.

If `Godot.SourceGenerators.dll` is available, the runtime compiler invokes the Godot generators for classes declared as `partial`. This enables bindings for callbacks such as `_Ready` and `_Process`. The compiler logs a warning when the generator is unavailable. Mods using `ui_base` can use `ModNode`, `InputHandlerNode` and `ModWidget` as forwarder bases.

Add a node to its parent before assigning `GlobalPosition` so the assignment uses the parent transform. For GUI handlers on runtime-built controls, a `GuiInput` event subscription is one option.

## Diagnostics

Use `GameLogger` to put messages in the game log. Inspect `MODS_COMPILE` for Roslyn diagnostics and generator warnings. A failed compilation leaves that mod’s C# types unavailable. Data files can still load, but features that use the missing classes can fail.

- [Manifest and source patterns](../configs/)
- [Integrations and reload](integrations.md)
- [Runtime TSCN loading](../scenes/tscn-runtime/)
- [UI wrappers](../wrappers/)
- [Mod settings](../settings/)
