# 模组存档 API

每个模组在常规源码中实现一个公开的 `IModSaveable` 类。`ModAssemblyLoader.RegisterAssembly(assembly, modId)` 调用 `ModSaveableConsumer`，它在 `ModSaveableRegistry` 中注册处理器。

## 处理器约定

```csharp
namespace ExampleMod
{
    using Cthangover.Core.Mods;
    using Cthangover.Core.Settings;

    public class CounterSave : IModSaveable
    {
        public static int Visits { get; set; }

        public void OnSave(ModSlot slot)
        {
            // ModId, ModName and ModVersion are already populated.
            slot.Data["Visits"] = new DataBlob(1, Visits);
        }

        public bool OnLoad(ModSlot slot, out string errorMessage)
        {
            errorMessage = null;
            if (slot?.Data == null || !slot.Data.TryGetValue("Visits", out var blob))
                return true;
            if (blob.Version != 1)
            {
                errorMessage = "Unsupported Visits blob version";
                return false;
            }
            Visits = blob.ReadJson<int>();
            return true;
        }

        public void OnJoinedExistingGame()
        {
            // Optional: supply starter state when no slot was restored.
        }
    }
}
```

`CollectSaveData()` 在调用 `OnSave` 前填写 `ModId`、`ModName` 和 `ModVersion`。处理器可以设定 `MinCoreVersion` 和可选的 `CustomData`，并将数据写入 `Data`。普通存档中，`OnSave` 抛出异常时会记入日志并跳过新槽位。如果重载检查点要求完整状态，则会创建失败。

`DispatchLoad(modData, failedModIds)` 将兼容槽位交给 `OnLoad`。返回 `false` 或抛出异常时，原槽位会以 `LoadFailed` 原因保留。其他兼容槽位继续加载。默认 `OnLoad` 会调用旧方法 `OnLoadVoid`，至少实现其中一个。请在模组内处理迁移，并避免依赖处理器调用顺序。

槽位恢复后，`NotifyJoined(restoredModIds)` 对没有恢复数据的模组调用 `OnJoinedExistingGame()`，包括槽位休眠或被拒绝的情况。新游戏的状态重置应单独实现。`OnJoinedExistingGame()` 默认不执行操作。

## 数据块与迁移

用 `TryGetValue` 处理缺失键，读取前检查 `blob.Version`。每个逻辑数据块独立版本化，加载时转换旧 DTO，保存时只写当前版本。无法迁移时返回 `false` 并说明原因。每个块只使用一种访问方式。写入整个 JSON 与逐键修改可能相互覆盖。

- JSON 使用 `new DataBlob(2, data)` 和 `ReadJson<T>()`。
- 键值对使用 `SetInt`/`GetInt`、`SetFloat`/`GetFloat`、`SetString`/`GetString`、`SetBool`/`GetBool`。 用键值方法写入后，先调用 `GetBytes()` 刷新字节，再将数据块放入槽位。
- 二进制使用 `new DataBlob(bytes)` 或 `SetBytes`/`GetBytes`。

## 存档列表 API

| SaveService 成员 | 用途 |
| --- | --- |
| `SaveDirectory`, `Path` | 当前游戏的 Godot 存档目录与文件系统路径。 |
| `Save(fileName)`, `Load(fileName)` | 保存或读取当前游戏的逻辑槽位。 |
| `BuildPackage(saveId)`, `ApplyPackage(package, sourceName)` | 在内存中创建或应用存档数据包。 |
| `GameDirectory(gameId)` | 获取游戏的存档目录。 |
| `ListSaves(gameId)` | 列出游戏所有存档和预览。 |
| `GetSaveSlots(slotCount)` | 填充旧式存档网格，包括空槽位。 |
| `ListGamesWithSaves()` | 列出拥有存档的游戏。 |
| `NextSlotName(gameId)` | 获取下一个可用逻辑槽位名。 |
| `ReadPackage(gameId, fileName)` | 读取存档包而不应用。 |
| `BackupSave(gameId, fileName)` | 创建存档备份。 |
| `CopyGameSaves(fromGameId, toGameId)` | 将存档复制到另一游戏并更新保存的游戏 ID。 |
| `LastLoadDormancy` | 读取上次加载的槽位分类。 |
| `PurgeDormantData()` | 从存档和当前会话中清除休眠槽位。 |
| `DeleteSave(fileName)` | 删除当前游戏槽位的 JSON 和 PNG。 |

游戏存档在 `user://saves/<game_id>/`。未指定游戏时使用 `user://saves/`。游戏 ID 和槽位名会转换为合法的文件名。

## 预览与缩略图

`RuntimeSerializer.ReadSlotPreview(metadata)` 从内核槽位的 `CustomData` 读取 `CurrentSceneName`、`GameTime` 和 `CharacterCount`。`SaveSlotInfo` 也提供游戏标识和存档中的模组组成。参见[数据模型](data-model.md)。

`SaveScreenshotService.CaptureAndSave(fileName)` 将当前背景纹理缩放成 320×180 PNG，写在 JSON 旁。没有背景时采用纯色。`LoadScreenshot(fileName)` 从当前游戏读取，`LoadScreenshotFromPath(path)` 按路径读取 PNG。文件缺失或无法解码时均返回 `null`。
