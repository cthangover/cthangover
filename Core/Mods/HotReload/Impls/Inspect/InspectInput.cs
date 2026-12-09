namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Arguments of <c>inspect</c>. <c>area</c> selects what is read and therefore which arguments apply; each area
    /// accepts only its own fields.
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "area")]
    [JsonDerivedType(typeof(InspectNodeInput), "node")]
    [JsonDerivedType(typeof(InspectCacheInput), "cache")]
    [JsonDerivedType(typeof(InspectRuntimeInput), "runtime")]
    [JsonDerivedType(typeof(InspectResourceInput), "resource")]
    [JsonDerivedType(typeof(InspectModInput), "mod")]
    public abstract class InspectInput
    {
        /// <summary>Mod id syntax accepted by the mod-scoped areas.</summary>
        internal const string ModIdPattern = ModIdArgument.Pattern;
    }
}
