namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Result of <c>log.query</c>: an entry page, an entry page with neighbour context, or counts. The derived types
    /// carry no discriminator, so each reply keeps its flat historical shape (a member is present only in the variant
    /// that produces it) while the schema lists the three forms.
    /// </summary>
    [JsonDerivedType(typeof(LogEntryPage))]
    [JsonDerivedType(typeof(LogContextPage))]
    [JsonDerivedType(typeof(LogCountPage))]
    public abstract class LogQueryOutput : LogInterval
    {
    }
}
