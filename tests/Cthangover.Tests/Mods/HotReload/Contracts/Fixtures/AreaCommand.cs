namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Reports which polymorphic variant was bound.</summary>
    public sealed class AreaCommand : ModDevelopmentCommand<AreaInput, ProbeOutput>
    {
        public override string Name => "probe.area";

        public override string Description => "Reports the bound area variant.";

        public override Task<ProbeOutput> ExecuteAsync(AreaInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(new ProbeOutput { Name = input is AreaNodeInput node ? "node:" + node.Path : "mod:" + ((AreaModInput)input).Mod });
    }
}
