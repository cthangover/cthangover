namespace Cthangover.Core.Mods.HotReload.Impls.Vision
{
    using System;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Vision;
    using Godot;

    /// <summary>
    /// Identifies what is in view by raycast (3D) or screen hit testing (2D and UI) and optionally labels the hits for
    /// the player. The overlay is a node of the scene owned by <see cref="RaycastVisionService"/>, found per call, so
    /// this command and <c>vision.clear</c> share no state of their own.
    /// <para>
    /// The result stays a <see cref="JsonObject"/>: it is assembled by the vision service (whose editor autotest reads
    /// the same object), its fields differ per dimension, and hits and <c>terrain</c> carry details that raycast vision
    /// providers in mods supply.
    /// </para>
    /// </summary>
    public sealed class VisionRaycastCommand : ModDevelopmentCommand<VisionRaycastInput, JsonObject>
    {
        /// <inheritdoc />
        public override string Name => "vision.raycast";

        /// <inheritdoc />
        public override string Description => "Identifies what is in view: 3D ray (depth, radius) or 2D/screen UI area (area point|circle|rect|screen, at center|cursor, screen_radius, size); scan, max, ui_max budgets; labels=false suppresses player labels. Esc or vision.clear dismisses them.";

        /// <inheritdoc />
        public override Task<JsonObject> ExecuteAsync(VisionRaycastInput input, ModDevelopmentContext context, CancellationToken token)
        {
            if (input.Area == VisionArea.Rect && input.Size == null)
                throw new ArgumentException("field 'size' is required for area=rect: send [width, height] in logical pixels.");
            if (input.Size != null && input.Area != VisionArea.Rect)
                throw new ArgumentException("field 'size' applies only to area=rect; remove it or send area=rect.");
            var request = new RaycastVisionRequest
            {
                Dimension = input.Dimension,
                Depth = input.Depth,
                Radius = input.Radius,
                Scan = input.Scan,
                Max = input.Max,
                At = input.At == VisionAt.Cursor ? "cursor" : "center",
                Area = input.Area.ToString().ToLowerInvariant(),
                ScreenRadius = input.ScreenRadius,
                ScreenSize = input.Size == null ? null : new Vector2(input.Size[0], input.Size[1]),
                Labels = input.Labels,
                Ui = input.Ui,
                UiMax = input.UiMax,
            };
            var result = RaycastVisionService.Cast(context.Tree, request, out var changed, token);
            if (changed)
                context.MarkChanged();
            return Task.FromResult(result);
        }
    }
}
