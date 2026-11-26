# 启动参数

将应用参数放在 Godot 的 `--` 分隔符之后。开关写作 `--key`，有值的参数写作 `--key=value`。包含空格的值用引号括起，使 shell 将每次参数出现视为一个参数。

```shell
godot --path . -- --game=my_game --new --log-file="logs/dev run.log"
```

| 参数 | 用途 |
|---|---|
| `--game=<id>`, `--new`, `--load=<slot>` | 选择集合，开始新游戏或载入存档槽 |
| `--with-mods=<id,id>`, `--all-mods` | 将指定 ID 加入选择，或加载所有普通的已安装模组 |
| `--scene=<name>`, `--frontend` | 跳转到逻辑场景，或保留启动器界面 |
| `--hot-reload`, `--no-hot-reload` | 开启或关闭文件监视。显式关闭优先 |
| `--development-control`, `--no-development-control`, `--allow-debug-scripts` | 控制 [DebugHost](debug-host.md) 的启动功能 |
| `--run-tests`, `--mod=<id>`, `--test-filter=<pattern>`, `--itest=<id,id>` | 选择自动化测试或集成测试套件。`--itest` 可以重复指定 |
| `--with-test-suites`, `--choices=<id,id>`, `--timeout=<seconds>` | 挂载测试套件、指定自动选择顺序或设定驱动超时 |
| `--test-fixtures` | 手动运行时将 `tests/fixtures/mods/` 加入来源。用 `--with-mods=<id>` 选择测试夹具 |
| `--resource-atlas`, `--locale-atlas`, `--atlas-out=<path>` | 生成资源或本地化报告 |
| `--log-file=<path>`, `--wait-for-debugger` | 覆盖日志路径，或在启动前提示连接调试器 |

## 在 C# 中读取参数

`GameLaunchArgs.Startup` 是引擎参数和用户参数的原始快照。`GameLaunchArgs.Current` 是当前生效的快照。`Get<T>()` 返回类型化参数或其默认值，`Contains<T>()` 检查有效参数是否存在，`GetAll<T>()` 按顺序读取重复的用户参数。对于 `--log-file`，用户参数优先于原生引擎参数。

```csharp
using Cthangover.Core.Games;
using Cthangover.Core.Games.LaunchParameters;

var launch = GameLaunchArgs.Current;
var extraMods = launch.Get<WithModsParameter>().Value;
var startFresh = launch.Contains<NewGameParameter>();
```

`Core/Games/LaunchParameters` 中的每个定义都有 `Key`、`Documentation` 和 `Format`。公开无参构造函数提供默认值。公开的 `string` 构造函数解析 `=` 后的值，开关无值时传入 `null`。参数类型决定值的形式和验证规则。`--all-mods` 这样的开关也是类型化参数。

## 读取和修改生效快照

`args.read` 返回启动时的引擎参数、用户参数，以及当前生效的用户参数。`args.catalog` 列出键、格式、所有者和启动时与生效的值。传入 `key` 可查询单个定义。`args.set` 接受 `arguments`，即新的完整用户参数数组，在替换当前快照前验证已知的参数值。要保留的参数需要一并传入。原始快照及引擎参数保持启动时的值。读取 `Current` 的使用方将在下一次读取时看到新值。仅在启动时检查的设置（例如允许脚本）仍需启动新进程。
