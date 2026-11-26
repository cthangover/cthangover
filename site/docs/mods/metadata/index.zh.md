# 场景事件与模组元数据

用 `[SceneEvent]` 将代码加入逻辑场景的事件链。模组的标识、依赖、库和界面条目写入清单。

## 场景事件类

将 `[SceneEvent]` 应用于实现 `IExecutableEvent` 的类。`dialog_base` 的 `ExecutableEvent` 基类已经实现它。必填参数是场景名。类按完整类型名注册，其他事件可在 `After` 使用该名称。

```csharp
using Cthangover.Core.Scenes;
using Cthangover.Mods.Dialog;
using Cthangover.Mods.Dialog.Executable;

namespace ExampleMod
{
    [SceneEvent("home_kitchen", Priority = 5)]
    public partial class KitchenWelcome : ExecutableEvent
    {
        protected override void CreateDialog(DialogQueue dialog)
        {
            dialog.PText("Welcome to the kitchen.");
        }
    }
}
```

`Priority` 值越小越先运行，默认值为 0。`After` 指定应先运行的事件 ID。`Condition` 使用脚本条件语法。`SceneManager` 将 C# 事件和 `.scenario` 合并到同一链，在入队前发布 `scene_entered`。需要处理离开场景时，订阅 `scene_exited`。

清单的 `ui` 条目把面板或覆盖层挂到命名槽位。优先级决定槽位内的顺序。`scene` 可将可用范围限定为一个逻辑场景。

## 清单字段与模组 ID

使用固定的小写 `snake_case` 模组 `id`。例如 `dialog_base` 是引擎，`cooking` 是游戏机制，`cthangover_game` 是游戏内容，`cthangover_murakami` 是剧情章节，`town_pack` 是资源包，`map_editor` 是工具。可启动的游戏由这些包组成合集。

```json
{
  "id": "example_mod",
  "name": "Example Mod",
  "version": "0.1.0",
  "depends": ["dialog_base>=0.1.0", "cthangover_game>=0.1.0"],
  "sources": ["src/**/*.cs"],
  "categories": ["gameplay", "RPG"]
}
```

| 字段 | 用途 |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `legacy_save_id` | 标识、显示名称、版本、作者和简介。`legacy_save_id` 映射旧存档槽 ID。 |
| `sources`, `gd_sources`, `references` | C# 和 GDScript 源文件模式及随附托管程序集引用。 |
| `depends`, `depends_native`, `conflicts_with` | 模组依赖、原生库模式和目录冲突提示。 |
| `test_sources`, `test_suites`, `fixture` | 测试专用 C# 文件、套件和夹具。 |
| `integrations` | 满足伙伴模组条件时装载的虚拟模组。 |
| `ui`, `main_menu` | 游戏内面板、覆盖层与主菜单条目。 |
| `categories` | 目录分组和筛选。 |

## 依赖与库

只写依赖 ID 时接受任何版本。`>=`、`<=`、`>`、`<` 按点分段比较，缺失段补零。`=` 比较完整版本，`^` 比较要求的前缀。末尾 `?` 允许依赖缺失。选中依赖时仍校验其版本。先加载依赖，再加载使用它的模组。`conflicts_with` 提供目录提示，加载器负责解析选中的模组。

`depends_native` 指定原生 `.dll`、`.so` 或 `.dylib`。加载器将当前平台文件解包到 `user://mod_cache/native/` 并安装 P/Invoke 解析器。也可以把预编译 .NET 程序集放在 `dll/`。启动流程在编译 `sources` 前加载它们，然后正常注册。源代码引用随附的托管库时使用 `references`。

## 目录分类

`categories` 是字符串数组。客户端去除首尾空白与空值，按不区分大小写的方式合并重复项，保留首次拼写和顺序。第一项是主分类。空数组显示为 `other`。筛选器显示已安装模组与目录中的分类。

编辑器支持自由命名和选择主分类。保存分类会修改开发目录的本地清单。已安装包和压缩包的分类只读。用 `locale/` 中的 `mod_category/<名称>` 翻译分类。系统也会尝试小写键，缺少翻译时显示作者的拼写。

分类字段格式错误时，清单会被拒绝或目录条目被跳过。Keyserver 输入限 32 个字符串，每个最多 64 个 Unicode 字符，不可含控制字符。

- [配置与清单](../configs/)
- [加载顺序](../load-order/)
- [界面封装](../wrappers/)
- [事件总线](../events/)
