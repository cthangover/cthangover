namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    /// <summary>No store of that name is registered for the owner (and generation); the reply has <c>ok:false</c>.</summary>
    public sealed class MemoryStorageMissing : MemoryInspectOutput
    {
        /// <summary>The owner as sent.</summary>
        public string Mod { get; init; }

        /// <summary>The store name as sent.</summary>
        public string Name { get; init; }

        /// <summary>What was not found and how to list the stores.</summary>
        public string Error { get; init; }
    }
}
