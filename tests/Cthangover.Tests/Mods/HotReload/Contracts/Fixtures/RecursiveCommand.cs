namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Uses a recursive input type.</summary>
    public sealed class RecursiveCommand : ModDevelopmentCommand<RecursiveInput, ProbeOutput>
    {
        public override string Name => "probe.recursive";

        public override string Description => "Takes a recursive tree.";

        public override Task<ProbeOutput> ExecuteAsync(RecursiveInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(new ProbeOutput());
    }
}
