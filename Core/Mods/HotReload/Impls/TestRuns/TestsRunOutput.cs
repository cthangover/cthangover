namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    /// <summary>Receipt of a started run.</summary>
    public sealed class TestsRunOutput
    {
        /// <summary>The new run id.</summary>
        public string RunId { get; init; }

        /// <summary>Always <c>running</c>: completion is read through <c>tests.status</c>.</summary>
        public string State { get; init; }
    }
}
