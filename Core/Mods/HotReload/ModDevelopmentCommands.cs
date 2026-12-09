namespace Cthangover.Core.Mods.HotReload
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Games;
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Cthangover.Core.Mods.Testing;
    using Cthangover.Core.Utils;
    using Godot;

    /// <summary>
    /// The process's development command registry and its link to the live game. The debug host owns transport and
    /// dispatching; <see cref="ModDevelopmentCommandRegistry"/> owns meaning; this facade owns the process instance,
    /// registers the kernel's commands eagerly at boot, and samples the gate (test run, transitions) per request.
    /// <para>
    /// Kernel commands live under the empty owner and are registered by <see cref="RegisterKernel"/> before mods load:
    /// an invalid or duplicate kernel command throws there, failing the boot instead of a later call. Mod commands
    /// arrive through <see cref="Cthangover.Core.Mods.Consumers.ModDevelopmentCommandConsumer"/>, one batch per mod
    /// assembly, and leave with the assembly, so a hot-reloaded mod can never leave a stale command behind. A request
    /// names its owner with the optional <c>provider</c> field — omitting it addresses the kernel namespace.
    /// </para>
    /// </summary>
    internal static class ModDevelopmentCommands
    {
        private static readonly ModDevelopmentCommandRegistry Registry = new();
        private static bool kernelRegistered;

        /// <summary>
        /// Creates and validates every kernel command once (kernel and mod commands share one typed contract). Throws
        /// <see cref="InvalidOperationException"/> listing every problem when any kernel command is invalid or a name
        /// is declared twice.
        /// </summary>
        internal static void RegisterKernel()
        {
            if (kernelRegistered)
                return;
            kernelRegistered = true;
            var kernel = typeof(ModDevelopmentCommands).Assembly;
            var problems = Registry.AddBatch("", kernel, Reflections.FindAndCreate<ModDevelopmentCommand>(kernel));
            if (problems.Count != 0)
                throw new InvalidOperationException("Invalid kernel development commands: " + string.Join(" | ", problems));
        }

        /// <summary>Registers the commands of one mod assembly as a batch (errors are logged by the registry).</summary>
        internal static void AddBatch(string owner, object batch, IEnumerable<ModDevelopmentCommand> commands)
            => Registry.AddBatch(owner, batch, commands);

        /// <summary>Drops the commands of one mod assembly and their serializer metadata.</summary>
        internal static void RemoveBatch(string owner, object batch) => Registry.RemoveBatch(owner, batch);

        /// <summary>Every registered command of one owner (null for all), sorted by owner, then name.</summary>
        internal static List<ModDevelopmentCommandRegistration> Describe(string owner) => Registry.Describe(owner);

        /// <summary>One registered command, or null.</summary>
        internal static ModDevelopmentCommandRegistration Find(string owner, string name) => Registry.Find(owner, name);

        /// <summary>The registered command a request addresses (its <c>command</c> and <c>provider</c>), or null.</summary>
        internal static ModDevelopmentCommandRegistration Resolve(JsonObject request) => Registry.Resolve(request);

        internal static Task<JsonObject> ExecuteAsync(SceneTree tree, JsonObject request, CancellationToken token)
        {
            var transition = ModHotReloadService.IsReloadRunning ? "a mod hot reload"
                : GameSession.IsSwitching ? "a game switch"
                : ModManager.Instance.IsReloading ? "a mod set reload"
                : null;
            if (!kernelRegistered)
            {
                return Task.FromResult(new JsonObject
                {
                    ["ok"] = false, ["code"] = "host_unavailable",
                    ["error"] = "Kernel development commands are not registered yet; boot has not reached command registration. Retry once the game has booted.",
                });
            }

            return Registry.ExecuteAsync(tree, request, new ModDevelopmentGateState(ModTestRuns.IsRunning, transition), token);
        }
    }
}
