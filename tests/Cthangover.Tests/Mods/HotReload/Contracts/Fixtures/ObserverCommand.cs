namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Declared available during test runs; marks a change when its name is "change".</summary>
    public sealed class ObserverCommand : ModDevelopmentCommand<ProbeInput, ProbeOutput>
    {
        public override string Name => "probe.observe";

        public override string Description => "Read-only observer that may misbehave.";

        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTestRun;

        public override Task<ProbeOutput> ExecuteAsync(ProbeInput input, ModDevelopmentContext context, CancellationToken token)
        {
            if (input.Name == "change")
                context.MarkChanged();
            return Task.FromResult(new ProbeOutput { Name = input.Name });
        }
    }
}
