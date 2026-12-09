namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    /// <summary>
    /// Arguments of <c>log.summary</c>: only the shared interval and selectors. The page controls of
    /// <c>log.query</c> (<c>max</c>, <c>counts_only</c>, <c>collapse</c>, <c>context</c>) do not apply to a summary
    /// and are refused as unknown fields.
    /// </summary>
    public sealed class LogSummaryInput : LogSelectionInput
    {
    }
}
