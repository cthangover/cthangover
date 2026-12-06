namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System;
    using System.Diagnostics;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Games;
    using Cthangover.Core.Games.LaunchParameters;
    using Cthangover.Core.Mods.Testing;

    /// <summary>Exposes test outcomes and report tables without opening artifact files.</summary>
    public sealed class ModDevelopmentTestsCommand : IModDevelopmentCommand
    {
        private static readonly JsonSerializerOptions Protocol = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
        };

        /// <inheritdoc />
        public IReadOnlyCollection<string> Commands { get; } =
            new[] { "tests.list", "tests.run", "tests.status", "tests.results", "tests.attachment", "tests.results.ack" };

        /// <inheritdoc />
        public string Description { get; } = "List suites and recent runs; run LiveSafe tests; read progress, paged outcomes, report entries and attachment chunks; acknowledge consumed results.";

        /// <inheritdoc />
        public Task<JsonNode> ExecuteAsync(ModDevelopmentContext context, string command, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (GameLaunchArgs.Startup.Contains<NoDevelopmentControlParameter>()
                || GameLaunchArgs.Current.Contains<NoDevelopmentControlParameter>())
                throw new InvalidOperationException("Development control is disabled for this process.");
            var input = context.Request;
            var run = ModTestRuns.Find(Text(input, "run_id"));
            var answer = command switch
            {
                "tests.list" => List(input, token),
                "tests.run" => Start(context),
                "tests.status" => Encode(run == null ? new { state = "idle" } : Status(run)),
                "tests.results" => Results(RequireRun(run), input),
                "tests.attachment" => ReadAttachment(RequireRun(run), input),
                "tests.results.ack" => Acknowledge(context),
                _ => throw new ArgumentException("Unknown test command."),
            };
            return Task.FromResult(answer);
        }

        private static JsonNode List(JsonObject input, CancellationToken token)
        {
            var suite = Text(input, "suite");
            var filter = Text(input, "filter");
            var offset = Number(input, "offset", 0, 0, int.MaxValue);
            var limit = Number(input, "limit", 30, 1, 50);
            if (Text(input, "view") == "runs")
                return Encode(new { runs = ModTestRuns.Snapshot().Reverse().Skip(offset).Take(limit).Select(Status) });
            var modules = ModTestEngine.EligibleModules(suite);
            if (suite == null)
            {
                var ids = modules.Select(mod => mod.Id).Where(id => Matches(id, filter)).ToArray();
                return Encode(new { suites = ids.Skip(offset).Take(limit), total = ids.Length, next = Next(offset, limit, ids.Length) });
            }
            if (ModTestRuns.IsRunning)
                throw new InvalidOperationException("Cannot discover suites while a test run is active.");
            var selected = modules.SingleOrDefault() ?? throw new ArgumentException("Unknown test suite: " + suite);
            var assembly = ModTestEngine.CompileTestAssembly(selected, token)
                ?? throw new InvalidOperationException("The selected test suite did not compile.");
            var tests = ModTestDiscovery.Discover(assembly)
                .Where(test => ModTestFilter.Matches(test.Name, filter)).ToArray();
            return Encode(new
            {
                suite,
                tests = tests.Skip(offset).Take(limit).Select(test => new { test.Name, test.TimeoutSeconds, test.Skip, test.LiveSafe }),
                total = tests.Length,
                next = Next(offset, limit, tests.Length)
            });
        }

        private static JsonNode Start(ModDevelopmentContext context)
        {
            var operation = context.Require("operation_id");
            if (!Guid.TryParse(operation, out _)) throw new ArgumentException("operation_id must be a GUID.");
            var run = ModTestEngine.StartLive(context.Require("suite"), Text(context.Request, "filter"), operation);
            context.MarkChanged();
            return Encode(new { run_id = run.Id, state = "running" });
        }

        private static object Status(ModTestRun run)
        {
            var latest = run.Running && run == ModTestRuns.Latest ? ModTestProgress.Current : null;
            var entries = run.Running ? run.Ledger.SnapshotEntries() : null;
            var passed = entries?.Count(e => e.Status == ModTestStatus.Passed) ?? run.TerminalTotals.Passed;
            var failed = entries?.Count(IsFailure) ?? run.TerminalTotals.Failed;
            var skipped = entries?.Count(e => e.Status == ModTestStatus.Skipped) ?? run.TerminalTotals.Skipped;
            return new
            {
                run_id = run.Id,
                run.Mode,
                run.CreatedUtc,
                state = run.Running ? "running" : run.Acknowledged.IsCompleted ? "acknowledged" : "completed",
                success = run.Running ? (bool?)null : run.Success,
                failure = Clip(run.Failure),
                passed, failed, skipped,
                remaining = !run.Running ? 0 : run.PlanComplete ? Math.Max(0, run.KnownTests - passed - failed - skipped) : (int?)null,
                current = latest == null ? null : new { suite = latest.ModId, test = latest.TestId, latest.Index, latest.Total, latest.CaseSeconds }
            };
        }

        private static JsonNode Results(ModTestRun run, JsonObject input)
        {
            if (run.Acknowledged.IsCompleted) throw new InvalidOperationException("This test report was acknowledged and released.");
            return (Text(input, "view") ?? "outcomes") switch
            {
                "outcomes" => Outcomes(run, input),
                "toc" => TableOfContents(run, input),
                "entry" => Entry(run, input, false),
                "aggregate" => Entry(run, input, true),
                _ => throw new ArgumentException("Unknown test result view."),
            };
        }

        private static JsonNode TableOfContents(ModTestRun run, JsonObject input)
        {
            var after = Long(input, "after", 0);
            var page = ModTestDataStore.Shared.List(run.Id, after, Number(input, "limit", 30, 1, 50),
                Text(input, "test"), Text(input, "step"), Text(input, "name"), Text(input, "kind"),
                Flag(input, "violations_only"), input["through"]?.GetValue<long>())
                ?? new ModTestDataStore.Page(Array.Empty<ModTestDataStore.Entry>(), after, null, 0, 0, false, 0);
            if (Flag(input, "failed_only"))
            {
                var failures = run.Ledger.SnapshotEntries().Where(IsFailure)
                    .Select(entry => (entry.ModId, entry.TestName)).ToHashSet();
                page = page with { Entries = page.Entries.Where(e => failures.Contains((e.Suite, e.Test))).ToArray() };
            }
            return Encode(page);
        }

        private static JsonNode Entry(ModTestRun run, JsonObject input, bool aggregate)
        {
            var id = RequiredEntry(input);
            EnsureBelongs(run, id);
            object value = aggregate
                ? ModTestDataStore.Shared.Aggregate(id, Text(input, "column"), Number(input, "offset", 0, 0, int.MaxValue),
                    input["limit"]?.GetValue<int>())
                : ModTestDataStore.Shared.Select(id, Number(input, "offset", 0, 0, int.MaxValue),
                    Number(input, "limit", 64, 1, 128),
                    input["columns"] is JsonArray values ? values.Select(v => v.GetValue<string>()).ToArray() : null);
            return Encode(value ?? throw new ArgumentException("Unknown or expired test report entry."));
        }

        private static JsonNode Outcomes(ModTestRun run, JsonObject input)
        {
            var offset = Number(input, "offset", 0, 0, int.MaxValue);
            var limit = Number(input, "limit", 30, 1, 50);
            var filter = Text(input, "test");
            var failedOnly = Flag(input, "failed_only");
            var matches = run.Ledger.SnapshotEntries()
                .Where(e => Matches(e.TestName, filter) && (!failedOnly || IsFailure(e))).ToArray();
            return Encode(new
            {
                run_id = run.Id,
                outcomes = matches.Skip(offset).Take(limit).Select(e => new
                {
                    suite = e.ModId, test = e.TestName, e.Status, e.DurationMs,
                    message = Clip(e.Message), log_lines = e.Log.Count,
                }),
                total = matches.Length,
                next = Next(offset, limit, matches.Length)
            });
        }

        private static JsonNode ReadAttachment(ModTestRun run, JsonObject input)
        {
            var id = RequiredEntry(input);
            EnsureBelongs(run, id);
            var blob = ModTestDataStore.Shared.ReadBlob(id, Text(input, "sha256"), Number(input, "offset", 0, 0, int.MaxValue),
                Number(input, "length", 32768, 1, ModTestDataStore.MaximumChunkSize))
                ?? throw new ArgumentException("Unknown or expired attachment.");
            if (!Flag(input, "io_timing"))
                return Encode(blob);
            var started = Stopwatch.GetTimestamp();
            var result = Encode(blob).AsObject();
            result["encoding_ms"] = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            return result;
        }

        private static void EnsureBelongs(ModTestRun run, long id)
        {
            var page = ModTestDataStore.Shared.List(run.Id, id - 1, 1, throughId: id);
            if (page?.Entries.Length != 1) throw new ArgumentException("Unknown test report entry in this run.");
        }

        private static JsonNode Acknowledge(ModDevelopmentContext context)
        {
            var run = RequireRun(ModTestRuns.Find(context.Require("run_id")));
            ModTestRuns.Acknowledge(run);
            context.MarkChanged();
            return Encode(new { run_id = run.Id, acknowledged = true });
        }

        private static bool IsFailure(ModTestEntry entry) => entry.Status is ModTestStatus.Failed or ModTestStatus.Timeout or ModTestStatus.Error;
        private static bool Matches(string value, string filter) => filter == null || value.Contains(filter, StringComparison.OrdinalIgnoreCase);
        private static string Clip(string value) => value?.Length > 1024 ? value[..1024] : value;
        private static int? Next(int offset, int limit, int total) => offset < total && total - offset > limit ? offset + limit : null;
        private static string Text(JsonObject input, string key) => input[key]?.GetValue<string>();
        private static bool Flag(JsonObject input, string key) => input[key]?.GetValue<bool>() == true;
        private static long Long(JsonObject input, string key, long fallback) => input[key]?.GetValue<long>() ?? fallback;
        private static ModTestRun RequireRun(ModTestRun run) => run ?? throw new ArgumentException("Unknown test run.");
        private static JsonNode Encode(object value) => JsonSerializer.SerializeToNode(value, value.GetType(), Protocol);

        private static long RequiredEntry(JsonObject input)
        {
            var value = Long(input, "id", 0);
            return value > 0 ? value : throw new ArgumentException("id must be a positive entry ID.");
        }

        private static int Number(JsonObject input, string key, int fallback, int minimum, int maximum)
        {
            var value = input[key]?.GetValue<int>() ?? fallback;
            return value >= minimum && value <= maximum
                ? value : throw new ArgumentException($"{key} must be between {minimum} and {maximum}.");
        }
    }
}
