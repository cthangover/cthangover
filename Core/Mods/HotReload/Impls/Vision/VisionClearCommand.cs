namespace Cthangover.Core.Mods.HotReload.Impls.Vision
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Vision;

    /// <summary>Removes the raycast vision labels shown to the player, if any.</summary>
    public sealed class VisionClearCommand : ModDevelopmentCommand<VisionClearInput, VisionClearOutput>
    {
        /// <inheritdoc />
        public override string Name => "vision.clear";

        /// <inheritdoc />
        public override string Description => "Removes the player labels shown by vision.raycast.";

        /// <inheritdoc />
        public override Task<VisionClearOutput> ExecuteAsync(VisionClearInput input, ModDevelopmentContext context, CancellationToken token)
        {
            var removed = RaycastVisionService.Clear(context.Tree);
            if (removed)
                context.MarkChanged();
            return Task.FromResult(new VisionClearOutput { Cleared = removed });
        }
    }
}
