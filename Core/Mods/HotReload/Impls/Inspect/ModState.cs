namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    /// <summary>Registration facts of one mod id; the descriptive fields are null when the mod is not active.</summary>
    public sealed class ModState : InspectOutput
    {
        /// <summary>The requested mod id.</summary>
        public string Id { get; init; }

        /// <summary>Whether the mod is registered in this process.</summary>
        public bool Active { get; init; }

        /// <summary>Manifest name.</summary>
        public string Name { get; init; }

        /// <summary>Manifest version.</summary>
        public string Version { get; init; }

        /// <summary>Root path of the mod's file provider.</summary>
        public string Root { get; init; }

        /// <summary>Whether a compiled assembly of the mod is loaded.</summary>
        public bool HasLoadedAssembly { get; init; }
    }
}
