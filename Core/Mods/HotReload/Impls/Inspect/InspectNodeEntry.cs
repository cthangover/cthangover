namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    /// <summary>One node found by an <c>area=node</c> search.</summary>
    public sealed class InspectNodeEntry
    {
        /// <summary>Godot instance id.</summary>
        public ulong Id { get; init; }

        /// <summary>Absolute tree path.</summary>
        public string Path { get; init; }

        /// <summary>Full CLR type name.</summary>
        public string Type { get; init; }

        /// <summary>Direct child count.</summary>
        public int Children { get; init; }
    }
}
