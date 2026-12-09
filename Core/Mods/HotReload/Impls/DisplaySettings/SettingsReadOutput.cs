namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    /// <summary>Result of <c>settings.read</c>: the live values and the saved profile values.</summary>
    public class SettingsReadOutput
    {
        /// <summary>What the renderer uses now.</summary>
        public DisplayValues Effective { get; set; }

        /// <summary>What the settings profile stores.</summary>
        public DisplayValues Profile { get; set; }
    }
}
