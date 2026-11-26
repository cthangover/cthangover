![cthangover 徽标](/img/logo.png)

# 文档

这里收录内核与模组开发指南、代码示例和配置参考。

## 内核

`Core/` 中的 C# 内核启动游戏、在运行时编译程序集、解析资源并提供场景、存档、事件和界面基础设施。它基于 Godot 4.6.3 .NET 和 .NET 10。集合提供选定的玩法系统和入口场景。

| 主题 | 内容 |
| --- | --- |
| [内核概览](core/) | 构建、启动、重载和编译缓存 |
| [启动参数](core/launch-arguments.md) | 类型化参数和生效值 |
| [DebugHost](core/debug-host.md) | 本地命令传输、诊断与结果 |
| [内存与缓存](core/memory.md) | 可观察存储和堆指标 |
| [显示设置](core/display-settings.md) | 显示配置和 3D 渲染缩放 |
| [资源发现](resources/) | 扫描器、加载器和文件提供器 |

## 引擎模组与游戏

游戏从引擎模组（`*_base`）中选择部件，包括 2D 外壳 `shell2d_base`、对话与剧本 DSL `dialog_base`、角色、物品、任务、技能、世界地图、时间与光照、采用 `card_battle` 或 `ff_battle` 的回合制战斗、格子世界 `rpg`、界面和主菜单。

游戏是包含自身内容和选定玩法的[集合](mods/collections/)。启动器可以在同一进程中切换游戏集合。下表列出四个示例。

| 游戏 | 内容模组 | 玩法 |
| --- | --- | --- |
| `cthangover` | `cthangover_game`, `cthangover_murakami` | 包含角色、任务、物品、烹饪和回合制战斗的视觉小说 |
| `rpg_plus` | `rpg_plus_game`, `village_pack`, `classic_rpg_pack` | RPG Maker 风格的游戏。在序章选择职业，用 WASD 移动、用 E/F 交互。还包含[属性、检定和装备](mods/stats/)、公式技能、地图编辑器和[数据编辑器](mods/schemas/) |
| `junior_reaper_paper_grief` | `junior_reaper_paper_grief` | 等距视角调查，室内用鼠标操作，有地图事件和并行的 NPC 对话 |
| `novel_template` | `my_novel_game`, `town_pack` | 可游玩的短篇视觉小说，可作为新故事的起点 |

| 层 | 位置 | 职责 |
| --- | --- | --- |
| 内核 | `Core/` | 管理模组、数据、场景、存档、事件和界面的通用服务 |
| 引擎模组 | `mods/<subject>_base` 与玩法模块 | 游戏外壳、对话、角色、战斗、格子世界和菜单 |
| 游戏 | `collections/<game>` | 一款游戏的玩法集合和入口场景 |
| 内容模组 | `mods/<game>_game`、`mods/<theme>_pack` | 场景、地图、剧本、角色、美术和文本 |

内核为各种类型的游戏提供通用服务。模组若需要另一个模组，请在 `depends` 中声明。见[模组清单](mods/configs/)。

## 模组资源与数据

| 主题 | 内容 |
| --- | --- |
| [头像](mods/avatars/) | 对话立绘与 [PNG 分层头像](mods/avatars/layers.md) |
| [背景](mods/backgrounds/) | 场景背景图和深度图 |
| [角色](mods/characters/) | 角色 JSON 定义与属性 |
| [交互对象](mods/interactives/) | 场景中的点击区域及动作 |
| [物品](mods/items/) | 消耗品、材料和配方 |
| [属性补丁](mods/patches/) | 通过补丁扩展其他模组的实体 |
| [技能](mods/skills/) | 技能卡牌系统 |
| [音效](mods/sounds/) | 音效定义 |
| [着色器](mods/shaders/) | 自定义着色效果 |

## 模组配置

| 主题 | 内容 |
| --- | --- |
| [模组清单](mods/configs/) | `manifest.json` 参考 |
| [游戏配置](mods/configs/game_config) | 默认游戏设置 |
| [模组配置](mods/configs/mod_config) | 缓存和文件查找 |
| [目录与网络](mods/catalog/) | 在线模组目录架构、合并和导出 |
| [集合](mods/collections/) | 游戏、工具集、玩法和依赖关系 |

## 剧本与 DSL

| 主题 | 内容 |
| --- | --- |
| [场景](mods/scenes/) | 场景定义和生命周期 |
| [运行时 TSCN 场景](mods/scenes/tscn-runtime/) | 运行时从模组加载 Godot `.tscn` 文件 |
| [剧本](mods/scenes/scenarios/) | `.scenario` 格式和元数据 |
| [剧本动作](mods/scenes/scenarios/actions/) | `action` 命令参考 |
| [DSL 命令](mods/scenes/scenarios/dsl/) | 内置与模组提供的命令 |
| [条件](mods/scenes/scenarios/dsl/conditions/) | 标记、任务和可选玩法共用的条件语言 |
| [表达式](mods/scenes/scenarios/expressions.md) | 数值赋值、随机函数和严格的对话变量 |
| [背景剧本](mods/scenes/scenarios/background.md) | 并行 NPC 对话、空间条件、触发反应、补丁和调试 |

## 玩法系统

| 主题 | 内容 |
| --- | --- |
| [RPG 世界](mods/rpg/) | 地图、物体、放置、投影、同伴和可选战斗 |
| [地图事件](mods/rpg/events.md) | 隐形交互区域、内联剧本和局部标记 |
| [属性和装备](mods/stats/) | 职业、检定、装备、公式和角色面板 |
| [制作](mods/crafting/) | 工作台、配方和材料交换 |
| [交易](mods/trading/) | 商店、货币、购买与出售 |
| [特效](mods/effects/) | 场景特效、环境发射器和地图遮罩 |
| [战斗](mods/battle/) | 战斗系统架构和自定义战斗模组 |
| [任务](mods/quests/) | 任务定义及进度 |
| [状态效果](mods/status_effects/) | 增益、减益和眩晕 |
| [时间](mods/time/) | 游戏时钟、昼夜和光照 |
| [地图与旅行区域](mods/map/) | 世界地图、旅行区域、命令和编辑器 |
| [招募](mods/recruiting/) | 让角色加入玩家队伍 |
| [存档](mods/save/) | 数据模型与保存和加载 |
| [模组设置](mods/settings/) | 游戏中各模组的设置 |

## 音频

| 主题 | 内容 |
| --- | --- |
| [音乐和播放列表](mods/musics/) | 背景音乐与列表配置 |
| [播放列表格式](mods/musics/playlists/) | JSON 架构 |

## 模组开发

| 主题 | 内容 |
| --- | --- |
| [启动与测试](mods/testing/) | 选择游戏、开发选项、测试和诊断图谱 |
| [集成与重载](mods/src/integrations.md) | 条件式模组集成和程序集处理 |
| [随附模块](mods/modules/) | 子系统、玩法、工具和内容 |
| [C# 源代码](mods/src/) | Roslyn 编译和接口 |
| [模组中的 GDScript](mods/src/gdscript/) | 动作、条件、战斗、物品和生命周期 |
| [开发者工具](mods/editor_tools/) | 自定义编辑窗口和工具栏 |
| [本地化](mods/locale/) | 语言资源 |
| [界面模板](mods/wrappers/) | 界面包装模板系统 |
| [场景事件](mods/metadata/) | 声明式 `[SceneEvent]` 特性 |
| [ZIP 分发](mods/zip/) | 模组打包与发布 |

## 模组来源

| 主题 | 内容 |
| --- | --- |
| [资源概览](resources/) | 扫描器 → 加载器 → 文件提供器 |
| [文件提供器](resources/providers/) | 目录和压缩包的 `IModFileProvider` 接口 |
| [扫描器](resources/scanners/) | 用户目录、游戏目录和其他来源的 `IModScanner` 接口 |
| [加载器](resources/loaders/) | 目录、ZIP 和 7z 的 `IModLoader` 接口 |
| [发现注册表](resources/discovery-registry/) | `ModDiscoveryRegistry` 中的注册及逆序查找 |
