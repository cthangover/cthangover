# 扫描器 — `IModScanner`

扫描器确定模组来源的根目录并枚举候选项。`IModScanner` 扩展了 `IModDiscoveryProvider`，后者提供用于诊断的 `Name` 和用于检查是否可用的 `IsCanProvide(url)`。

```csharp
public interface IModScanner : IModDiscoveryProvider
{
    IEnumerable<ModSourceRoot> GetRoots();
    IEnumerable<DiscoveredModEntry> Discover(string rootUrl);
}
```

`ModSourceRoot` 包含 `Url` 和 `Priority`。`DiscoveredModEntry` 中的 `Url` 会传给加载器，`EntryName` 可用于诊断和确定备用 ID。

## 内置扫描器

| 扫描器 | 运行时根目录 | 优先级 |
|---|---|---|
| `UserDataModScanner` | `user://mods/` 的绝对路径 | 0 |
| `GameDirModScanner` | 项目中或导出游戏旁的 `mods/`，以及存在时的 `mods_private/` | 1 |

运行时，如果存在测试执行上下文或启动时指定了 `--test-fixtures`，`GameDirModScanner` 还会添加已有的 `tests/fixtures/mods/` 目录，优先级为 1。

在 Godot 外，游戏目录扫描器返回优先级为 0 的相对路径，用户目录扫描器原样返回 `user://mods/`。可用性检查需要实际存在的目录。

## 运行时机

`ModBootPipeline.PreparePaths` 在 Godot 线程上收集所有已注册扫描器提供的根目录。随后 `DiscoverAndCompile` 检查 `IsCanProvide`，并对每个可用根目录调用相应扫描器的 `Discover`。目录扫描器只枚举直接子项。发现流程跳过隐藏条目，将剩余 URL 交给[加载器注册表](../discovery-registry/)。如果工具需要在启动流程之外获取可用根目录，可以调用 `ModRoots.ResolveModsRoots()`。
