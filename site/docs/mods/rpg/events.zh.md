# 地图事件

不可见的交互区域直接存放在 RPG 地图的 `Events` 列表中。它无需图像、`rpg_object` 或 `rpg_placement`。可见的箱子或人物用放置项表示，隐形门口、剧情区域和按键触发区用地图事件。

```json
{
  "Id": "greeting", "X": 1, "Y": 1, "Width": 2, "Height": 1,
  "Trigger": "Step", "When": "self.done != 1", "Solid": false,
  "Commands": ["text \"Welcome to the meadow.\"", "flag self.done 1", "end"]
}
```

这是 `rpg_map` 实体的一个 `Events` 条目。`Width`、`Height` 默认为 1，`Trigger` 默认为 `Use`（E/F），`Solid` 默认为 `false`。`When` 在事件自己的作用域求值。可选 `Name` 是提示文本的本地化键。共享 `Scenario` 可以在 `Commands` 前执行。`Teleport` 可单独作为替代。

`my_meadow` 上的 `greeting` 事件作用域是 `my_meadow/greeting`，因此 `flag self.done 1` 写入 `my_meadow/greeting:done`。ID 在地图事件与放置项中都必须唯一。将旧的不可见放置项移入 `Events` 时保留 ID，确保原有标记仍有效。

## 用鼠标编辑

在 RPG 地图编辑器中选中事件工具，拖出矩形，选择踩入或按 E/F 触发。填写指令，应用事件并保存。还可设置条件、共享剧本或传送。选择工具移动矩形，角柄在两种投影下都能调整大小。撤销会一次还原整个拖动。

事件直接在地图中保存 `X`、`Y`、`Width` 和 `Height`。旧式无图放置项继续使用 `Footprint.Size`。碰撞画笔会显示两者，`o`、`#` 可覆盖通行性。

## 扩展其他模组的地图

声明对地图所属模组的依赖，再通过 `patches/rpg_map/<your_mod>.json` 添加补丁。

```json
{
  "Items": [{
    "Id": "my_meadow",
    "Events$add": [{
      "Id": "my_mod_exit", "X": 3, "Y": 1,
      "Trigger": "Step", "Teleport": {"Map": "rpg_village", "X": 1, "Y": 8, "Dir": "Right"}
    }]
  }]
}
```

`Events` 以 `Id` 为合并键。`$add` 更新匹配项或添加新事件。`"Events$remove": ["my_mod_exit"]` 按 ID 删除事件。事件属于地图补丁。编辑器、验证器和资源图谱检查事件条件、指令、共享剧本和传送目标。

实现见 `RpgMap.Events`、`RpgMapEvent`、RPG 交互运行器和 `mods/rpg_editor/src/Document/RpgMapDocument.Events.cs`。
