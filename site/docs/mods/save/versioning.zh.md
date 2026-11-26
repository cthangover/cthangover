# 版本管理与兼容性

## 旧存档格式

读档要求 `ModData` 中存在 `__core__`。缺少该槽位的旧 `SaveData` 文件需要转换。引擎也不会自动将旧的 `Characters`/`BattleSet`、`Inventory`/`Recipes` 或 `Quests` 数据块从 `__core__` 迁出。其拥有者现从独立的模组槽位读取，无数据时使用默认值。

## 比较版本的方式

`VersionHelper.Compare` 去除两端空白，按点拆分版本字符串，并用 `0` 补齐较短的一方。如果两段都能解析为 `int`，就按数值比较，否则使用 `String.CompareOrdinal`。第一对不相等的段决定结果。比较器将空版本视为 `0.0.0.0`。

| 示例 | 结果 |
| --- | --- |
| `1.0` 与 `1.0.0` | 补零后相等。 |
| `2.9` < `2.10` | 将不同的一段按数值比较。 |
| `1b.2.0` | 含字母的不同段按序数方式比较。 |
| `v2` > `v10`, `Enigma1.5`, `alpha-1` | 前缀、代号和标签也按序数方式比较。 |

## 加载规则

加载时比较槽位中的 `ModMetadata.ModVersion` 和已加载模组的 `IModInfo.Version`。未声明版本的模组使用 `0.0.0`。槽位没有记录版本时，跳过模组版本比较。

| 条件 | 结果 |
| --- | --- |
| 模组缺失或已禁用。 | 休眠原因为 `NotLoaded`。 |
| 存档的模组版本更新。 | 休眠原因为 `Downgrade`。 |
| 槽位通过 `MinCoreVersion` 要求更新的内核。 | 休眠原因为 `CoreTooOld`。 |
| 槽位通过这些检查。 | 交给 `OnLoad`。 |
| 模组拒绝数据，或加载处理器抛出异常。 | 休眠原因为 `LoadFailed`。 |

通过检查的槽位会交给模组，包括来自旧版本的存档。请在 `OnLoad` 中处理迁移。休眠槽位会保留到后续存档，模组恢复兼容后可以重新启用，也可以在存档设置中主动删除。没有恢复数据的新模组会在默认值准备好后收到 `OnJoinedExistingGame()`。参见[存档系统](index.md)。

## 重命名模组

尽量保持 `id` 不变。要变更 ID，可以在 `manifest.json` 的 `legacy_save_id` 中填写旧 ID。旧 ID 必须不在已加载的合集中，且只有一个模组声明它。已有当前 ID 的槽位优先，即使该槽位处于休眠状态。

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "0.1.0",
  "legacy_save_id": "old_mod_id",
  "sources": ["src/**/*.cs"]
}
```

## 模组作者须知

- 在 `manifest.json` 中使用 `0.1.0` 这样的数字版本。传递顺序为 `ModManifest.Version` → `IModInfo.Version` → `ModMetadata.ModVersion`。
- 为每个模组实现一个 `IModSaveable`。内核填写 `ModId`、`ModName` 和 `ModVersion`。由模组设置 `MinCoreVersion`、可选的 `CustomData` 和 `Data`。
- 实现 `bool OnLoad(ModSlot, out string)` 显式报告加载失败。旧方法 `OnLoadVoid` 通过抛出异常报告失败。
- 为每个 `DataBlob` 数据块单独设置版本，为缺失键提供默认值，并让模组状态独立于分发顺序。
