namespace Cthangover.Core.Mods.HotReload.Impls.Diagnose
{
    using System.Text.Json.Serialization;
    using Cthangover.Core.Mods.HotReload.Impls.Errors;
    using Cthangover.Core.Mods.HotReload.Impls.Inspect;
    using Cthangover.Core.Mods.HotReload.Impls.Runtime;

    /// <summary>Result of <c>diagnose</c>: an error feed page plus process status and, with <c>mod</c>, that mod's facts.</summary>
    public sealed class DiagnoseOutput : ErrorFeedPage
    {
        /// <summary>Process identity and phase (no mod list).</summary>
        public ProcessStatus Status { get; set; }

        /// <summary>Registration state of the requested mod; omitted without <c>mod</c>.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ModState Mod { get; set; }

        /// <summary>Compilation cache facts of the requested mod; omitted without <c>mod</c>.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ModCompilationState Cache { get; set; }
    }
}
