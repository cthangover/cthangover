namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Declares an envelope name as an argument.</summary>
    public sealed class ReservedCommand : ModDevelopmentCommand<ReservedInput, ProbeOutput>
    {
        public override string Name => "probe.reserved";

        public override string Description => "Reads operation_id as an argument.";

        public override Task<ProbeOutput> ExecuteAsync(ReservedInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(new ProbeOutput());
    }
}
