namespace Cthangover.Core.Mods.HotReload.Impls.Windows
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Settings;
    using Godot;

    /// <summary>
    /// Changes the live main window's mode or windowed size without touching saved preferences or scene ownership,
    /// waits one frame for the display server, and reports the resulting state.
    /// </summary>
    public sealed class WindowApplyCommand : ModDevelopmentCommand<WindowApplyInput, WindowState>
    {
        /// <inheritdoc />
        public override string Name => "window.apply";

        /// <inheritdoc />
        public override string Description => "Changes the live window: optional mode (windowed, maximized, fullscreen, exclusivefullscreen) and/or width and height together for windowed mode; preferences are not saved.";

        /// <inheritdoc />
        public override async Task<WindowState> ExecuteAsync(WindowApplyInput input, ModDevelopmentContext context, CancellationToken token)
        {
            var root = WindowSupport.Root(context);
            token.ThrowIfCancellationRequested();
            if (input.Width.HasValue != input.Height.HasValue)
                throw new ArgumentException("fields 'width' and 'height' go together: send both for a windowed size, or neither.");
            if (input.Mode == null && input.Width == null)
                throw new ArgumentException("nothing to apply: send mode, or width and height (windowed), or both.");

            var oldMode = DisplayServer.WindowGetMode();
            var oldSize = DisplayServer.WindowGetSize();
            var mode = input.Mode.HasValue ? Mode(input.Mode.Value) : oldMode;
            if (input.Width.HasValue && mode != DisplayServer.WindowMode.Windowed)
                throw new ArgumentException($"fields 'width' and 'height' apply only to windowed mode, but the target mode is {mode.ToString().ToLowerInvariant()}; add mode=windowed or drop the size.");

            var profile = GameData.Instance.Settings;
            var size = input.Width.HasValue ? new Vector2I(input.Width.Value, input.Height.Value)
                : oldMode == DisplayServer.WindowMode.Windowed ? oldSize
                : new Vector2I(profile.ResolutionWidth, profile.ResolutionHeight);
            DisplaySettingsService.ApplyWindow(DisplayServer.WindowGetCurrentScreen(), mode, size);
            await context.Tree.ToSignal(context.Tree, SceneTree.SignalName.ProcessFrame);
            if (oldMode != DisplayServer.WindowGetMode() || oldSize != DisplayServer.WindowGetSize())
                context.MarkChanged();
            return WindowSupport.Read(root);
        }

        private static DisplayServer.WindowMode Mode(WindowModeName mode) => mode switch
        {
            WindowModeName.Windowed => DisplayServer.WindowMode.Windowed,
            WindowModeName.Maximized => DisplayServer.WindowMode.Maximized,
            WindowModeName.Fullscreen => DisplayServer.WindowMode.Fullscreen,
            _ => DisplayServer.WindowMode.ExclusiveFullscreen,
        };
    }
}
