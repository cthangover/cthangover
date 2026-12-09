namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>settings.restore</c>.</summary>
    public sealed class SettingsRestoreInput
    {
        /// <summary>The receipt from <c>settings.apply</c>.</summary>
        [JsonRequired]
        [Description("The restore_id a settings.apply reply returned in this game process.")]
        public string RestoreId { get; init; }
    }
}
