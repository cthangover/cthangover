# 开发者工具

模组可注册编辑窗口并在游戏内的工具菜单中打开。`dev_tools` 合集组合创作工具，`editor_tools` 是原有七种工具的兼容包。`tools_base` 提供公共表单和文件服务，`scenario_tools_base` 提供脚本文件、语法和图模型。

## 注册工具

实现 `IToolProvider`，提供唯一 `Id`、本地化 `LocaleKey` 和返回 Godot `Window` 的 `CreateWindow()`。工具菜单使用 `IToolBoxButton`，其中 `ToolId` 对应提供器 ID，`LocaleKey` 指定菜单文本，`IsVisible()` 控制可见性。接口也声明了 `IconPath`。当前工具菜单使用文字条目和一个共用图标。

程序集处理器在模组加载时查找工具和按钮，在卸载时移除。`ToolFactory.Instance.Get(id)` 查找工具，`GetAll()` 返回列表。`ToolBoxButtonFactory.GetVisible()` 提供可见项目，`ToolBox` 按译名排序。选择后通过 `ToolWindow.ShowWindow(...)` 打开。清单面板有自己的工具栏按钮，例如 Scenario Studio。

## 窗口和草稿

`ToolWindow` 为 `Window` 添加可拖动标题栏、缩放、最大化和关闭。布局可用 `CreateFillContainer()`、`CreateToolbar()` 和 `CreateSidebar(...)`。`SetDirty()`、`MarkClean()` 管理未保存标识。关闭时会确认未保存的编辑。重写 `Cleanup()` 可在离开场景树时释放资源。

面向文档的工具可以实现 `IToolDraftState`，保存 JSON 草稿并在替换窗口时恢复。附件使用传入的缓存目录，状态数据避免保留编辑器实例引用。替换流程见 Debug Host。

## 选择工具

| 模组 | 用途 |
|---|---|
| `scenario_editor` | 编写 .scenario 和图，编辑头部字段并试玩。除非测试脚本自己更换场景，否则停止后回到之前的路线。 |
| `scene_editor` | 编辑逻辑场景、背景、环境音和脚本关联。 |
| `scenario_studio` | 暂停、单步、设置断点、回滚和修改正在运行的对话。Background 标签页管理并行 NPC 脚本。 |
| `scene_builder` | 实时预览、检查并编辑 Godot 场景节点。 |
| `light_editor`, `interactive_editor`, `map_editor` | 编辑背景灯光、点击区域和旅行区域。 |
| `items_editor`, `characters_editor` | 编辑物品与角色，包括译文、图像和游戏数据。 |
| `rpg_editor`, `rpg_object_editor` | 绘制 RPG 网格、碰撞和效果，放置物件，编写地图事件并从选定格试玩。物件编辑器还可编辑部件、状态和变体。 |
| `map2d_editor`, `fog2d_editor`, `map_battle_editor` | 编辑预制地形地图、迷雾配置和地图回合制战斗。 |
| `schema_tools` | 根据模式编辑实体，并用命令面板组装经过验证的脚本行。 |
| `locale_editor`, `effects_editor` | 补齐译文并预览环境效果。 |
| `catalog_export` | 生成目录元数据和可安装包。 |

## 编辑与保存数据

选择可写模组，再保存修改的实体或场景。物品和角色编辑器可在所选模组中用最小补丁修改依赖项。重置字段会恢复所属模组的值。编辑器保留表单无法识别的字段，并可把名称写入本地化文件。角色编辑器可以在共用脚本后追加加入队伍的命令。若装有 RPG 地图编辑器，物品编辑器可转交拾取物放置。

- [创建自定义工具](tutorial.md)
- [RPG 地图](../rpg/)
- [地图事件](../rpg/events.md)
- [模式](../schemas/)
- [后台脚本](../scenes/scenarios/background.md)
- [Debug Host](../../core/debug-host.md)
