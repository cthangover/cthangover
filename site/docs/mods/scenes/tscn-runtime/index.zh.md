# 运行时加载 TSCN 场景

Cthangover 可以实例化模组目录及 ZIP 包中的 Godot 4 文本场景。加载器使用 `IModFileProvider` 读取文件，并在游戏运行时构建支持的节点与资源。

## 从文件到节点树

调用 `TscnScenes.LoadAndBuild("scenes/my_scene.tscn")`。`TscnSceneResolver` 按模组顺序解析路径，读取最终文件，交给 `TscnLexer` 和 `TscnParser`，并应用场景补丁。`SceneBuilder` 创建资源和节点树，解析导出的节点引用并连接信号。每次调用从构建缓存获得独立实例。

资源条目使用相对模组路径。解析器会规范化 `res://` 及 `res://mods/<mod>/scenes/...` 等磁盘路径。若模组未提供该场景，可回退到原生 `PackedScene`。已打补丁的原生文本场景走运行时流程。可用的二进制 `.scn` 和 `.escn` 由原生加载器处理。

## 场景语法

示例包含根节点、带样式的按钮和脚本。脚本类名应与文件名相同。

```ini
[gd_scene format=3]

[ext_resource type="Script" path="src/MyPanel.cs" id="1_script"]

[node name="MyPanel" type="Control"]
script = ExtResource("1_script")

[node name="StartButton" type="Button" parent="."]
text = "Start"
theme_override_font_sizes/font_size = 18

[connection signal="pressed" from="StartButton" to="." method="OnStart"]
```

| 段或字段 | 运行时含义 |
|---|---|
| `[gd_scene]` | Godot 4 文本场景头。`uid` 和 `load_steps` 是编辑器元数据。 |
| `[ext_resource]` | 资源类型、路径和场景内 ID。子场景可递归实例化。导出的 `PackedScene` 属性接收封装后的场景。 |
| `[node]` | 带名字的 Godot 类型或 `instance=ExtResource(...)`。父路径相对根节点。`groups` 添加分组，`node_paths` 声明导出的节点绑定。 |
| `[sub_resource]` | 内联资源。内置构建器含 `StyleBoxFlat`、`StyleBoxEmpty`、`ShaderMaterial`、`ImageTexture`、`Gradient`、`GradientTexture1D`、`Curve` 和 `FontFile`。 |
| `[connection]` | 填写相对根节点的 `from`、信号和方法，目标使用 `to="."`。可选 `flags`。运行时解析器保留以根节点为目标的连接。绑定和解绑参数不属于此格式。 |

属性值支持标量、节点路径、字符串名称、向量、矩形、颜色、变换、封装数组、`ExtResource(...)` 和 `SubResource(...)`。解析器保存值描述，构建器再转换为 Godot 值。请在游戏中验证特殊资源或属性。运行时覆盖 Godot 完整格式的一部分。

## 脚本与入口

```csharp
using Godot;

public partial class MyPanel : Control
{
    public void OnStart()
    {
        GetNode<Button>("StartButton").Disabled = true;
    }
}
```

`script = ExtResource(...)` 引用已编译的 C# 时，`ScriptTypeRegistry` 查找对应的 `Godot.Node` 类型。若需在树构建后回调，在根节点设置 `__entry_point`，值为实现 `ITscnSceneEntryPoint` 的类。`OnSceneBuilt` 在节点路径和信号解析之后调用。加载器可能复制缓存的树，每个实例均需执行的工作应写在节点生命周期方法中。

## 扩展构建器

在模组中实现 `ISectionParser`、`IPropertyResolver`、`ISubResourceBuilder` 或 `IExtResourceBuilder` 可添加扩展。程序集处理器随模组加载和卸载进行注册和注销。用 `TSCN` 和 `TSCN_BUILD` 日志检查资源解析和构建故障。

- [场景补丁](../../patches/scenes.md)
- [模组中的 C# 源代码](../../src/)
- [界面封装](../../wrappers/)
