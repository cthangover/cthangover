# 模组本地化

将游戏字符串存为 UTF-8 `.properties` 文件，放入模组的 `locale/` 目录。游戏按所选语言加载。

## 文件与优先顺序

加载器读取 `locale/` 直属目录中的 `<lang>.properties`，以及所有以 `_<lang>.properties` 结尾的文件。`scenarios_en.properties` 是对话文件命名习惯，其键会和界面键合并。每行写一个 `key=value`。两侧空白会被裁剪，以 `#` 开头的行是注释。按第一个 `=` 分割。

先加载合集包的字符串，包括游戏名称和描述，再按加载顺序合并已启用模组的字符串。较晚的值覆盖较早的值。对于已安装但未加载的模组，启动器也会在键仍缺失时读取 `mod_<id>_name` 和 `mod_<id>_desc`。

## 键的命名

使用稳定的键。可以使用 `characters/`、`items/`、`rooms/`、`quest/`、`settings/` 或 `ui/` 等前缀。物品名称和描述常用 `name` 和 `desc` 后缀。任务日志标记使用 `{quest Name}/tag/{tag}`。各译文须保留 `{0}`、`{1}` 等格式占位符。

以下各行来自 `menu_base`、`cthangover_game` 和 `cooking` 的语言文件。

```properties
settings/language = Language
settings/volume = Volume
characters/player/marao = Marao
mod_cooking_name = Cooking
```

## 对话键

将剧本文字放在 `scenarios_<lang>.properties`，由 `key=` 引用。示例中 Cook 选项来自 `cooking/locale/scenarios_en.properties`。缺少键时可以使用剧本原文作为备用。没有提示文字的空 `select ""` 无须键。

```properties
rooms/kitchen/opt_cook = Cook
```

```scenario
option "Cook" key=rooms/kitchen/opt_cook -> :cook
```

## 语言与 API

设置菜单使用 `LanguageCode.Supported` 的顺序。

| 语言 | 代码 |
| --- | --- |
| 俄语 | `ru` |
| 英语 | `en` |
| 西班牙语 | `es` |
| 中文 | `zh` |
| 日语 | `ja` |
| 韩语 | `ko` |
| 越南语 | `vi` |

`LocaleLoader.LoadCurrentLanguage()` 读取当前合集的 `settings.language` 或已保存的设置，将 `en-US`、`en_us`、`EN` 规范为 `en`。设置不受支持时记录警告并使用 `ru`。`LoadLocale(locale)` 构建 Godot `Translation`，替换相应语言的资源并启用。直接调用时请传准确的代码。

C# 中，若 Godot 原样返回未翻译的键，`GodotTranslationProvider.Instance.Get(key)` 就返回 `null`。调用者可以提供备用文字。没有备用文字的界面可能显示原始键。

要添加语言，请扩展 `LanguageCode.Supported` 和 `SettingsMenu` 中的语言键，在 `menu_base/locale/languages_<lang>.properties` 中添加本地化语言名称，并翻译内容。

## 校验文件

`locale_atlas` 扫描已安装模组、剧本和代码引用、合集文本、`.tscn` 及文件编码。缺少翻译是警告。未声明的必需键、无效编码、冲突声明可能是错误。用 `report.md` 和 `report.json` 查找来源。本地化编辑器将修改写入资源所属模组。

```bash
godot --path . -- --locale-atlas --locale-out=res://tests/artifacts/locale_atlas
```
