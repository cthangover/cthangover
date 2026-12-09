namespace Cthangover.Tests.Mods.HotReload.Journal
{
    using System;
    using System.Linq;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Cthangover.Core.Mods.HotReload.Impls.Journal;
    using Cthangover.Tests.Mods.HotReload.Contracts.Fixtures;

    /// <summary>
    /// The typed journal commands <c>log.query</c>, <c>log.summary</c> and <c>log.mark</c> driven through the
    /// development command registry without a running game: strict input, the reply shapes, and the rule that a
    /// journal bookmark is diagnostics rather than a state change.
    /// </summary>
    [Collection(Cthangover.Tests.Mods.HotReload.Kernel.LaunchArgsCollection.Name)]
    public sealed class LogCommandContractTests
    {
        private static readonly ModDevelopmentGateState Quiet = new(false, null);
        private static readonly ModDevelopmentGateState TestRun = new(true, null);

        private static ModDevelopmentCommandRegistry Registry(params ModDevelopmentCommand[] extra)
        {
            var registry = new ModDevelopmentCommandRegistry();
            var commands = new ModDevelopmentCommand[] { new LogQueryCommand(), new LogSummaryCommand(), new LogMarkCommand() };
            var problems = registry.AddBatch("", new object(), commands.Concat(extra));
            Assert.True(problems.Count == 0, "The journal commands satisfy the registration checks: " + string.Join(" | ", problems));
            return registry;
        }

        private static Task<JsonObject> Run(ModDevelopmentCommandRegistry registry, JsonObject request, ModDevelopmentGateState gate)
            => registry.ExecuteAsync(null, request, gate, CancellationToken.None);

        private static Task<JsonObject> Run(ModDevelopmentCommandRegistry registry, string json, ModDevelopmentGateState gate)
            => Run(registry, JsonNode.Parse(json)!.AsObject(), gate);

        private static bool Ok(JsonObject reply) => reply["ok"]?.GetValue<bool>() == true;

        private static string Code(JsonObject reply) => reply["code"]?.GetValue<string>() ?? "";

        private static string Error(JsonObject reply) => reply["error"]?.GetValue<string>() ?? "";

        private static string UniqueMark() => "contract-" + Guid.NewGuid().ToString("N")[..16];

        [Fact]
        public void JournalCommands_AreTypedObserversAvailableDuringTestRuns()
        {
            var registry = Registry();
            foreach (var name in new[] { "log.query", "log.summary", "log.mark" })
            {
                var registration = registry.Find("", name);
                Assert.True(registration != null, $"{name} is registered as a kernel command");
                Assert.True(registration.Availability == ModDevelopmentAvailability.DuringTestRun,
                    $"{name} stays a read-only observer: test runs only, no transitions; declared {registration.Availability}");
                Assert.True(registration.InputSchema != null && registration.OutputSchema != null, $"{name} publishes input and output schemas for describe");
            }
        }

        [Fact]
        public async Task Query_MaxAboveRange_IsRefusedNotClamped()
        {
            var reply = await Run(Registry(), """{"command":"log.query","max":500}""", Quiet);
            Assert.True(!Ok(reply) && Code(reply) == "invalid_arguments", "The legacy query clamped max to 256; the typed contract refuses it: " + reply.ToJsonString());
            Assert.True(Error(reply).StartsWith("log.query: invalid arguments: invalid value 500 for field 'max': maximum allowed is 256 (allowed range 1..256)", StringComparison.Ordinal),
                "The refusal names the command, the field, the received value and the range: " + Error(reply));
            Assert.True(Error(reply).Contains("""{"command":"describe","name":"log.query"}""", StringComparison.Ordinal),
                "The refusal points to describe for the journal query contract: " + Error(reply));
        }

        [Fact]
        public async Task Summary_QueryOnlyField_IsAnUnknownField()
        {
            var reply = await Run(Registry(), """{"command":"log.summary","collapse":true}""", Quiet);
            Assert.True(!Ok(reply) && Code(reply) == "invalid_arguments", "collapse shapes query pages only and summary used to ignore it silently: " + reply.ToJsonString());
            Assert.True(Error(reply).Contains("unknown field 'collapse': accepted fields are category, code, contains, from_utc, level, mark, max_bytes, max_frame, max_seq, min_frame, min_level, min_seq, missing, mod, operation_id_filter, regex, run_id, since, step_id, test_id, through, to_utc", StringComparison.Ordinal),
                "The refusal names the field and lists exactly the summary's selectors: " + Error(reply));
        }

        [Theory]
        [InlineData("""{"command":"log.query","level":"WARNING"}""", "invalid value \"WARNING\" for field 'level': allowed values are debug, message, warning, error")]
        [InlineData("""{"command":"log.query","since":-1}""", "invalid value -1 for field 'since': minimum allowed is 0")]
        [InlineData("""{"command":"log.query","max_bytes":1000}""", "invalid value 1000 for field 'max_bytes': minimum allowed is 4096 (allowed range 4096..131072)")]
        [InlineData("""{"command":"log.query","context":13}""", "invalid value 13 for field 'context': maximum allowed is 12")]
        [InlineData("""{"command":"log.query","category":""}""", "invalid value \"\" for field 'category': it has 0 characters, the minimum allowed is 1")]
        [InlineData("""{"command":"log.query","counts_only":"yes"}""", "invalid type for field 'counts_only': expected boolean, received string \"yes\"")]
        [InlineData("""{"command":"log.summary","min_frame":1.5}""", "invalid value 1.5 for field 'min_frame': expected an integer")]
        [InlineData("""{"command":"log.mark"}""", "missing required field 'name' (string)")]
        [InlineData("""{"command":"log.mark","name":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}""", "it has 65 characters, the maximum allowed is 64")]
        public async Task StrictInput_RefusesWithFieldValueAndRule(string request, string expected)
        {
            var reply = await Run(Registry(), request, Quiet);
            Assert.True(!Ok(reply) && Code(reply) == "invalid_arguments", "The binder refuses the request before the command runs: " + reply.ToJsonString());
            Assert.True(Error(reply).Contains(expected, StringComparison.Ordinal), $"The refusal explains the broken rule '{expected}': " + Error(reply));
        }

        [Theory]
        [InlineData("""{"command":"log.query","context":2,"counts_only":true}""", "field 'context' received 2")]
        [InlineData("""{"command":"log.query","min_frame":9,"max_frame":3}""", "field 'min_frame' received 9, which exceeds max_frame 3")]
        [InlineData("""{"command":"log.summary","from_utc":"yesterday"}""", "field 'from_utc' received \"yesterday\", which is not an ISO 8601 timestamp")]
        [InlineData("""{"command":"log.query","regex":"(a)\\1"}""", "field 'regex' received \"(a)\\1\", which needs backtracking")]
        public async Task CrossFieldRules_AreRefusedByTheCommand(string request, string expected)
        {
            var reply = await Run(Registry(), request, Quiet);
            Assert.True(!Ok(reply) && Code(reply) == "command_rejected", "A rule the schema cannot express is refused by the command body: " + reply.ToJsonString());
            Assert.True(Error(reply).Contains(expected, StringComparison.Ordinal), $"The refusal names the field and received value ('{expected}'): " + Error(reply));
        }

        [Fact]
        public async Task Query_UnknownMark_NamesTheMarkAndHowToCreateIt()
        {
            var mark = UniqueMark();
            var reply = await Run(Registry(), new JsonObject { ["command"] = "log.query", ["mark"] = mark }, Quiet);
            Assert.True(Code(reply) == "command_rejected" && Error(reply).StartsWith($"log.query: field 'mark' received \"{mark}\"", StringComparison.Ordinal)
                && Error(reply).Contains("log.mark", StringComparison.Ordinal),
                "No bookmark of that name was created, so the query refuses and says how to create one: " + reply.ToJsonString());
        }

        [Fact]
        public async Task Mark_DuringTestRun_SucceedsWithoutAdvancingTheRevision()
        {
            var registry = Registry();
            var mark = UniqueMark();
            var reply = await Run(registry, new JsonObject { ["command"] = "log.mark", ["name"] = mark, ["operation_id"] = Guid.NewGuid().ToString("D") }, TestRun);
            Assert.True(Ok(reply), "A bookmark is diagnostics, so it is admitted during a test run and is no contract violation: " + reply.ToJsonString());
            Assert.True(reply["revision"]?.GetValue<long>() == 0 && registry.Revision == 0,
                "A bookmark does not change the game, so it must not advance the process revision: " + reply.ToJsonString());
            var result = reply["result"]!.AsObject();
            Assert.True(result["name"]?.GetValue<string>() == mark && result["next"]?.GetValue<long>() >= 0 && result["utc"] != null,
                "The reply keeps its name, next and utc fields: " + reply.ToJsonString());
        }

        [Fact]
        public async Task ReplyShapes_KeepTheirFieldsPerVariant()
        {
            var registry = Registry();
            var mark = UniqueMark();
            Assert.True(Ok(await Run(registry, new JsonObject { ["command"] = "log.mark", ["name"] = mark }, Quiet)), "The bookmark the reads start from is created");

            var page = (await Run(registry, new JsonObject { ["command"] = "log.query", ["mark"] = mark, ["max"] = 5 }, Quiet))["result"]!.AsObject();
            foreach (var field in new[] { "oldest", "latest", "through", "next", "has_more", "history_truncated", "evicted", "oversize_dropped", "scanned", "matched", "entries_omitted" })
                Assert.True(page.ContainsKey(field), $"Every journal page carries the watermark '{field}': " + page.ToJsonString());
            Assert.True(page["entries"] is JsonArray && !page.ContainsKey("levels") && !page.ContainsKey("context"),
                "An ordinary page has entries but neither counts nor context: " + page.ToJsonString());

            var context = (await Run(registry, new JsonObject { ["command"] = "log.query", ["mark"] = mark, ["context"] = 1 }, Quiet))["result"]!.AsObject();
            Assert.True(context["entries"] is JsonArray && context["context"] is JsonArray && context.ContainsKey("context_omitted"),
                "A context page adds context and context_omitted to the entries: " + context.ToJsonString());

            var counts = (await Run(registry, new JsonObject { ["command"] = "log.query", ["mark"] = mark, ["counts_only"] = true }, Quiet))["result"]!.AsObject();
            Assert.True(!counts.ContainsKey("entries") && counts["levels"] is JsonObject levels
                && new[] { "debug", "message", "warning", "error" }.All(levels.ContainsKey)
                && counts["categories"] is JsonObject && counts.ContainsKey("category_rows_omitted"),
                "counts_only replaces entries with levels, categories and category_rows_omitted: " + counts.ToJsonString());

            var summary = (await Run(registry, new JsonObject { ["command"] = "log.summary", ["mark"] = mark }, Quiet))["result"]!.AsObject();
            Assert.True(summary["levels"] is JsonObject && summary["categories"] is JsonObject && summary["top_repeated"] is JsonArray
                && summary["first_errors"] is JsonArray && summary["exceptions"] is JsonArray && !summary.ContainsKey("entries"),
                "A summary carries counts and the three row lists, never entries: " + summary.ToJsonString());
        }

        [Fact]
        public async Task ObserverThatMarksChanged_DuringTestRun_IsStillAViolation()
        {
            var registry = Registry(new ObserverCommand());
            var reply = await Run(registry, """{"command":"probe.observe","name":"change"}""", TestRun);
            Assert.True(!Ok(reply) && Code(reply) == "contract_violation",
                "Exempting log.mark by semantics must not weaken the rule: a DuringTestRun command that calls MarkChanged is a violation: " + reply.ToJsonString());
            Assert.True(registry.Revision == 1, "The observer's change was applied, so the revision advanced while the reply reports the violation");
        }
    }
}
