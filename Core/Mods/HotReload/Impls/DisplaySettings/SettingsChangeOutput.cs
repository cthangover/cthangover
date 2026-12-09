namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    /// <summary>Result of <c>settings.apply</c> and <c>settings.restore</c>: the state after the change and the receipt.</summary>
    public sealed class SettingsChangeOutput : SettingsReadOutput
    {
        /// <summary>The live values before the change.</summary>
        public DisplayValues Previous { get; set; }

        /// <summary>The receipt: pass it to <c>settings.restore</c> to undo an apply.</summary>
        public string RestoreId { get; set; }

        /// <summary>Whether the change was also written to the settings profile.</summary>
        public bool Persisted { get; set; }
    }
}
