namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Declared available during transitions only.</summary>
    public sealed class TransitionCommand : ModDevelopmentCommand<EmptyInput, ProbeOutput>
    {
        public override string Name => "probe.transition";

        public override string Description => "Runs during transitions.";

        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTransition;

        public override Task<ProbeOutput> ExecuteAsync(EmptyInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(new ProbeOutput { Name = "transition" });
    }
}
