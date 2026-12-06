namespace Cthangover.Core.Mods.Compilation
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text.Json;
    using Cthangover.Core.Utils;
    using Godot;

    /// <summary>
    /// Seeds a missing user-cache entry from a loose release only when its computed key and both
    /// artifact names match. The user's ordinary invalidation generation and publication lease still apply.
    /// </summary>
    internal static class PackagedModAssemblies
    {
        private const string DirectoryName = "prebuilt_mod_assemblies";
        private static readonly Lazy<string> root = new(() =>
            GameEnvironment.IsRuntime && !OS.HasFeature("editor")
                ? GamePaths.Globalize("res://" + DirectoryName) : null);

        internal static void TrySeed(AssemblyCacheEntry entry, string destination)
        {
            if (root.Value == null)
                return;

            var packagedDll = Path.Combine(root.Value, Path.GetFileName(destination));
            var packagedPdb = Path.ChangeExtension(packagedDll, ".pdb");
            if (!File.Exists(packagedDll) || !File.Exists(packagedPdb))
                return;

            try
            {
                using var assembly = File.OpenRead(packagedDll);
                using var symbols = File.OpenRead(packagedPdb);
                entry.Publish(assembly, symbols);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                GameLogger.Log("MODS_COMPILE", $"Could not seed {Path.GetFileName(destination)}: {error.Message}", LogLevel.Warning);
            }
        }

        // The packaging process launches the exported game with an isolated user directory and
        // stops at the compilation boundary so collection resources or world startup do not run.
        internal static bool FinishBuildProbe(SceneTree tree)
        {
            var mode = System.Environment.GetEnvironmentVariable("CTHANGOVER_RELEASE_MOD_CACHE");
            if (mode is not ("prepare" or "verify") || OS.HasFeature("editor"))
                return false;

            var rows = ModAssemblyCache.Decisions.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => new
            {
                mod = pair.Key,
                artifact = Path.GetFileName(pair.Value.Path),
                outcome = pair.Value.Outcome
            }).ToArray();
            var valid = rows.Length > 0 && GameLogger.CompilationErrors.Count == 0
                && rows.All(row => mode == "verify" ? row.outcome == "hit" : row.outcome is "hit" or "compiled");
            GD.Print("RELEASE_MOD_CACHE " + JsonSerializer.Serialize(new { mode, valid, rows }));
            tree.Quit(valid ? 0 : 1);
            return true;
        }
    }
}
