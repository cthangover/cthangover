# 随附模组及参考文档

表中列出公开目录的顶层模组。合集启用选定模组及其依赖。安装后，可将模组加入合集。

在“模组与合集”的文档标签页中，可以查看模组提供的 `docs/<language>.md`。最后一列链接到站内相关文档。

| 模组 | 用途 | 参考 |
|---|---|---|
| `audio_base` | 音频引擎：场景音乐、音效和环境音走各自独立、音量分开的总线，音乐播放器跟随当前场景。 | [指南](../musics/) |
| `avatar_base` | 使用命名预设控制可复用的头像，独立于具体的渲染技术。 | [指南](../avatars/layers.md) |
| `avatar_layers` | 将多层 PNG 图像合成为头像，并通过预设控制显示。 | [指南](../avatars/layers.md) |
| `battle_formulas` | 以数据书写的战斗技能：基于双方属性的伤害与治疗公式、资源消耗、穿透护盾和眩晕——无需代码，同一技能可在任何战斗核心中使用。 | [指南](../stats/) |
| `card_battle` | 以卡牌进行的战斗系统：选中角色卡，再把它的动作卡拖到目标上。基于 Turn Battle Base 构建；Cthangover 的战斗。 | [指南](../battle/) |
| `catalog_export` | 导出目录条目 | [指南](../editor_tools/) |
| `characters_base` | 角色引擎：拥有战斗属性与行动卡的英雄、同伴和敌人，角色行动面板，以及对话肖像。 | [指南](../characters/) |
| `characters_editor` | 在游戏运行时编辑模组的角色：各语言的名称、立绘、RPG 行走图、战斗数值和行动。保存后立刻反映到运行中的游戏。 | [指南](../editor_tools/) |
| `classic_rpg_pack` | 以数据形式提供的现成经典奇幻规则：六项属性、三个职业、装备栏位、装备和四个公式技能。RPG Plus 就构建于其上。 | [指南](../stats/) |
| `cooking` | Cthangover 的厨房：学习配方、在 home_kitchen 工作台烹饪，并留意队伍的口粮还剩多少。 | [指南](../items/) |
| `crafting` | 把材料变成物品的工作台站点：站点和配方都是纯数据，任何剧本用一条命令就能打开站点。 | [指南](../crafting/) |
| `cthangover_game` | Cthangover 的剧情内容：场景、剧本、角色、物品、任务，以及马劳那个糟透夜晚的世界地图。具体的机器都在引擎模组里。 | [指南](../collections/) |
| `cthangover_murakami` | Cthangover 的一条剧情线：跟随在镇上潜行的野兽，与村上相遇——包含剧本、她的角色和表情、日志任务以及战斗。 | [指南](../collections/) |
| `debug_client` | 将 MCP 客户端连接到当前游戏会话，检查游戏状态并执行开发命令。 | [指南](../../core/debug-host.md) |
| `dialog_base` | 对话引擎：带肖像与选项的对话框，以及让合集中的每个游戏讲述自身故事的 .scenario 语言。 | [指南](../scenes/scenarios/) |
| `editor_tools` | 兼容工具包，安装场景、剧本、地图、交互、灯光、Godot 场景和目录导出工具。 | [指南](../editor_tools/) |
| `effects_base` | 场景特效与持续环境：可编辑的粒子配置和可扩展的落叶、萤火虫、雪、雨及尘埃发射器。 | [指南](../effects/) |
| `effects_editor` | 实时预览和编辑环境特效，并将其放置到地图上。 | [指南](../effects/) |
| `equipment` | 适用于任何有属性游戏的可穿戴装备：栏位以数据定义，物品凭自身 JSON 键成为装备，穿戴中的加成会即时体现在面板、战斗、检定和条件中。 | [指南](../stats/) |
| `exploration_base` | 在 2D 和 3D 地图之间共享已探索的格子，由各视图负责可见性计算和绘制。 | [指南](../rpg/) |
| `expressions_base` | 通用数值表达式，支持模组扩展函数与运算符。 | [指南](../scenes/scenarios/expressions.md) |
| `ff_battle` | 经典主机 RPG 风格的战斗系统：队伍、敌人和一个指令菜单——Attack、Items、Defend、Escape。RPG Plus 的战斗。 | [指南](../battle/) |
| `fog2d_base` | 计算受墙壁阻挡的视野，并记录已探索的地形。 | [指南](../rpg/) |
| `fog2d_editor` | 通过表单和画笔编辑视野、不透明度和初始探索区域。 | [指南](../editor_tools/) |
| `interactive_base` | 为图像场景提供可点击对象：叠在背景之上的独立图片、鼠标悬停时的微光，以及点击即可启动的剧本。 | [指南](../interactives/) |
| `interactive_editor` | 交互编辑器 | [指南](../editor_tools/) |
| `items_base` | 物品与背包：物品的定义、背包面板、存档保存的内容，以及发放、移除和检查物品的剧本命令。 | [指南](../items/) |
| `items_editor` | 在游戏运行时编辑模组的物品：各语言的名称和描述、价格、图片、类型和使用动作。保存后游戏立刻显示变化。 | [指南](../editor_tools/) |
| `junior_reaper_paper_grief` | 初级复苏经理的调查：勘查磨坊、重置世界，查明守卫反复死亡的原因。 | [指南](../collections/) |
| `light_editor` | 光照编辑器 | [指南](../time/) |
| `live2d_base` | 面向 C# 的 Live2D Cubism 运行时：会呼吸、会眨眼、带物理运动的绘制角色，播放美术做好的动作与表情。 | [指南](../scenes/scenarios/actions/catalog.md) |
| `locale_atlas` | 映射每个模组的每一个翻译键：每种语言声明了什么、键在哪里被使用，以及哪里出了问题——缺失、为空、未声明或重复的键和编码问题。 | [指南](../locale/) |
| `locale_editor` | 翻译窗口：列出某种语言缺少的所有文本，输入后保存到模组的本地化文件中。 | [指南](../locale/) |
| `map2d_base` | 使用预制地形地图显示已探索区域、玩家朝向和标记。 | [指南](../scenes/) |
| `map2d_editor` | 通过表单编辑预制地图图层、命名地点和探索区域。 | [指南](../editor_tools/) |
| `map_base` | 世界地图引擎：一幅全屏的世界图景，上面有可以往来的地点；剧本会随剧情推进打开、关闭、隐藏或显示它们。 | [指南](../map/) |
| `map_battle` | 在当前 2D 地图上直接进行回合制战斗。 | [指南](../battle/) |
| `map_battle_editor` | 设置 2D 回合制战斗的参与者、格子和技能，并进行可还原的测试。 | [指南](../editor_tools/) |
| `map_editor` | 地图编辑器 | [指南](../map/) |
| `menu_base` | 主菜单：开始或继续游戏、选择已安装的游戏、读取存档，以及更改语言、声音和显示设置。 | [指南](../collections/) |
| `mod_manager` | 模组与合集屏幕：装了什么、每个模组做什么、从在线目录安装和更新，以及每款现成游戏由哪些模组构成。 | [指南](../collections/) |
| `music_pack` | 适用于任何游戏的共享音乐：22 首曲目，附探索、战斗和主菜单播放列表；游戏可以覆盖播放列表，同时保留曲目名。 | [指南](../musics/) |
| `my_novel_game` | 小说模板的内容：傍晚的小镇、一家酒吧和一处住宅，由选项相连。复制它、改个名，就从这三个地点生长出你自己的故事。 | [指南](../collections/) |
| `npc_barks_base` | 支持并行运行的背景剧本、头顶对话气泡，以及 NPC 对听到的话作出的反应。 | [指南](../scenes/scenarios/background.md) |
| `perf_overlay` | 显示帧耗时、资源计数和当前测试的诊断信息。 | [指南](../testing/) |
| `quests_base` | 任务引擎：由剧本开启、推进并完成的分步任务，以及展示它们的日志面板。 | [指南](../quests/) |
| `recruiting` | 被击败的敌人可以在胜利后被俘获，之后在玩家一方作战；等待在招募名单里时，它们按自己的规则生活。 | [指南](../recruiting/) |
| `resource_atlas` | 描绘哪个模组在用谁的资源，以及每条关联是否都有 depends 支撑——它会抓出未声明的依赖，以及任何 depends 顺序都定不出胜负的重复提供者。 | [指南](../testing/) |
| `rpg` | RPG Maker 风格、可以行走的图块世界：WASD 网格移动，E/F 触发事件，传送，随机遇敌；地图就是游戏的普通场景。 | [指南](../rpg/) |
| `rpg_editor` | 在游戏运行时编辑 rpg 引擎的 RPG 地图：按形状分类的调色板、两种投影下的地图、摆放物（他人的以补丁形式）、碰撞、出生点、传送链接和遭遇。保存后世界立即更新。 | [指南](../editor_tools/) |
| `rpg_object_editor` | 运行中编辑 RPG 对象（地面、墙、道具、角色）：按形状显示表单、图片、占地格、锚点、交互与继承。俯视与等距预览由游戏本身绘制。其他模组的对象以补丁形式写入你自己的模组。 | [指南](../editor_tools/) |
| `rpg_plus_game` | 一款完整的小型 RPG：选择职业的序章、村庄与森林之谜、制作、交易、沙漠和回合制战斗——只有数据和剧本。 | [指南](../collections/) |
| `scenario_editor` | 剧本编辑器 | [指南](../editor_tools/) |
| `scenario_studio` | 停靠在运行中游戏旁边的面板：暂停、单步并编辑正在播放的剧本，支持断点、带状态回滚的重启，以及写入模组或游戏专属层的实时修改。 | [指南](../editor_tools/) |
| `scenario_tools_base` | 共用的剧本文件、语法和图模型，不添加编辑器窗口。 | [指南](../editor_tools/) |
| `scene_builder` | 场景构建器 | [指南](../editor_tools/) |
| `scene_editor` | 场景编辑器 | [指南](../editor_tools/) |
| `schema_base` | 让每个模组以数据的形式描述自己的剧本动作、DSL 命令和数据字段；各工具依据这些描述构建表单、选择器和校验。 | [指南](../schemas/) |
| `schema_tools` | 「数据编辑器」窗口和命令面板：用表单编辑任何已描述的实体，并按各模组的模式拼出经过校验的剧本行。 | [指南](../schemas/) |
| `shell2d_base` | 每一款 2D 游戏都在其中绘制的框架：背景视口、工具栏、面板槽位和通知，由内容模组填充。 | [指南](../editor_tools/) |
| `skills_base` | 玩家的技能卡收藏：技能可以开启其他机制中的可能性、授予战斗行动卡，并汇入收藏效果。 | [指南](../skills/) |
| `stat_checks` | 一条剧本命令 check：掷角色属性加骰子对抗难度，让故事按成功或失败分支。 | [指南](../stats/) |
| `stats_base` | 适用于任何类型的属性引擎：属性、原型与特性皆为数据，派生数值的公式，角色面板、等级与消耗型属性——原样交给战斗。 | [指南](../stats/) |
| `tile_isometric_base` | 以一定角度绘制图块地图，呈 2:1 的菱形网格，让建筑和树木从地面里立起来。Tile Rendering 的两种视图之一。 | [指南](../rpg/) |
| `tile_render_base` | 图块地图背后的共享引擎：把准备好的地图描述变成画面；观看角度由其上的一个小型渲染器模组决定。 | [指南](../rpg/) |
| `tile_topdown_base` | 以经典 2D RPG 的风格，在方格网格上从正上方绘制图块地图。Tile Rendering 的两种视图之一；RPG Plus 使用的就是它。 | [指南](../rpg/) |
| `time_base` | 游戏内时钟与昼夜：场景随时间改变外观，灯与窗户为其照明，天黑后还有便携提灯帮忙。 | [指南](../time/) |
| `tools_base` | 编辑器共用的表单、文件、翻译和界面组件，不添加工具窗口。 | [指南](../editor_tools/) |
| `town_pack` | 为小镇故事准备的现成布景：城镇入口、住宅门厅和夜晚酒吧三张背景图，外加酒吧环境音。不含剧情。 | [指南](../collections/) |
| `trading` | 以数据形式存在的商店和双背包交易窗口：一边是商人的货物，另一边是玩家的背包，钱则是一种普通物品。 | [指南](../trading/) |
| `turn_battle_base` | 每场回合制战斗背后的平台：从剧本发起战斗、战斗场景、胜利与失败、经验和掉落——玩家怎么打，由独立的战斗系统决定。 | [指南](../battle/) |
| `ui_base` | 所有游戏共用的界面层：工具栏、游戏内菜单、存档指示器、通知，以及面板、按钮和列表的统一外观。 | [指南](../editor_tools/) |
| `validator` | 不运行游戏即可检查每个模组：断裂的引用、未知的剧本命令、错误的参数、缺失的依赖——每次启动游戏都生成报告。 | [指南](../testing/) |
| `village_pack` | 可复用 RPG 物件与独立图片：地表、植被、建筑、室内、容器、行走精灵、战斗美术、雪地敌人及可编辑氛围配置。 | [指南](../rpg/) |

## 游戏与工具集

下列合集在 `collections/<id>/collection.json` 中声明了 `kind: game`。

- `aquatic_demo`
- `cthangover`
- `gloom_demo`
- `junior_reaper_paper_grief`
- `nature_biomes_demo`
- `nature_demo`
- `novel_template`
- `ognishchanin`
- `rpg_plus`

`frontend` 提供主菜单，`dev_tools` 组合创作工具。无源代码的兼容包 `editor_tools` 组合七种工具，合集也可单独选择。`tools_base` 提供公共界面和文件服务，`scenario_tools_base` 添加脚本文件与图模型。

`rpg__battles` 和 `turn_battle_base__quests` 是在所需模组存在时装载的集成。`test_defaults_and_patches` 和 `test_integrations` 等测试夹具位于 `tests/fixtures/mods/`，需要显式启动测试。

- [合集](../collections/)
- [集成](../src/integrations.md)
- [测试](../testing/)
