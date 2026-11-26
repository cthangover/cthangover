# 界面面板、覆盖层与模板

在 `manifest.json` 的 `ui` 数组中声明界面。`UiHost` 构建根节点为 `Control` 的 `.tscn`。`panel` 带工具栏按钮。`overlay` 可在进入场景时或由代码和动作显示。

## 面板与覆盖层示例

下面的面板来自 `mods/map_base/manifest.json`。按钮使用界面图标与本地化提示。参见[地图与旅行区域](../map/)。

```json
{
  "ui": [
    {
      "id": "map",
      "kind": "panel",
      "slot": "ModBeforeUIPanel",
      "scene_path": "scenes/ui/map_widget.tscn",
      "button": {
        "icon": "map",
        "locale": "ui/map/title",
        "index": 10
      },
      "priority": 10
    }
  ]
}
```

以下覆盖层来自 `mods/cooking/manifest.json`。料理台首次使用时缓存，初始隐藏。口粮面板进入厨房显示，退出时释放。

```json
{
  "ui": [
    {
      "id": "cooking_workbench",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "ModLastPanel",
      "scene_path": "scenes/cooking_panel.tscn",
      "once": true,
      "show_on_start": false,
      "priority": 10
    },
    {
      "id": "ration_stats",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "Lastground",
      "scene_path": "scenes/ration_statistics_panel.tscn",
      "once": false,
      "show_on_start": true,
      "priority": 20
    }
  ]
}
```

## 条目字段

| 字段 | 含义 |
| --- | --- |
| `id` | 在整个当前合集中使用唯一 ID。宿主用它查找并缓存实例。 |
| `kind` | `panel` 带工具栏按钮，`overlay` 不带按钮。 |
| `scene` | 可选逻辑场景 ID。绑定的元素在该场景中可用，退出时隐藏或释放。 |
| `slot` | 清单必填的锚点名称。临时覆盖层挂在此节点。面板和 `once` 覆盖层使用持久宿主层。 |
| `scene_path` | 相对于模组的 `.tscn` 路径，根节点须为 `Control`。参见[运行时 TSCN](../scenes/tscn-runtime/)。 |
| `once` | 在当前宿主中保留覆盖层实例。设为 `false` 时，绑定场景的覆盖层退出即释放。面板始终采用 `once` 行为。 |
| `show_on_start` | 进入场景时显示覆盖层。不绑定场景则在外壳就绪时显示。 |
| `priority` | 模组内条目顺序，默认为 10，相同则按 ID。 |
| `button` | 面板必填，覆盖层禁止填写。提供 `icon`、`locale` 及可选 `index`。按钮按索引、模组顺序和 ID 排序。 |

`UiRegistry` 记录并跳过无效声明。要在剧本中切换 `cooking_workbench`，先设置对话变量 `name`。参见[剧本动作](../scenes/scenarios/actions/)。

```scenario
set name cooking_workbench
action ui.toggle_panel
```

## 场景事件

使用 `.scenario` 或带 `[SceneEvent]` 的 C# 类加入场景队列。用[事件总线](../events/)订阅场景生命周期。参见[场景](../scenes/)和[场景事件元数据](../metadata/)。

## 旧 `.wrappertmpl` 文件

`WrapperTemplateResolver` 递归读取已加载模组的 `wrappers/`。`WrapperTemplates.Collect()` 返回含 `ModId`、不带扩展名的 `Name` 和原始 `Content` 的记录。模组可以显式使用这些记录。旧 `subscriptions` 字段已无法把模板绑定到场景。

## 用 C# 构建控件

继承 `ui_base` 的 `Cthangover.Mods.Interface.Base.Lists.ModWidget` 并覆盖 `Construct()`。`UiHost` 对 `IUiLazyConstruct` 调用 `EnsureConstructed()`。自行创建控件时，在显示前调用。它防止重复创建，已构建控件退出树时调用 `Destruct()`。

```csharp
using Cthangover.Mods.Interface.Base.Lists;
using Godot;

public partial class MyPanel : ModWidget
{
    protected override void Construct()
    {
        AddChild(new Label { Text = "Hello from mod!" });
    }
}
```
