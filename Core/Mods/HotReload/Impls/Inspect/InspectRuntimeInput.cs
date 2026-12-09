namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary><c>area=runtime</c>: process status and game time, optionally one detached save slot.</summary>
    public sealed class InspectRuntimeInput : InspectInput
    {
        /// <summary>Save slot to include, e.g. <c>__core__</c> or a mod id.</summary>
        [Description("Save slot id to include, e.g. __core__ or a mod id.")]
        public string Mod { get; init; }

        /// <summary>Top-level fields of the slot state to keep; all when omitted.</summary>
        [MaxLength(64)]
        [Description("Top-level fields of the slot state to keep; all when omitted.")]
        public string[] Fields { get; init; }
    }
}
