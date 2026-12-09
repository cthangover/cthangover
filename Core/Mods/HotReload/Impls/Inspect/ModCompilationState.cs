namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    using System;
    using System.Text.Json.Serialization;

    /// <summary>
    /// The compiled artifact of one mod and the assembly cache's last decision about it. The decision fields are
    /// omitted, not null, when the cache made no decision for the mod in this process.
    /// </summary>
    public sealed class ModCompilationState : InspectOutput
    {
        /// <summary>The mod id.</summary>
        public string Mod { get; init; }

        /// <summary>Path of the current compiled artifact, or null.</summary>
        public string CompiledArtifact { get; init; }

        /// <summary>Whether the artifact file exists.</summary>
        public bool DllExists { get; init; }

        /// <summary>Whether its symbol file exists.</summary>
        public bool PdbExists { get; init; }

        /// <summary>Artifacts the active load context runs.</summary>
        public string[] LoadedArtifacts { get; init; }

        /// <summary>Cache decision outcome.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string Outcome { get; init; }

        /// <summary>Why the cache decided so.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string Reason { get; init; }

        /// <summary>The candidate artifact path the decision concerned.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string Candidate { get; init; }

        /// <summary>When the decision was made.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateTimeOffset? Time { get; init; }
    }
}
