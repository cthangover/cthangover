namespace Cthangover.Tests.Mods.HotReload.Contracts
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Text.Json.Nodes;
    using System.Threading;
    using Cthangover.Core.Mods;
    using Cthangover.Core.Mods.HotReload;
    using Cthangover.Core.Mods.HotReload.Contracts;
    using Cthangover.Core.Mods.Unload;
    using Cthangover.Tests.Mods.Unload;

    /// <summary>
    /// A typed mod command compiled into its own collectible context is registered, bound, executed and described
    /// (filling serializer metadata for its types), then its batch is removed. The context must then be collectible
    /// while the registry itself stays alive — the registry must not pin mod types through cached options or
    /// schemas. The production unload also flushes System.Text.Json's process-wide caches
    /// (<see cref="JsonCacheReset"/>, called by ModUnloader), so the test does the same before collecting.
    /// </summary>
    [Collection("mod-load-context")]
    public sealed class ModDevelopmentCommandRegistryUnloadTests
    {
        private const string ModSource = @"
namespace UnloadProbe
{
    using System.ComponentModel.DataAnnotations;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    public sealed class ProbeArguments
    {
        [Range(1, 5)]
        public int Value { get; init; } = 1;
    }

    public sealed class ProbeResult
    {
        public int Doubled { get; init; }
    }

    public sealed class ProbeUnloadCommand : ModDevelopmentCommand<ProbeArguments, ProbeResult>
    {
        public override string Name => ""probe.unload"";
        public override string Description => ""Doubles a small value."";
        public override Task<ProbeResult> ExecuteAsync(ProbeArguments input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(new ProbeResult { Doubled = input.Value * 2 });
    }
}
";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference RegisterRunAndRemove(ModDevelopmentCommandRegistry registry, string modId, bool remove)
        {
            var dllPath = TestMods.Compile(modId, ModSource).Location;
            ModAssemblyLoader.UnloadMod(modId);

            var context = new ModLoadContext(modId + "_commands", null);
            context.StageAssembly(dllPath);
            var assembly = context.LoadStaged(modId);
            var command = (ModDevelopmentCommand)Activator.CreateInstance(assembly.GetType("UnloadProbe.ProbeUnloadCommand")!)!;
            var problems = registry.AddBatch(modId, assembly, new[] { command });
            Assert.True(problems.Count == 0, "The compiled mod command is a valid contract: " + string.Join(" | ", problems));

            var request = JsonNode.Parse($$"""{"command":"probe.unload","provider":"{{modId}}","value":3}""")!.AsObject();
            var reply = registry.ExecuteAsync(null, request, new ModDevelopmentGateState(false, null), CancellationToken.None).GetAwaiter().GetResult();
            Assert.True(reply["result"]?["doubled"]?.GetValue<int>() == 6, "The mod command bound its input and serialized its output: " + reply.ToJsonString());
            Assert.True(registry.Find(modId, "probe.unload")!.InputSchema?["properties"]?["value"]?["maximum"]?.GetValue<double>() == 5,
                "The schema of the mod's input type was generated at registration");

            if (remove)
                registry.RemoveBatch(modId, assembly);
            var weak = new WeakReference(context);
            context.TryUnload();
            return weak;
        }

        [Fact]
        public void RemovedBatch_ReleasesTheModContext()
        {
            var registry = new ModDevelopmentCommandRegistry();
            var modId = TestMods.NewId("test_devcmd");
            var weak = RegisterRunAndRemove(registry, modId, remove: true);

            Assert.True(JsonCacheReset.Clear(), "The runtime cache reset used by the production unload is available");
            var diagnostic = ModLoadContext.CollectAndVerify(weak, modId);
            Assert.True(diagnostic == null, "After RemoveBatch the live registry must not pin the mod context: " + diagnostic);
            Assert.True(registry.Describe(null).Count == 0, "The registry forgot the mod's command");
        }

        [Fact]
        public void RegisteredBatch_PinsTheModContext_ProvingTheProbeDetectsLeaks()
        {
            var registry = new ModDevelopmentCommandRegistry();
            var modId = TestMods.NewId("test_devcmd_pin");
            var weak = RegisterRunAndRemove(registry, modId, remove: false);

            JsonCacheReset.Clear();
            Assert.True(ModLoadContext.CollectAndVerify(weak, modId) != null,
                "While its batch is registered the command instance must keep the context alive; otherwise the release test proves nothing");
            GC.KeepAlive(registry);
        }
    }
}
