namespace Cthangover.Core.Mods.HotReload.Impls.Scripts
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>script.run</c>.</summary>
    public sealed class ScriptRunInput
    {
        /// <summary>C# source with one public <c>IDebugRuntimeScript</c> class.</summary>
        [JsonRequired]
        [MinLength(1)]
        [Description("Trusted C# source (at most 32 KiB of UTF-8) defining exactly one public IDebugRuntimeScript class with a public parameterless constructor.")]
        public string Source { get; init; }

        /// <summary>Loaded mods whose assemblies the script references.</summary>
        [MaxLength(16)]
        [Description("Ids of loaded mods to reference (their active dependencies are added); at most 16.")]
        public string[] Mods { get; init; }

        /// <summary>Compile-and-run budget in milliseconds.</summary>
        [Range(100, 30000)]
        [Description("Time budget for compilation and cooperative execution, in milliseconds.")]
        public int TimeoutMs { get; init; } = 5000;
    }
}
