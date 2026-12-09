namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    using System.IO;
    using System.Linq;
    using Cthangover.Core.Mods.Compilation;

    /// <summary>
    /// Reads the registration and compilation facts of one mod, shared by <c>inspect</c> (areas <c>mod</c> and
    /// <c>cache</c>) and <c>diagnose</c> so both report the same shape. No command logic.
    /// </summary>
    internal static class ModFacts
    {
        /// <summary>Registration facts of <paramref name="id"/>, active or not.</summary>
        internal static ModState Mod(string id)
        {
            ModRegistry.Instance.Mods.TryGetValue(id, out var mod);
            return new ModState
            {
                Id = id,
                Active = mod != null,
                Name = mod?.Name,
                Version = mod?.Version,
                Root = mod?.FileProvider?.RootPath,
                HasLoadedAssembly = ModAssemblyLoader.ArtifactsOf(id).Count != 0,
            };
        }

        /// <summary>The compiled artifact and cache decision of <paramref name="mod"/>.</summary>
        internal static ModCompilationState Compilation(string mod)
        {
            ModAssemblyCache.CurrentArtifacts.TryGetValue(mod, out var artifact);
            var known = ModAssemblyCache.Decisions.TryGetValue(mod, out var decision);
            return new ModCompilationState
            {
                Mod = mod,
                CompiledArtifact = artifact,
                DllExists = File.Exists(artifact),
                PdbExists = artifact != null && File.Exists(Path.ChangeExtension(artifact, ".pdb")),
                LoadedArtifacts = ModAssemblyLoader.ArtifactsOf(mod).ToArray(),
                Outcome = known ? decision.Outcome : null,
                Reason = known ? decision.Reason : null,
                Candidate = known ? decision.Path : null,
                Time = known ? decision.Time : null,
            };
        }
    }
}
