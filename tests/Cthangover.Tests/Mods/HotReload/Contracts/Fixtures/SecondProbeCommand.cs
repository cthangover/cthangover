namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>A different class claiming the same name as <see cref="ProbeCommand"/>.</summary>
    public sealed class SecondProbeCommand : ModDevelopmentCommand<EmptyInput, ProbeOutput>
    {
        public override string Name => "probe.echo";

        public override string Description => "Collides with ProbeCommand.";

        public override Task<ProbeOutput> ExecuteAsync(EmptyInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(new ProbeOutput());
    }
}
