namespace Cthangover.Core.Mods.HotReload.Contracts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Utils;
    using Godot;

    /// <summary>
    /// Registry and interpreter of development commands, free of engine singletons so its rules are unit-testable;
    /// <see cref="ModDevelopmentCommands"/> owns the process instance and feeds it the live gate state.
    /// <para>
    /// Commands are validated and registered in batches — the kernel's at boot, each mod assembly when it registers —
    /// and looked up by owner, then name. The uniqueness scope is the owner: the same name under two owners is legal.
    /// A name declared twice inside one batch rejects every claimant, and a name already taken by another batch of the
    /// same owner rejects the newcomer; both are logged as errors naming the types, never resolved by order. Each
    /// batch owns its serializer options, dropped with the batch when the assembly unloads.
    /// </para>
    /// <para>
    /// Execution resolves the command, applies its declared <see cref="ModDevelopmentAvailability"/> against the gate,
    /// runs it inside a diagnostic scope and converts every refusal or failure into a reply that names the command
    /// and tells the caller what to change, with a stable <c>code</c> beside the human <c>error</c> text (the reply
    /// envelope DebugHost already uses).
    /// </para>
    /// </summary>
    public sealed class ModDevelopmentCommandRegistry
    {
        private const int AllowedListLimit = 40;

        private readonly Dictionary<string, Dictionary<string, ModDevelopmentCommandRegistration>> owners = new(StringComparer.Ordinal);
        private readonly Dictionary<(string Owner, object Batch), List<ModDevelopmentCommandRegistration>> batches = new();
        private long revision;

        /// <summary>Process revision, advanced by every reply whose command marked a change.</summary>
        public long Revision => revision;

        /// <summary>
        /// Validates and registers one batch of an owner (empty for the kernel). Invalid commands and duplicate names
        /// are rejected, logged as errors and returned; the valid rest registers. Registering the same batch twice is a
        /// no-op, which makes assembly catch-up replays harmless.
        /// </summary>
        public IReadOnlyList<string> AddBatch(string owner, object batch, IEnumerable<ModDevelopmentCommand> commands)
        {
            ArgumentNullException.ThrowIfNull(owner);
            ArgumentNullException.ThrowIfNull(batch);
            if (batches.ContainsKey((owner, batch)))
                return Array.Empty<string>();

            var options = ModDevelopmentProtocol.CreateOptions();
            var problems = new List<string>();
            var accepted = new List<ModDevelopmentCommandRegistration>();
            foreach (var command in commands)
            {
                var registration = Prepare(owner, command, options, problems);
                if (registration != null)
                    accepted.Add(registration);
            }

            foreach (var group in accepted.GroupBy(registration => registration.Name, StringComparer.Ordinal).Where(group => group.Count() > 1).ToArray())
            {
                problems.Add($"{OwnerLabel(owner)}: command '{group.Key}' is declared by {string.Join(" and ", group.Select(TypeName))}; all of them are rejected, give each command a unique name");
                accepted.RemoveAll(registration => registration.Name == group.Key);
            }

            owners.TryGetValue(owner, out var named);
            foreach (var registration in accepted.ToArray())
            {
                if (named != null && named.TryGetValue(registration.Name, out var existing))
                {
                    problems.Add($"{OwnerLabel(owner)}: command '{registration.Name}' of {TypeName(registration)} is rejected because {TypeName(existing)} already registered that name");
                    accepted.Remove(registration);
                }
            }

            if (accepted.Count != 0)
            {
                if (named == null)
                    owners.Add(owner, named = new Dictionary<string, ModDevelopmentCommandRegistration>(StringComparer.Ordinal));
                foreach (var registration in accepted)
                    named.Add(registration.Name, registration);
            }

            batches.Add((owner, batch), accepted);
            foreach (var problem in problems)
                GameLogger.Log("DEVHOST", "development command registration: " + problem, LogLevel.Error);
            return problems;
        }

        /// <summary>Removes every command one batch registered; the owner disappears with its last command.</summary>
        public void RemoveBatch(string owner, object batch)
        {
            if (!batches.Remove((owner, batch), out var registered) || !owners.TryGetValue(owner, out var named))
                return;
            foreach (var registration in registered)
                named.Remove(registration.Name);
            if (named.Count == 0)
                owners.Remove(owner);
        }

        /// <summary>
        /// The command a request addresses — its <c>command</c> and optional <c>provider</c> fields, read the way
        /// <see cref="ExecuteAsync"/> reads them — or null when the request names no registered command. Lets a
        /// transport consult a declaration such as <see cref="ModDevelopmentCommandRegistration.RequiresConfirmedReply"/>
        /// before dispatching; a malformed request resolves to null and <see cref="ExecuteAsync"/> refuses it.
        /// </summary>
        public ModDevelopmentCommandRegistration Resolve(JsonObject request)
        {
            if (request?["command"] is not JsonValue commandValue || !commandValue.TryGetValue<string>(out var name))
                return null;
            var owner = "";
            if (request["provider"] != null && (request["provider"] is not JsonValue providerValue || !providerValue.TryGetValue(out owner)))
                return null;
            return Find(owner, name);
        }

        /// <summary>The command <paramref name="name"/> of <paramref name="owner"/>, or null.</summary>
        public ModDevelopmentCommandRegistration Find(string owner, string name)
            => owners.TryGetValue(owner, out var named) && named.TryGetValue(name, out var registration) ? registration : null;

        /// <summary>Every command of one owner, or of all owners when <paramref name="owner"/> is null, sorted by owner and name.</summary>
        public List<ModDevelopmentCommandRegistration> Describe(string owner)
        {
            return owners.Where(pair => owner == null || pair.Key == owner)
                .SelectMany(pair => pair.Value.Values)
                .OrderBy(registration => registration.Owner, StringComparer.Ordinal)
                .ThenBy(registration => registration.Name, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>True when a command declared with <paramref name="availability"/> may run under <paramref name="gate"/>.</summary>
        public static bool IsAdmitted(ModDevelopmentAvailability availability, ModDevelopmentGateState gate)
            => Refusal(availability, gate) == null;

        /// <summary>
        /// Resolves, admits and runs one request on the calling (game) thread and returns the reply:
        /// <c>{ok, revision, result}</c> on completion — <c>ok</c> is false when the command set
        /// <see cref="ModDevelopmentContext.Succeeded"/> to false and returned its structured diagnostics as the result —
        /// and <c>{ok:false, code, error}</c> on any refusal or failure. A <see cref="ModDevelopmentRefusalException"/>
        /// supplies its own <c>code</c>; other refusals reply <c>command_rejected</c>.
        /// Cancellation requested through <paramref name="token"/> propagates to the transport.
        /// </summary>
        public async Task<JsonObject> ExecuteAsync(SceneTree tree, JsonObject request, ModDevelopmentGateState gate, CancellationToken token)
        {
            if (request["command"] is not JsonValue commandValue || !commandValue.TryGetValue<string>(out var name) || string.IsNullOrWhiteSpace(name))
                return Failure("invalid_request", "The request has no \"command\" string. Send {\"command\":\"commands\"} to list the available commands.");
            var owner = "";
            if (request["provider"] != null)
            {
                if (request["provider"] is not JsonValue providerValue || !providerValue.TryGetValue(out owner))
                    return Failure("invalid_request", $"{name}: \"provider\" must be a string mod id, received {ModDevelopmentInputValidator.Preview(request["provider"])}; omit it for kernel commands.");
            }

            if (!owners.TryGetValue(owner, out var named) && owner.Length != 0)
            {
                var loaded = owners.Keys.Where(key => key.Length != 0).Order(StringComparer.Ordinal).ToArray();
                return Failure("unknown_provider", $"{name}: no command provider '{owner}' is loaded. Loaded providers: "
                    + (loaded.Length == 0 ? "none" : string.Join(", ", loaded)) + ". Omit \"provider\" for kernel commands.");
            }

            if (named == null || !named.TryGetValue(name, out var registration))
                return Failure("unknown_command", UnknownCommand(owner, name));

            var refusal = Refusal(registration.Availability, gate);
            if (refusal != null)
                return Failure(refusal.Value.Code, registration.Label + " is refused: " + refusal.Value.Message + " Commands allowed now: " + Allowed(gate) + ".");

            var context = new ModDevelopmentContext(tree, request);
            JsonNode result;
            using (DiagnosticScope.Enter(sourceMod: owner.Length == 0 ? null : owner, operationId: context.OperationId))
            {
                try
                {
                    result = await registration.Command.InvokeAsync(registration, request, context, token);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    throw;
                }
                catch (ModDevelopmentInputException error)
                {
                    return Failure("invalid_arguments", error.Message);
                }
                catch (ModDevelopmentRefusalException error)
                {
                    return Failure(error.Code, registration.Label + ": " + error.Message);
                }
                catch (Exception error) when (error is ArgumentException or InvalidOperationException or OperationCanceledException)
                {
                    return Failure("command_rejected", registration.Label + ": " + error.Message);
                }
                catch (Exception error)
                {
                    GameLogger.Log("DEVHOST", registration.Label + " failed: " + error, LogLevel.Warning);
                    return Failure("command_failed", $"{registration.Label} failed with {error.GetType().Name}: {error.Message}");
                }
            }

            if (context.Changed)
                revision++;
            if (context.Changed && registration.Availability.HasFlag(ModDevelopmentAvailability.DuringTestRun))
            {
                return Failure("contract_violation", $"{registration.Label} violated its contract: it is declared available during test runs "
                    + "(a read-only observer) but called MarkChanged. The change was applied and the revision advanced to "
                    + revision + "; the command must either stop changing state or drop DuringTestRun from its Availability.");
            }

            return new JsonObject { ["ok"] = context.Succeeded, ["revision"] = revision, ["result"] = result?.DeepClone() };
        }

        private static (string Code, string Message)? Refusal(ModDevelopmentAvailability availability, ModDevelopmentGateState gate)
        {
            var observer = availability.HasFlag(ModDevelopmentAvailability.DuringTestRun);
            if (gate.Transition != null && !availability.HasFlag(ModDevelopmentAvailability.DuringTransition) && !(gate.TestRunActive && observer))
                return ("transition_in_progress", $"a game transition is already in progress ({gate.Transition}) and the command is not declared available during transitions. Retry after the transition completes.");
            if (gate.TestRunActive && !observer)
                return ("test_run_in_progress", "a test run is already in progress and the command is not declared available during test runs. Poll tests.status until the run completes.");
            return null;
        }

        private ModDevelopmentCommandRegistration Prepare(string owner, ModDevelopmentCommand command,
            JsonSerializerOptions options, List<string> problems)
        {
            var label = $"{OwnerLabel(owner)}: command '{command.Name}' ({command.GetType().FullName})";
            var errors = ModDevelopmentContractInspector.Inspect(command, options);
            if (errors.Count != 0)
            {
                problems.Add(label + " is rejected: " + string.Join("; ", errors));
                return null;
            }

            try
            {
                var input = new ModDevelopmentSchemaBuilder(options, true).Build(command.InputType);
                var output = new ModDevelopmentSchemaBuilder(options, false).Build(command.OutputType);
                return new ModDevelopmentCommandRegistration(owner, command, options, input, output);
            }
            catch (Exception error) when (error is InvalidOperationException or NotSupportedException or ArgumentException)
            {
                problems.Add(label + " is rejected: its schema cannot be generated: " + error.Message);
                return null;
            }
        }

        private string UnknownCommand(string owner, string name)
        {
            var elsewhere = owners.Where(pair => pair.Key != owner && pair.Value.ContainsKey(name)).Select(pair => pair.Key)
                .Order(StringComparer.Ordinal).ToArray();
            var space = owner.Length == 0 ? "the kernel namespace (no \"provider\")" : $"provider '{owner}'";
            var hint = elsewhere.Length == 0 ? ""
                : " It is provided by " + string.Join(", ", elsewhere.Select(key => key.Length == 0 ? "the kernel (omit \"provider\")" : $"\"provider\":\"{key}\"")) + ".";
            var listing = owner.Length == 0 ? "{\"command\":\"commands\"}" : $"{{\"command\":\"commands\",\"mod\":\"{owner}\"}}";
            return $"Unknown command '{name}' in {space}.{hint} Send {listing} to list the available commands.";
        }

        private string Allowed(ModDevelopmentGateState gate)
        {
            var allowed = Describe(null).Where(registration => IsAdmitted(registration.Availability, gate))
                .Select(registration => registration.Label).ToArray();
            if (allowed.Length == 0)
                return "none";
            return string.Join(", ", allowed.Take(AllowedListLimit)) + (allowed.Length > AllowedListLimit ? $" and {allowed.Length - AllowedListLimit} more" : "");
        }

        private static string OwnerLabel(string owner) => owner.Length == 0 ? "kernel" : "mod '" + owner + "'";

        private static string TypeName(ModDevelopmentCommandRegistration registration)
            => registration.Command.GetType().FullName;

        private static JsonObject Failure(string code, string message) => new() { ["ok"] = false, ["code"] = code, ["error"] = message };
    }
}
