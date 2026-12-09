namespace Cthangover.Tests.Mods.HotReload.Kernel
{
    using System;
    using System.Linq;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Games;
    using Cthangover.Core.Mods.HotReload;
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Cthangover.Core.Utils;

    /// <summary>
    /// The whole kernel command batch driven through a registry without a running game. Strict input refuses before
    /// any command body runs, so every family can be checked here; the bodies themselves need a live scene tree and
    /// are covered only where they refuse before touching the engine (cross-field rules, guards, the shared
    /// development-control refusal).
    /// </summary>
    [Collection(LaunchArgsCollection.Name)]
    public sealed class KernelCommandContractTests
    {
        private static readonly ModDevelopmentGateState Quiet = new(false, null);

        private static ModDevelopmentCommandRegistry Kernel()
        {
            var kernel = typeof(ModDevelopmentCommand).Assembly;
            var registry = new ModDevelopmentCommandRegistry();
            var problems = registry.AddBatch("", kernel, Reflections.FindAndCreate<ModDevelopmentCommand>(kernel));
            Assert.True(problems.Count == 0, "The kernel batch registers cleanly: " + string.Join(" | ", problems));
            return registry;
        }

        private static Task<JsonObject> Run(ModDevelopmentCommandRegistry registry, string json)
            => registry.ExecuteAsync(null, JsonNode.Parse(json)!.AsObject(), Quiet, CancellationToken.None);

        private static string Code(JsonObject reply) => reply["code"]?.GetValue<string>() ?? "";

        private static string Error(JsonObject reply) => reply["error"]?.GetValue<string>() ?? "";

        [Theory]
        [InlineData("""{"command":"assets.refresh"}""", "missing required field 'mod' (string)")]
        [InlineData("""{"command":"diagnose","limit":101}""", "invalid value 101 for field 'limit': maximum allowed is 100 (allowed range 1..100)")]
        [InlineData("""{"command":"errors.pull","level":"info"}""", "invalid value \"info\" for field 'level': allowed values are warning, error")]
        [InlineData("""{"command":"errors.pull","since":-1}""", "invalid value -1 for field 'since': minimum allowed is 0")]
        [InlineData("""{"command":"args.set","arguments":"--game=demo"}""", "invalid type for field 'arguments': expected array of string, received string \"--game=demo\"")]
        [InlineData("""{"command":"commands","query":"x"}""", "unknown field 'query': accepted fields are mod")]
        [InlineData("""{"command":"describe","limit":0}""", "invalid value 0 for field 'limit': minimum allowed is 1")]
        [InlineData("""{"command":"memory.stats","limit":0}""", "invalid value 0 for field 'limit': minimum allowed is 1")]
        [InlineData("""{"command":"memory.inspect","mod":"__core__","name":"x","offset":10000}""", "invalid value 10000 for field 'offset': maximum allowed is 9999")]
        [InlineData("""{"command":"node.set","path":"/root","property":"position"}""", "missing required field 'value' (any JSON value)")]
        [InlineData("""{"command":"node.tween","path":"/root","property":"position","value":[1,2],"duration_s":0.01}""", "invalid value 0.01 for field 'duration_s': minimum allowed is 0.05")]
        [InlineData("""{"command":"node.sine","path":"/root","property":"position","amplitude":1}""", "missing required field 'period_s' (number)")]
        [InlineData("""{"command":"node.motion.stop","path":"/root"}""", "missing required field 'property' (string)")]
        [InlineData("""{"command":"node.inspect","path":"/root","list_properties":"yes"}""", "invalid type for field 'list_properties': expected boolean, received string \"yes\"")]
        [InlineData("""{"command":"app.quit","destroy_unsaved_data_and_accept_loss":"true"}""", "invalid type for field 'destroy_unsaved_data_and_accept_loss': expected boolean, received string \"true\"")]
        [InlineData("""{"command":"vision.raycast","dimension":"4d"}""", "invalid value \"4d\" for field 'dimension': the value must match the pattern auto|2d|3d")]
        [InlineData("""{"command":"vision.raycast","area":"rect","size":[100]}""", "invalid value [100] for field 'size': it has 1 items, the minimum allowed is 2")]
        [InlineData("""{"command":"vision.clear","labels":false}""", "unknown field 'labels': accepted fields are none")]
        [InlineData("""{"command":"mod.attach","mod":"probe","transfer_live_state":true}""", "unknown field 'transfer_live_state': accepted fields are checkpoint, mod")]
        [InlineData("""{"command":"mod.reload","mod":"bad id"}""", "invalid value \"bad id\" for field 'mod': the value must match the pattern [A-Za-z0-9_-]{1,128}")]
        [InlineData("""{"command":"status","verbose":true}""", "unknown field 'verbose': accepted fields are none")]
        [InlineData("""{"command":"runtime.inspect","mod":""}""", "invalid value \"\" for field 'mod': it has 0 characters, the minimum allowed is 1")]
        [InlineData("""{"command":"scene.switch"}""", "missing required field 'scene' (string)")]
        [InlineData("""{"command":"script.run","source":"x","timeout_ms":50}""", "invalid value 50 for field 'timeout_ms': minimum allowed is 100")]
        [InlineData("""{"command":"settings.apply","values":{"max_fps":-1}}""", "invalid value -1 for field 'values.max_fps': minimum allowed is 0")]
        [InlineData("""{"command":"settings.apply","values":{"fps":30}}""", "unknown field 'values.fps': accepted fields of 'values' are max_fps, render_scale_3d, vsync_enabled")]
        [InlineData("""{"command":"settings.restore"}""", "missing required field 'restore_id' (string)")]
        [InlineData("""{"command":"window.apply","mode":"Windowed"}""", "invalid value \"Windowed\" for field 'mode': allowed values are windowed, maximized, fullscreen, exclusivefullscreen")]
        [InlineData("""{"command":"window.read","mode":"windowed"}""", "unknown field 'mode': accepted fields are none")]
        public async Task StrictInput_RefusesEveryFamilyWithFieldValueAndRule(string request, string expected)
        {
            var reply = await Run(Kernel(), request);
            Assert.True(reply["ok"]?.GetValue<bool>() == false && Code(reply) == "invalid_arguments",
                "The binder refuses the request before the command body runs: " + reply.ToJsonString());
            Assert.True(Error(reply).Contains(expected, StringComparison.Ordinal), $"The refusal explains the broken rule '{expected}': " + Error(reply));
            var name = JsonNode.Parse(request)!["command"]!.GetValue<string>();
            Assert.True(Error(reply).StartsWith(name + ": invalid arguments: ", StringComparison.Ordinal)
                && Error(reply).Contains($$"""{"command":"describe","name":"{{name}}"}""", StringComparison.Ordinal),
                "The refusal names the command and points to describe for its contract: " + Error(reply));
        }

        [Theory]
        [InlineData("""{"command":"describe","name":"status","query":"x"}""", "describe: fields 'query', 'offset' and 'limit' page a search and cannot be combined with 'name'")]
        [InlineData("""{"command":"mod.reload","mod":"probe","checkpoint":true,"destroy_unsaved_data_and_accept_loss":true}""", "mod.reload: destroy_unsaved_data_and_accept_loss=true cannot be combined with checkpoint=true")]
        [InlineData("""{"command":"mod.reload","mod":"probe","checkpoint":true,"transfer_live_state":true}""", "mod.reload: transfer_live_state=true is exclusive")]
        [InlineData("""{"command":"vision.raycast","area":"rect"}""", "vision.raycast: field 'size' is required for area=rect")]
        [InlineData("""{"command":"vision.raycast","size":[10,10]}""", "vision.raycast: field 'size' applies only to area=rect")]
        [InlineData("""{"command":"inspect","area":"node","properties":["name"]}""", "inspect: fields 'properties', 'fields' and 'list_properties' read one node and require 'path'")]
        [InlineData("""{"command":"inspect","area":"runtime","fields":["x"]}""", "inspect: field 'fields' selects top-level fields of a save slot's state and requires 'mod'")]
        [InlineData("""{"command":"app.quit"}""", "app.quit: missing envelope field 'operation_id'")]
        [InlineData("""{"command":"window.read"}""", "window.read: window commands require a running graphical window")]
        [InlineData("""{"command":"window.apply","mode":"windowed"}""", "window.apply: window commands require a running graphical window")]
        [InlineData("""{"command":"settings.read"}""", "settings.read: display settings require a running game window")]
        public async Task CrossFieldRulesAndGuards_AreRefusedByTheCommandBeforeTouchingTheEngine(string request, string expected)
        {
            var reply = await Run(Kernel(), request);
            Assert.True(reply["ok"]?.GetValue<bool>() == false && Code(reply) == "command_rejected",
                "A rule the schema cannot express is refused by the command body: " + reply.ToJsonString());
            Assert.True(Error(reply).StartsWith(expected, StringComparison.Ordinal), $"The refusal names the command and the rule ('{expected}'): " + Error(reply));
        }

        [Theory]
        [InlineData("""{"command":"app.quit","operation_id":"96753f52-b676-41a3-aea3-91463a52713f"}""", "app.quit")]
        [InlineData("""{"command":"tests.status"}""", "tests.status")]
        [InlineData("""{"command":"log.mark","name":"guard"}""", "log.mark")]
        public async Task DisabledDevelopmentControl_RefusesWithItsOwnCode(string request, string name)
        {
            try
            {
                GameLaunchArgs.SetCurrent(GameLaunchArgs.Parse(new[] { "--no-development-control" }));
                var reply = await Run(Kernel(), request);
                Assert.True(reply["ok"]?.GetValue<bool>() == false && Code(reply) == "development_control_disabled",
                    "The shared guard restores the stable code instead of the generic command_rejected: " + reply.ToJsonString());
                Assert.True(Error(reply).StartsWith(name + ": development control is disabled for this process (--no-development-control)", StringComparison.Ordinal),
                    "The refusal names the command, the switch and what to do: " + Error(reply));
            }
            finally
            {
                GameLaunchArgs.SetCurrent(null);
            }
        }

        [Fact]
        public void OutputSchemas_KeepTheHistoricalReplyFieldNames()
        {
            var registry = Kernel();
            var window = registry.Find("", "window.read")!.OutputSchema!.ToJsonString();
            Assert.True(window.Contains("\"render_scale_3d\"", StringComparison.Ordinal) && window.Contains("\"ui_viewport\"", StringComparison.Ordinal),
                "window replies keep render_scale_3d and ui_viewport: " + window);
            var settings = registry.Find("", "settings.apply")!.InputSchema!.ToJsonString();
            Assert.True(settings.Contains("\"render_scale_3d\"", StringComparison.Ordinal) && settings.Contains("\"low_power\"", StringComparison.Ordinal),
                "settings.apply accepts render_scale_3d and preset low_power: " + settings);
            var errors = registry.Find("", "errors.pull")!.OutputSchema!.ToJsonString();
            Assert.True(errors.Contains("\"Sequence\"", StringComparison.Ordinal) && errors.Contains("\"history_truncated\"", StringComparison.Ordinal),
                "error feed records keep their PascalCase member names inside the snake_case page: " + errors);
            var quit = registry.Find("", "app.quit")!.OutputSchema!.ToJsonString();
            Assert.True(new[] { "\"accepted\"", "\"operation_id\"", "\"unsaved\"", "\"lost\"", "\"code\"" }.All(field => quit.Contains(field, StringComparison.Ordinal)),
                "app.quit keeps accepted, operation_id, unsaved, lost and code: " + quit);
        }
    }
}
