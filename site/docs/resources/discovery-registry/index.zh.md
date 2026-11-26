# 发现注册表 — `ModDiscoveryRegistry`

注册表通过反射查找 `IModScanner` 和 `IModLoader` 的具体实现。`Initialize()` 扫描初始化时可用的程序集，可以多次调用。后续加载的程序集通过 `RegisterAssembly(assembly)` 注册，卸载时通过 `UnregisterAssembly(assembly)` 移除。

| API | 行为 |
| --- | --- |
| `Scanners`, `Loaders` | 按注册顺序返回线程安全的快照 |
| `FindScanner(url)`, `FindLoader(url)` | 按注册顺序的逆序遍历对应快照。返回 `IsCanProvide` 接受 URL 的第一个策略，或者返回 `null` |
| `RegisterAssembly(assembly)` | 发现指定程序集中的扫描器和加载器 |
| `UnregisterAssembly(assembly)` | 移除由该程序集提供的策略 |

## 启动期间的查找

`ModBootPipeline.PreparePaths` 从各扫描器收集根目录并保存提供该目录的扫描器。启动时使用相应扫描器扫描其根目录，再为每个条目调用 `FindLoader`。之后注册的策略会参与后续查找。启动所用根目录列表在准备路径时生成。

加载器顺序决定如何打开单个条目。来源优先级和版本则决定哪个候选项使用重复的 ID。选择规则见[资源](/docs/resources/)。
