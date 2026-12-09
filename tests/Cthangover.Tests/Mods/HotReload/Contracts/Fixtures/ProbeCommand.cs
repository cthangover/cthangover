namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Echoes its bound input; not available during test runs or transitions.</summary>
    public sealed class ProbeCommand : ModDevelopmentCommand<ProbeInput, ProbeOutput>
    {
        public override string Name => "probe.echo";

        public override string Description => "Echoes the bound probe input.";

        public override Task<ProbeOutput> ExecuteAsync(ProbeInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(new ProbeOutput { Name = input.Name, Limit = input.Limit, Mode = input.Mode, OperationId = context.OperationId });
    }
}
