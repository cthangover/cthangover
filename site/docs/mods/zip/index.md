# Packaging mods as ZIP files

Distribute your mod as a `.zip` file. During development, use a folder so you can edit individual files and reload from the game.

## Archive layout

Put `manifest.json` and the mod's directories at the archive root. Include a stable `id` in the manifest. Otherwise `ZipModLoader` derives the ID from the archive name, so renaming the file can change the mod ID.

```filestree
my_mod.zip/
├── manifest.json
├── src/
│   └── MyCode.cs
├── scenarios/
│   └── my_scene.scenario
├── items/
│   └── rations.json
├── backgrounds/
│   └── my_bg.png
└── locale/
    └── en.properties
```

## Creating the archive

From the mod's parent directory, run the following command. It archives the contents of `my_mod/` directly.

```bash
(cd my_mod && zip -r ../my_mod_v0.1.0.zip .)
```

To package from Python, pass the mod folder as the archive's root directory.

```python
import shutil

shutil.make_archive("my_mod_v0.1.0", "zip", root_dir="my_mod")
```

## Discovery and loading

`UserDataModScanner` and `GameDirModScanner` find archives and folders in the mod roots. `ZipModLoader` recognizes `.zip` files, and `ZipModFileProvider` indexes entries with case-sensitive paths. Entries are read on demand. The kernel reads the manifest, discovers assets, and compiles code through the same pipeline as folder mods. See [Resource loaders](../../resources/loaders/).

## Testing the packaged mod

Place the archive in `mods/`, move the original folder outside the scanned roots, launch the game and check the log. The repository has a sample archive at `tests/fixtures/mods/test_mod.zip`.

When multiple candidates have the same mod ID, `ModDiscoveryService` checks root priority first. At the same priority, the higher `version` wins. If the versions also match, the first discovered candidate wins. The package format does not affect this decision.

## Manifest version

Use a version such as `1.2.0` to track releases and to let the loader compare matching mod IDs.

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "1.2.0",
  "author": "you",
  "description": "..."
}
```

## Working with archived assets

Repack the archive after making changes and restart the game to test it. Use folders for development and file-level reloads. `GetFileSystemPath()` returns `null` for archived files. Resolvers that need a filesystem path, such as the shader resolver, can extract those resources to the mod cache. Archives with many entries take more time and memory to index.
