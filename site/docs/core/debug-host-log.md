# In-process journal

Use `log.mark` before an action to bookmark the current sequence. Use `log.summary` afterwards to find errors or repeat traffic, then `log.query` to retrieve a small interval. These commands do not open log files and are blocked by `--no-development-control`.

```json
{"command":"log.mark","name":"meadow-reload","operation_id":"3a5cc5ce-c581-4146-be38-cbeb7ca33fad"}
```

```json
{"command":"log.summary","mark":"meadow-reload"}
```

```json
{"command":"log.query","mark":"meadow-reload","min_level":"warning","mod":"terrain_base","max":20,"context":2}
```

## Select a bounded interval

| Argument | Meaning |
| --- | --- |
| `since`, `through` | Read above the exclusive lower sequence through the inclusive upper sequence. The first page takes its upper value from the journal when `through` is omitted. |
| `mark`, `min_seq`, `max_seq` | An optional bookmark as a lower bound and optional inclusive sequence bounds. All bounds apply together. |
| `level`, `min_level` | Exact and minimum severity, each one of `debug`, `message`, `warning` or `error`. |
| `category`, `mod`, `contains`, `regex` | Case-insensitive exact category and source mod, case-insensitive message substring, and a distinct case-sensitive .NET regular expression. Regex uses a non-backtracking engine, has a length limit and times out per record. Unsupported expressions are rejected. |
| `code`, `missing` | Case-insensitive exact matches on the structured string fields of those names. The maximum lengths are 128 and 512 characters respectively. Records without the requested field do not match. |
| `from_utc`, `to_utc`, `min_frame`, `max_frame` | Inclusive UTC timestamp and engine frame bounds. A record without a frame is excluded when a frame bound is supplied. |
| `operation_id_filter`, `run_id`, `test_id`, `step_id` | Exact correlation selectors. The envelope's `operation_id` identifies the DebugHost request itself. |
| `max`, `max_bytes` | At most 1–256 entries, default 100. At most 4–128 KiB UTF‑8 per result, default 128 KiB. |
| `counts_only`, `collapse`, `context` | Request counts by severity and category, group repeat messages by severity/category/source mod, or request 0–12 adjacent records per match. Context is only for ordinary pages. |

Reuse the returned `through` as the upper bound and send `next` as the new `since` while `has_more` is true. The cursor advances over checked records, including nonmatches. A page may be empty and still have another page. Each request scans up to 4,096 records, with a work budget on filtering. Counts, summaries and repeat groups describe the examined page. The same record can appear as neighbor context on another page. An entry that is individually too large has `response_truncated=true` and its sequence, so the client can retry that interval with a higher byte limit.

`log.summary` accepts the same interval and selectors. It returns counts, the most repeated messages, the first errors, and explicit exceptions with their type and top frame. `log.mark` replaces a named bookmark and returns its `next` and `utc`. Bookmarks are limited to 128 per process, with names up to 64 characters. They do not pin records. A cursor older than the retained history yields `history_truncated=true`. Inspect `oldest`, `latest`, `evicted`, and `oversize_dropped` before treating counts as complete.

## Diagnose a failed scene or script

After a rejected `script.run`, query `debug_script.reference_mod_unloaded` for the
requested mod, or `debug_script.reference_assembly_missing` for a loaded mod without
a usable assembly. The record carries that mod ID in both `mod` and `fields.missing`.
`operation_id_filter` restricts the result to the original request. A rejected
`scene.switch` for an unknown name logs `scene.not_registered` with that logical
scene name in `fields.missing`. For an admitted scene that fails during preparation,
query `scene.preparation_failed` for the location and stage, then query the owner's
records in the same interval. A missing compiler dependency uses
`mod_compile.dependency_failed` and names the dependency in `fields.missing`.

```json
{"command":"log.query","mark":"meadow-reload","mod":"terrain_base","code":"runtime_cache.unsupported_category","missing":"terrain","max":10}
```

This terrain cache event indicates an incompatible running core. The report names the
requested category and cache family. The shared benchmark wrapper requires a fresh
core build before it starts a process.

## Produce correlated entries

`GameLogger.LogStructured` accepts detached scalar fields, an explicit source mod and an optional exception. Existing `GameLogger.Log` calls also enter the journal. Ordinary log lines inherit available scope identifiers from `DiagnosticScope.Enter`. Context flows across managed awaits, tracked work that writes after its scope closes reports `late=true`. The current main-thread frame is recorded when available, and background producers use the last published value. The journal stores up to 16,384 records or 8 MiB of conservatively charged data, whichever limit is reached first. Console, recent-line, file and `errors.pull` behavior remains available through its existing interface.
