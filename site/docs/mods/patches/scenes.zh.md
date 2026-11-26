# 场景补丁

模组可通过继承场景补丁修改指定路径的 `.tscn`。补丁列出更改，运行时保留最终选中的基础文件中的其余内容。实体补丁使用另一种格式。 [实体补丁](index.md)

## 创建补丁

在 Godot 中选择“文件 → 新建继承场景”，选择基础场景并保存到模组的 `patches/scenes/` 下。根节点实例化一个 `PackedScene`，其资源路径指向目标。`scenes/menu/main_menu.tscn`、`res://scenes/menu/main_menu.tscn` 和 `res://mods/<mod>/scenes/menu/main_menu.tscn` 都可引用同一个场景。

```ini
[gd_scene format=3]

[ext_resource type="PackedScene" path="res://mods/my_mod/scenes/menu/main_menu.tscn" id="1_target"]

[node name="MainMenuScene" instance=ExtResource("1_target")]
```

## 应用各层

运行时先按通常的覆盖顺序选出基础场景，再按模组加载顺序应用补丁，模组内部按文件路径排序。可用 `00-`、`10-` 等前缀控制顺序。每一层都在上一层的结果上修改。

例如，`shell2d_base` 提供 `scenes/ui/base_scene.tscn`。`dialog_base` 的补丁挂载对话脚本，并在 `Scene` 下的索引 2 处插入 `DialogCanvas`。`rpg` 依赖 `dialog_base`，在同一索引插入 `RpgWorldHost`，因此格子世界位于对话下方。

```ini
[gd_scene load_steps=4 format=3]

[ext_resource type="PackedScene" path="res://mods/shell2d_base/scenes/ui/base_scene.tscn" id="1_target"]
[ext_resource type="Script" path="res://mods/dialog_base/src/UI/Executable/ExecutableMainEventChain.cs" id="2_chain"]
[ext_resource type="PackedScene" path="res://scenes/ui/dialog_canvas.tscn" id="3_dialog"]

[node name="BaseScene" instance=ExtResource("1_target")]
script = ExtResource("2_chain")

[node name="DialogCanvas" parent="Scene" index="2" instance=ExtResource("3_dialog")]
```

## 操作

节点头带 `type=` 或 `instance=` 就添加节点，省略这两项时覆盖现有路径。路径不存在时，运行时记录日志并跳过。普通操作可在 Godot 中编辑，其他操作可在 `.tscn` 中添加保留元数据。

| 操作 | 写法 |
|---|---|
| 覆盖场景根节点或属性。 | `key = value` |
| 添加节点或场景实例。 | `type=` / `instance=ExtResource(...)` |
| 替换脚本、改变同级顺序或替换分组。 | `script`, `index`, `groups` |
| 添加或移除单个组名。 | `metadata/_patch_add_groups` / `metadata/_patch_remove_groups` |
| 重绑导出的节点引用。 | `node_paths` / `NodePath(...)` |
| 移除节点或子资源。 | `metadata/_patch_delete = true` |
| 按路径模板删除后代节点。 | `metadata/_patch_delete_nodes` |
| 按键或模板删除属性。 | `metadata/_patch_remove` |
| 按选择器删除连接。 | `metadata/_patch_remove_connections` |
| 按 ID 删除未使用的外部资源。 | `metadata/_patch_remove_ext_resources` |
| 在全部补丁应用后回收未引用的资源。 | `metadata/_patch_gc = true` |
| 更改运行时入口。 | `__entry_point` |

```ini
[node name="TelegramLink" parent="."]
metadata/_patch_delete = true

[node name="LoadBtn" parent="MenuContainer"]
metadata/_patch_remove = PackedStringArray("theme_override_*")
```

删除节点也会删除它的后代、关联连接和指向其子树的 `NodePath` 绑定。场景根节点保留。路径从根节点的子节点开始。`*` 匹配任意字符序列（含 `/`），`?` 匹配一个字符。删除属性后采用 Godot 默认值。数组整体替换。

## 连接与资源

用普通的 `[connection ...]` 段添加连接。`from` 使用相对根节点的路径，例如 `Panel/Button`，目标写成 `to="."`。运行时解析器保留指向根节点的连接。构建器验证源信号和目标方法。删除连接时，在补丁根节点设置 `_patch_remove_connections`。选择器须包含 `signal` 和 `from` 或 `to`，也可加 `method` 与 `flags`。省略的字段匹配任意值。

```ini
[connection signal="pressed" from="MenuContainer/LoadBtn" to="." method="_on_load_pressed"]
```

```ini
[node name="MainMenuScene" instance=ExtResource("1_target")]
metadata/_patch_remove_connections = PackedStringArray(
    "from=MenuContainer/LoadBtn;signal=pressed",
    "to=.;signal=quit"
)
```

外部资源类型和路径相同时会复用已有资源。如果不同资源使用相同 ID，运行时会添加 `_pN` 后缀并重写引用。`_patch_gc` 在全部补丁应用后一次清理未使用的外部资源和子资源。

## 调试最终场景

Godot 编辑器显示单个继承场景。要查看多个模组叠加后的结果，请使用 `ScenePatchDebug.DumpEffective(scene, label)` 和 `TSCN` 日志类别。其他模组引用的节点路径应保持稳定。补丁适用于文本 `.tscn` 场景。原生场景打补丁后也由运行时构建器生成。
