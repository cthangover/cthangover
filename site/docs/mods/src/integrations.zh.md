# 集成、程序集使用方与重载

## 条件式集成

只有所有者和声明的伙伴模组都存在时，集成才加入活动模组集。伙伴由游戏集合选择。下面是所有者的声明示例。

```json
{"integrations": [{"id": "battles", "with": ["turn_battle_base"]}]}
```

`integrations/battles/manifest.json` 及其代码和数据形成虚拟模组 `<host>__battles`。可选的 `path` 用于更改目录。虚拟模组隐式依赖所有者和伙伴，清单可以补充依赖。玩家无需单独启用。启动及进程内切换游戏时都会重新计算集成。

`rpg__battles` 为 RPG 世界添加回合制战斗和随机遭遇。`turn_battle_base__quests` 让战斗结果影响任务。RPG 地图可以独立于战斗系统使用，战斗也可独立于任务。测试套件由单独的 `test_suites` 机制管理。

集成可提供代码或条件数据，供所有者和伙伴模组加载时使用。存档数据由管理该数据的模组持有。

## 发现扩展

`ModAssemblyLoader.RegisterAssembly(assembly, modId)` 将已加载程序集交给 `AssemblyConsumerRegistry`。内核使用方注册动作、初始化器、存档、设置、发现策略、工具、场景事件、TSCN 构建器和资源解析器。模组可声明 `ModTypeConsumer<T>` 的公开无参子类，提供唯一的 `Id` 及 `Add`、`Remove` 方法。

使用方会收到已有程序集（包括自身）和后来注册程序集中的实现。卸载时，只对该程序集的实现调用 `Remove`。注册表应释放这些实例和引用。静态列表保留旧实例会阻止程序集回收。表达式策略、头像渲染器工厂和环境发射器采用此机制。

命名空间是 `Cthangover.Core.Mods.Consumers`，源代码位于 `Core/Mods/Consumers/`。新注册表可通过公共接口声明自己的使用方。其他编译约定见 [C# 源代码](index.md)。

## 热重载

从 Godot 编辑器运行时，默认监视文件，自动化测试和图谱运行除外。导出版本可在 `--` 后指定 `--hot-reload`。`--no-hot-reload` 优先。

监视器跟踪源码、清单、数据、场景、本地化和资源，跳过构建目录、编辑器内部文件及临时文件。修改后会出现重载按钮。点击它或按 `Ctrl+Shift+R` 开始。引擎先准备并编译候选集合。若编译失败，旧版本继续运行并报告错误。成功后卸载和注册变更，刷新数据解析器并发布重载事件。

卸载时应取消订阅，释放界面与原生资源，移除回调和旧实例。Godot 节点、头像适配器及发射器的生命周期由各自所有者负责。进程内切换游戏使用同一生命周期。请测试首次启动与多次切换。

实现见 `Core/Mods/HotReload/`、`Core/Mods/Pipeline/ModSetReloader.cs` 和 `Core/Mods/ModIntegrations.cs`。`hot_reload` 和 `resettables` 覆盖编译失败及重复切换。
