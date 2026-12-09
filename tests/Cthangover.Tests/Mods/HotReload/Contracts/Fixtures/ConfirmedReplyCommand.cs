namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Declares that its effect must follow a confirmed reply delivery.</summary>
    public sealed class ConfirmedReplyCommand : ModDevelopmentCommand<EmptyInput, ProbeOutput>
    {
        public override string Name => "probe.confirmed";

        public override string Description => "Acts only after its reply was delivered.";

        public override bool RequiresConfirmedReply => true;

        public override Task<ProbeOutput> ExecuteAsync(EmptyInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(new ProbeOutput { Name = "accepted" });
    }
}
