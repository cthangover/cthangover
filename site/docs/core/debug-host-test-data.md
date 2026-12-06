# Publishing test data in memory

A mod test receives a `ModTestContext.Reports` publisher. A report belongs to the current run, suite and case. A named step also correlates diagnostics emitted within its scope, including across awaits.

```csharp
using System.Text.Json.Nodes;

// In a method marked with ModTest:
using (context.Reports.BeginStep("ridge"))
{
    context.Reports.Metric("gpu.p95", 18.4, "ms", maximum: 25);
    context.Reports.Series("frames", new[] { "frame", "gpu_ms" }, new JsonArray(
        new JsonArray(1, 13.1),
        new JsonArray(2, 15.6)));
    context.Reports.Json("camera", new JsonObject { ["horizontal_fov"] = 75 });
}
```

- `Metric` accepts a finite number, an optional unit, and optional inclusive upper and lower bounds. The table of contents includes the number and whether either bound was violated.
- `Series` accepts numeric cells and nulls. `Table` also accepts flags and strings of up to 1,024 characters. Each row has one cell per named column. Both accept up to 32 distinct columns and 32,768 rows.
- `Json` accepts a JSON document with nesting up to 32 levels. `Blob` accepts bytes already encoded by the producer and a content type. Capture images with the game's shared viewport capture API and encode them before publication. The store owns a copy.
- Each method returns whether the entry was retained and accepts an optional schema version and frame number. Pass the observation's frame explicitly when the measurement records it. Closing the case prevents further publications.

The store keeps up to 32 MiB of payloads and conservatively charged metadata and up to 4,096 entries across up to 64 runs. The per-case limits are 4 MiB of payload and 512 entries. Within these limits, the store reserves room for metrics. Completed cases can lose their older payloads to quota pressure. Active case data cannot be evicted to admit another publication. The table of contents marks retained, rejected and evicted entries where their headers still fit. Dropped byte totals cover known sizes, and the unknown-size drop count identifies interrupted encodes. Publication never waits for a slot when the four concurrent payload encoders are busy.

Use the [DebugHost test command reference](debug-host.md) to read the table of contents first. Its cursor applies to a fixed high-water entry ID. Payload selection supports row offsets and explicit column projection. Numeric aggregation returns minimum, mean, nearest-rank p95, maximum and count over the requested row range, excluding null and nonnumeric cells. Selected row or document content is capped at 120 KiB before the response envelope. Use explicit hash-checked chunks of up to 512 KiB (32 KiB by default) for larger documents and attachments. Acknowledging a completed run releases its retained report data.

## Measurements in a live game

A diagnostic script can use `ModTestMeasurement.Begin(suite, name)` on the game thread while no test run is active. Publish through `Reports`, call `Complete()` after the last sample, then use `RunId` to read the result. Disposing an incomplete measurement preserves partial evidence and records an error.

`python DebugClient/wilderness_route.py --pid <pid> --tiers high --reenter` runs the named route in an existing game. It reads stage records from the journal and station data from the report channel, acknowledges each measurement and prints one JSON result. Raw frame series remain separately selectable. Pass `--sheet <review.jpg>` with up to 12 selected stations to compose a review sheet from checked in-memory attachments. Pass `--output <directory>` for explicit summary and PNG export in a controlled comparison.

The leased `DebugClient/benchmark/benchmark_live_run.py` wrapper can start a disposable review game and invoke this driver with its PID. Keep the lease until the process exits. To close after a planned return to the menu, pass `--return-to-menu` explicitly. The wrapper waits for the title scene instance before requesting normal shutdown. Use an existing DebugHost connection for a player-owned or editor session.

Pass `--with-mods <id,id>` to add installed mods to the selected game, or `--snapshot <directory>` to pin mod providers for a comparison. Use `--cold` for a disposable launch without the shared cache.
