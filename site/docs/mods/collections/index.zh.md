# 模组合集

合集选择模组，再按剧情、战斗和创作工具等机制分组。启动器按这个组成构建选中的游戏。同一个模组可以在一个合集中必选，在另一个中可选。

## 打包和优先级

文件夹或 ZIP 可包含 `collection.json`、可选封面和 `locale/<lang>.properties`。内置包位于 `res://collections/`，玩家包位于 `user://collections/`。`ModCollectionStore.LoadAll()` 按 ID 合并，优先级从低到高为目录、内置、玩家包。在目录根 `collections` 数组中发布合集，可通过下载条目提供含资源的完整包。

`kind` 接受 `game`、`component`、`toolset` 和 `frontend`，默认为 `game`。游戏出现在可玩展馆中。组件和工具集可作为块加入。`frontend` 提供公共菜单，可在选游戏前运行。

## 合集字段

下面是 Novel Template 的精简版，加入了默认关闭的可选卡牌战斗块。

```json
{
  "id": "my_novel",
  "kind": "game",
  "name": "My Novel",
  "entry": { "scene": "my_novel_town" },
  "settings": { "battle.core": "card_battle" },
  "locale": [
    { "lang": "ru", "name": "Моя новелла", "description": "Вечер в маленьком городе." }
  ],
  "mechanics": [
    {
      "id": "story",
      "name": "Story",
      "role": "story",
      "mods": ["my_novel_game>=0.1.0", "town_pack>=0.1.0"]
    },
    {
      "id": "cards",
      "name": "Card battles",
      "role": "battle",
      "mods": ["card_battle>=0.1.0"],
      "optional": true,
      "selected": false
    }
  ]
}
```

| 字段 | 用途 |
|---|---|
| `id`, `name`, `description`, `author`, `version`, `cover`, `tags` | 合集 ID、显示名称、描述、作者、版本、封面路径和搜索标签。 |
| `entry.scene`, `settings` | 起始逻辑场景和字符串游戏设置，如 `battle.core`、`tile.renderer`。 |
| `mechanics` | 按顺序排列的模组块，可配置 `id`、`name`、`description`、`role` 和 `mods`。 |
| `includes` | 其他合集引用，可设置 `ref`、`role`、`optional`、`selected`，并通过 `label` 和 `note` 指定名称与描述。 |
| `provides`, `requires` | 能力 ID。示意图可报告未满足的要求和占用同一必选角色的冲突。 |
| `locale` | 译文包含 `lang`、`name` 和 `description`。每个机制也可有自己的 `locale`。 |

`mechanics[].mods` 与 `includes[].ref` 使用依赖语法，例如 `card_battle>=0.1.0`。设置 `optional: true` 允许玩家关掉机制或块。省略 `selected` 表示启用，必选块保持启用。`includes` 从合并后的合集库查找。

## 本地化名称和描述

游戏先在 `locale` 找当前语言，再依次使用普通字段、英语条目和首个非空条目，最终用 ID 作为名称，或用空文字作描述。显示字段中的 `@key` 会交给本地化服务。把文本放在包的 `locale/<lang>.properties` 中，例如 `@collections/my_novel/name`。

## 解析和编辑游戏

`ModCollectionResolver` 递归展开引用，按机制分组。它从清单读取依赖边与传递依赖。示意图显示缺失块、循环、必选角色冲突和未满足的能力。模组状态是 `Installed`、`Disabled`、`InCatalog`、`VersionMismatch` 或 `Missing`。`ModCollectionPlan.Build` 生成下载启用计划，并记录版本问题和缺失模组。

打开“模组与合集 → 合集”选择游戏。编辑方案可加机制或目录块、切换可选内容、检查依赖和查看计划。保存写入玩家包。应用会下载可用模组并启用已安装的模组。缺少必选模组或有方案错误时会阻止应用。版本不符记录在计划中。再次进入游戏可加载更新后的模组组成。

## 创建自己的合集

复制 `collections/novel_template` 到新目录，设置唯一 `id`、`entry.scene`、`cover` 和 `mechanics`，并翻译名称和描述。把剧情与数据放进 `<game>_game` 等模组，通过依赖复用引擎和资源包。Cthangover 与 RPG Plus 是选用不同战斗核心的实际合集。用 `--game=novel_template --new` 试运行模板。

- [模组目录](../catalog/)
- [加载顺序和依赖](../load-order/)
- [随附模组](../modules/)
- [游戏配置](../configs/game_config.md)
