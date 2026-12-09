namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    /// <summary>One page of the cases discovered in a suite.</summary>
    public sealed class TestsCasePage : TestsListOutput
    {
        /// <summary>The suite that was compiled and scanned.</summary>
        public string Suite { get; init; }

        /// <summary>Cases on this page.</summary>
        public TestsCase[] Tests { get; init; }

        /// <summary>Matching cases in total.</summary>
        public int Total { get; init; }

        /// <summary>Offset of the next page, or null on the last page.</summary>
        public int? Next { get; init; }
    }
}
