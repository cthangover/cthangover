# 实体补丁

补丁修改由类型解析器加载的实体字段。请声明对提供目标的模组的依赖。继承 `.tscn` 节点等其他机制见[场景补丁](scenes.md)。

## 位置和格式

使用 `patches/<kind>.json` 或直接放在 `patches/<kind>/` 中的 `.json`。类型取自目标文件的 `Kind`，如 `character`、`item`、`action`、`quest`、`recipe`。每个模组先按序数文件名顺序读取目录中的文件，再读取该类型的单独文件。`Items` 每一项包含 `Id` 和待修改字段。

`Id` 不区分大小写。`Id: "*"` 应用于该类型的所有实体。示例来自 `test_defaults_and_patches` 夹具的 `patches/character.json`。

```json
{
  "Items": [
    { "Id": "Marao", "TestPatched": 42, "TestDefault": 100 },
    { "Id": "*", "TestDefault": -20, "TestGlobalPatch": 1 }
  ]
}
```

## 修改顺序

解析器基于实体原始数据。若使用 `Extends`，先解析父实体并应用其补丁，再合并子实体声明的字段。随后先应用通配补丁，再应用具体 ID 补丁。各组内遵循[模组加载顺序](../load-order/)，文件内按条目顺序。

示例中，其他角色得到 `TestDefault: -20` 和 `TestGlobalPatch: 1`。`Marao` 保留 `TestGlobalPatch: 1`，并得到 `TestDefault: 100` 和 `TestPatched: 42`。同一字段的定向补丁优先。

## 物品补丁

`ItemInfo` 接收扩展属性，可通过 `IItem.Properties` 读取。夹具中也有物品补丁示例。

```json
{
  "Items": [
    { "Id": "food/ration", "Durability": 99, "SpecialProp": true },
    { "Id": "*", "Durability": 50, "GlobalItemProp": "patched" }
  ]
}
```

## 替换、追加与移除

对象递归合并，标量或普通数组替换旧值。普通 `null` 删除属性。`$set` 替换整体值，`$add` 追加或按键合并，`$remove` 移除匹配项。`"$delete": true` 可删除指定 ID 的实体。参见[数组操作与标识](arrays-and-identity.md)。

`PatchResolver` 在副本上应用每项修改并检查反序列化。失败日志会标明模组、文件、实体和 JSON 路径，其他有效补丁继续应用。

## API 与测试夹具

`Patches.Collect(kind)` 按目标 ID 返回补丁。`JsonPatchMerger.Apply(JsonObject, JsonObject, Type)` 修改传入对象。`JsonPatchMerger.Merge(..., Type targetType = null)` 应用通配和定向补丁。`MergeTypeMap` 提供类型化列表的键元数据。

夹具位于 `tests/fixtures/mods/test_defaults_and_patches/`。运行器的 `property_patches` 测试会加载它并检查物品和角色结果。手动选择夹具时传入 `--test-fixtures` 和 `--with-mods=test_defaults_and_patches`。

```text
dotnet run --project tests/Cthangover.TestRunner -- --test property_patches
```
