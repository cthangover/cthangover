namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System;

    /// <summary>Result of <c>log.mark</c>.</summary>
    public sealed class LogMarkOutput
    {
        /// <summary>The bookmark name as sent.</summary>
        public string Name { get; init; }

        /// <summary>The sequence the bookmark holds: the latest record when it was set. Usable as <c>since</c>.</summary>
        public long Next { get; init; }

        /// <summary>When the bookmark was set.</summary>
        public DateTimeOffset Utc { get; init; }
    }
}
