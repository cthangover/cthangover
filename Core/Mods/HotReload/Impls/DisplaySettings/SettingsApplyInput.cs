namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using System.ComponentModel;

    /// <summary>Arguments of <c>settings.apply</c>: a preset, explicit values, or both (values win over the preset).</summary>
    public sealed class SettingsApplyInput
    {
        /// <summary>Named patch.</summary>
        [Description("Named patch; low_power caps frames at 30 and the 3D scale at 0.75.")]
        public DisplayPreset? Preset { get; init; }

        /// <summary>Explicit values.</summary>
        [Description("Explicit display values; they override the preset's.")]
        public DisplaySettingsPatch Values { get; init; }

        /// <summary>Also write the profile.</summary>
        [Description("Also write the changed values to the settings profile.")]
        public bool Persist { get; init; }
    }
}
