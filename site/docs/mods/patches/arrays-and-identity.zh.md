# 数组操作与显式标识

补丁可修改任意深度的 JSON。对象递归合并，标量和普通数组替换原值。不带操作符的 `null` 会删除属性，反序列化时便使用默认值。`Key$set` 会完整替换值，包括对象。

| 补丁键 | 行为 |
| --- | --- |
| `Skills` / `Skills$set` | 替换数组。 |
| `Skills$add` | 追加元素。若声明了标识且已有匹配元素，则合并其字段。 |
| `Skills$remove` | 按声明的标识移除。没有标识时按 JSON 语义相等移除。 |

```json
{"Items": [{"Id": "Marao", "Skills$add": ["cook"], "Skills$remove": ["block"]}]}
```

未指定标识的追加允许重复项。JSON 属性次序不影响语义相等。`$add` 可创建缺失的数组。从缺失数组移除元素不会改变数据。遇到不兼容的操作时，错误会指出实体内的路径。

## 如何声明标识

引擎按以下顺序查找标识。

1. 操作值中显式指定 `{"$key": ..., "$items": [...]}`。
2. DTO 列表属性上的 `[MergeKey("Id")]` 特性。
3. 类型化列表元素的 `IMergeable.MergeKeyProperty` 属性。

单凭 `Id`、`ItemId` 或 `Name` 字段名不会推断标识。遍历嵌套对象、列表和字典时，引擎遵循 JSON 属性名。缺少 DTO 元数据的扩展字段应显式声明 `$key`。标识可包含一个或多个属性。键名和字符串值的比较不区分大小写。

下面的示例按 `Id` 更新 `gold` 奖励并移除 `exp`。

```json
{
  "Items": [{
    "Id": "daily_hunt",
    "Rewards$add": {"$key": "Id", "$items": [{"Id": "gold", "Count": 200}]},
    "Rewards$remove": {"$key": "Id", "$items": ["exp"]}
  }]
}
```

`$add` 只将提供的字段合并到匹配元素。如果找不到匹配项，就追加元素。`$remove` 可以接收含标识字段的对象。单属性标识也可以直接传值。复合标识可用 `"$key": ["Layer", "X", "Y"]`，并在每个元素中提供全部字段。

RPG 的 `Parts`、`States`、`Strokes` 和 `Events` 使用 `Id`，`Lights` 使用 `id`。`LootEntry` 通过 `IMergeable` 使用 `ItemId`。商店商品没有声明标识。可用 `"Sells$add": {"$key": "Item", "$items": [...]}` 更新价格。

## 延迟应用的层

`Variants`、放置覆盖和状态组件可储存补丁，等最终对象构建时再执行。`[PatchLayer(typeof(...))]` 让引擎合并这些层并保留操作。例如，在放置补丁中向 `Interact.Commands` 追加内容，会在解析该放置项时执行。请使用编辑器的字段补丁或保留原层结构。

## 删除、隔离与 API

面向具体 ID 的补丁可用 `"$delete": true` 删除实体。通配符 `*` 无法删除实体。普通 `null` 只删除属性。先应用 `*` 补丁，再应用定向补丁，每组内都遵循模组加载顺序。解析器在副本上应用补丁并验证反序列化。失败时记录模组、文件、实体和 JSON 路径，其他有效补丁继续执行。

`JsonPatchMerger.Apply(JsonObject target, JsonObject patch, Type targetType)` 直接修改对象，直接调用者负责回滚。`JsonPatchMerger.Merge(...)` 按组应用补丁，并可接收 DTO 类型。`MergeTypeMap` 提供嵌套类型和标识元数据。

实现文件

- `Core/Mods/Patches/JsonPatchMerger.cs`
- `Core/Mods/Patches/MergeTypeMap.cs`
- `Core/Mods/Patches/PatchLayerComposer.cs`
- `Core/Mods/Resolvers/Impls/PatchResolver.cs`
