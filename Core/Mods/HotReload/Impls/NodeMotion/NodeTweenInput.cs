namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>node.tween</c>.</summary>
    public sealed class NodeTweenInput : NodePropertyInput
    {
        /// <summary>Target value; its JSON shape depends on the property type.</summary>
        [JsonRequired]
        [Description("Target value shaped for the property type: a number, or an array of 2/3/4 numbers for vectors, colors and quaternions.")]
        public JsonNode Value { get; init; }

        /// <summary>Duration in seconds.</summary>
        [JsonRequired]
        [Range(0.05, 300)]
        [Description("Duration in seconds.")]
        public double DurationS { get; init; }
    }
}
