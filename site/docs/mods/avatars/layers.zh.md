# 逻辑头像与 PNG 图层

`avatar_base` 提供头像定义、预设组和独立的实例状态。`avatar_layers` 提供使用透明 PNG 的 `layers` 渲染器。这些 API 可由 C# 调用。对话中的 `first=`、`second=` 仍接收肖像图片路径。头像渲染和存档需要显式接入。

## 定义和图片

添加依赖 `avatar_layers>=0.1.0`。将图片放在 `avatar_layers/<prefix>/`，并创建 `Kind: avatar` 实体，例如 `avatars/hero.json`。

```json
{
  "Kind": "avatar",
  "Items": [{
    "Id": "my_game/hero", "Renderer": "layers",
    "BaseValues": {
      "canvas": {"Width": 512, "Height": 1024},
      "layers/body": {"Image": "hero/body.png", "Order": 0}
    },
    "Groups": {
      "eyes": {
        "Default": "open", "Priority": 100,
        "Presets": {
          "open": {"Values": {"layers/eyes": {"Image": "hero/eyes_open.png", "Order": 10}}},
          "closed": {"Values": {"layers/eyes": {"Image": "hero/eyes_closed.png", "Order": 10}}}
        }
      }
    }
  }]
}
```

图片路径相对于 `avatar_layers/`，须精确匹配并包含 `.png`。模组文件提供器也能解析 ZIP 中的路径。请为内容选择独有的前缀。

## 组合预设

每组选用一个预设。从 `BaseValues` 开始，按 `Priority` 升序应用各组，优先级相同则按组名的序数顺序应用。后应用的值会完整替换该键的原值。组名和预设名区分大小写。空预设不添加值，`auto` 是普通名称。

`ApplyPresets` 在修改前验证所有传入组合。未知名称会导致错误，未指定的组保留原选择。各实例保存独立的定义副本和选项。`Resolve()` 返回完整目标，更新时会移除目标中缺失的图层。

## 图层字段

| 键或字段 | 含义 |
| --- | --- |
| `canvas` | 有限的正数 `Width` 和 `Height`，默认 512×1024。 |
| `layers/<id>` `string` | 填满画布的 PNG 路径，绘制顺序为 0。 |
| `layers/<id>` `object` | 使用下方设置。 |
| `layers/<id>` `null` | 隐藏图层。此处 `null` 是渲染器处理的字面值。 |
| `Image` | 可见图层必填。 |
| `Order` | 按升序绘制，同序时按键 ID 的序数顺序。 |
| `X`, `Y`, `Width`, `Height` | 以画布像素为单位。尺寸为 0 时使用画布对应尺寸。 |
| `Visible`, `Opacity` | 默认为 `true` 和 `1`，透明度范围为 0–1。 |
| `FlipH`, `FlipV` | 在矩形内镜像图像。 |

未知的键和属性以及无效尺寸会被拒绝。即使指定正的过渡时长，PNG 也会立即切换。没有内置眨眼、骨骼变形、遮罩或逐层动画。

## 挂载与存档

```csharp
IAvatar avatar = AvatarCatalog.Create("my_game/hero");
IAvatarRenderer renderer = AvatarRenderers.Create(avatar);
host.AddChild(renderer.View);
avatar.ApplyPresets(new Dictionary<string, string> { ["eyes"] = "closed" });
renderer.Apply(avatar.Resolve(), transitionSeconds: 0.15);
AvatarState state = avatar.CaptureState();
// Before freeing the host or unloading the renderer mod:
renderer.Dispose();
```

使用 `Cthangover.Mods.Avatars`。`AvatarRenderers.Create(avatar)` 会应用初始帧。拥有者在自己的数据中保存 `AvatarState`，并用 `AvatarCatalog.Create(state.AvatarId, state)` 恢复。缺失的组使用默认值，头像 ID 不匹配或预设未知会导致错误。已移除的预设应显式迁移。

在 Godot 主线程执行可视操作。渲染器拥有自己创建的节点与纹理，应在父节点释放前释放它。视觉校验失败会保留上一帧，拥有者仍须处理已应用的逻辑更改。`IAvatarRendererFactory` 在加载模组时注册，在卸载时移除。

实现在 `mods/avatar_base/src/` 和 `mods/avatar_layers/src/`。`avatar_layers__contracts` 测试渲染和资源归属。
