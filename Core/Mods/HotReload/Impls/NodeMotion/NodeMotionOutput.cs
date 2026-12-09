namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System.Text.Json.Nodes;

    /// <summary>
    /// Result of every <c>node.*</c> motion command: the property's value right after the command and whether it is
    /// still animating. <see cref="Value"/> is a <see cref="JsonNode"/> because its type is the property's.
    /// </summary>
    public sealed class NodeMotionOutput
    {
        /// <summary>Absolute node path.</summary>
        public string Path { get; init; }

        /// <summary>Property name.</summary>
        public string Property { get; init; }

        /// <summary>Current value, read as <c>node.inspect</c> reads properties.</summary>
        public JsonNode Value { get; init; }

        /// <summary>True while a tween or sine motion of the property runs.</summary>
        public bool Moving { get; init; }
    }
}
