namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    using System.Text.Json.Serialization;
    using Cthangover.Core.Mods.HotReload.Impls.Nodes;
    using Cthangover.Core.Mods.HotReload.Impls.Runtime;

    /// <summary>
    /// Result of <c>inspect</c>, one form per area and selector. The derived types carry no discriminator, so each
    /// reply keeps its flat historical shape while the output schema lists every form. Several forms are also the
    /// results of other commands (<see cref="NodeSnapshot"/> of <c>node.inspect</c>, <see cref="RuntimeSnapshot"/> of
    /// <c>runtime.inspect</c>, <see cref="ModState"/> and <see cref="ModCompilationState"/> inside <c>diagnose</c>),
    /// which is why they derive from this base: the union must stay flat, and C# allows one base class.
    /// </summary>
    [JsonDerivedType(typeof(NodeSnapshot))]
    [JsonDerivedType(typeof(InspectNodePage))]
    [JsonDerivedType(typeof(ModCompilationState))]
    [JsonDerivedType(typeof(InspectCompilationPage))]
    [JsonDerivedType(typeof(RuntimeSnapshot))]
    [JsonDerivedType(typeof(InspectResourcePage))]
    [JsonDerivedType(typeof(ModState))]
    [JsonDerivedType(typeof(InspectModPage))]
    public abstract class InspectOutput
    {
    }
}
