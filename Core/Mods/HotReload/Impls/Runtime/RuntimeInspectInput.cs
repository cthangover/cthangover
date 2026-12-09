namespace Cthangover.Core.Mods.HotReload.Impls.Runtime
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>Arguments of <c>runtime.inspect</c>.</summary>
    public sealed class RuntimeInspectInput
    {
        /// <summary>Save slot to include.</summary>
        [MinLength(1)]
        [Description("Save slot id to include, e.g. __core__ or a mod id; omit for status and game time only.")]
        public string Mod { get; init; }
    }
}
