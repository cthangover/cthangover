# 创建自定义工具

声明对 `tools_base>=0.1.0` 和 `ui_base>=0.1.0` 的依赖，在 `sources` 中纳入新的 `.cs` 文件。以下三个类放在不同文件中。工具窗口可从游戏工具栏打开。

## 1. 工具提供器 — `IToolProvider`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public class MyToolProvider : IToolProvider
    {
        public string Id => "my_tool";
        public string LocaleKey => "tools/my_tool/title";
        public Window CreateWindow() => new MyToolWindow();

    }
}
```

## 2. 窗口基类 `ToolWindow`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public partial class MyToolWindow : ToolWindow
    {
        public MyToolWindow() : base("tools/my_tool/title")
        {
            var root = CreateFillContainer();
            AddChild(root);

            var toolbar = CreateToolbar();
            root.AddChild(toolbar);

            var closeBtn = new Button { Text = TranslationServer.Translate("tools/my_tool/close") };
            closeBtn.Pressed += () => QueueFree();
            toolbar.AddChild(closeBtn);
        }
    }
}
```

## 3. 工具栏按钮 — `IToolBoxButton`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public class MyToolBoxButton : IToolBoxButton
    {
        public string ToolId => "my_tool";
        public string IconPath => "";
        public string LocaleKey => "tools/my_tool/title";
        public bool IsVisible() => true;
    }
}
```

## 4. 添加本地化键

将以下内容写入模组的 `locale/ui_en.properties`。

```properties
tools/my_tool/title = My Custom Tool
tools/my_tool/close = Close
```

## 注册检查

| 步骤 | 操作 |
| --- | --- |
| 1 | 为 `IToolProvider` 实现设置唯一 `Id`。 |
| 2 | 继承 `ToolWindow`，用 `CreateFillContainer`、`CreateToolbar` 创建界面。 |
| 3 | 实现 `IToolBoxButton`，将工具添加到工具栏。 |
| 4 | 在 `locale/ui_en.properties` 中添加本地化键。 |
| 5 | 确保 `manifest.json` 的 `sources` 包含新增的 `.cs`。 |

程序集加载时，引擎通过反射发现提供器和按钮。

## 通用翻译键

| 键 | 用途 |
| --- | --- |
| `tools/unsaved_title` | 未保存更改确认框的标题 |
| `tools/unsaved_text` | 未保存更改确认框的正文 |

工具专用键 `tools/<tool_id>/...` 保存在工具模组的语言文件中。

## 另请参阅

- [模组中的 C#](../src/) — 编译和模组启动。
- [场景](../scenes/) — 场景生命周期和工具接入。
- [交互对象](../interactives/) — `interactive_editor` 创建的定义。
- [本地化](../locale/) — 工具界面的 `.properties` 文件。
