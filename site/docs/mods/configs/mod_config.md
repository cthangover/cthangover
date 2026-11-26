# Mod configuration — mod_config.json

`ModConfig` reads `res://config/mod_config.json` at runtime. It configures assembly reuse, mod diagnostics, catalog sources and resource discovery.

## Example configuration

```json
{
  "use_assembly_cache": true,
  "development_control": false,
  "development_discovery": null,
  "catalog_ignore_patterns": [".*", "bin", "obj"],
  "catalog_urls": [],
  "catalog_token_files": {},
  "run_mod_tests": false,
  "mod_test_exclude": [],
  "texture_extensions": [".png", ".jpg", ".jpeg"],
  "shader_extensions": [".gdshader", ".gdshaderinclude"],
  "texture_groups": ["ui", "backgrounds", "avatars", "icons", "items", "cards", "effects", "skills"],
  "cache": {
    "root": "user://mod_cache/",
    "max_sizes": {
      "avatars": 64, "backgrounds": 64, "items": 64, "ui/icons": 64,
      "ui": 64, "music": 64, "sounds": 64, "effects": 64,
      "actions": 128, "characters": 128, "recipes": 128
    }
  }
}
```

## Compilation, diagnostics and tests

| Field | Meaning |
| --- | --- |
| `use_assembly_cache` | Reuse matching compiled assemblies between runs. Defaults to `true`. With `false`, the current process can still reuse an artifact it already loaded. |
| `development_control` | Enable local same-user DebugHost. See [Launch arguments](/docs/core/launch-arguments) for command-line overrides. |
| `development_discovery` | Discovery document path. Use `user://` or `res://`. Missing or blank values skip publishing. An invalid nonempty path falls back to `res://dev_host.json`. The location has to be writable in the running installation. See [DebugHost](/docs/core/debug-host). |
| `run_mod_tests` | Enable mod unit-test mode from configuration. Defaults to `false`. The command-line flag `--run-tests` can enable the mode for one run. |
| `mod_test_exclude` | Mod IDs excluded from the unit-test run. |

## Catalog sources

| Field | Meaning |
| --- | --- |
| `catalog_ignore_patterns` | Patterns applied to path components when computing `install_sha256`. The code default excludes dot-prefixed entries (`.*`). The shipped file also excludes `bin` and `obj`. |
| `catalog_urls` | JSON catalog URLs. Multiple catalogs merge by mod ID, keeping the highest-version metadata and combining download entries. |
| `catalog_token_files` | Map of exact catalog URLs to token-file paths. See [Private catalog sources](../catalog/). |

On the first save of the catalog source list, the mod manager creates `user://catalog_servers.json`. From then on that profile file supplies the enabled URLs and token paths, including an explicitly empty list.

## Assets and caches

| Field | Meaning |
| --- | --- |
| `texture_extensions` | File extensions that count as textures. |
| `texture_groups` | Top-level mod directories inspected by `TextureResolver`. The shipped list has `cards`, and the code default instead has `characters`. |
| `shader_extensions` | Shader file extensions, including shader includes. |
| `audio_extensions` | The JSON property exists, and the current `ModConfig.Load` keeps the built-in `.ogg`, `.wav` order. |
| `cache.root` | Disk cache location for assets such as extracted shaders and catalog icons. The assembly cache has its own path. |
| `cache.max_sizes` | Per-factory LRU capacities in number of entries. Missing and negative values use the factory's fallback. The code default is an empty map. The values in the example are the shipped overrides. |

`TextureResolver` works with files exposed by mod providers, including folder and archive packages. Factories load those files with their own caches. See [Resource providers](/docs/resources/providers/).
