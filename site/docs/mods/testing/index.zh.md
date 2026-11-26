# 启动、测试与诊断工具

使用 Godot 4.6.3 .NET 和 .NET SDK 10.0.201 或更新的稳定 .NET 10 功能带。`dotnet build Cthangover.csproj` 构建内核。`mods/` 中的模组由 Roslyn 在运行时编译，也要检查运行时编译日志。

## 选择游戏或场景

在 Godot 参数分隔符 `--` 后传入用户参数。

```text
godot --path . -- --game=novel_template --new
godot --path . -- --game=rpg_plus --load=slot_1
godot --path . -- --game=junior_reaper_paper_grief --new
godot --path . -- --game=rpg_plus --new --with-mods=rpg_object_editor --studio
```

| 参数 | 作用 |
| --- | --- |
| `--game=<collection_id>` | 加载合集并进入游戏。 |
| `--new`, `--load=<slot>` | 开始新游戏或读取指定槽位。默认为新游戏。 |
| `--with-mods=a,b` | 仅本次运行附加指定模组和必需依赖。 |
| `--all-mods` | 加载所有常规已安装模组，排除测试夹具和未启用的测试套件。 |
| `--frontend` | 加载启动器模组，显式指定游戏或加载全部模组时除外。 |
| `--scene=<logical_id>` | 启动后进入已注册的逻辑场景。未知 ID 记入错误日志并保留普通启动行为。 |
| `--tile-renderer=topdown` / `isometric` | 覆盖合集的瓦片渲染器。 |
| `--studio` | 可用时打开剧本工作室。 |
| `--hot-reload`, `--no-hot-reload` | 覆盖默认文件监视策略。 |
| `--wait-for-debugger` | 启动前显示附加调试器对话框。 |

选择顺序为 `--all-mods`、`--game=`、`--frontend`，之后是 `--scene=`、`--itest=`、`--run-tests` 等开发参数触发的全模组加载。没有这些参数时只加载启动器。若要指定原生场景，请将 `.tscn` 作为 Godot 的位置参数传入。

## 统一测试运行器

```text
dotnet run --project tests/Cthangover.TestRunner -- --list
dotnet run --project tests/Cthangover.TestRunner -- --test unit --filter <VSTest-expression>
dotnet run --project tests/Cthangover.TestRunner -- --mod <id> --filter <pattern>
dotnet run --project tests/Cthangover.TestRunner -- --test resource_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test locale_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test coverage
```

未指定选择器时运行 `tests/tests.manifest.json` 中的默认套件。`requiresExplicitSelection: true` 的条目必须指定准确的测试 ID。`--no-build` 检查现有构建产物。报告与运行日志位于 `tests/artifacts/runs/<run-id>/`。退出码 0 表示检查通过。

xUnit 测试位于 `tests/Cthangover.Tests`。`test_sources` 定义的模组测试会编译到独立程序集，可用 `--run-tests [--mod=<id>]` 直接运行。`test_suites` 中的图形套件在匹配启用前缀或指定 `--with-test-suites` 时挂载为 `<host>__<suite>`。使用 `tests/fixtures/mods/` 的夹具时传入 `--test-fixtures` 和 `--with-mods=<id>`。窗口测试需要实际渲染器和显示环境。

在共享 `/workspace` 环境中，通过 `hostserver/client.py action` 在 Windows 主机上运行完整套件和重任务。提供 `--description-ru`，用 `action-status <id> --wait` 等待，并检查退出码和日志。容器内只运行一个指定测试或组件。参见 `/workspace/AGENTS.md` 和 `/workspace/hostserver/README.md`。

## 自动游玩与捕获

`--choices=0,1 --timeout=30` 启用 `dialog_base__autoplay`，推进对话并按索引选答案。对持续有活动的大厅游戏，`--dialogs=N` 在完成 N 段对话后退出。请检查 `[TEST_RESULT]`、错误和编译日志。

在启动游戏时传入 `--itest=doc_shots --doc-steps=<file> --shots=<directory>` 来启用 `dialog_base__doc_shots`。它可以切换场景、操作面板、发送输入和保存实际帧。`cthangover_game__site_shots` 与 `site/make-shots.ps1` 用来制作站点截图。原始捕获和分析文件放在模组仓库之外。

## 校验器与图谱

`validator` 检查数据和剧本引用、模式、条件及未知参数。`resource_atlas` 检查缺少传递依赖的资源、冲突提供者和无依赖的补丁，也扫描地图事件脚本和传送链接。缺失资源提供者会产生警告。

`locale_atlas` 将字符串声明与使用位置对应起来。未声明键、无效文本或编码及矛盾声明都是错误。缺少翻译时会警告并使用备用文本。本地化编辑器读取扫描结果并写入拥有该资源的模组。

直接使用 `--resource-atlas` 或 `--locale-atlas` 会生成报告并退出。用 `--with-test-suites` 将未启用的测试资源纳入检查。

## 截图颜色

保持常用渲染器及 `rendering/viewport/hdr_2d=true`。用 `Cthangover.Mods.Interface.View.ViewportCapture.SavePng(viewport, path)` 或 `Take(viewport)` 捕获，并释放 `Take` 返回的图像。对于 RenderingDevice 的 HDR 2D，辅助方法在量化为 8 位前将线性 RGB 转为 sRGB。Compatibility 已返回编码颜色时跳过转换。单独调用 `Convert(Rgba8)` 不会完成转换。批量捕获前先检查一帧。
