# Mod catalog and repositories

The game reads online JSON catalogs to find available mods and collections, compare them with the local installation, and offer downloads. Several catalog servers can be enabled at once.

## Catalog document

A catalog has a `catalog` header, a `mods` array, and an optional `collections` array. Mod IDs match `manifest.json`. The collection format is documented separately.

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

| Fields | Role |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `tags` | Release metadata and search tags. |
| `locale` | `locale` entries use `lang`, `name` and `description`. The game tries the requested language, English, then the first entry, before falling back to flat fields. |
| `categories`, `depends`, `conflicts_with` | Categories, dependency pins, and catalog conflict hints. The first category is primary. |
| `icon_url`, `status`, `min_game_version`, `max_game_version` | Icon URL, release status, and compatibility bounds. |
| `downloads` | One record per version can list mirror `urls`, `size_bytes`, `changelog`, `archive_sha256` and `install_sha256`. |

## Versions and integrity

For matching IDs, the catalog normally keeps the newest metadata and combines mirrors by version. If versions share an ID and disagree on a known content hash, the manager keeps separate variants and marks the conflict. A newer version is an update; a matching version with a different installed content hash can show Modified locally.

`archive_sha256` verifies the ZIP bytes. `install_sha256` verifies the installed content using paths and file bytes, with the per-file hashes combined in case-insensitive path order. The shipped `catalog_ignore_patterns` are `.*`, `bin` and `obj`. The default in code only excludes `.*`.

## Configure catalog servers

Open Catalogs in Mods & Collections to add, edit or disable sources. A bare server address with no path expands to `/v1/catalog`. Configured sources initially come from `catalog_urls` and `catalog_token_files` in `config/mod_config.json`. Once you save the list, `user://catalog_servers.json` supplies it. Refresh catalog fetches enabled sources.

For a private source, enter the issued access key in the catalog manager. The key is 1024 Base64URL characters. The client uses HTTPS or literal loopback HTTP and sends the bearer only to the configured catalog URL, with redirects disabled. The manager stores new keys in `user://catalog_keys/` and the server list records paths. Private entries and temporary archive URLs stay in memory. The public cache is `user://catalog_cache.json`.

## Export and publish

Export to Catalog creates an archive and an entry for a locally installed mod. Publish mod or the collection’s publishing action can send a snapshot to a private server if its permissions allow an eligible section. Select the destination and review any consent shown in the form. Development categories can be saved in the manifest locally before exports or publishing.

For an offline release build, run `python3 build_mod_releases.py --no-git --only=audio_base`. The script writes reproducible ZIPs, per-mod entries and `catalog.json` to `releases/`. `--skip`, `--hosts` and `--out` select modules, mirrors and output. The release workflow in `sync_mods.py` can also publish to the configured remotes.

- [Collection packages](../collections/)
- [Mod metadata and categories](../metadata/)
- [Catalog settings](../configs/mod_config.md)
- [Discovery scanners](../../resources/scanners/)
