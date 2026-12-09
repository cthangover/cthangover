namespace Cthangover.Core.Mods.HotReload.Impls.LaunchArgs
{
    using System.Text.Json.Nodes;

    /// <summary>
    /// One registered launch parameter with its startup and effective values. The values are <see cref="JsonNode"/>s
    /// because each parameter defines its own value type (switch, number, text, list, JSON).
    /// </summary>
    public sealed class LaunchParameterEntry
    {
        /// <summary>Parameter key without dashes.</summary>
        public string Key { get; init; }

        /// <summary>Declaring mod id, or <c>__core__</c>.</summary>
        public string Owner { get; init; }

        /// <summary>Documentation text.</summary>
        public string Documentation { get; init; }

        /// <summary>Accepted value format.</summary>
        public string Format { get; init; }

        /// <summary>Whether the startup arguments specify it.</summary>
        public bool StartupSpecified { get; init; }

        /// <summary>Parsed startup value.</summary>
        public JsonNode StartupValue { get; init; }

        /// <summary>Whether the effective arguments specify it.</summary>
        public bool EffectiveSpecified { get; init; }

        /// <summary>Parsed effective value.</summary>
        public JsonNode EffectiveValue { get; init; }
    }
}
