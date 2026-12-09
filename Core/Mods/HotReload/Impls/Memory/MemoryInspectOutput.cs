namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Result of <c>memory.inspect</c>: the store's metrics with a preview page, or — with <c>ok:false</c> — the
    /// marker that no such store is registered. Derived types carry no discriminator, so both stay flat.
    /// </summary>
    [JsonDerivedType(typeof(MemoryInspection))]
    [JsonDerivedType(typeof(MemoryStorageMissing))]
    public abstract class MemoryInspectOutput
    {
    }
}
