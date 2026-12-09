namespace Cthangover.Core.Mods.HotReload.Impls.Runtime
{
    using Cthangover.Core.Mods.HotReload.Impls.Inspect;

    /// <summary>
    /// Identity and phase of the running process: the part of <c>status</c> that <c>diagnose</c> embeds (without the
    /// mod list). It derives from <see cref="InspectOutput"/> only so that <see cref="RuntimeSnapshot"/>, a form of the
    /// <c>inspect</c> union, can extend it.
    /// </summary>
    public class ProcessStatus : InspectOutput
    {
        /// <summary>Development protocol version; 1.</summary>
        public int Protocol { get; set; }

        /// <summary>The debug host instance id, new per process.</summary>
        public string Instance { get; set; }

        /// <summary>Operating-system process id.</summary>
        public int Pid { get; set; }

        /// <summary>Boot phase name.</summary>
        public string Phase { get; set; }

        /// <summary>Absolute project root (<c>res://</c>).</summary>
        public string ProjectRoot { get; set; }

        /// <summary>Open legacy-pipe connections.</summary>
        public int Connections { get; set; }

        /// <summary>Active game id, or null in the menu.</summary>
        public string Game { get; set; }

        /// <summary>Current logical scene name.</summary>
        public string Scene { get; set; }

        /// <summary>Whether the scene tree is paused.</summary>
        public bool Paused { get; set; }

        /// <summary>Instance id of the current scene root, or null.</summary>
        public ulong? SceneInstance { get; set; }
    }
}
