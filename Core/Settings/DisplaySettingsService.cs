namespace Cthangover.Core.Settings
{
    using Cthangover.Core.Games;
    using Cthangover.Core.Games.LaunchParameters;
    using Cthangover.Core.Utils;
    using Godot;

    /// <summary>
    /// Puts the saved display settings (<see cref="SettingsData"/>) on the game
    /// window: monitor, window mode, window size, V-Sync, frame rate cap, and the optional 3D scale.
    /// The game data autoload applies the profile at start. The settings menu calls
    /// <see cref="ApplyWindow"/> / <see cref="ApplyRendering"/> on every change,
    /// so what the player sees is always what the next start restores.
    /// <para/>
    /// Moving a fullscreen window to another monitor is unreliable on some
    /// platforms, so the window leaves fullscreen first, moves, and enters the
    /// mode again on the new monitor. A windowed window is sized to fit the
    /// monitor's usable area and centred on it — otherwise a size picked on a
    /// big monitor opens half off-screen on a small one. Nothing is touched
    /// when the window is already in the requested state, so changing V-Sync
    /// does not flicker a fullscreen window.
    /// </summary>
    public static class DisplaySettingsService
    {
        private const float ReferenceUiHeight = 1080f;

        /// <summary>Number of monitors, at least 1.</summary>
        public static int ScreenCount => Mathf.Max(1, DisplayServer.GetScreenCount());

        /// <summary><paramref name="screen"/> when such a monitor exists, the primary monitor otherwise (a monitor was unplugged).</summary>
        public static int ClampScreen(int screen) =>
            screen >= 0 && screen < ScreenCount ? screen : DisplayServer.GetPrimaryScreen();

        /// <summary>Applies startup overrides without changing the loaded profile.</summary>
        internal static void ApplyStartup(SettingsData settings, Window root)
        {
            if (DisplayServer.GetName() != "headless")
            {
                var before = $"window {DisplayServer.WindowGetSize()}, viewport {root.GetVisibleRect().Size}";
                // A zero base size leaves the render target at the native client size.
                // The content scale factor changes the canvas coordinates only.
                root.ContentScaleSize = Vector2I.Zero;
                root.SizeChanged += ApplyContentScale;
                var requested = GameLaunchArgs.Startup.Get<WindowResolutionParameter>();
                if (requested.IsSpecified)
                    ApplyWindow(settings.CurrentScreen, DisplayServer.WindowMode.Windowed, requested.Value);
                else
                    ApplyWindow(settings);
                ApplyContentScale();
                GameLogger.Log("UI", $"Startup display: {before} -> window {DisplayServer.WindowGetSize()}, viewport {RenderViewportSize(root)}, UI scale {root.ContentScaleFactor}");
            }
            ApplyRendering(settings);
            ApplyProfileScale(settings);
        }

        private static void ApplyContentScale()
        {
            if (Engine.GetMainLoop() is not SceneTree tree || tree.Root.Size.Y <= 0)
                return;

            var scale = tree.Root.Size.Y / ReferenceUiHeight;
            if (!Mathf.IsEqualApprox(tree.Root.ContentScaleFactor, scale))
                tree.Root.ContentScaleFactor = scale;
        }

        internal static Vector2I RenderViewportSize(Window root)
        {
            var renderSize = root.GetVisibleRect().Size * root.GetStretchTransform().Scale;
            return (Vector2I)renderSize.Round();
        }

        /// <summary>Applies the full display profile, including the project 3D scale when no override is saved.</summary>
        public static void Apply(SettingsData settings)
        {
            if (settings == null)
                return;
            ApplyWindow(settings);
            ApplyRendering(settings);
            ApplyProfileScale(settings);
        }

        /// <summary>Monitor, window mode and (in windowed mode) the centred window size.</summary>
        public static void ApplyWindow(SettingsData settings)
        {
            var mode = DisplayOptions.WindowModes[DisplayOptions.WindowModeIndex(settings.WindowMode)];
            ApplyWindow(settings.CurrentScreen, mode, new Vector2I(settings.ResolutionWidth, settings.ResolutionHeight));
        }

        internal static void ApplyWindow(int screen, DisplayServer.WindowMode mode, Vector2I windowSize)
        {
            screen = ClampScreen(screen);

            if (DisplayServer.WindowGetCurrentScreen() != screen)
            {
                if (DisplayServer.WindowGetMode() != DisplayServer.WindowMode.Windowed)
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                DisplayServer.WindowSetCurrentScreen(screen);
            }

            if (mode == DisplayServer.WindowMode.Windowed)
            {
                if (DisplayServer.WindowGetMode() != DisplayServer.WindowMode.Windowed)
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                var area = DisplayServer.ScreenGetUsableRect(screen);
                var size = DisplayOptions.Fit(windowSize, area.Size);
                DisplayServer.WindowSetSize(size);
                DisplayServer.WindowSetPosition(area.Position + (area.Size - size) / 2);
            }
            else if (DisplayServer.WindowGetMode() != mode)
            {
                DisplayServer.WindowSetMode(mode);
            }

            GameLogger.Log("UI", $"display settings: screen {screen}, mode {mode}, window {DisplayServer.WindowGetSize()}");
        }

        /// <summary>V-Sync and the frame rate cap; no window changes.</summary>
        public static void ApplyRendering(SettingsData settings)
        {
            ApplyRendering(settings.MaxFps,
                settings.VsyncEnabled ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled,
                null, null);
        }

        private static void ApplyProfileScale(SettingsData settings)
        {
            if (!GameEnvironment.IsRuntime || Engine.GetMainLoop() is not SceneTree tree)
                return;

            var configured = ProjectSettings.GetSettingWithOverride("rendering/scaling_3d/scale");
            var scale = settings.RenderScale3D ?? (configured.VariantType == Variant.Type.Nil ? 1f : configured.AsSingle());
            ApplyRendering(null, null, tree.Root, scale);
        }

        /// <summary>Applies specified live render values without moving the window or writing user preferences.</summary>
        internal static void ApplyRendering(int? maxFps, DisplayServer.VSyncMode? vsyncMode, Viewport viewport, float? scale)
        {
            if (!GameEnvironment.IsRuntime)
                return;

            if (vsyncMode.HasValue && DisplayServer.GetName() != "headless")
                DisplayServer.WindowSetVsyncMode(vsyncMode.Value);
            if (maxFps.HasValue)
                Engine.MaxFps = Mathf.Max(0, maxFps.Value);
            if (viewport != null && scale.HasValue && float.IsFinite(scale.Value))
                viewport.Scaling3DScale = scale.Value;
        }
    }
}
