namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Vision;
    using Godot;

    /// <summary>Exposes raycast vision through DebugHost.</summary>
    public sealed class ModDevelopmentRaycastVision : IModDevelopmentCommand
    {
        public IReadOnlyCollection<string> Commands { get; } = new[] { "vision.raycast", "vision.clear" };
        public string Description => "Raycast vision: identify what is in the view. "
            + "3D depth=10 m, radius=0 m (positive for a swept sphere). 2D and screen UI use area=point/circle/rect/screen, "
            + "at=center/cursor, screen_radius or size. scan=100, max=10, separate 3D screen UI ui_max=5. "
            + "Results include matching player labels (labels=false to suppress). Esc or vision.clear dismisses them.";

        public Task<JsonNode> ExecuteAsync(ModDevelopmentContext context, string command, CancellationToken token)
        {
            if (command == "vision.clear")
            {
                var removed = RaycastVisionService.Clear(context.Tree);
                if (removed) context.MarkChanged();
                return Task.FromResult<JsonNode>(new JsonObject { ["cleared"] = removed });
            }

            var request = context.Request;
            var options = new RaycastVisionRequest
            {
                Dimension = request["dimension"]?.GetValue<string>() ?? "auto",
                Depth = request["depth"]?.GetValue<float>() ?? 10,
                Radius = request["radius"]?.GetValue<float>() ?? 0,
                Scan = request["scan"]?.GetValue<int>() ?? 100,
                Max = request["max"]?.GetValue<int>() ?? 10,
                At = request["at"]?.GetValue<string>() ?? "center",
                Area = request["area"]?.GetValue<string>() ?? "point",
                ScreenRadius = request["screen_radius"]?.GetValue<float>() ?? 32,
                ScreenSize = request["size"] is JsonArray { Count: 2 } sides
                    ? new Vector2(sides[0].GetValue<float>(), sides[1].GetValue<float>()) : null,
                Labels = request["labels"]?.GetValue<bool>() ?? true,
                Ui = request["ui"]?.GetValue<bool>() ?? true,
                UiMax = request["ui_max"]?.GetValue<int>() ?? 5
            };
            var result = RaycastVisionService.Cast(context.Tree, options, out var changed, token);
            if (changed) context.MarkChanged();
            return Task.FromResult<JsonNode>(result);
        }
    }
}
