namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Completes unsuccessfully: returns its typed diagnostics with Succeeded set to false.</summary>
    public sealed class UnsuccessfulCommand : ModDevelopmentCommand<EmptyInput, ProbeOutput>
    {
        public override string Name => "probe.unsuccessful";

        public override string Description => "Returns structured diagnostics with ok:false.";

        public override Task<ProbeOutput> ExecuteAsync(EmptyInput input, ModDevelopmentContext context, CancellationToken token)
        {
            context.Succeeded = false;
            return Task.FromResult(new ProbeOutput { Name = "compile", Limit = 3 });
        }
    }
}
