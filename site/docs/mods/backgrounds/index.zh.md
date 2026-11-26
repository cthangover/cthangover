# 场景背景

场景加载器和 `background` 命令会查找背景图以及可选的 `_depth` 和 `_albedo` 配套图像。启用时段光照时，2D 光照着色器会使用这两张图。

## 目录结构

```filestree
backgrounds/
└── {scene_name}/
    ├── {image_name}.png
    └── {image_name}_depth.png   # optional depth map
```

## 游戏实例：与村上会面

文件来自 `mods/cthangover_murakami/backgrounds/town/meetingmurakami/`。

```filestree
meetingmurakami/
├── 00002-1920617752.png       # wolf tracks at the door
├── 00002-1920617752_depth.png
├── 00014-1724512349.png       # Murakami at her door
├── 00014-1724512349_depth.png
├── 00024-3950100873.png
├── 00024-3950100873_depth.png
├── 00031-3535505844.png       # werewolf reveal
├── 00031-3535505844_depth.png
├── 00055-1920617752.png
├── 00055-1920617752_depth.png
├── 00078-2783395178.png       # inside, different angle
├── 00078-2783395178_depth.png
├── 00079-2783395178.png       # inside the house
├── 00079-2783395178_depth.png
├── 00136-3647329618.png       # dark room
└── 00136-3647329618_depth.png
```

示例中的每张背景图都有一张灰度 `_depth.png`。2D 光照着色器用它调节每个像素的受光程度。`light_set` 设置光源的位置、半径、颜色和影响程度。

## 在剧本中使用

```scenario
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks

background "town/meetingmurakami/00014-1724512349"
text "- Dear lady!" key=meeting/after_wolf/greeting first=marao/think
```

路径相对于 `backgrounds/`，省略 `.png`。

## 场景默认背景

场景定义可以指定进入时加载的背景。

```jsonc
{
  "name": "home_kitchen",                                  // Scene identifier
  "defaultBackground": "home/kitchen",                     // Background image loaded when entering the scene
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario" // Fallback when the scene has no candidates
}
```

`priority` 决定满足条件的场景事件的执行顺序。要改变背景，请设置 `defaultBackground` 或使用 `background`。重复图像 ID 遵循[模组加载顺序](../load-order/)。

## 添加背景

1. 在模组中创建 `backgrounds/{scene}/{name}.png`。
2. 按需添加灰度深度图 `{name}_depth.png`。
3. 在剧本中调用 `background "scene/name"`。
4. 要设置默认背景，请修改场景 JSON 的 `defaultBackground`。

## 生成背景

项目使用 Stable Diffusion 和 Flux 等工具生成背景。

1. 编写场景描述。
2. 生成基础 PNG。
3. 借助深度估计模型或 ControlNet 生成深度图。
4. 将两幅图放入相应目录。
