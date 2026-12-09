namespace Cthangover.Core.Mods.HotReload.Impls.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using Cthangover.Core.Utils;

    /// <summary>
    /// Resolves the file-backed assemblies of the mods a debug script references, together with their active
    /// dependency closure, and checks after compilation that the same assemblies are still loaded. No command logic.
    /// </summary>
    internal static class ScriptReferences
    {
        /// <summary>Assemblies by simple name for the selected mods (none when <paramref name="ids"/> is null).</summary>
        internal static Dictionary<string, Assembly> Load(string[] ids)
        {
            var references = new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);
            if (ids == null)
                return references;

            var selected = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var index = 0; index < ids.Length; index++)
            {
                if (string.IsNullOrWhiteSpace(ids[index]))
                    throw new ArgumentException($"field 'mods[{index}]' must be a nonempty mod id.");
                selected.Add(ids[index]);
            }

            var activeMods = new Dictionary<string, IModInfo>(ModRegistry.Instance.Mods, StringComparer.OrdinalIgnoreCase);
            var closure = new SortedSet<string>(selected, StringComparer.OrdinalIgnoreCase);
            foreach (var id in selected)
            {
                if (!activeMods.TryGetValue(id, out var candidate) || candidate is not ModInfo mod)
                    continue;
                foreach (var dependency in ModCompiler.DependencyClosure(mod, activeMods))
                {
                    if (activeMods.ContainsKey(dependency))
                        closure.Add(dependency);
                }
            }

            foreach (var record in ModAssemblyLoader.Records(closure))
            {
                var found = Add(references, record.Assemblies);
                if (record.Context != null)
                    found |= Add(references, record.Context.Assemblies);
                if (selected.Remove(record.ModId) && !found)
                {
                    LogMissing(record.ModId, "debug_script.reference_assembly_missing", "The loaded mod has no file-backed assemblies: " + record.ModId);
                    throw new ArgumentException($"field 'mods' names \"{record.ModId}\", a loaded mod without file-backed assemblies; a script can reference only mods with compiled code.");
                }
            }

            if (selected.Count != 0)
            {
                foreach (var id in selected)
                    LogMissing(id, "debug_script.reference_mod_unloaded", "Mods must already be loaded: " + id);
                throw new ArgumentException($"field 'mods' names mods that are not loaded: {string.Join(", ", selected)}; reference only active mods (see status).");
            }
            return references;
        }

        /// <summary>True when the selection still resolves to exactly the assemblies the script was compiled against.</summary>
        internal static bool AreCurrent(Dictionary<string, Assembly> compiled, string[] ids)
        {
            if (compiled.Count == 0)
                return true;

            Dictionary<string, Assembly> current;
            try
            {
                current = Load(ids);
            }
            catch (ArgumentException)
            {
                return false;
            }

            if (current.Count != compiled.Count)
                return false;
            foreach (var (name, assembly) in compiled)
            {
                if (!current.TryGetValue(name, out var active) || !ReferenceEquals(active, assembly))
                    return false;
            }
            return true;
        }

        private static void LogMissing(string mod, string code, string message) =>
            GameLogger.LogStructured("DEBUG_SCRIPT", message, LogLevel.Error,
                new Dictionary<string, object> { ["code"] = code, ["missing"] = mod, ["stage"] = "references" }, mod);

        private static bool Add(Dictionary<string, Assembly> references, IEnumerable<Assembly> assemblies)
        {
            var found = false;
            foreach (var assembly in assemblies)
            {
                if (assembly.IsDynamic || string.IsNullOrEmpty(assembly.Location) || !File.Exists(assembly.Location))
                    continue;
                var name = assembly.GetName().Name;
                if (references.TryGetValue(name, out var existing) && !ReferenceEquals(existing, assembly))
                    throw new ArgumentException($"field 'mods': the selected mods contain different assemblies named {name}; reference fewer mods.");
                references[name] = assembly;
                found = true;
            }
            return found;
        }
    }
}
