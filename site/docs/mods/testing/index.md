# Launching, testing and diagnostic tools

Use Godot 4.6.3 .NET and .NET SDK 10.0.201 or a newer stable .NET 10 feature band. `dotnet build Cthangover.csproj` builds the kernel. Mods under `mods/` compile at runtime with Roslyn, so also check the runtime compilation log.

## Choosing a game or scene

Pass user arguments to Godot after `--`.

```text
godot --path . -- --game=novel_template --new
godot --path . -- --game=rpg_plus --load=slot_1
godot --path . -- --game=junior_reaper_paper_grief --new
godot --path . -- --game=rpg_plus --new --with-mods=rpg_object_editor --studio
```

| Argument | Effect |
| --- | --- |
| `--game=<collection_id>` | Load the collection and enter its game. |
| `--new`, `--load=<slot>` | Start a new game or load the specified save slot. New game is the default. |
| `--with-mods=a,b` | Add the named mods and their required dependencies for this run. |
| `--all-mods` | Load all ordinary installed mods. Fixtures and inactive test suites stay excluded. |
| `--frontend` | Load the frontend selection unless an explicit game or all-mods selection takes precedence. |
| `--scene=<logical_id>` | Navigate after boot to a registered logical scene. Unknown IDs log an error and keep normal launcher behavior. |
| `--tile-renderer=topdown` / `isometric` | Override the collection's tile renderer. |
| `--studio` | Open Scenario Studio when available. |
| `--hot-reload`, `--no-hot-reload` | Override the default file-watching policy. |
| `--wait-for-debugger` | Show the attach-debugger dialog before boot. |

The selection order is `--all-mods`, `--game=`, `--frontend`, then the all-mods fallback for development arguments such as `--scene=`, `--itest=` and `--run-tests`. Without any of these, only the frontend loads. Give Godot a `.tscn` as its positional main-scene argument if you need a native scene.

## Unified runner

```text
dotnet run --project tests/Cthangover.TestRunner -- --list
dotnet run --project tests/Cthangover.TestRunner -- --test unit --filter <VSTest-expression>
dotnet run --project tests/Cthangover.TestRunner -- --mod <id> --filter <pattern>
dotnet run --project tests/Cthangover.TestRunner -- --test resource_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test locale_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test coverage
```

Without a selector, the runner executes the default suite in `tests/tests.manifest.json`. Entries with `requiresExplicitSelection: true` require their exact test ID. `--no-build` verifies existing build artifacts. See reports and launch logs in `tests/artifacts/runs/<run-id>/`. Exit code 0 means the checks passed.

xUnit tests are in `tests/Cthangover.Tests`. Mod unit tests declared in `test_sources` compile into a separate test assembly. Launch them directly with `--run-tests [--mod=<id>]`. GUI suites declared in `test_suites` mount as `<host>__<suite>` when an activation prefix matches or when `--with-test-suites` is set. For a fixture in `tests/fixtures/mods/`, use `--test-fixtures` and select it with `--with-mods=<id>`. Windowed checks need a real renderer and display.

In the shared `/workspace` environment, use `hostserver/client.py action` for full test suites and heavy jobs on the Windows host. Provide `--description-ru`, then wait with `action-status <id> --wait` and inspect the exit code and logs. Run a single selected test or component inside a container. See `/workspace/AGENTS.md` and `/workspace/hostserver/README.md`.

## Autoplay and capture

`--choices=0,1 --timeout=30` activates `dialog_base__autoplay` to advance dialogue and pick numbered answers. `--dialogs=N` finishes after N dialogs in games with continuous hub activity. Inspect `[TEST_RESULT]`, errors, and compilation logs.

Use `--itest=doc_shots --doc-steps=<file> --shots=<directory>` with a game to activate `dialog_base__doc_shots`. It can switch scenes, operate panels, send input and save actual frames. `cthangover_game__site_shots` and `site/make-shots.ps1` prepare site frames. Keep source captures and analysis outside mod repositories.

## Validator and atlases

`validator` checks data and scenario references, schemas, conditions, and unknown parameters. `resource_atlas` finds resources used without a transitive dependency, conflicting providers, and patches without a dependency. It scans map event scripts and teleport links. Missing providers produce warnings.

`locale_atlas` maps string declarations and uses. Undeclared keys, invalid text or encoding, and contradictory declarations are errors. Missing translations are warnings and use fallback text. The locale editor reads the scan and writes to the owning mod's locale files.

Direct `--resource-atlas` and `--locale-atlas` runs write reports and exit. Add `--with-test-suites` to include dormant test resources in the audit.

## Screenshot color

Keep the normal renderer and `rendering/viewport/hdr_2d=true`. Use `Cthangover.Mods.Interface.View.ViewportCapture.SavePng(viewport, path)` or `Take(viewport)`, and dispose any image returned by `Take`. The helper converts linear RGB from rendering-device HDR 2D to sRGB before 8-bit quantization. It skips the conversion when Compatibility already returns encoded color. `Convert(Rgba8)` alone does not perform it. Check one frame before a series.
