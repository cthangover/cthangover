# Mod load order

The selected game or frontend decides which mods are candidates. Discovery first chooses one installation per mod ID by root priority, then by version within that root priority. The load order applies to the resulting active set. See [ZIP packaging](../zip/) for duplicate installation rules.

## Dependencies and versions

Declare dependencies in `manifest.json` using `modId[operator][version][?]`.

```json
{
  "id": "my_mod",
  "version": "0.1.0",
  "depends": ["ui_base>=0.1.0", "stats_base^0.1?"]
}
```

| Constraint | Meaning |
| --- | --- |
| `ui_base` | Any version. |
| `ui_base>=1` | At least the specified version. |
| `ui_base>1` | Greater than the specified version. |
| `ui_base<=2` | At most the specified version. |
| `ui_base<2` | Below the specified version. |
| `ui_base=1.0` | Exact segments after padding with `0`. `1.0` matches `1.0.0`. |
| `ui_base^1.0` | Match the given prefix only. `1.0` matches `1.0.5`, but `1.1.0` fails. |
| `ui_base>=1?` | Optional when absent from the selected set. If present, it must satisfy the constraint. |

For range comparisons, segments are compared numerically if both parse as integers, otherwise by ordinal string comparison. `=` and `^` compare segment text. A missing required mod, malformed declaration or mismatched loaded version removes the dependent from the active set. The filter runs again to propagate removals. Avoid dependency cycles.

`conflicts_with` appears in mod details and catalog metadata. The runtime leaves the declared mods eligible to load together.

## How mods are sorted

The kernel computes dependency depth first. A mod with no active dependencies has depth 0. A mod with dependencies comes one level after its deepest dependency. Present optional dependencies also affect depth. Order within the same depth follows positions in `user://mod_load_order.json`, then mod ID for unlisted mods. ID ordering ignores case.

```json
["ui_base", "stats_base", "my_mod"]
```

The finalized active order is saved as an array of IDs. New or removed entries are reconciled when the active set changes. Earlier IDs within a level load earlier. The Mods & Collections screen shows computed order, without manual reorder controls.

## Overriding resources

| Resource | Behavior |
| --- | --- |
| `shaders/, backgrounds/, music/` | A later mod can supply the same file key. |
| `Kind + Id` | Definitions with the same kind and ID replace the earlier definition. |
| `locale/*.properties` | Later strings replace earlier values with the same key. |
| `scenarios/*.scenario` | Different filenames contribute separate events. The last definition of the same basename wins even if it changes the target scene. Events have their own `priority` and `after:` order. |
| `scenes/*.json` | Same-scene definitions append backgrounds and merge fields such as nonempty `defaultAmbient`, `defaultScenario`, and `shell`, plus explicit `saveAllowed`. |
| `patches/**/*.json` | Plain patch arrays replace prior values. Use `$add` or `$remove` for edits. See [Array operations](../patches/arrays-and-identity.md). |

For new content, use unique IDs and paths. To intentionally override another mod's content, declare it in `depends` and reuse the resource's key. The resource atlas reports competing providers that lack a dependency relationship. Resolution may report overrides in the log or `ModConflictRegistry`.
