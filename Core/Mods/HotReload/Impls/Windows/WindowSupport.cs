namespace Cthangover.Core.Mods.HotReload.Impls.Windows
{
    using System;
    using Cthangover.Core.Settings;
    using Cthangover.Core.Utils;
    using Godot;

    /// <summary>The graphical-window guard and the live window snapshot shared by <c>window.*</c>; no command logic.</summary>
    internal static class WindowSupport
    {
        /// <summary>The root window; refuses in tests, headless runs and before the tree exists.</summary>
        internal static Window Root(ModDevelopmentContext context)
        {
            if (!GameEnvironment.IsRuntime || DisplayServer.GetName() == "headless" || context.Tree?.Root == null)
                throw new InvalidOperationException("window commands require a running graphical window; this process is headless or has no scene tree.");
            return context.Tree.Root;
        }

        /// <summary>The live window state.</summary>
        internal static WindowState Read(Window root)
        {
            var window = DisplayServer.WindowGetSize();
            var viewport = DisplaySettingsService.RenderViewportSize(root);
            var ui = root.GetVisibleRect().Size;
            return new WindowState
            {
                Mode = DisplayServer.WindowGetMode().ToString().ToLowerInvariant(),
                Window = new[] { window.X, window.Y },
                Viewport = new[] { viewport.X, viewport.Y },
                UiViewport = new[] { ui.X, ui.Y },
                UiScale = root.ContentScaleFactor,
                RenderScale3D = root.Scaling3DScale,
            };
        }
    }
}
