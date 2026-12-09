namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    /// <summary>Matching records per severity on the examined page.</summary>
    public sealed class LogLevelCounts
    {
        /// <summary>Debug records.</summary>
        public int Debug { get; init; }

        /// <summary>Message records.</summary>
        public int Message { get; init; }

        /// <summary>Warning records.</summary>
        public int Warning { get; init; }

        /// <summary>Error records.</summary>
        public int Error { get; init; }
    }
}
