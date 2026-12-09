namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Refuses from its body with an explanatory message.</summary>
    public sealed class RejectingCommand : ModDevelopmentCommand<EmptyInput, ProbeOutput>
    {
        public override string Name => "probe.reject";

        public override string Description => "Always refuses.";

        public override Task<ProbeOutput> ExecuteAsync(EmptyInput input, ModDevelopmentContext context, CancellationToken token)
            => throw new InvalidOperationException("Nothing to reject yet; start a probe first.");
    }
}
