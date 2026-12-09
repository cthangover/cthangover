namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Text.Json.Serialization;
    using Cthangover.Core.Mods.HotReload;

    /// <summary>Polymorphic probe input whose discriminator defaults to node.</summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "area")]
    [JsonDerivedType(typeof(AreaNodeInput), "node")]
    [JsonDerivedType(typeof(AreaModInput), "mod")]
    [ModDevelopmentDefaultVariant("node")]
    public abstract class AreaInput
    {
    }
}
