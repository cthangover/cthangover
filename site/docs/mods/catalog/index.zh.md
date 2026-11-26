# 模组目录与仓库

游戏读取在线 JSON 目录来查找模组与合集，对比本地安装并提供下载。可以启用多个目录服务器。

## 目录文档

目录包含 `catalog` 头、`mods` 数组和可选的 `collections` 数组。模组 ID 与 `manifest.json` 一致。合集格式另有说明。

```json
{
  "catalog": { "version": 1, "updated_at": "2026-11-26T00:00:00Z" },
  "mods": [
    {
      "id": "example_mod",
      "name": "Example Mod",
      "version": "0.1.0",
      "categories": ["gameplay", "RPG"],
      "locale": [
        { "lang": "ru", "name": "Мод-пример", "description": "Пример записи каталога." }
      ],
      "downloads": [
        { "version": "0.1.0", "urls": ["https://example.com/mods/example_mod.zip"] }
      ]
    }
  ],
  "collections": []
}
```

| 字段 | 用途 |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `tags` | 版本元数据与搜索标签。 |
| `locale` | `locale` 条目使用 `lang`、`name` 和 `description`。游戏依次尝试所选语言、英语和第一项，最后使用普通字段。 |
| `categories`, `depends`, `conflicts_with` | 分类、依赖版本与目录冲突提示。第一项是主分类。 |
| `icon_url`, `status`, `min_game_version`, `max_game_version` | 图标 URL、发布状态和兼容范围。 |
| `downloads` | 每个版本可列出镜像 `urls`、`size_bytes`、`changelog`、`archive_sha256` 和 `install_sha256`。 |

## 版本与完整性

同 ID 通常采用最新元数据，并按版本合并镜像。同一 ID 和版本的已知哈希不同时，管理器保留各版本变体并标记冲突。较新版本表示可更新。版本相同但安装内容哈希不同时，可显示本地已修改。

`archive_sha256` 校验 ZIP 字节。`install_sha256` 校验已安装的文件路径与内容，将逐文件哈希按不区分大小写的路径顺序组合。随附配置的 `catalog_ignore_patterns` 为 `.*`、`bin`、`obj`，代码默认只排除 `.*`。

## 配置目录服务器

打开“模组与合集”中的目录列表来添加、编辑或禁用来源。没有路径的服务器地址会补上 `/v1/catalog`。初始列表来自 `config/mod_config.json` 的 `catalog_urls` 和 `catalog_token_files`。保存后使用 `user://catalog_servers.json`。刷新会请求已启用来源。

私有来源使用管理器录入的已发放访问密钥。密钥由 1024 个 Base64URL 字符组成。客户端使用 HTTPS 或字面环回地址的 HTTP，仅向配置的目录 URL 发送 bearer，并禁用重定向。新密钥保存在 `user://catalog_keys/`，服务器列表保存路径。私有条目和临时下载 URL 留在内存。公开缓存为 `user://catalog_cache.json`。

## 导出与发布

目录导出为本地安装的模组生成压缩包和目录条目。模组或合集的发布操作在权限允许时将快照上传到私有服务器的可用分区。选择目标并查看表单上的授权确认。开发目录中的分类可在导出或发布前写回本地清单。

用 `python3 build_mod_releases.py --no-git --only=audio_base` 在本地构建发布包。脚本把可复现 ZIP、模组条目与 `catalog.json` 写到 `releases/`。`--skip`、`--hosts`、`--out` 控制模组、镜像和输出。`sync_mods.py` 也可向已配置的远程仓库发布。

- [合集包](../collections/)
- [模组元数据和分类](../metadata/)
- [目录设置](../configs/mod_config.md)
- [发现扫描器](../../resources/scanners/)
