# 存档数据模型

## 存档包

| 字段 | 类型 | 含义 |
| --- | --- | --- |
| `SaveId` | `string` | 逻辑存档名，例如 `slot_1`。 |
| `Timestamp` | `DateTime` | UTC 保存时间。 |
| `CoreVersion` | `string` | 写入存档的内核版本。 |
| `ModData` | `Dictionary<string, ModSlot>` | 以内核和已启用模组的 ID 为键的槽位。 |
| `Game` | `SaveGameInfo` | 游戏 ID、名称、版本，以及按加载顺序排列的模组 ID 和版本。未指定游戏时为 `null`。旧 ID 从当前清单读取。 |
| `Dormant` | `Dictionary<string, ModSlot>` | 保留的休眠或不兼容槽位。没有休眠槽位时为 `null`。 |

## 内核槽位

| 数据块键 | 类型 | 含义 |
| --- | --- | --- |
| `Time` | `long` | 以分钟计的游戏时刻。 |
| `Lamp` | `Dictionary<string, float>` | 浮点值 `Radius` 和 `Influence`。 |
| `ActionPool` | `List<string>` | 持久化行动卡 ID。 |
| `Skills` | `List<string>` | 已解锁的技能 ID。 |
| `CompletedScenarios` | `List<string>` | 已完成的剧本 ID。 |
| `MapZones` | `MapZoneStateData` | 世界地图可见性和可访问性的覆盖值。 |
| `Flags` | `Dictionary<string, string>` | 全局标记及使用 `<map>/<event>:<name>` 等键的局部标记。 |

## 模组槽位

| 模组 ID | 数据块键 | 含义 |
| --- | --- | --- |
| `characters_base` | `Characters`, `BattleSet` | 队伍快照和出战角色 ID。 |
| `items_base` | `Inventory`, `Recipes`, `Storage`, `Instances` | 物品数量、已学配方、仓库内容和独立物品实例。无法解析的数据仍会保留。 |
| `quests_base` | `Quests` | 任务状态，包括无法解析的记录。 |
| `rpg` | `Position` | 当前 RPG 地图和位置。 |
| `stats_base` | `Stats` | 属性和成长进度。 |
| `equipment` | `Worn` | 已装备物品。 |
| `recruiting` | `Recruits` | 招募名单。 |
| `npc_barks_base` | `History` | 已播放的环境台词和剩余冷却时间。 |
| `map_battle` | `Encounter` | 命令间的遭遇状态和已完成战斗记录。 |
| `fog2d_base` | `RememberedScenes` | 各场景的记忆画面。 |
| `exploration_base` | `Exploration` | 已探索的格子。 |

每个拥有者通过 `IModSaveable` 写入自己的槽位。旧 `__core__` 中的角色、物品栏和任务数据需要显式迁移。`turn_battle_base` 的进行中战斗和并发台词执行位置是临时状态。

## 槽位元数据

`ModSlot` 包含用于校验的 `Metadata`（`ModMetadata`）及存放有名数据块的 `Data`（`Dictionary<string, DataBlob>`）。内核设置标识和休眠状态。模组设置 `MinCoreVersion`、可选的 `CustomData` 及自己的数据块。

| 字段 | 类型 | 含义 |
| --- | --- | --- |
| `ModId` | `string` | 来自 `IModInfo.Id` 的模组 ID。 |
| `ModName` | `string` | 来自 `IModInfo.DisplayTitle` 的显示名称。 |
| `ModVersion` | `string` | 已加载模组的版本，通常来自 `manifest.json`。 |
| `MinCoreVersion` | `string` | 兼容的最低内核版本。 |
| `Dormant` | `bool` | 槽位是否休眠。 |
| `DormantReason` | `string` | `NotLoaded`、`Downgrade`、`CoreTooOld` 或 `LoadFailed`。 |
| `DormantSince` | `DateTime?` | 首次进入休眠的日期。 |
| `CustomData` | `string` | 以字符串形式存储的可选 JSON。 |

## 带版本的数据块

`DataBlob` 保存 `Version` 和字节载荷。每个逻辑块独立设置版本，并只用一种访问方式。

| 访问方式 | API |
| --- | --- |
| 键值 | `GetInt`/`SetInt`, `GetFloat`/`SetFloat`, `GetString`/`SetString`, `GetBool`/`SetBool` |
| JSON | `ReadJson<T>()`, `WriteJson<T>(data)` |
| 二进制 | `GetBytes()`, `SetBytes(byte[])` |

```csharp
new DataBlob();                          // version=1, empty
new DataBlob(version: 2);               // version=2, empty
new DataBlob(version: 2, myObject);      // version=2, serialises myObject as JSON byte payload
new DataBlob(rawBytes);                  // version=1, stores raw bytes
```

`Payload` 是 `byte[]`。赋值 `null` 会得到空数组。序列化前调用 `GetBytes()`，将待写入的键值更新到字节数组。直接读取 `Payload` 不会刷新。

## 存档列表预览

`__core__` 的 `CustomData` 以 JSON 保存 `CurrentSceneName`、`GameTime` 和 `CharacterCount`。读档后按记录的场景导航。`RuntimeData.CurrentScene` 在运行时解析。`SaveService.ListSaves(gameId)` 和旧的 `GetSaveSlots(slotCount)` 返回 `SaveSlotInfo` 预览。

| 字段 | 类型 | 含义 |
| --- | --- | --- |
| `FileName` | `string` | 逻辑槽位名和文件标识，例如 `slot_1`。 |
| `SaveTime` | `DateTime` | UTC 时间戳。空槽位使用 `DateTime.MinValue`。 |
| `SceneName` | `string` | 预览中的场景，无法确定时为 `unknown`。 |
| `ScreenshotPath` | `string` | 可选 PNG 缩略图的 Godot 路径。 |
| `HasScreenshot` | `bool` | 缩略图是否存在。 |
| `IsEmpty` | `bool` | 是否是空占位槽。 |
| `GameTime` | `long` | 以分钟计的游戏时间。 |
| `CharacterCount` | `int` | 保存时的角色数量。 |
| `GameId, GameName` | `string` | 游戏 ID 和显示名称。 |
| `Mods` | `List<SaveGameMod>` | 模组组成快照。 |
| `LampPercent` | `float` | 当前固定为占位值 `0f`。 |
