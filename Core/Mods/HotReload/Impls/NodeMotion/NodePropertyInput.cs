namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>The node property every <c>node.*</c> motion command addresses.</summary>
    public class NodePropertyInput
    {
        /// <summary>Node path from the root.</summary>
        [JsonRequired]
        [MinLength(1)]
        [Description("Node path from the root, e.g. /root/Main/Camera.")]
        public string Path { get; init; }

        /// <summary>Godot property name.</summary>
        [JsonRequired]
        [MinLength(1)]
        [Description("Writable Godot property name, e.g. position or modulate.")]
        public string Property { get; init; }
    }
}
