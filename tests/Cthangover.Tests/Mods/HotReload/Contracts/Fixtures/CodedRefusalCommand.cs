namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Refuses from its body with its own stable machine code.</summary>
    public sealed class CodedRefusalCommand : ModDevelopmentCommand<EmptyInput, ProbeOutput>
    {
        public override string Name => "probe.coded";

        public override string Description => "Always refuses with the code probe_locked.";

        public override Task<ProbeOutput> ExecuteAsync(EmptyInput input, ModDevelopmentContext context, CancellationToken token)
            => throw new ModDevelopmentRefusalException("probe_locked", "the probe is locked; unlock it with probe.unlock first.");
    }
}
