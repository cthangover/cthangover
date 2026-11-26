# 模组清单 — manifest.json

每个模组根目录都需要 `manifest.json`。清单定义标识、依赖、源码、测试、集成和入口。玩家可以在游戏合集中选择模组，或用 `--with-mods=my_first_mod` 为单次运行启用。无代码模组也可以从约定目录发现资源。

## 最小模组

将示例保存为 `mods/my_first_mod/manifest.json`。

```json
{
  "id": "my_first_mod",
  "name": "My First Mod",
  "version": "0.1.0"
}
```

## 字段参考

| 字段 | 含义 |
| --- | --- |
| `id` | 依赖和目录使用的稳定 ID。省略时采用文件夹或归档名称。 |
| `name`, `author`, `description` | 显示名称、作者和说明。参见[本地化](../locale/)中的目录键。 |
| `version` | 用于版本比较、存档兼容和重名候选选择的发行版本。 |
| `legacy_save_id` | 模组改名时的旧存档归属 ID。参见[存档兼容性](../save/versioning.md)。 |
| `categories` | 分类字符串数组，首项为主分类。去掉首尾空格并按不区分大小写去重，保留首次出现的拼写。空列表表示 `other`。翻译键为 `mod_category/<name>`。参见[目录](../catalog/)。 |
| `sources` | 用于 Roslyn 编译的 C# 源码模式。 |
| `gd_sources` | Godot 的 GDScript 模式。参见[模组中的 GDScript](../src/gdscript/)。 |
| `references` | 托管 DLL 引用，例如 `lib/*.dll`。运行时编译和生成的 IDE 项目都会使用。旧 `dll/` 目录仍自动包含。 |
| `depends_native` | `ModNativeLoader` 使用的原生共享库模式（`.dll`、`.so`、`.dylib`）。 |
| `depends` | 按 ID 指定依赖，可含版本比较和 `?` 后缀。参见[加载顺序](../load-order/)。 |
| `conflicts_with` | 详情和目录中显示的不兼容 ID。运行时不会据此阻止加载。 |
| `ui` | 外壳槽位中的面板或覆盖层。参见[界面包装器](../wrappers/)。 |
| `main_menu` | 启动菜单中打开模组场景的按钮，由 `MenuRegistry` 收集。 |
| `integrations` | 条件集成，包含 `id`、`with` 和可选 `path`。参见[集成](../src/integrations.md)。 |
| `test_sources` | 模组测试模式中单独编译的 C# 测试源码。 |
| `test_suites` | 按需启用的虚拟测试模组。条目包含 `id`、可选 `path` 和 `activate` 前缀。 |
| `fixture` | 测试夹具需要显式启用，例如 `--with-mods=<id>`。参见[测试](../testing/)。 |

## 选择 C# 与 GDScript 源码

C# 编译器递归遍历目录。`src/*.cs` 和 `src/**/*.cs` 都包含子目录中的 `.cs`。如果配置的模式没有匹配项，则在模组的可见文件中搜索 `.cs`。将测试放在生产源码目录之外，并检查生产模式是否匹配。省略 `sources` 时不会启动编译。`scripts/*.gd` 也递归搜索。

## 依赖与场景事件

内核按依赖排序已选模组。`ui_base>=0.1.0` 要求该版本或更新版本。`stats_base?` 是可选依赖。C# 编译可见已声明的直接和传递依赖。循环无效。`cthangover_game` 是内容模组，在选中或被依赖时加载。

用 `.scenario` 头部或带 `[SceneEvent]` 的 C# 类定义场景事件。可通过[事件总线](../events/)订阅全局出入事件。要附加界面，在 `ui` 条目中设置 `scene` 和 `slot`。参见[场景](../scenes/)、[剧本](../scenes/scenarios/)和[场景事件元数据](../metadata/)。

## Cooking 示例

以下 `mods/cooking/manifest.json` 片段在 `home_kitchen` 配置两个覆盖层。料理台只创建一次，初始隐藏。口粮面板进入场景时创建并立刻显示。

```json
{
  "id": "cooking",
  "depends": [
    "cthangover_game>=0.1.0",
    "ui_base>=0.1.0",
    "items_base>=0.1.0",
    "time_base>=0.1.0",
    "crafting>=0.1.0"
  ],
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

## 测试套件

在 `test_suites/<id>/` 或指定的 `path` 放置普通 `manifest.json`。匹配激活前缀或使用 `--with-test-suites` 时，套件以 `<host>__<id>` 挂载。它隐式依赖宿主，也可声明其他依赖。普通运行和 `--all-mods` 不包含测试驱动及专用资源。

例如，`interactive_base` 清单用 `--itest=interactives` 启用 `interactives` 套件。

```json
{
  "test_suites": [
    {
      "id": "interactives",
      "activate": [
        "--itest=interactives"
      ]
    }
  ]
}
```
