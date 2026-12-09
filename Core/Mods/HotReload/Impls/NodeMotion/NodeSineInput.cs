namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>node.sine</c>.</summary>
    public sealed class NodeSineInput : NodePropertyInput
    {
        /// <summary>Peak offset around the current value.</summary>
        [JsonRequired]
        [Description("Peak offset around the current value: a number for a float property, an array of 2/3/4 numbers for a vector.")]
        public JsonNode Amplitude { get; init; }

        /// <summary>Full period in seconds.</summary>
        [JsonRequired]
        [Range(0.05, 300)]
        [Description("Full oscillation period in seconds.")]
        public double PeriodS { get; init; }
    }
}
