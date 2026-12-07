namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Settings;
    using Cthangover.Core.Utils;
    using Godot;

    /// <summary>Reads or changes the live main window without altering saved preferences or scene ownership.</summary>
    public sealed class ModDevelopmentWindowCommand : IModDevelopmentCommand
    {
        /// <inheritdoc />
        public IReadOnlyCollection<string> Commands { get; } = new[] { "window.read", "window.apply" };

        /// <inheritdoc />
        public string Description => "window.read: live mode, client size, viewport size and 3D scale. window.apply: optional mode (windowed, maximized, fullscreen, exclusivefullscreen), width and height together for windowed mode.";

        /// <inheritdoc />
        public async Task<JsonNode> ExecuteAsync(ModDevelopmentContext context, string command, CancellationToken token)
        {
            if (!GameEnvironment.IsRuntime || DisplayServer.GetName() == "headless" || context.Tree?.Root == null)
                throw new InvalidOperationException("Window commands require a running graphical window.");

            var root = context.Tree.Root;
            if (command == "window.apply")
            {
                token.ThrowIfCancellationRequested();
                var oldMode = DisplayServer.WindowGetMode();
                var oldSize = DisplayServer.WindowGetSize();
                var mode = context.Request.ContainsKey("mode") ? ParseMode(context.Require("mode")) : oldMode;
                var width = context.Request.ContainsKey("width");
                var height = context.Request.ContainsKey("height");
                if (width != height || (width && mode != DisplayServer.WindowMode.Windowed)
                    || (!width && !context.Request.ContainsKey("mode")))
                    throw new ArgumentException("Supply a mode or both width and height in windowed mode.");

                var profile = GameData.Instance.Settings;
                var size = width ? new Vector2I(ReadDimension(context.Request, "width"), ReadDimension(context.Request, "height"))
                    : oldMode == DisplayServer.WindowMode.Windowed ? oldSize
                    : new Vector2I(profile.ResolutionWidth, profile.ResolutionHeight);
                DisplaySettingsService.ApplyWindow(DisplayServer.WindowGetCurrentScreen(), mode, size);
                await context.Tree.ToSignal(context.Tree, SceneTree.SignalName.ProcessFrame);
                if (oldMode != DisplayServer.WindowGetMode() || oldSize != DisplayServer.WindowGetSize())
                    context.MarkChanged();
            }

            var window = DisplayServer.WindowGetSize();
            var viewport = DisplaySettingsService.RenderViewportSize(root);
            var uiViewport = root.GetVisibleRect().Size;
            return new JsonObject
            {
                ["mode"] = DisplayServer.WindowGetMode().ToString().ToLowerInvariant(),
                ["window"] = new JsonArray(window.X, window.Y),
                ["viewport"] = new JsonArray(viewport.X, viewport.Y),
                ["ui_viewport"] = new JsonArray(uiViewport.X, uiViewport.Y),
                ["ui_scale"] = root.ContentScaleFactor,
                ["render_scale_3d"] = root.Scaling3DScale
            };
        }

        private static int ReadDimension(JsonObject request, string field)
            => request[field] is JsonValue value && value.TryGetValue<int>(out var pixels) && pixels > 0
                ? pixels : throw new ArgumentException(field + " must be a positive integer in pixels.");

        private static DisplayServer.WindowMode ParseMode(string mode)
            => mode.ToLowerInvariant() switch
            {
                "windowed" => DisplayServer.WindowMode.Windowed,
                "maximized" => DisplayServer.WindowMode.Maximized,
                "fullscreen" => DisplayServer.WindowMode.Fullscreen,
                "exclusivefullscreen" => DisplayServer.WindowMode.ExclusiveFullscreen,
                _ => throw new ArgumentException("Unknown window mode: " + mode)
            };
    }
}
