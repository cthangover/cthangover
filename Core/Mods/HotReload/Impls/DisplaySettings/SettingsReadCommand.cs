namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>Reads the live and saved display values (frame cap, vsync, 3D scale).</summary>
    public sealed class SettingsReadCommand : ModDevelopmentCommand<SettingsReadInput, SettingsReadOutput>
    {
        /// <inheritdoc />
        public override string Name => "settings.read";

        /// <inheritdoc />
        public override string Description => "Reads the live and profile display values: max_fps, vsync and render_scale_3d.";

        /// <inheritdoc />
        public override Task<SettingsReadOutput> ExecuteAsync(SettingsReadInput input, ModDevelopmentContext context, CancellationToken token)
        {
            var profile = DisplaySettingsSupport.Profile(context);
            token.ThrowIfCancellationRequested();
            return Task.FromResult(DisplaySettingsSupport.Describe(new SettingsReadOutput(),
                DevelopmentDisplayValues.Capture(context.Tree.Root), DevelopmentDisplayValues.ReadProfile(profile)));
        }
    }
}
