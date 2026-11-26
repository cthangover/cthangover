# 对话头像

对话中的立绘用 `first=` 放在左侧，用 `second=` 放在右侧。通常左侧是玩家，右侧是交谈对象。

有关预设组和透明 PNG 分层合成，请参阅[逻辑头像和 PNG 图层](layers.md)。该 API 独立于对话立绘。

## 目录结构

```filestree
avatars/
└── {character_name}/
    └── {expression}.png
```

## 游戏实例：村上

文件来自 `mods/cthangover_murakami/avatars/murakami/`。

```filestree
murakami/
├── normal_1.png      # neutral expression
├── normal_2.png      # neutral variant
├── fear_1.png        # scared
└── fear_2.png        # terrified
```

`Avatars.cs` 的常量目录也列出了 `murakami/normal_3`。在 `first=` 或 `second=` 中使用 `<character>/<expression>`，省略 `.png`。

## 在剧本中使用

通过 `text` 命令指定立绘。

```scenario
text "- Help me..." key=murakami/help second=murakami/fear_1
text "- What are you doing here alone?" key=murakami/alone first=marao/think
```

- `first=` 是左侧说话者，通常为玩家。
- `second=` 是右侧说话者，通常为 NPC。
- 值使用 `{character}/{expression}`，无需 `.png`。

## 添加新立绘

1. 在模组中创建 `avatars/{character_name}/`。
2. 为每种表情加入 PNG。
3. 角色 JSON 的 `Image` 用于角色面板。对话行则单独指定其立绘。

   ```jsonc
   {
     "Id": "Murakami",                                        // Unique character identifier
     "Image": "characters/player/murakami"                    // Base path to character textures
   }
   ```

4. 在剧本中使用 `first=murakami/normal_1` 或 `second=murakami/fear_1`。

## 多个角色

所有角色使用相同的表情命名规则。

```filestree
avatars/
├── marao/
│   ├── sad.png
│   ├── smile.png
│   └── think.png
└── murakami/
    ├── normal_1.png
    ├── normal_2.png
    ├── fear_1.png
    └── fear_2.png
```

文件与常量可能不同。`Avatars.cs` 还列出 Marao 的 `angry`、`what`、`relax` 以及村上的 `normal_3`。Marao 的 `sad` 仅存在于磁盘上。请检查模组的 `avatars/` 目录。

## 文件格式

- 支持透明的 PNG。
- 可根据布局选择尺寸。可以使用任意大小的矩形图像。
- 使用小写，以 `_` 分隔词，如 `fear_1` 或 `very_happy`。
- 引擎将无扩展名的引用解析为 `avatars/{character}/{expression}.png`。
