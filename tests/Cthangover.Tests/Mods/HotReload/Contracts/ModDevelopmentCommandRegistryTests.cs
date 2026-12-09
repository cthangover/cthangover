namespace Cthangover.Tests.Mods.HotReload.Contracts
{
    using System;
    using System.Linq;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Cthangover.Tests.Mods.HotReload.Contracts.Fixtures;

    /// <summary>
    /// Batch registration, owner-scoped lookup, availability gating and the reply contract of the development
    /// command registry, driven through its public API without a running game.
    /// </summary>
    public sealed class ModDevelopmentCommandRegistryTests
    {
        private static readonly ModDevelopmentGateState Quiet = new(false, null);
        private static readonly ModDevelopmentGateState TestRun = new(true, null);
        private static readonly ModDevelopmentGateState Transition = new(false, "a game switch");
        private static readonly ModDevelopmentGateState TestRunTransition = new(true, "a mod hot reload");

        private static ModDevelopmentCommandRegistry Registry(params ModDevelopmentCommand[] commands)
        {
            var registry = new ModDevelopmentCommandRegistry();
            var problems = registry.AddBatch("probe_mod", new object(), commands);
            Assert.True(problems.Count == 0, "The fixture batch is valid: " + string.Join(" | ", problems));
            return registry;
        }

        private static Task<JsonObject> Run(ModDevelopmentCommandRegistry registry, string json, ModDevelopmentGateState gate)
            => registry.ExecuteAsync(null, JsonNode.Parse(json)!.AsObject(), gate, CancellationToken.None);

        private static string Error(JsonObject reply) => reply["error"]?.GetValue<string>() ?? "";

        private static string Code(JsonObject reply) => reply["code"]?.GetValue<string>() ?? "";

        [Fact]
        public async Task TypedCommand_BindsDefaultsAndSeesEnvelopeOperationId()
        {
            var registry = Registry(new ProbeCommand());
            var operation = Guid.NewGuid().ToString("D");
            var reply = await Run(registry, $$"""{"command":"probe.echo","provider":"probe_mod","operation_id":"{{operation}}","client":"cli","keep_connection":true,"io_timing":true,"name":"x"}""", Quiet);
            Assert.True(reply["ok"]?.GetValue<bool>() == true, "Envelope fields are stripped before strict binding: " + reply.ToJsonString());
            var result = reply["result"]!;
            Assert.True(result["name"]!.GetValue<string>() == "x" && result["limit"]!.GetValue<int>() == 30 && result["mode"]!.GetValue<string>() == "fast",
                "Omitted members keep their declared defaults and the output is snake_case: " + reply.ToJsonString());
            Assert.True(result["operation_id"]!.GetValue<string>() == operation, "The operation id reaches the command through the context: " + reply.ToJsonString());
        }

        [Fact]
        public async Task OutOfRange_IsRefusedWithCommandFieldValueAndDescribeHint()
        {
            var reply = await Run(Registry(new ProbeCommand()), """{"command":"probe.echo","provider":"probe_mod","name":"x","limit":500}""", Quiet);
            Assert.True(reply["ok"]?.GetValue<bool>() == false && Code(reply) == "invalid_arguments", "A value above the range is a refusal, never clamped: " + reply.ToJsonString());
            Assert.True(Error(reply).StartsWith("probe.echo (provider probe_mod): invalid arguments: invalid value 500 for field 'limit': maximum allowed is 50", StringComparison.Ordinal),
                "The refusal names the command, field, received value and limit: " + Error(reply));
            Assert.True(Error(reply).Contains("""{"command":"describe","name":"probe.echo","mod":"probe_mod"}""", StringComparison.Ordinal),
                "The refusal points to describe for this exact command: " + Error(reply));
        }

        [Fact]
        public async Task UnknownAndMissingFields_AreReportedTogether()
        {
            var reply = await Run(Registry(new ProbeCommand()), """{"command":"probe.echo","provider":"probe_mod","nmae":"x"}""", Quiet);
            var error = Error(reply);
            Assert.True(error.Contains("unknown field 'nmae': accepted fields are limit, mode, name, nested, offset, tags", StringComparison.Ordinal),
                "The misspelt field is named with the accepted list: " + error);
            Assert.True(error.Contains("missing required field 'name' (string)", StringComparison.Ordinal),
                "The missing required field is reported in the same reply: " + error);
        }

        [Fact]
        public async Task WrongType_IsRefused()
        {
            var reply = await Run(Registry(new ProbeCommand()), """{"command":"probe.echo","provider":"probe_mod","name":5}""", Quiet);
            Assert.True(Error(reply).Contains("invalid type for field 'name': expected string, received number 5", StringComparison.Ordinal),
                "A number for a string member is refused with both kinds: " + Error(reply));
        }

        [Fact]
        public async Task PolymorphicInput_UsesDefaultVariantAndSelectedVariant()
        {
            var registry = Registry(new AreaCommand());
            var defaulted = await Run(registry, """{"command":"probe.area","provider":"probe_mod","path":"/root"}""", Quiet);
            Assert.True(defaulted["result"]?["name"]?.GetValue<string>() == "node:/root", "An omitted area binds the default node variant: " + defaulted.ToJsonString());
            var selected = await Run(registry, """{"command":"probe.area","provider":"probe_mod","area":"mod","mod":"abc"}""", Quiet);
            Assert.True(selected["result"]?["name"]?.GetValue<string>() == "mod:abc", "area=mod binds the mod variant: " + selected.ToJsonString());
        }

        [Fact]
        public async Task DuplicateNameInOneBatch_RejectsBothAndNamesBothTypes()
        {
            var registry = new ModDevelopmentCommandRegistry();
            var problems = registry.AddBatch("probe_mod", new object(), new ModDevelopmentCommand[] { new ProbeCommand(), new SecondProbeCommand() });
            var problem = problems.Single();
            Assert.True(problem.Contains(typeof(ProbeCommand).FullName!, StringComparison.Ordinal) && problem.Contains(typeof(SecondProbeCommand).FullName!, StringComparison.Ordinal),
                "Both claimants are named so the author can find them: " + problem);
            Assert.True(registry.Find("probe_mod", "probe.echo") == null, "Neither claimant wins: first-wins would hide the conflict");
            var reply = await Run(registry, """{"command":"probe.echo","provider":"probe_mod","name":"x"}""", Quiet);
            Assert.True(Code(reply) == "unknown_provider", "A rejected name is not callable: " + reply.ToJsonString());
        }

        [Fact]
        public void SameNameUnderDifferentOwners_IsLegal_ButNotTwiceForOneOwner()
        {
            var registry = new ModDevelopmentCommandRegistry();
            Assert.True(registry.AddBatch("first_mod", new object(), new ModDevelopmentCommand[] { new ProbeCommand() }).Count == 0, "First owner registers probe.echo");
            Assert.True(registry.AddBatch("second_mod", new object(), new ModDevelopmentCommand[] { new SecondProbeCommand() }).Count == 0,
                "Uniqueness is scoped to the owner namespace");
            var later = registry.AddBatch("first_mod", new object(), new ModDevelopmentCommand[] { new SecondProbeCommand() });
            Assert.True(later.Count == 1 && later[0].Contains("already registered", StringComparison.Ordinal),
                "Another batch of the same owner cannot take a registered name: " + string.Join(" | ", later));
            Assert.True(registry.Find("first_mod", "probe.echo")!.Command is ProbeCommand, "The live registration is kept");
            Assert.True(registry.Find("second_mod", "probe.echo")!.Command is SecondProbeCommand, "The other owner's command is unaffected");
        }

        [Fact]
        public void InvalidCommands_AreRejectedAtRegistration_ValidOnesStay()
        {
            var registry = new ModDevelopmentCommandRegistry();
            var problems = registry.AddBatch("probe_mod", new object(),
                new ModDevelopmentCommand[] { new ProbeCommand(), new StatefulCommand(), new RecursiveCommand(), new ReservedCommand() });
            Assert.True(problems.Count == 3, "Stateful, recursive and reserved-name commands are each rejected: " + string.Join(" | ", problems));
            Assert.True(problems.All(problem => problem.StartsWith("mod 'probe_mod': command 'probe.", StringComparison.Ordinal)),
                "Every registration problem names the owner and command: " + string.Join(" | ", problems));
            Assert.True(registry.Describe("probe_mod").Select(entry => entry.Name).SequenceEqual(new[] { "probe.echo" }), "Only the valid command registered");
        }

        [Fact]
        public void RemoveBatch_DropsItsCommands_AndRepeatedAddIsIgnored()
        {
            var registry = new ModDevelopmentCommandRegistry();
            var batch = new object();
            registry.AddBatch("probe_mod", batch, new ModDevelopmentCommand[] { new ProbeCommand() });
            Assert.True(registry.AddBatch("probe_mod", batch, new ModDevelopmentCommand[] { new ProbeCommand() }).Count == 0,
                "Replaying the same assembly batch is a no-op, not a duplicate");
            registry.RemoveBatch("probe_mod", batch);
            Assert.True(registry.Find("probe_mod", "probe.echo") == null, "Unloading the batch removes its commands");
            Assert.True(registry.Describe(null).Count == 0, "The owner disappears with its last command");
        }

        [Fact]
        public void Schemas_AreCachedWithTheRegistration()
        {
            var registration = Registry(new ProbeCommand()).Find("probe_mod", "probe.echo")!;
            Assert.True(registration.InputSchema?["properties"]?["limit"] != null, "The input schema is generated at registration");
            Assert.True(registration.OutputSchema?["properties"]?["operation_id"] != null, "The output schema is generated at registration");
            Assert.True(registration.Label == "probe.echo (provider probe_mod)", "Messages name mod commands with their provider");
        }

        [Fact]
        public async Task TestRun_RefusesNonObservers_AndAdmitsObservers()
        {
            var registry = Registry(new ProbeCommand(), new ObserverCommand());
            var refused = await Run(registry, """{"command":"probe.echo","provider":"probe_mod","name":"x"}""", TestRun);
            Assert.True(Code(refused) == "test_run_in_progress", "A command without DuringTestRun is refused during a test run: " + refused.ToJsonString());
            Assert.True(Error(refused).Contains("Commands allowed now: probe.observe (provider probe_mod)", StringComparison.Ordinal),
                "The refusal lists what may run meanwhile: " + Error(refused));
            var admitted = await Run(registry, """{"command":"probe.observe","provider":"probe_mod","name":"x"}""", TestRun);
            Assert.True(admitted["ok"]?.GetValue<bool>() == true, "An observer runs during a test run: " + admitted.ToJsonString());
        }

        [Fact]
        public void TransitionGate_PreservesTheLegacySemantics()
        {
            var observer = ModDevelopmentAvailability.DuringTestRun;
            var status = ModDevelopmentAvailability.DuringTestRun | ModDevelopmentAvailability.DuringTransition;
            Assert.False(ModDevelopmentCommandRegistry.IsAdmitted(observer, Transition), "An observer passes the transition gate only while a test run is active");
            Assert.True(ModDevelopmentCommandRegistry.IsAdmitted(observer, TestRunTransition), "An observer reads the run that drives the transition");
            Assert.True(ModDevelopmentCommandRegistry.IsAdmitted(status, Transition) && ModDevelopmentCommandRegistry.IsAdmitted(status, TestRunTransition),
                "status always passes");
            Assert.False(ModDevelopmentCommandRegistry.IsAdmitted(ModDevelopmentAvailability.DuringTransition, TestRun),
                "Transition availability alone does not admit a command during a test run");
            Assert.True(ModDevelopmentCommandRegistry.IsAdmitted(ModDevelopmentAvailability.DuringTransition, Transition), "DuringTransition admits during a transition");
            Assert.False(ModDevelopmentCommandRegistry.IsAdmitted(ModDevelopmentAvailability.None, Transition), "Ordinary commands wait for the transition");
            Assert.True(ModDevelopmentCommandRegistry.IsAdmitted(ModDevelopmentAvailability.None, Quiet), "Everything runs in the quiet state");
        }

        [Fact]
        public async Task TransitionRefusal_NamesTheTransition()
        {
            var reply = await Run(Registry(new ProbeCommand(), new TransitionCommand()), """{"command":"probe.echo","provider":"probe_mod","name":"x"}""", Transition);
            Assert.True(Code(reply) == "transition_in_progress" && Error(reply).Contains("(a game switch)", StringComparison.Ordinal),
                "The refusal says which transition blocks the call: " + reply.ToJsonString());
            Assert.True(Error(reply).Contains("probe.transition (provider probe_mod)", StringComparison.Ordinal), "Commands declared for transitions are listed as allowed: " + Error(reply));
        }

        [Fact]
        public async Task ObserverThatMarksChanged_IsAContractViolation()
        {
            var registry = Registry(new ObserverCommand());
            var reply = await Run(registry, """{"command":"probe.observe","provider":"probe_mod","name":"change"}""", Quiet);
            Assert.True(reply["ok"]?.GetValue<bool>() == false && Code(reply) == "contract_violation",
                "A declared observer must not change the process: " + reply.ToJsonString());
            Assert.True(Error(reply).Contains("probe.observe (provider probe_mod)", StringComparison.Ordinal) && Error(reply).Contains("MarkChanged", StringComparison.Ordinal),
                "The violation names the command and the broken declaration: " + Error(reply));
            Assert.True(registry.Revision == 1, "The change did happen, so the revision still advances");
        }

        [Fact]
        public async Task BodyRefusal_ReachesTheCallerWithItsMessage()
        {
            var reply = await Run(Registry(new RejectingCommand()), """{"command":"probe.reject","provider":"probe_mod"}""", Quiet);
            Assert.True(Code(reply) == "command_rejected" && Error(reply) == "probe.reject (provider probe_mod): Nothing to reject yet; start a probe first.",
                "An exception from the body keeps its text, prefixed with the command: " + reply.ToJsonString());
        }

        [Fact]
        public async Task CodedRefusal_RepliesWithTheCommandsOwnCode()
        {
            var reply = await Run(Registry(new CodedRefusalCommand()), """{"command":"probe.coded","provider":"probe_mod"}""", Quiet);
            Assert.True(reply["ok"]?.GetValue<bool>() == false && Code(reply) == "probe_locked",
                "A ModDevelopmentRefusalException keeps its stable code instead of the generic command_rejected: " + reply.ToJsonString());
            Assert.True(Error(reply) == "probe.coded (provider probe_mod): the probe is locked; unlock it with probe.unlock first.",
                "The message is prefixed with the command label like every other refusal: " + Error(reply));
            Assert.True(reply["result"] == null, "A refusal carries no result: " + reply.ToJsonString());
        }

        [Theory]
        [InlineData("")]
        [InlineData("Probe_Locked")]
        [InlineData("probe-locked")]
        [InlineData("1probe")]
        public void RefusalCode_MustBeLowerSnakeCase(string code)
        {
            var error = Assert.Throws<ArgumentException>(() => new ModDevelopmentRefusalException(code, "message"));
            Assert.True(error.Message.Contains("lower snake_case", StringComparison.Ordinal) && error.Message.Contains("'" + code + "'", StringComparison.Ordinal),
                "A malformed refusal code is a programming error that names the rule and the received code: " + error.Message);
        }

        [Fact]
        public void RefusalWithoutMessage_IsRejected()
        {
            var error = Assert.Throws<ArgumentException>(() => new ModDevelopmentRefusalException("probe_locked", " "));
            Assert.True(error.Message.Contains("probe_locked", StringComparison.Ordinal), "The caller must always learn what to change, so an empty message is refused: " + error.Message);
        }

        [Fact]
        public async Task UnsuccessfulCompletion_KeepsTheTypedResult()
        {
            var reply = await Run(Registry(new UnsuccessfulCommand()), """{"command":"probe.unsuccessful","provider":"probe_mod"}""", Quiet);
            Assert.True(reply["ok"]?.GetValue<bool>() == false && reply["code"] == null && reply["error"] == null,
                "Succeeded=false is a completed call with ok:false, not a refusal: " + reply.ToJsonString());
            Assert.True(reply["result"]?["name"]?.GetValue<string>() == "compile" && reply["result"]?["limit"]?.GetValue<int>() == 3,
                "The structured diagnostics reach the caller as the typed, snake_case result: " + reply.ToJsonString());
        }

        [Fact]
        public void Resolve_FindsTheAddressedRegistrationAndItsReplyRequirement()
        {
            var registry = Registry(new ConfirmedReplyCommand(), new ProbeCommand());
            Assert.True(registry.Resolve(JsonNode.Parse("""{"command":"probe.confirmed","provider":"probe_mod"}""")!.AsObject())?.RequiresConfirmedReply == true,
                "The host reads the declared delivery requirement from the resolved registration");
            Assert.True(registry.Resolve(JsonNode.Parse("""{"command":"probe.echo","provider":"probe_mod"}""")!.AsObject())?.RequiresConfirmedReply == false,
                "Commands do not require a confirmed reply unless they declare it");
            Assert.True(registry.Resolve(JsonNode.Parse("""{"command":"probe.confirmed"}""")!.AsObject()) == null,
                "Without provider the request addresses the kernel namespace, where the mod command does not exist");
            Assert.True(registry.Resolve(JsonNode.Parse("""{"command":"probe.confirmed","provider":7}""")!.AsObject()) == null
                && registry.Resolve(JsonNode.Parse("""{"provider":"probe_mod"}""")!.AsObject()) == null,
                "A malformed request resolves to nothing; ExecuteAsync refuses it with its own explanation");
        }

        [Fact]
        public async Task UnknownProviderAndCommand_ExplainWhereToLook()
        {
            var registry = Registry(new ProbeCommand());
            var provider = await Run(registry, """{"command":"probe.echo","provider":"missing_mod"}""", Quiet);
            Assert.True(Code(provider) == "unknown_provider" && Error(provider).Contains("Loaded providers: probe_mod", StringComparison.Ordinal),
                "An unknown provider lists the loaded ones: " + provider.ToJsonString());
            var kernel = await Run(registry, """{"command":"probe.echo"}""", Quiet);
            Assert.True(Code(kernel) == "unknown_command" && Error(kernel).Contains("\"provider\":\"probe_mod\"", StringComparison.Ordinal),
                "A mod command sent without provider points to its provider: " + kernel.ToJsonString());
            var command = await Run(registry, """{"command":"probe.nope","provider":"probe_mod"}""", Quiet);
            Assert.True(Code(command) == "unknown_command" && Error(command).Contains("{\"command\":\"commands\",\"mod\":\"probe_mod\"}", StringComparison.Ordinal),
                "An unknown command points to the listing of that namespace: " + command.ToJsonString());
        }

        [Fact]
        public void KernelTypedCommands_FormAValidBatch()
        {
            var kernel = typeof(ModDevelopmentCommand).Assembly;
            var commands = Cthangover.Core.Utils.Reflections.FindAndCreate<ModDevelopmentCommand>(kernel).ToArray();
            var registry = new ModDevelopmentCommandRegistry();
            var problems = registry.AddBatch("", kernel, commands);
            Assert.True(problems.Count == 0, "Boot throws on any kernel registration problem, so the typed kernel commands must be clean: " + string.Join(" | ", problems));
            var names = registry.Describe("").Select(entry => entry.Name).ToArray();
            var expected = new[]
            {
                "app.quit", "args.catalog", "args.read", "args.set", "assets.refresh", "commands", "describe", "diagnose", "errors.pull",
                "inspect", "log.mark", "log.query", "log.summary", "memory.inspect", "memory.stats", "mod.attach", "mod.reload",
                "node.inspect", "node.motion.stop", "node.set", "node.sine", "node.tween", "runtime.inspect", "scene.switch", "script.run",
                "settings.apply", "settings.read", "settings.restore", "status", "tests.attachment", "tests.list", "tests.results",
                "tests.results.ack", "tests.run", "tests.status", "vision.clear", "vision.raycast", "window.apply", "window.read",
            };
            Assert.True(names.SequenceEqual(expected), "The kernel registers exactly its typed command set: " + string.Join(", ", names));
            Assert.True(registry.Describe("").All(entry => entry.InputSchema != null && entry.OutputSchema != null),
                "describe can publish an input and an output schema for every kernel command, itself included");
            var observers = registry.Describe("").Where(entry => entry.Availability == ModDevelopmentAvailability.DuringTestRun).Select(entry => entry.Name);
            Assert.True(observers.SequenceEqual(new[] { "commands", "errors.pull", "log.mark", "log.query", "log.summary", "tests.attachment", "tests.list", "tests.results", "tests.status" }),
                "The migrated observers keep the availability of the former kernel observer list: " + string.Join(", ", observers));
            var both = registry.Describe("").Where(entry => entry.Availability == (ModDevelopmentAvailability.DuringTestRun | ModDevelopmentAvailability.DuringTransition))
                .Select(entry => entry.Name);
            Assert.True(both.SequenceEqual(new[] { "status" }), "Only status passes both the test-run and the transition gate, as its legacy special case did: " + string.Join(", ", both));
            var confirmed = registry.Describe("").Where(entry => entry.RequiresConfirmedReply).Select(entry => entry.Name);
            Assert.True(confirmed.SequenceEqual(new[] { "app.quit" }), "Only app.quit must follow a confirmed reply delivery: " + string.Join(", ", confirmed));
            var inspect = registry.Find("", "inspect")!.InputSchema!["anyOf"]!.AsArray()
                .Select(variant => variant!["properties"]!["area"]!["const"]!.GetValue<string>());
            Assert.True(inspect.SequenceEqual(new[] { "node", "cache", "runtime", "resource", "mod" }),
                "inspect publishes one input variant per area: " + string.Join(", ", inspect));
        }

        [Fact]
        public async Task MissingCommandField_IsAnInvalidRequest()
        {
            var reply = await Run(Registry(new ProbeCommand()), """{"provider":"probe_mod"}""", Quiet);
            Assert.True(Code(reply) == "invalid_request" && Error(reply).Contains("{\"command\":\"commands\"}", StringComparison.Ordinal),
                "A request without command explains how to discover commands: " + reply.ToJsonString());
        }
    }
}
