# 模组中的 C# 源代码

Cthangover 在运行时通过 Roslyn 编译模组的 C# 代码。合集可以用它添加游戏机制、界面、战斗核心和脚本命令。模组也可以只由数据和资源组成。

## 最小 C# 模组

在模组中新建 `src/ExampleMod.cs`，并使用以下 `manifest.json`。`sources` 中的 `src/**/*.cs` 会包含 `src` 下的文件。通过 `depends` 引用其他模组 API，通过 `references` 声明随模组提供的托管 DLL。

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

`OnModLoaded(modId)` 会通知各个模组的加载，包括合集中的其他模组。需要完整资源集时使用 `OnModResourcesReady()`。如果模组持有资源或事件订阅，请实现集成指南中的卸载回调。

## 编译与注册

加载器收集源代码、解析引用、运行 Roslyn，再加载生成的程序集。`ModAssemblyLoader.RegisterAssembly` 通过 `AssemblyConsumerRegistry` 分发。核心与已安装模组都可提供注册处理器。常见的接口和特性如下。

| 接口或特性 | 用途 |
|---|---|
| `IScenarioAction`, `IScenarioCommandStrategy` | 添加脚本 `action` 或独立的 DSL 命令。 |
| `[SceneEvent]` | 注册实现 `IExecutableEvent` 的场景事件。 |
| `IModInitializer`, `IModSaveable`, `IModSettings` | 提供模组加载回调、存档数据和设置。 |
| `IToolProvider`, `IToolBoxButton` | 添加工具窗口或游戏工具栏按钮。 |
| `IModAssetResolver`, `ISectionParser`, `IPropertyResolver` | 添加模组资源解析器或 TSCN 加载组件。 |
| `IItemAction`, `IBattleCore` | 在对应引擎模组存在时添加物品使用处理器或回合制战斗核心。 |

例如，`mods/card_battle/src/CardBattleCore.cs` 的 `IBattleCore.Id` 为 `card_battle`，由 `turn_battle_base` 的 `BattleCoreConsumer` 注册。模组自有的注册表可通过 `ModTypeConsumer<T>` 接收已加载的程序集和卸载通知。

## Godot 场景脚本

`ScriptTypeRegistry` 将 `.tscn` 中的脚本路径映射到已注册程序集内具体的 `Godot.Node` 子类。让文件名与类名一致。查找按模组顺序使用规范化且不区分大小写的路径，也可回退到类名。启动和重载时，根据程序集及其源文件注册映射。

在 `Godot.SourceGenerators.dll` 可用时，运行时编译器会为 `partial` 类调用 Godot 源生成器，从而生成 `_Ready`、`_Process` 等回调的绑定。无法使用生成器时会记录警告。使用 `ui_base` 的模组可选用 `ModNode`、`InputHandlerNode` 或 `ModWidget` 作为事件转发基类。

先把节点加入父节点，再设置 `GlobalPosition`，让位置计算使用父节点变换。运行时构建的控件也可以订阅 `GuiInput` 事件处理输入。

## 诊断

用 `GameLogger` 将消息写入游戏日志。在 `MODS_COMPILE` 中查看 Roslyn 诊断和生成器警告。编译失败时，该模组的 C# 类型不可用。数据文件仍可加载，使用缺失类型的功能可能失败。

- [清单和源文件模式](../configs/)
- [集成与重载](integrations.md)
- [运行时 TSCN 加载](../scenes/tscn-runtime/)
- [界面封装](../wrappers/)
- [模组设置](../settings/)
