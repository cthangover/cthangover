# 内核

`Core/` 中的 C# 内核负责启动流程、运行时编译、资源查找、场景和事件基础设施、持久化、应用设置和诊断。集合决定可启动的游戏及其入口场景。内核提供 API，供玩法程序集注册自身的系统。

| 指南 | 内容 |
|---|---|
| [启动参数](launch-arguments.md) | 类型化参数、启动时快照和运行时覆盖 |
| [DebugHost](debug-host.md) | 本地命令传输、诊断和命令结果 |
| [内存与缓存](memory.md) | 可观察集合、缓存限制和内存查询 |
| [显示设置](display-settings.md) | 默认、已保存及当前的显示设置，包括 3D 渲染缩放 |
| [资源发现](/docs/resources/) | 扫描器、加载器、文件提供器和来源优先级 |
| [安装默认设置](/docs/mods/configs/game_config)与[内核配置](/docs/mods/configs/mod_config) | 安装级别的两个 JSON 文件 |

## 构建与运行

从仓库根目录使用 **Godot 4.6.3 .NET** 和 **.NET SDK 10.0.201** 或更新的 .NET 10 稳定功能带。内核目标框架为 `net10.0`。导出桌面版本还需要匹配的 Godot .NET 模板。

```shell
dotnet build Cthangover.csproj
godot --path .
```

`Cthangover.csproj` 编译 `Core/**/*.cs`。启动时，Roslyn 编译选中的玩法程序集，并在可用时运行 Godot 源代码生成器。发布版本包含 CLR 10.0.15、.NET 引用包、内核引用程序集及其验证凭据，以及 Godot 源代码生成器。借助随附的引用包，运行时编译器可以在未安装 SDK 的机器上工作。

## 启动和重载

1. `ModBootPipeline.PreparePaths` 在 Godot 线程上解析资源根目录和运行时路径。
2. `DiscoverAndCompile` 扫描根目录，筛选候选项，解析依赖并准备程序集。启动器在工作线程上执行此步骤。
3. `FinalizeGodotInit` 在 Godot 线程上注册程序集、加载资源并调用初始化程序。启动达到 `Ready` 后，会检查是否启用用于重载的文件监视，并安装 DebugHost。

程序集加载到可回收的上下文中。重载改变选中的模组集时，内核先注销受影响的程序集及其注册内容，然后释放上下文。编译器诊断见 `MODS_COMPILE`，发现或清单错误见 `MODS_REGISTRY`。

## 编译缓存

`config/mod_config.json` 中的 `use_assembly_cache` 允许在多次启动之间复用程序集。运行时会根据已加载的内核和构建凭据验证内核引用程序集。只修改内核实现时，可以继续使用兼容产物。引用程序集变更会使相应产物失效。元数据缺失或过期时，使用已加载内核的模块版本 ID，因此内核二进制变化时缓存也会失效。源码、依赖和编译器输入同样影响复用。
