namespace Cthangover.Core.Mods.HotReload.Impls.Windows
{
    /// <summary>
    /// Window modes <c>window.apply</c> accepts. <see cref="Exclusivefullscreen"/> is spelt as one word so its wire
    /// name stays <c>exclusivefullscreen</c>, the value the command has always accepted and <c>window.read</c> reports.
    /// </summary>
    public enum WindowModeName
    {
        /// <summary>A movable window of the given size.</summary>
        Windowed,

        /// <summary>A maximized window.</summary>
        Maximized,

        /// <summary>Borderless fullscreen.</summary>
        Fullscreen,

        /// <summary>Exclusive fullscreen.</summary>
        Exclusivefullscreen,
    }
}
