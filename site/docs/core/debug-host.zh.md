# DebugHost

`DebugHost` 将 JSON 命令交给运行中的游戏。命令在 Godot 线程上依次执行，即使场景树处于暂停状态。终端客户端和可选 MCP 适配器共用这个调度器。

## 连接终端或 MCP 客户端

启动时在 `--` 后传入 `--development-control`，或启用 `config/mod_config.json` 中的 `development_control`。每个进程有同一用户可访问的本地管道。`--no-development-control` 阻止外部连接。要发布发现文件，请给 `development_discovery` 指定如 `user://dev_host.json` 的路径。把示例 PID 换成 Godot 进程号。

```shell
godot --path . -- --development-control
python3 -B DebugClient/dev_control.py --pid 12345 status
```

使用 MCP 时，将 `debug_client` 加入当前合集，或在 `--` 后加 `--with-mods=debug_client`。在客户端用 Python 3 配置 `DebugClient/mcp_stdio.py` 的绝对路径。适配器与游戏需在同一系统和用户下运行。Linux 上共用 `TMPDIR`。多进程时加 `--pid`。

## 发现命令与跟踪请求

| 命令 | 用途 |
|---|---|
| `status`, `commands`, `describe` | 查看进程或列出命令契约。模组可增加命令。 |
| `diagnose`, `errors.pull` | 读取启动诊断和分页错误。将返回的 `next` 用作下次 `since`。 |
| `inspect`, `node.inspect` | 检查节点、资源及已注册状态。`node.inspect` 使用 `list_properties=true` 列出属性名和类型。 |
| `args.read`, `args.catalog`, `args.set` | 读取或更改生效的启动参数。 |
| `memory.stats`, `memory.inspect` | 读取已注册的内存指标和预览。 |
| `settings.read`, `settings.apply`, `settings.restore` | 读取、应用或恢复显示设置。 |
| `scene.switch`, `assets.refresh`, `mod.attach`, `mod.reload` | 切换场景、刷新资源、挂载或重载模组。 |
| `operation.status` | 用 `operation_id` 查询命令状态。 |

更改状态时传入 `operation_id` UUID。连接中断后，重试前用相同 UUID 查询 `operation.status`。`--connect-timeout` 只控制打开管道的时间。确认可能仅表示任务已进队列。通过结果或测试产物核实完成情况。`--pid PID raw -` 从标准输入读 JSON。另一种位置参数形式是 `PID -`。

## 检查运行中的场景

用 `inspect` 的 `area=node` 搭配 `query` 或 `type` 过滤查找节点路径。`node.set`、`node.tween`、`node.sine`、`node.motion.stop` 接收 `path` 和 `property`。3D 向量是 `[x, y, z]`。新动作覆盖同一属性的旧动作。正弦以当前值为中心，停止会固定当前值。用 `node.inspect` 检查结果。

| 命令 | 用途 |
|---|---|
| `node.set` | `property="scale"`, `value=[1.5,1.5,1.5]` |
| `node.tween` | `property="rotation_degrees"`, `value=[-15,40,0]`, `duration_s=6` |
| `node.sine` | `property="position"`, `amplitude=[0,0.2,0]`, `period_s=4` |
| `node.motion.stop` | `property="position"` |

在支持的 3D 场景中，F7 打开开发用自由相机。鼠标控制视角，WASD 飞行，空格/Ctrl 升降，Shift 加速，Alt 释放光标。F7 或 Esc 恢复原视角。

## 在一个进程内测量多个配置

加载 `perf_overlay` 后，用 `perf.configure` 重置采样，再用 `perf.read` 读取。临时修改显示时，关闭 `persist` 调用 `settings.apply` 并记录 `restore_id`，测量完调用 `settings.restore`。保持种子、路线、图形基线、预热和测量时段相同。冷启动需独立进程。在开发工作区完整运行 Windows 测试时，请遵循 hostserver 说明。

```powershell
$gamePid = 12345
py -3 -B DebugClient/dev_control.py --pid $gamePid --connect-timeout 45 status
@{ provider = 'perf_overlay'; command = 'perf.configure'; enabled = $true; overlay = $false; reset = $true; operation_id = [guid]::NewGuid().ToString() } |
    ConvertTo-Json -Compress | py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
'{"provider":"perf_overlay","command":"perf.read"}' |
    py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
```

例如，Ognishchanin 战斗测试通过 `ognishchanin_game__battle_profile` 提供 `battle.status` 和 `battle.profile`，可在一个 Godot 进程安排多个配置。比较报告中的 `process_id` 与 `scene_host_id`，确认复用进程及预期的场景重建。`result.scheduled` 是入队数量。首次实验出现起手攻击失败，所以结果无法用于比较碰撞表现。

<a id="repeated-location-preparation-after-editing-textures"></a>

## 刷新资源和替换工具

纹理文件有变动时，监视器会显示重载按钮，持续两分钟。点击按钮或按 `Ctrl+Shift+R` 应用更改。对比 `MODS_RELOAD`、场景实例和帧计数。DebugHost 就绪且没有错误时，场景仍可能在准备。`terrain.species.refresh` 接收 `world` 和 `species` ID，重读已保存资源并仅替换该物种。检查 `updated_sessions`，并确认场景和地形 ID 保持一致。还可独立核实实际呈现帧与窗口可见性。

### 实时更新地形和植被

在可游玩的地点重新读取已保存文件。植物配方或图集变化后，先调用 `assets.refresh`，再发布散布配置。响应包含 `elapsed_ms`。

| 命令 | 参数和结果 |
|---|---|
| `terrain.cover.refresh` | 必填 `world`，可选 `species`。重读生态群系组成及陆地、水域和排除图，包括蓝色通道中的海滩。保留相同布置的单元缓冲区。模型组或散布规则发生变化时重建配置。返回 `updated_sessions`、`refreshed_profiles` 和 `replaced_cells`。 |
| `terrain.material.refresh` | 必填 `world`。重读材质参数和纹理，重新绑定 `rebound_patches` 个区块，保留网格、碰撞和场景。共享外部材质由其所有者重新绑定。 |
| `terrain.species.refresh` | 必填 `world` 和 `species`。`model` 可选择已加载的兼容单网格变体或图集供体，保留布置缓冲区。返回 `updated_sessions`、`refreshed_profiles`、`replaced_cells` 和 `rebound_groups`。 |
| `water.presentation.refresh` | 必填 `location`。替换水体和材质，并保留水体时钟。返回 `replaced_bodies` 和 `water_time`。浮动支撑和干燥体积使用带检查点的 `mod.reload`。 |
| `aquatic.placement.refresh` | 必填 `location`。预先准备变化的水生植物栖息区并替换。返回 `replaced_patches`、`resident_patches` 和 `resident_instances`。 |
| `graphics3d.presets.refresh` | 可选 `preset`。重读并临时应用预设。草的距离读取自 `terrain_base/definitions/grass_bands.json`。返回 `preset` 和 `effective_terrain_values`。 |

```jsonl
{"provider":"terrain_base","command":"terrain.cover.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.material.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"command":"assets.refresh","mod":"temperate_plants_pack","path":"models3d/temperate_plants/cornflower.plant","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.species.refresh","world":"ognishchanin/wilderness","species":"ognishchanin/wilderness/biome_flowers","model":"temperate_plants/cornflower","operation_id":"<UUID>"}
{"provider":"water3d_base","command":"water.presentation.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"vegetation3d_base__water","command":"aquatic.placement.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"graphics3d_base","command":"graphics3d.presets.refresh","preset":"graphics3d/high","operation_id":"<UUID>"}
```

测量进入时间时，在同一进程通过 `scene.switch` 离开再返回。等待地点可游玩并验证帧继续更新。替换拥有场景节点的程序集时用 `checkpoint=true` 调用 `mod.reload`，检查 `applied`、`elapsed_ms`、泄漏及恢复后的场景状态。

检查河岸或草地时可使用[命名视角脚本](terrain-review.md)。一次 `script.run` 会等待场景稳定，通过 `ViewportCapture` 保存画面，并返回帧时间统计。

[荒野路线测量](wilderness-route.md)在同一 PID 中测量重进、三档画质及帧时间。

替换实现 `IToolDraftState` 的工具时保持 `ui_base` 活跃。调用 `tool.draft.suspend`，重载工具模组，再用返回的 `capture_id` 调用 `tool.draft.reopen`。每次请求使用新 UUID。临时 `cthangover-tool-drafts` 保存 JSON 与附件。`tool.draft.capture` 捕获打开的窗口，`tool.draft.inspect` 读草稿，`tool.draft.restore` 按路径恢复到现有窗口。

```jsonl
{"provider":"ui_base","command":"tool.draft.suspend","path":"<window path>","tool":"vegetation3d_editor","operation_id":"<UUID>"}
{"command":"mod.reload","mod":"vegetation3d_editor","checkpoint":false,"operation_id":"<UUID>"}
{"provider":"ui_base","command":"tool.draft.reopen","capture_id":"<capture_id>","operation_id":"<UUID>"}
```

检查 `mapping_complete`、`unmapped` 和 `preview_succeeded`。已完成请求仍可能列出未映射字段、原值和原因。重开会刷新本地化再创建窗口。开花编辑器检查中，编辑器和生成器程序集已更换，PID 和场景标识保持一致。临时快照保留草稿。要写入模组，请另行保存文档。

## 一次性运行可信 C#

`script.run` 要求初始和生效参数中都有 `--allow-debug-scripts`。`--no-development-control` 会阻止它。`source` 提供最多 32 KiB 的公开 `IDebugRuntimeScript` 类，`mods` 可添加引用，`timeout_ms` 为 100 至 30000，默认 5000。响应返回独立 JSON、编译诊断和程序集卸载状态。代码拥有游戏进程权限，请使用检查协作取消的可信源码。

- [启动参数](launch-arguments.md)
- [内存指标](memory.md)
- [显示设置](display-settings.md)
- [模组配置](../mods/configs/mod_config.md)
- [开发者工具](../mods/editor_tools/)

`terrain.cover.sample` 接受 `world`、地形局部坐标 `x`、`z` 和可选的 `size`（最大 100 米），返回各模型的数量和比例百分位。`composition` 可在不更改场景的情况下测量另一套配置。

## 丢弃未保存数据并重新加载

本次调用必须取得人的明确同意，代理不得自行启用。可选 JSON 布尔值 `destroy_unsaved_data_and_accept_loss` 只从当前 `mod.reload` 请求读取，仅在替换活动游戏场景时有效，且不能与 `checkpoint=true` 同用。省略或设为 `false` 会保留原来的拒绝行为，当前场景不受影响。

游戏重置未保存的状态并重新进入同一逻辑场景。若该场景已删除，则进入游戏入口。已有存档文件保留。响应的 `lost` 列出丢弃的状态，MCP 响应还包含 `human_consent_warning`。另行确认场景已可操作。

```json
{"command":"mod.reload","mod":"terrain_base","destroy_unsaved_data_and_accept_loss":true,"operation_id":"<UUID>"}
```

## 在内存中传输兼容的场景状态

在 `mod.reload` 中使用 `transfer_live_state: true`，不得同时使用检查点或丢弃选项。每个要卸载的模组须在 `AssemblyMetadata` 中仅声明一个 `Cthangover.LiveSceneTransfer` 版本，并与新程序集匹配。版本不兼容时保持原场景。

核心在内存中保存最多 128 MiB JSON，不写入存档。模组通过 `IModSaveable` 与 `ModLiveSceneTransfer.IsTransferring` 提供相机或地形状态。响应包含 `transferred_state_owners`。

```json
{"command":"mod.reload","mod":"my_state_provider","transfer_live_state":true,"operation_id":"<UUID>"}
```

在 Ognishchanin 的 Wilderness 区域，激活游戏轨道相机并指定 `mod: "ognishchanin_game"`。游戏保留相机角度、缩放和镜头设置，校验地形数据签名，并在加载画面后准备视野。调用前退出自由飞行或拍照模式，然后等待区域恢复可操作状态。
