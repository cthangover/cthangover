# In-process test runs

Use the development endpoint to inspect runs without opening a report file. The flags and commands below use the same local authorization as other DebugHost commands. `--no-development-control` blocks them.

| Command | Parameters and result |
| --- | --- |
| `tests.list` | With no suite, lists enabled suite IDs. With `suite` and optional case glob `filter`, discovers cases and their `live_safe` declaration. `view="runs"` lists retained run summaries. Use `offset` and `limit` (1–50). |
| `tests.run` | `suite`, optional case glob `filter`, required UUID `operation_id`. Returns `run_id` and starts execution. Existing sessions admit only tests marked `[ModTest(..., LiveSafe = true)]`. They run without the launcher test mode’s global scene and registry reset. |
| `tests.status` | Optional `run_id`, latest by default. Returns state, outcome counts, running case and known remaining count. The remaining count can be null during startup suite discovery. |
| `tests.results` | `run_id`, `view="outcomes"` by default, optionally `failed_only`, `test`, `offset`, `limit`. `view="toc"` reads only summaries and attachment IDs. Use `after`, `through`, `test`, `step`, `name`, `kind`, `violations_only` to narrow the page. Continue with `next` and the returned `through_id`. |
| `tests.results` | `view="entry"` with `id`, optional row `offset`, `limit` and `columns` for selected content. `view="aggregate"` with `id`, `column`, optional row bounds computes min, average, p95 and max in the game. |
| `tests.attachment` | `run_id`, entry `id`, `sha256`, byte `offset`, `length` up to 512 KiB (default 32 KiB). Returns a Base64 chunk and the next byte offset. |
| `tests.results.ack` | `run_id`. Releases the consumed result and its attachments. Call only after retrieving what you need. |

Each command accepts only the fields listed for it, and for `tests.results` only the fields of the selected `view`. A value outside a stated range is refused rather than clamped. Request `{"command":"describe","name":"tests.results"}` for the exact schema. Without `run_id`, `tests.status`, `tests.results` and `tests.attachment` use the latest run. An unknown `run_id` is refused. `tests.status` reports `idle` only before the first run. `tests.results.ack` requires `run_id`.

```json
{"command":"tests.results","run_id":"<run>","view":"toc","kind":"metric","violations_only":true,"limit":10}
```

### Read over a reusable local connection

Use `keep_connection:true` on sequential `tests.results` and `tests.attachment` requests
over a single same-user local pipe. Wait for each newline-terminated response before
sending the next request. The server confirms that the connection stays open with
`connection_open:true`. A request without this confirmation uses the one-request
protocol. The server allows at most 128 requests and five seconds after the first
reply on an open report connection. Close the connection when selection is complete.
Send acknowledgement and other mutations on a separate ordinary request.

For a JPEG review frame, request up to 512 KiB, then continue with the returned offset
if more data remains. The lifetime, hash verification and authorization rules are
unchanged. The default 32 KiB still works with previous clients and older servers.

```json
{"command":"tests.attachment","run_id":"<run>","id":123,"sha256":"<64 hex digits>","offset":0,"length":524288,"keep_connection":true}
```

For diagnostics, `io_timing:true` adds `transport_timing.dispatch_ms` and
`transport_timing.json_ms` on local report reads. Attachment results also include
`encoding_ms` for the base64 conversion. The client can time
the full exchange and connection open. Dispatch includes time waiting on the game
thread. The reported JSON time covers serialization before timing fields and UTF‑8
framing. These optional values never affect cursors or chunk contents.

A test case can publish [typed evidence](debug-host-test-data.md) independently of the [journal](debug-host-log.md). Use the same run, case and step identifiers to find diagnostics. The runner retains up to four outcome ledgers. Test report payloads have separate quotas and may be evicted sooner.

Live execution relies on author opt-in. Use a dedicated test launch for tests that replace the scene, change settings globally, create a save or use suite-wide reset. The launcher continues to support such tests.

## File output

Launch dedicated tests with `--run-tests --test-results-in-memory --development-control` to skip the ordinary report files. Pass `--test-report-export` to write the usual JSON and JSONL files from the same run ledger. Existing unattended launches without the in-memory flag retain the file report and `[TEST_RESULT]` lines.

In the in-memory launch, `--test-log-files=off` is the default for managed log files. Use `--test-log-files=errors` for the managed error file or `--test-log-files=all` to reproduce file logging for a paired measurement. The journal and protocol results remain available. The separate execution-context CI runner retains its private sink contract. Godot's native desktop file logger is independent. A disposable project can disable it in its own project override. Otherwise keep its native log in the temporary user directory and remove that directory after the run. [Godot native file logging](https://docs.godotengine.org/en/4.6/classes/class_projectsettings.html#class-projectsettings-property-debug-file-logging-enable-file-logging-pc)

## Finish a dedicated run

Set `--test-report-wait=60` to leave the completed process available for 60 seconds. The accepted range is 1–600 seconds. Poll `tests.status`, retrieve the needed result pages, acknowledge the run and call `app.quit`. After acknowledgement the client has up to five seconds, bounded by the original deadline, to send the shutdown request. At timeout the launcher exits normally with the test success or failure exit code. For a client-requested quit use the report's `success` field as the test verdict and the process exit code as the cleanup verdict.

## Reuse a benchmark cache

`DebugClient/benchmark/benchmark_test_run.py` starts a dedicated test launch from an exclusive host lease. Check that the desktop is free first, supply your existing `--lease-marker`, and hold the lease until the owned process has exited. The wrapper prints outcomes and, with `--toc`, attachment metadata. It acknowledges the result, requests normal exit without a discard flag, and removes its private settings, saves, scratch data and native log after exit. A process still alive leaves its lease receipt available to the calling harness.

By default the wrapper reads immutable artifacts from a shared benchmark profile under the OS temporary directory. The private overlay receives misses, usage markers and invalidations. Use `--populate-cache` only for conditioning. It publishes new cache keys after the process has stopped while the exclusive lease is still held. Use `--cold` for a completely private cache or `--warm-profile` to select a dedicated shared profile. The native log stays in the disposable profile unless `--native-log` requests an export. Request `--sheet <review.jpg>` and selected `--shot <attachment-name>` to compose a single JPEG before acknowledging the report.

The shared base covers mod and test assemblies, model scenes, model pages and validated terrain artifacts. The terrain mod uses its normal writable path for misses and leaves seed receipts untouched.

The wrapper can also reuse Godot's shader and Vulkan cache files. It associates them with the engine executable and mounts protected file links in the private profile. Godot validates Vulkan blobs against the GPU and driver before using them. New shader keys can be written to the overlay. Updates to a linked native file stay in memory during the measurement. An explicit conditioning run gives both native caches private writable paths and can publish new snapshots after the process exits. The wrapper reports the size of seed links separately from overlay files.

A timed-out test retains its timeout outcome. The engine allows up to 500 ms for the cancelled task to unwind. If it returns, the normal recovery runs and the next case starts. A callback that keeps running can still mutate the global scene, so the engine reports the blocked remainder and ends the run when it cannot guarantee isolation.

On a dedicated benchmark launch, `--resume-blocked` can run those blocked cases in a fresh process after the original one has exited. It preserves the original timeout result and reports the continuation runs. The same wall-time budget applies across the attempts. Collect a review sheet from a single run without this option.
