namespace Cthangover.Core.Mods
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using Cthangover.Core.Bootstrap;
    using Cthangover.Core.Utils;
    using Cthangover.Core.Mods.Host;
    using Cthangover.Core.Mods.Compilation;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;

    /// <summary>
    /// Roslyn-based C# compiler for mod source files. The compilation
    /// pipeline is:
    ///
    /// 1. <b>Source collection</b> — walks each mod's declared source
    ///    patterns (from <c>manifest.json</c>'s <c>sources</c> list),
    ///    matching <c>.cs</c> files. Falls back to scanning the entire
    ///    mod root if no patterns are declared, so a mod that just
    ///    drops <c>.cs</c> files anywhere still compiles.
    ///
    /// 2. <b>Topological sort</b> — orders mods by their
    ///    <c>depends</c> declarations so that a mod referencing another
    ///    mod's types compiles after its dependency. Circular
    ///    dependencies log a warning and break the cycle rather than
    ///    deadlocking.
    ///
    /// 3. <b>Assembly reference discovery</b> — scans every loaded
    ///    assembly's directory and the Godot build output directory
    ///    for <c>.dll</c> files, adding them as metadata references
    ///    so that mod code can call into any type in the game.
    ///
    /// 4. <b>SHA-256 output caching</b> — the compilation output is
    ///    stored at <c>user://mod_cache/assemblies/{modId}_{hash}.dll</c>.
    ///    On subsequent loads the hash is recomputed from source files;
    ///    if it matches a cached DLL, recompilation is skipped
    ///    entirely. The <c>use_assembly_cache</c> config toggle can
    ///    force recompilation even when a cached DLL exists.
    ///
    /// 5. <b>Registration</b> — successful assemblies are passed to
    ///    <c>ModAssemblyLoader.RegisterAssembly</c>, which fans them
    ///    out to every reflection-based plugin registry in the game.
    ///
    /// <c>CompileString</c> is a separate entry point for ad-hoc code
    /// compilation (used by tools and the in-game script editor).
    ///
    /// This class is the thin orchestrator of the pipeline; each step
    /// lives in its own type in
    /// <see cref="Cthangover.Core.Mods.Compilation"/>:
    /// <see cref="ModSourceCollector"/>, <see cref="ModCompileOrder"/>,
    /// <see cref="ModReferenceProvider"/>, <see cref="ModAssemblyCache"/>
    /// and <see cref="GodotGeneratorHost"/>.
    /// </summary>
    public static class ModCompiler
    {
        /// <summary>
        /// Absolute path to the assembly cache directory
        /// (<c>user://mod_cache/assemblies/</c>). Resolved once at
        /// static init time with a fallback to the OS temp folder.
        /// Storage and invalidation live in
        /// <see cref="ModAssemblyCache"/>; this wrapper keeps the
        /// historical <c>ModCompiler.CacheRoot</c> access path for the
        /// assembly loader and the mod test engine.
        /// </summary>
        public static string CacheRoot
        {
            get
            {
                return ModAssemblyCache.CacheRoot;
            }
        }

        /// <summary>
        /// Compiles all mods that declare source files in their manifest and
        /// returns the resulting assemblies WITHOUT registering them. Mods are
        /// sorted topologically by dependencies before compilation; results are
        /// cached on disk by SHA-256 content hash.
        ///
        /// This is the pure-.NET phase of mod loading — it only does Roslyn
        /// compilation and file I/O, so it can run on a background thread during
        /// boot. Registration into the game's registries (which may instantiate
        /// Godot types) must happen later on the main thread via
        /// <see cref="ModAssemblyLoader.RegisterAssembly"/> and
        /// <see cref="ScriptTypeRegistry.RegisterAssembly"/>.
        /// </summary>
        /// <returns>A list of <c>(modId, assembly, sourceFiles)</c> tuples for
        /// every successfully compiled mod, in dependency order.</returns>
        public static List<(string ModId, Assembly Assembly, List<(string FilePath,
             string Source)> Sources)> CompileAll(IDictionary<string, IModInfo> mods, CancellationToken cancellationToken = default)
        {
            var result = new List<(string ModId, Assembly Assembly, List<(string FilePath, string Source)> Sources)>();
            foreach (var compiled in PrepareAll(mods, cancellationToken))
            {
                var assembly = ModAssemblyLoader.LoadFromPath(compiled.ArtifactPath,
                     compiled.ModId) ?? ModAssemblyLoader.LoadFromBytes(File.ReadAllBytes(compiled.ArtifactPath));
                if (assembly == null)
                {
                    continue;
                }

                result.Add((compiled.ModId, assembly, compiled.Sources));
                GameLogger.Log("MODS_COMPILE",
                     $"ModCompiler.CompileAll: loaded prepared assembly for '{compiled.ModId}', {compiled.Sources.Count} source file(s)",
                     LogLevel.Debug);
            }

            return result;
        }

        /// <summary>
        /// The compile half of <see cref="CompileAll"/>: every mod with sources is
        /// compiled into the cache in dependency order (each dependent against the
        /// artifact its dependency just produced) and nothing is loaded. Failed
        /// mods are left out of the result and reported through
        /// <see cref="GameLogger.CompilationErrors"/> (cleared first), which is
        /// how an in-process reload learns that it must not touch the running set.
        /// Pure .NET, safe on a background thread.
        /// </summary>
        public static List<ModCompileArtifact> PrepareAll(IDictionary<string, IModInfo> mods, CancellationToken cancellationToken = default)
            => PrepareAll(mods, cancellationToken, null);

        internal static List<ModCompileArtifact> PrepareAll(IDictionary<string, IModInfo> mods,
            CancellationToken cancellationToken, IReadOnlySet<string> scope)
        {
            var result = new List<ModCompileArtifact>();
            cancellationToken.ThrowIfCancellationRequested();
            GameLogger.CompilationErrors.Clear();
            if (!Directory.Exists(CacheRoot))
            {
                Directory.CreateDirectory(CacheRoot);
            }

            // Sorted over the whole set, then filtered: a dependency without code
            // (shell2d_base) still orders its own dependencies (time_base) before the
            // mods that reach them through it (audio_base).
            var infos = new List<ModInfo>();
            foreach (var mod in mods.Values)
            {
                if (mod is ModInfo { Manifest: not null } info)
                {
                    infos.Add(info);
                }
            }

            var sorted = new List<ModInfo>();
            foreach (var info in ModCompileOrder.TopologicalSort(infos))
            {
                if (HasSources(info))
                {
                    sorted.Add(info);
                }
            }

            if (sorted.Count == 0)
            {
                return result;
            }

            var done = 0;
            foreach (var modInfo in sorted)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (scope != null && !scope.Contains(modInfo.Id))
                {
                    if (ModAssemblyCache.CurrentArtifacts.TryGetValue(modInfo.Id, out var reused))
                        result.Add(new ModCompileArtifact(modInfo.Id, reused, new()));
                    continue;
                }
                // Fine-grained progress for the launcher boot bar: every mod is
                // one step of the Discovering phase, cache hits included.
                BootProgress.ReportSub(done++ / (float)sorted.Count);
                try
                {
                    var sourceFiles = ModSourceCollector.CollectSourceFiles(modInfo, cancellationToken);
                    if (sourceFiles.Count == 0)
                    {
                        continue;
                    }

                    GameLogger.Log("MODS_COMPILE",
                         $"ModCompiler.CompileAll: checking cache for '{modInfo.Id}' with {sourceFiles.Count} source file(s)",
                         LogLevel.Debug);
                    foreach (var(path, _)in sourceFiles)
                        GameLogger.Log("MODS_COMPILE", $"  {path}", LogLevel.Debug);
                    var dependencySignature = ModAssemblyCache.BuildDependencySignature(modInfo, mods);
                    dependencySignature += ";managed=" + ModManagedReferences.BuildSignature(modInfo, mods);
                    if (!string.IsNullOrEmpty(dependencySignature))
                    {
                        GameLogger.Log("MODS_COMPILE", $"  dependencies: {dependencySignature}", LogLevel.Debug);
                    }

                    // A mod whose dependency failed to compile would only produce
                    // cascading errors against a stale dependency artifact.
                    var failedDependency = FailedDependency(modInfo, mods, result);
                    if (failedDependency != null)
                    {
                        var diagnostic = $"Mod '{modInfo.Id}': dependency '{failedDependency}' did not compile";
                        GameLogger.CompilationErrors.Add(diagnostic);
                        ModErrorFeed.RecordCompilation(modInfo.Id, diagnostic, "mod_compile.dependency_failed",
                            missing: failedDependency);
                        ModAssemblyCache.RecordDecision(modInfo.Id, "skipped", null, "dependency_failed");
                        GameLogger.Log("MODS_COMPILE",
                             $"ModCompiler.CompileAll: skipped '{modInfo.Id}': dependency '{failedDependency}' did not compile",
                             LogLevel.Error);
                        continue;
                    }

                    var visibleModIds = DependencyClosure(modInfo, mods);
                    var artifact = EnsureCompiled(modInfo.Id, sourceFiles, dependencySignature, cancellationToken, visibleModIds,
                         modInfo.FileProvider?.RootPath, mods.Values);
                    if (artifact != null)
                    {
                        result.Add(new ModCompileArtifact(modInfo.Id, artifact, sourceFiles));
                    }
                }
                catch (OperationCanceledException)when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    var diagnostic = $"Mod '{modInfo.Id}': {ex.Message}";
                    GameLogger.CompilationErrors.Add(diagnostic);
                    ModErrorFeed.RecordCompilation(modInfo.Id, diagnostic, "mod_compile.preparation_failed");
                    ModAssemblyCache.RecordDecision(modInfo.Id, "prepare_failed", null, "preparation_error");
                    GameLogger.Log("MODS_COMPILE",
                         $"ModCompiler.CompileAll: Failed to compile mod '{modInfo.Id}': {ex.Message}\n{ex.StackTrace}", LogLevel.Error);
                }
            }

            return result;
        }

        private static bool HasSources(IModInfo mod)
        {
            return mod is ModInfo { Manifest.Sources.Count: > 0 };
        }

        /// <summary>
        /// Finds a transitive source dependency absent from the prepared artifacts; content-only dependencies
        /// do not require an assembly and cannot block preparation.
        /// </summary>
        private static string FailedDependency(ModInfo modInfo, IDictionary<string, IModInfo> mods, List<ModCompileArtifact> compiled)
        {
            foreach (var id in DependencyClosure(modInfo, mods))
            {
                if (!mods.TryGetValue(id, out var dependency) || !HasSources(dependency))
                {
                    continue;
                }

                var found = false;
                foreach (var artifact in compiled)
                {
                    if (string.Equals(artifact.ModId, id, StringComparison.OrdinalIgnoreCase))
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    return id;
                }
            }

            return null;
        }

        /// <summary>
        /// Mods whose assemblies <paramref name="modInfo"/> may reference: the
        /// transitive closure of its manifest <c>depends</c>. Every other mod
        /// stays invisible to the compiler, so a type used without a matching
        /// dependency fails with a compile error (file:line) instead of
        /// compiling by accident of load order.
        /// </summary>
        public static List<string> DependencyClosure(ModInfo modInfo, IDictionary<string, IModInfo> mods)
        {
            var visible = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var pending = new Stack<string>(modInfo?.Manifest?.DependencyIds ?? new List<string>());
            while (pending.Count > 0)
            {
                var id = pending.Pop();
                if (!visible.Add(id))
                {
                    continue;
                }

                if (mods != null && mods.TryGetValue(id, out var dependency) && dependency is ModInfo dependencyInfo)
                {
                    foreach (var next in dependencyInfo.Manifest?.DependencyIds ?? new List<string>())
                    {
                        pending.Push(next);
                    }
                }
            }

            return visible.ToList();
        }

        /// <summary>
        /// Compiles a set of source files into an in-memory assembly.
        /// First checks the SHA-256 output cache; skips compilation
        /// if a cached DLL exists and <c>UseAssemblyCache</c> is true.
        /// </summary>
        public static Assembly Compile(string modId, IEnumerable<(string FilePath, string Source)> sources,
             CancellationToken cancellationToken = default)
        {
            return Compile(modId, sources, null, cancellationToken);
        }

        /// <summary>
        /// Same as <see cref="Compile(string, IEnumerable{ ( string  FilePath ,  string  Source ) } ,  CancellationToken )"/>,
        /// but mixes <paramref name="dependencySignature"/> into the cache key. The
        /// signature describes the mod's dependencies (id + resolved version), so a
        /// renamed or version-bumped dependency invalidates the cached assembly even
        /// when this mod's own sources did not change. Without it, a cached DLL keeps
        /// linking against the old dependency assembly name and fails to load.
        /// When <paramref name="knownModIds"/> is provided (production CompileAll does
        /// this), the reference scan of the compilation cache references at most one
        /// DLL per known mod id and ignores artifacts of unknown origin
        /// (e.g. <c>&lt;id&gt;_compile_test_&lt;hash&gt;.dll</c> from the compile guard).
        /// </summary>
        public static Assembly Compile(string modId, IEnumerable<(string FilePath, string Source)> sources, string dependencySignature,
             CancellationToken cancellationToken = default, IReadOnlyCollection<string> knownModIds = null)
        {
            var cachedPath = EnsureCompiled(modId, sources, dependencySignature, cancellationToken, knownModIds);
            if (cachedPath == null)
            {
                return null;
            }

            // Disk load keeps the module file-backed so the adjacent PDB binds;
            // byte load stays the fallback (plan §9.2). The modId overload
            // routes the load into the mod's collectible context so a later
            // unload can release it.
            return ModAssemblyLoader.LoadFromPath(cachedPath, modId) ?? ModAssemblyLoader.LoadFromBytes(File.ReadAllBytes(cachedPath));
        }

        /// <summary>
        /// Prepares an assembly without loading it: makes sure the cache holds the assembly for these
        /// sources and returns its path (null on a compile error, which is logged
        /// and added to <see cref="GameLogger.CompilationErrors"/>). An in-process
        /// mod reload compiles every changed mod this way first and touches
        /// nothing loaded until all of them compiled, so a typo leaves the running
        /// game on the previous version. Records the result in
        /// <see cref="ModAssemblyCache.CurrentArtifacts"/> for the dependents.
        /// <paramref name="modRoot"/> is the mod's directory on disk; syntax trees
        /// are parsed with paths under it so the Godot generator emits a correct
        /// <c>[ScriptPath]</c> (see <see cref="ModReferenceProvider.ResolveSourcePath"/>).
        /// <paramref name="referenceMods"/> supplies the selected providers for precompiled
        /// references, so duplicate installations cannot contribute conflicting DLLs. Runtime mods are optimized
        /// without a managed debugger; an attached C# debugger selects Debug before compilation. Both modes keep
        /// portable source PDBs and use separate cache identities. Attach before boot (or before reloading a mod)
        /// when inspecting unoptimized locals; CompileString keeps its existing Debug policy.
        /// </summary>
        public static string EnsureCompiled(string modId, IEnumerable<(string FilePath, string Source)> sources,
             string dependencySignature, CancellationToken cancellationToken = default, IReadOnlyCollection<string> knownModIds = null,
             string modRoot = null, IEnumerable<IModInfo> referenceMods = null)
        {
            var sourceList = sources.ToList();
            if (sourceList.Count == 0)
            {
                return null;
            }

            cancellationToken.ThrowIfCancellationRequested();
            var generators = GodotGeneratorHost.GetGodotGenerators();
            var scriptRoot = ModReferenceProvider.GetScriptResourceRoot(modRoot);
            // A project copy and an identical user/archive installation need
            // different bindings; never reuse res:// attributes outside res://.
            var optimization = System.Diagnostics.Debugger.IsAttached ? OptimizationLevel.Debug : OptimizationLevel.Release;
            var bindingSignature = (dependencySignature ?? string.Empty) + ";script-root=" + (scriptRoot ?? "managed") 
                + ";optimization=" + optimization;
            var cachedPath = ModAssemblyCache.BuildCachePath(modId, sourceList, bindingSignature, generators != null 
                && generators.Length > 0);
            if (ModAssemblyCache.FindReadOnlyPair(cachedPath) is { } readOnly)
            {
                ModAssemblyCache.CurrentArtifacts[modId] = readOnly;
                ModAssemblyCache.RecordDecision(modId, "hit", readOnly, "read_only_base");
                return readOnly;
            }
            using var cacheEntry = AssemblyCacheEntry.Acquire(cachedPath, cancellationToken);
            var hadArtifacts = cacheEntry.HasArtifacts;
            if (ModAssemblyCache.IsUsableHit(cacheEntry, cachedPath))
            {
                GameLogger.Log("MODS_COMPILE", $"ModCompiler: cache hit '{modId}' -> {cachedPath}", LogLevel.Debug);
                ModAssemblyCache.CurrentArtifacts[modId] = cachedPath;
                ModAssemblyCache.RecordDecision(modId, "hit", cachedPath,
                    ModConfig.Instance.UseAssemblyCache ? "matching_artifact" : "artifact_is_loaded");
                return cachedPath;
            }

            var reason = hadArtifacts ? "cache_disabled" : "missing_or_incomplete_artifact";

            var parseOptions = new CSharpParseOptions();
            // Encoding is mandatory for PDB emission: source strings read from
            // mod providers carry no BOM, and Roslyn refuses to emit debug
            // information for trees without an explicit encoding.
            var syntaxTrees = new List<SyntaxTree>();
            foreach (var source in sourceList)
            {
                syntaxTrees.Add(CSharpSyntaxTree.ParseText(source.Source, options: parseOptions,
                     path: ModReferenceProvider.ResolveSourcePath(modId, source.FilePath, modRoot), encoding: System.Text.Encoding.UTF8,
                     cancellationToken: cancellationToken));
            }

            var metadataReferences = new List<MetadataReference>();
            ModReferenceProvider.Collect(metadataReferences, modId, knownModIds, referenceMods);
            var compilation = CSharpCompilation.Create(assemblyName: modId, syntaxTrees: syntaxTrees, references: metadataReferences,
                 options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary).WithOptimizationLevel(optimization));
            compilation = GodotGeneratorHost.RunGodotGenerators(generators, compilation, modId, useScriptPaths: scriptRoot != null);
            cancellationToken.ThrowIfCancellationRequested();
            using var ms = new MemoryStream();
            // Portable PDB alongside the DLL: with the module file-backed on
            // disk, the debugger resolves symbols by naming convention and
            // stacks carry file:line (plan-mod-testing.md §9.2). Roslyn's
            // default EmitOptions already emit PortablePdb when a pdb stream
            // is provided.
            using var pdb = new MemoryStream();
            // The debug directory must name the PDB file actually written next
            // to the DLL: by default Roslyn records "<assemblyName>.pdb", but the
            // cache stores "<id>_<hash>.pdb", so neither the runtime (file:line
            // in stack traces) nor a debugger would find the symbols.
            var result = compilation.Emit(ms, pdb,
                options: new Microsoft.CodeAnalysis.Emit.EmitOptions(
                    debugInformationFormat: Microsoft.CodeAnalysis.Emit.DebugInformationFormat.PortablePdb,
                    pdbFilePath: Path.ChangeExtension(cachedPath, ".pdb")));
            cancellationToken.ThrowIfCancellationRequested();
            if (!result.Success)
            {
                var diagnostics = result.Diagnostics.Where(IsError).Take(20).ToArray();
                var errors = diagnostics.Select(FormatDiagnostic).ToList();
                GameLogger.CompilationErrors.Add($"Mod '{modId}' failed with {result.Diagnostics.Count(IsError)} error(s):\n  " 
                    + string.Join("\n  ", errors));
                var errCount = 0;
                foreach (var d in diagnostics)
                {
                    var formatted = errors[errCount++];
                    GameLogger.Log("MODS_COMPILE", $"  ERR{errCount}: {formatted}", LogLevel.Debug);
                    if (d.Location.IsInSource)
                    {
                        var location = d.Location.GetLineSpan();
                        ModErrorFeed.RecordCompilation(modId, formatted, d.Id, location.Path,
                            location.StartLinePosition.Line + 1, location.StartLinePosition.Character + 1);
                    }
                    else
                    {
                        ModErrorFeed.RecordCompilation(modId, formatted, d.Id);
                    }
                }

                GameLogger.Log("MODS_COMPILE",
                     $"ModCompiler.Compile: '{modId}' FAILED with {result.Diagnostics.Count(IsError)} error(s)", LogLevel.Error);
                ModAssemblyCache.RecordDecision(modId, "compile_failed", cachedPath, reason);
                return null;
            }

            cacheEntry.Publish(ms, pdb);
            GameLogger.Log("MODS_COMPILE",
                 $"ModCompiler.Compile: Compilation of mod '{modId}' with {sourceList.Count} source files - success -> {cachedPath}");
            ModAssemblyCache.CurrentArtifacts[modId] = cachedPath;
            ModAssemblyCache.RecordDecision(modId, "compiled", cachedPath, reason);
            return cachedPath;
        }

        private static bool IsError(Diagnostic diagnostic)
        {
            return diagnostic.Severity == DiagnosticSeverity.Error;
        }

        /// <summary>
        /// Formats a Roslyn diagnostic the way IDEs and terminals link it:
        /// <c>path(line,col): error CSxxxx: message</c> with 1-based line and
        /// column, instead of the default character-span form
        /// <c>SourceFile(path[3904..3923))</c>.
        /// </summary>
        public static string FormatDiagnostic(Diagnostic d)
        {
            var severity = d.Severity.ToString().ToLowerInvariant();
            if (!d.Location.IsInSource)
            {
                return $"{severity} {d.Id}: {d.GetMessage()}";
            }

            var span = d.Location.GetLineSpan();
            var start = span.StartLinePosition;
            return $"{span.Path}({start.Line + 1},{start.Character + 1}): {severity} {d.Id}: {d.GetMessage()}";
        }

        /// <summary>
        /// Compiles an arbitrary C# string into an assembly. Used by
        /// tools and the in-game script editor; does not check the
        /// output cache. Returns a <c>CompileResult</c> with errors
        /// on failure.
        /// </summary>
        public static CompileResult CompileString(string code, string scriptId)
        {
            var syntaxTree = CSharpSyntaxTree.ParseText(code, options: new CSharpParseOptions(preprocessorSymbols: new[] { 
                "TOOLS", 
                "DEBUG", 
                "LOG_MODS_COMPILE" 
            }), path: $"{scriptId}.cs");
            var references = new List<MetadataReference>();
            AddCoreReferences(references);
            var compilation = CSharpCompilation.Create(assemblyName: scriptId, syntaxTrees: new[] { syntaxTree }, references: references,
                 options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary).WithOptimizationLevel(OptimizationLevel.Debug));
            using var ms = new MemoryStream();
            var result = compilation.Emit(ms);
            if (!result.Success)
            {
                var errors = new List<string>();
                foreach (var d in result.Diagnostics)
                {
                    if (d.Severity == DiagnosticSeverity.Error)
                    {
                        errors.Add(d.GetMessage());
                    }
                }

                return new CompileResult
                {
                    Success = false,
                    Errors = errors
                };
            }

            var assembly = ModAssemblyLoader.LoadFromBytes(ms.ToArray());
            return new CompileResult
            {
                Success = true,
                Assembly = assembly
            };
        }

        /// <summary>
        /// Delegating entry point kept on <see cref="ModCompiler"/> because
        /// the mod test engine resolves it by name via reflection
        /// (<c>GetMethod("AddCoreReferences", NonPublic | Static)</c>) to
        /// compile test assemblies against exactly the same reference set as
        /// production mods. The implementation lives in
        /// <see cref="ModReferenceProvider.Collect"/>; the parameter shape
        /// must stay reflection-callable.
        /// </summary>
        private static void AddCoreReferences(List<MetadataReference> references, string currentModId = null,
             IReadOnlyCollection<string> knownModIds = null)
        {
            ModReferenceProvider.Collect(references, currentModId, knownModIds);
        }

        /// <summary>
        /// Resolves the Godot project root and Mono build output directory once
        /// on the main thread. Compilation may run on a background thread during
        /// boot, where <c>ProjectSettings.GlobalizePath</c> is not allowed, so the
        /// resolved paths are cached and reused by the reference scan. Must be
        /// called before the first background compilation.
        /// </summary>
        public static void WarmUpPaths()
        {
            ModReferenceProvider.WarmUpPaths();
        }

        /// <summary>
        /// Advances a mod's cache generation without deleting pairs another process may load.
        /// Returns true if cached artifacts existed and were invalidated.
        /// </summary>
        public static bool InvalidateCache(string modId)
        {
            return ModAssemblyCache.InvalidateCache(modId);
        }
    }
}
