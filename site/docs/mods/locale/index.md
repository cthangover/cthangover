# Localization in mods

Store game strings in UTF-8 `.properties` files in your mod's `locale/` directory. The game loads these files for the selected language.

## Files and precedence

The loader reads `<lang>.properties` and every file directly under `locale/` ending in `_<lang>.properties`. `scenarios_en.properties` is a naming convention for dialogue, and its keys merge with the UI keys. Use one `key=value` per line. Surrounding whitespace is trimmed, and lines starting with `#` are comments. The loader splits at the first `=`.

Collection packages provide strings first, including game names and descriptions. Then enabled mods merge their strings in load order. Later values win. For installed but unloaded mods, the launcher also reads `mod_<id>_name` and `mod_<id>_desc` if those keys are still missing.

## Naming keys

Use stable keys. A mod can use a prefix for its own content, for example `characters/`, `items/`, `rooms/`, `quest/`, `settings/` or `ui/`. Item names and descriptions generally have `name` and `desc` suffixes. Quests use `{quest Name}/tag/{tag}` for journal stamps. Preserve formatting placeholders such as `{0}` and `{1}` across translations.

These lines come from the locale files of `menu_base`, `cthangover_game` and `cooking`.

```properties
settings/language = Language
settings/volume = Volume
characters/player/marao = Marao
mod_cooking_name = Cooking
```

## Dialogue keys

Put scenario text in `scenarios_<lang>.properties` and point `key=` to it. In this example `cooking/locale/scenarios_en.properties` supplies the Cook choice. Scenario text can supply fallback wording when a key is missing. An empty `select ""` with no prompt needs no key.

```properties
rooms/kitchen/opt_cook = Cook
```

```scenario
option "Cook" key=rooms/kitchen/opt_cook -> :cook
```

## Languages and API

The settings menu uses the order from `LanguageCode.Supported`.

| Language | Code |
| --- | --- |
| Russian | `ru` |
| English | `en` |
| Spanish | `es` |
| Chinese | `zh` |
| Japanese | `ja` |
| Korean | `ko` |
| Vietnamese | `vi` |

`LocaleLoader.LoadCurrentLanguage()` reads the active collection's `settings.language` or the saved setting, normalizes `en-US`, `en_us` and `EN` to `en`, and falls back to `ru` with a warning for an unsupported setting. `LoadLocale(locale)` builds a Godot `Translation`, replaces the resource for that locale and activates it. Pass the exact code when calling it directly.

From C#, `GodotTranslationProvider.Instance.Get(key)` returns `null` when Godot echoes an untranslated key. Callers can supply fallback text. Missing strings can appear as raw keys in UI paths without a fallback.

To add a language, extend `LanguageCode.Supported` and the corresponding language keys in `SettingsMenu`, provide the localized display name in `menu_base/locale/languages_<lang>.properties`, and add translations for your content.

## Validating files

`locale_atlas` scans installed mods, scenario and code references, collection text, `.tscn` files and locale encodings. Missing translations are warnings. Undeclared required keys, invalid encoding and conflicting declarations can be errors. Read `report.md` and `report.json` for source locations. The locale editor writes changes to the resource's owning mod.

```bash
godot --path . -- --locale-atlas --locale-out=res://tests/artifacts/locale_atlas
```
