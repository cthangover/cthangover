namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System.ComponentModel;
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>node.set</c>.</summary>
    public sealed class NodeSetInput : NodePropertyInput
    {
        /// <summary>The new value; its JSON shape depends on the property type.</summary>
        [JsonRequired]
        [Description("New value shaped for the property type: boolean, number, string, or an array of 2/3/4 numbers for vectors, colors and quaternions.")]
        public JsonNode Value { get; init; }
    }
}
