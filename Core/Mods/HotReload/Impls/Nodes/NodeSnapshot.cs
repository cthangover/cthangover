namespace Cthangover.Core.Mods.HotReload.Impls.Nodes
{
    using System.Text.Json.Nodes;
    using System.Text.Json.Serialization;
    using Cthangover.Core.Mods.HotReload.Impls.Inspect;

    /// <summary>
    /// Snapshot of one live node: the result of <c>node.inspect</c> and of <c>inspect</c> with <c>area=node</c> and a
    /// path. <see cref="Properties"/> and <see cref="Fields"/> are <see cref="JsonObject"/>s keyed by the requested
    /// names because their values take whatever type the node declares (numbers, strings, vectors as text, nested
    /// node references) — genuinely open-ended.
    /// </summary>
    public sealed class NodeSnapshot : InspectOutput
    {
        /// <summary>Absolute tree path.</summary>
        public string Path { get; init; }

        /// <summary>Godot instance id.</summary>
        public ulong Id { get; init; }

        /// <summary>Full CLR type name.</summary>
        public string Type { get; init; }

        /// <summary>Names of the first 128 children.</summary>
        public string[] Children { get; init; }

        /// <summary>Requested Godot properties by name.</summary>
        public JsonObject Properties { get; init; }

        /// <summary>Requested managed instance fields by name.</summary>
        public JsonObject Fields { get; init; }

        /// <summary>Every property descriptor of the node; omitted unless <c>list_properties</c> was true.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public NodePropertyDescriptor[] PropertyList { get; init; }
    }
}
