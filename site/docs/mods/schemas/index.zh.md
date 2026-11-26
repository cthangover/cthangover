# 编辑与校验模式

将 JSON 模式放在模组的 `schemas/` 目录。`schema_base` 合并剧本动作、命令和实体类型描述，`schema_tools` 据此创建编辑控件。校验器和资源图谱也使用这些描述。

## 引擎模组示例

这些片段描述 `stats_base` 的 `stat.add`、`stat_checks` 的 `check` 与 `equipment` 添加到 `item` 的字段。照常在代码中注册动作或命令，并在模式中使用同一 ID。

```json
{
  "Actions": [{
    "Id": "stat.add",
    "Name": "stats/schema/stats/add",
    "Params": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "value", "Type": "number", "Default": "1" },
      { "Key": "who", "Type": "who" }
    ]
  }],
  "Commands": [{
    "Id": "check",
    "Arrow": "checks/schema/checks/arrow_success",
    "Positional": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "difficulty", "Type": "int", "Required": true }
    ],
    "Params": [{ "Key": "else", "Type": "label" }, { "Key": "dice", "Type": "text" }]
  }],
  "Kinds": [{
    "Kind": "item",
    "Fields": [
      { "Key": "Equip", "Type": "pick", "Kind": "equip_slot", "From": "Accepts" },
      { "Key": "Traits", "Type": "list", "Of": [
        { "Key": "Stat", "Type": "ref", "Kind": "stat", "Required": true },
        { "Key": "Add", "Type": "number" }
      ] }
    ]
  }]
}
```

## 字段与合并规则

同 `Id` 的 `Actions` 或 `Commands` 项按模组加载顺序整体覆盖。`Kinds` 项按 `Key` 合并 `Fields`，键不区分大小写。模组可以为其他模组的实体类型添加字段。

`Name` 和 `Description` 是本地化键。`Required` 标记必填项。`Default` 为表单初始值，应与运行时处理器一致。

| 类型 | 选项或用途 |
| --- | --- |
| `text`, `locale` | 普通文本和带翻译的语言键。 |
| `int`, `number`, `bool` | 整数、小数与布尔值。 |
| `choice` | `Options` 列出允许值。校验也接受从零开始的索引。 |
| `ref`, `ref_list` | 引用 `Kind` 实体或实体列表。 |
| `who`, `scene`, `picture`, `flag`, `label` | 角色、场景、`Group` 资源组、标记或剧本标签。 |
| `formula`, `condition` | 数值公式或共用条件表达式。 |
| `list`, `map` | `Of` 定义列表项，映射键来自 `Kind`。 |
| `pick` | 收集 `Kind` 实体中 `From` 的值，例如装备槽的 `Accepts`。选中值与实体 ID 无关。 |
| `stages`, `json` | 本地化的编号任务步骤和任意 JSON。 |

未知类型按文本显示。

## 使用模式的工具

数据编辑器（`schema_data_editor`）显示类型和模组条目，生成字段并提供真实资源选择器。保存写入修改的 JSON 和语言文件，清除缓存并刷新索引。

命令面板（`schema_palette`）从表单生成 DSL 行，检查后插入当前剧本。物品和角色编辑器显示其他模组的附加字段。校验器检查缺失或未知参数、数值、实体引用和条件。

## 编辑其他模组的数据

数据编辑器可显示依赖模组的条目。修改字段写入 `patches/<kind>/<mod>.json`。重置字段或整个条目可恢复继承值。表单未知字段会保留。参见[实体补丁](../patches/)。

重命名预览所选模组的变化及其他模组的引用。确认仅写入所选模组。撤销会恢复旧文件。现有存档和 RPG 放置 ID 有各自的迁移规则。
