namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    /// <summary>One page of enabled suite ids.</summary>
    public sealed class TestsSuitePage : TestsListOutput
    {
        /// <summary>Suite ids on this page.</summary>
        public string[] Suites { get; init; }

        /// <summary>Matching suites in total.</summary>
        public int Total { get; init; }

        /// <summary>Offset of the next page, or null on the last page.</summary>
        public int? Next { get; init; }
    }
}
