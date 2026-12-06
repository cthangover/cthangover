# In-process test runs

Use the development endpoint to inspect runs without opening a report file. The flags and commands below use the same local authorization as other DebugHost commands. `--no-development-control` blocks them.

| Command | Parameters and result |
| --- | --- |
| `tests.list` | With no suite, lists enabled suite IDs. With `suite` and optional case glob `filter`, discovers cases and their `live_safe` declaration. `view="runs"` lists retained run summaries. Use `offset` and `limit` (1–50). |
| `tests.run` | `suite`, optional case glob `filter`, required UUID `operation_id`. Returns `run_id` and starts execution. Existing sessions admit only tests marked `[ModTest(..., LiveSafe = true)]`. They run without the launcher test mode’s global scene and registry reset. |
| `tests.status` | Optional `run_id`, latest by default. Returns state, outcome counts, running case and known remaining count. The remaining count can be null during startup suite discovery. |
| `tests.results` | `run_id`, `view="outcomes"` by default, optionally `failed_only`, `test`, `offset`, `limit`. `view="toc"` reads only summaries and attachment IDs. Use `after`, `through`, `test`, `step`, `name`, `kind`, `violations_only` to narrow the page. Continue with `next` and the returned `through_id`. |
| `tests.results` | `view="entry"` with `id`, optional row `offset`, `limit` and `columns` for selected content. `view="aggregate"` with `id`, `column`, optional row bounds computes min, average, p95 and max in the game. |
| `tests.attachment` | `run_id`, entry `id`, `sha256`, byte `offset`, `length` up to 32 KiB. Returns a Base64 chunk and the next byte offset. |
| `tests.results.ack` | `run_id`. Releases the consumed result and its attachments. Call only after retrieving what you need. |

```json
{"command":"tests.results","run_id":"<run>","view":"toc","kind":"metric","violations_only":true,"limit":10}
```

A test case can publish [typed evidence](debug-host-test-data.md) independently of the [journal](debug-host-log.md). Use the same run, case and step identifiers to find diagnostics. The runner retains up to four outcome ledgers. Test report payloads have separate quotas and may be evicted sooner.

Live execution relies on author opt-in. Use a dedicated test launch for tests that replace the scene, change settings globally, create a save or use suite-wide reset. The launcher continues to support such tests.

## File output

Launch dedicated tests with `--run-tests --test-results-in-memory --development-control` to skip the ordinary report files. Pass `--test-report-export` to write the usual JSON and JSONL files from the same run ledger. Existing unattended launches without the in-memory flag retain the file report and `[TEST_RESULT]` lines.

In the in-memory launch, `--test-log-files=off` is the default for managed log files. Use `--test-log-files=errors` for the managed error file. This selection keeps the journal and protocol results available. The separate execution-context CI runner retains its private sink contract. Godot's native desktop file logger is independent. A disposable project can disable it in its own project override. Otherwise keep its native log in the temporary user directory and remove that directory after the run. [Godot native file logging](https://docs.godotengine.org/en/4.6/classes/class_projectsettings.html#class-projectsettings-property-debug-file-logging-enable-file-logging-pc)

## Finish a dedicated run

Set `--test-report-wait=60` to leave the completed process available for 60 seconds. The accepted range is 1–600 seconds. Poll `tests.status`, retrieve the needed result pages, acknowledge the run and call `app.quit`. After acknowledgement the client has up to five seconds, bounded by the original deadline, to send the shutdown request. At timeout the launcher exits normally with the test success or failure exit code. For a client-requested quit use the report's `success` field as the test verdict and the process exit code as the cleanup verdict.

## Reuse a benchmark cache

`DebugClient/benchmark/benchmark_test_run.py` starts a dedicated test launch from an exclusive host lease. Check that the desktop is free first, supply your existing `--lease-marker`, and hold the lease until the owned process has exited. The wrapper prints outcomes and, with `--toc`, attachment metadata. It acknowledges the result, requests normal exit without a discard flag, and removes its private settings, saves, scratch data and native log after exit. A process still alive leaves its lease receipt available to the calling harness.

By default the wrapper reuses three cache directories (assemblies, models and model pages) from one benchmark profile under the OS temporary directory. They are writable under the exclusive lease. Use `--cold` to keep those directories private to the run, or `--warm-profile` to name a specific shared benchmark profile. With no explicit `--native-log` export, the native logger's files stay in the disposable profile. Use `--help` for the project, engine, fixture, suite and test selectors.
