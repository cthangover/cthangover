namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using Cthangover.Core.Settings;
    using Godot;

    /// <summary>
    /// Detached render values (frame cap, vsync, 3D scale). Nullable members double as a mask: a patch or receipt
    /// carries only the settings it owns, and <see cref="Select"/> narrows any snapshot to those settings.
    /// </summary>
    internal readonly record struct DevelopmentDisplayValues(int? MaxFps, DisplayServer.VSyncMode? VsyncMode, float? RenderScale3D)
    {
        /// <summary>The live values; vsync is unknown on a headless display server.</summary>
        internal static DevelopmentDisplayValues Capture(Viewport viewport)
        {
            DisplayServer.VSyncMode? vsync = DisplayServer.GetName() == "headless" ? null : DisplayServer.WindowGetVsyncMode();
            return new DevelopmentDisplayValues(Engine.MaxFps, vsync, viewport.Scaling3DScale);
        }

        /// <summary>The values saved in the settings profile.</summary>
        internal static DevelopmentDisplayValues ReadProfile(SettingsData settings)
        {
            return new DevelopmentDisplayValues(settings.MaxFps,
                settings.VsyncEnabled ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled,
                settings.RenderScale3D);
        }

        /// <summary>These values narrowed to the settings <paramref name="mask"/> carries.</summary>
        internal DevelopmentDisplayValues Select(DevelopmentDisplayValues mask)
        {
            return new DevelopmentDisplayValues(mask.MaxFps.HasValue ? MaxFps : null,
                mask.VsyncMode.HasValue ? VsyncMode : null, mask.RenderScale3D.HasValue ? RenderScale3D : null);
        }

        /// <summary>Applies the carried values to the live renderer.</summary>
        internal void Apply(Viewport viewport)
        {
            DisplaySettingsService.ApplyRendering(MaxFps, VsyncMode, viewport, RenderScale3D);
        }

        /// <summary>Writes the settings <paramref name="mask"/> carries into <paramref name="profile"/> (not saved).</summary>
        internal void UpdateProfile(SettingsData profile, DevelopmentDisplayValues mask)
        {
            if (mask.MaxFps.HasValue)
                profile.MaxFps = MaxFps.Value;
            if (mask.VsyncMode.HasValue)
                profile.VsyncEnabled = VsyncMode != DisplayServer.VSyncMode.Disabled;
            if (mask.RenderScale3D.HasValue)
                profile.RenderScale3D = RenderScale3D;
        }

        /// <summary>The reply shape.</summary>
        internal DisplayValues ToOutput() => new()
        {
            MaxFps = MaxFps,
            VsyncEnabled = VsyncMode.HasValue ? VsyncMode != DisplayServer.VSyncMode.Disabled : null,
            VsyncMode = VsyncMode.HasValue ? VsyncMode.Value.ToString().ToLowerInvariant() : null,
            RenderScale3D = RenderScale3D,
        };
    }
}
