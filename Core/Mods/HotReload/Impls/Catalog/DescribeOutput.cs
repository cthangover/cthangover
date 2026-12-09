namespace Cthangover.Core.Mods.HotReload.Impls.Catalog
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Result of <c>describe</c>: one command's contract (with <c>name</c>) or a search page. The derived types carry
    /// no discriminator, so both keep their flat shape.
    /// </summary>
    [JsonDerivedType(typeof(CommandContract))]
    [JsonDerivedType(typeof(CommandSearchPage))]
    public abstract class DescribeOutput
    {
    }
}
