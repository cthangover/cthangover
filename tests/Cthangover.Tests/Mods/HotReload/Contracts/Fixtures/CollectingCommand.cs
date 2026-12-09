namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Keeps a readonly list that every call appends to.</summary>
    public sealed class CollectingCommand : ModDevelopmentCommand<EmptyInput, ProbeOutput>
    {
        private readonly List<string> seen = new();

        public override string Name => "probe.collect";

        public override string Description => "Collects names across calls.";

        public override Task<ProbeOutput> ExecuteAsync(EmptyInput input, ModDevelopmentContext context, CancellationToken token)
        {
            seen.Add("call");
            return Task.FromResult(new ProbeOutput { Limit = seen.Count });
        }
    }
}
