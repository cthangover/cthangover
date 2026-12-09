namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Counts calls in a mutable field: per-call state in a shared instance.</summary>
    public sealed class StatefulCommand : ModDevelopmentCommand<EmptyInput, ProbeOutput>
    {
        private int calls;

        public override string Name => "probe.stateful";

        public override string Description => "Keeps a call counter.";

        public override Task<ProbeOutput> ExecuteAsync(EmptyInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(new ProbeOutput { Limit = ++calls });
    }
}
