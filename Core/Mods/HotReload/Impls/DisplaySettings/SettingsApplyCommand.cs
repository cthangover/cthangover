namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Godot;

    /// <summary>
    /// Applies a small, atomic live display patch and issues a restore receipt for exactly the settings it owns. The
    /// profile is written only with <c>persist=true</c>.
    /// </summary>
    public sealed class SettingsApplyCommand : ModDevelopmentCommand<SettingsApplyInput, SettingsChangeOutput>
    {
        private readonly DisplaySettingsReceipts receipts = DisplaySettingsReceipts.Shared;

        /// <inheritdoc />
        public override string Name => "settings.apply";

        /// <inheritdoc />
        public override string Description => "Applies preset=low_power and/or values {max_fps 0..1000, vsync_enabled, render_scale_3d 0.25..1} live; persist=true also saves them. Returns a restore_id for settings.restore.";

        /// <inheritdoc />
        public override Task<SettingsChangeOutput> ExecuteAsync(SettingsApplyInput input, ModDevelopmentContext context, CancellationToken token)
        {
            var profile = DisplaySettingsSupport.Profile(context);
            token.ThrowIfCancellationRequested();
            var viewport = context.Tree.Root;
            var before = DevelopmentDisplayValues.Capture(viewport);
            var beforeProfile = DevelopmentDisplayValues.ReadProfile(profile);
            var patch = Patch(input, before);
            var updateProfile = input.Persist && patch.Select(patch) != beforeProfile.Select(patch);

            DisplaySettingsSupport.Commit(viewport, profile, patch, patch, patch, before, beforeProfile, updateProfile);
            var after = DevelopmentDisplayValues.Capture(viewport);
            var afterProfile = DevelopmentDisplayValues.ReadProfile(profile);
            if (before != after || updateProfile)
                context.MarkChanged();

            var id = Guid.NewGuid();
            receipts.Add(new DisplaySettingsReceipt(id, patch, before.Select(patch), after.Select(patch), beforeProfile.Select(patch),
                afterProfile.Select(patch), input.Persist));
            return Task.FromResult(DisplaySettingsSupport.Change(id, before, after, afterProfile, input.Persist));
        }

        private static DevelopmentDisplayValues Patch(SettingsApplyInput input, DevelopmentDisplayValues current)
        {
            var patch = default(DevelopmentDisplayValues);
            if (input.Preset == DisplayPreset.LowPower)
            {
                var cap = current.MaxFps.GetValueOrDefault();
                patch = new DevelopmentDisplayValues(cap == 0 ? 30 : Math.Min(cap, 30), null, Math.Min(current.RenderScale3D.GetValueOrDefault(1), 0.75f));
            }

            var values = input.Values;
            if (values?.MaxFps != null)
                patch = patch with { MaxFps = values.MaxFps };
            if (values?.VsyncEnabled != null)
                patch = patch with { VsyncMode = values.VsyncEnabled.Value ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled };
            if (values?.RenderScale3D != null)
                patch = patch with { RenderScale3D = values.RenderScale3D };

            if (patch == default)
                throw new ArgumentException("nothing to apply: send preset=low_power or values with at least one of max_fps, vsync_enabled, render_scale_3d.");
            return patch;
        }
    }
}
