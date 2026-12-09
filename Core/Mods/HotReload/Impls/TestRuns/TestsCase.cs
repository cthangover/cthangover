namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    /// <summary>One discovered test case and the declarations that decide whether it can run live.</summary>
    public sealed class TestsCase
    {
        /// <summary>Report name ("group/case").</summary>
        public string Name { get; init; }

        /// <summary>Per-case timeout in seconds.</summary>
        public int TimeoutSeconds { get; init; }

        /// <summary>Skip reason, or null.</summary>
        public string Skip { get; init; }

        /// <summary>The author allowed execution in an existing session.</summary>
        public bool LiveSafe { get; init; }
    }
}
