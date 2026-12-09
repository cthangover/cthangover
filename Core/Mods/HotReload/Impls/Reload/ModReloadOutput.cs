namespace Cthangover.Core.Mods.HotReload.Impls.Reload
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Result of <c>mod.attach</c> and <c>mod.reload</c>. The reply has <c>ok:false</c> when the change was not
    /// applied (see <see cref="Errors"/>, e.g. compiler diagnostics) or a released assembly leaked (see
    /// <see cref="Leaked"/>); the result is present either way.
    /// </summary>
    public sealed class ModReloadOutput
    {
        /// <summary>True when the process now runs the new mod set.</summary>
        public bool Applied { get; init; }

        /// <summary>The requested mod.</summary>
        public string Mod { get; init; }

        /// <summary>Artifacts the mod's active load context runs.</summary>
        public string[] ActiveArtifacts { get; init; }

        /// <summary>Wall time of the operation.</summary>
        public double ElapsedMs { get; init; }

        /// <summary>Mods loaded by the change.</summary>
        public string[] Loaded { get; init; }

        /// <summary>Mods unloaded by the change.</summary>
        public string[] Unloaded { get; init; }

        /// <summary>Mods kept loaded.</summary>
        public string[] Kept { get; init; }

        /// <summary>Released mods whose context is still alive after verification.</summary>
        public string[] Leaked { get; init; }

        /// <summary>Why the change was rejected; empty when applied.</summary>
        public string[] Errors { get; init; }

        /// <summary>Discarded state categories and owners; only with <c>destroy_unsaved_data_and_accept_loss</c>.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string[] Lost { get; init; }

        /// <summary>Owners whose state was carried over; only with <c>transfer_live_state</c>.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string[] TransferredStateOwners { get; init; }
    }
}
