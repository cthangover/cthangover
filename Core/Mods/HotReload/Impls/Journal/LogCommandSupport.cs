namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using Cthangover.Core.Utils;

    /// <summary>
    /// The journal access shared by the <c>log.*</c> commands; no command logic. The journal is the process-wide
    /// <see cref="GameLogger.Journal"/> ring, which every command reads or bookmarks directly — none of them opens a
    /// log file. The development-control guard they share with <c>tests.*</c> lives in
    /// <see cref="DevelopmentControl"/>.
    /// </summary>
    internal static class LogCommandSupport
    {
        /// <summary>The in-process journal every <c>log.*</c> command works on.</summary>
        internal static DiagnosticLogBuffer Journal => GameLogger.Journal;
    }
}
