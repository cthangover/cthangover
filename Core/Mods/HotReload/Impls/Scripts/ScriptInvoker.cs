namespace Cthangover.Core.Mods.HotReload.Impls.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Host;
    using Cthangover.Core.Utils;

    /// <summary>
    /// Loads a compiled debug script into its own collectible context, runs it on the game thread and detaches its
    /// result. The context is unloaded before returning; the caller verifies collection through the returned weak
    /// reference. Methods are kept non-inlined so no strong reference to the context survives on the stack. No
    /// command logic.
    /// </summary>
    internal static class ScriptInvoker
    {
        private const int MaxResultBytes = 128 * 1024;
        private const int MaxErrorLength = 2000;

        /// <summary>Runs the script and returns its reply (stage, value, error) and a weak reference to its load context.</summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static async Task<(ScriptRunOutput Reply, WeakReference Context)> InvokeAsync(string name, byte[] image,
            byte[] symbols, IReadOnlyDictionary<string, Assembly> mods, DebugScriptContext context, CancellationToken token)
        {
            var loadContext = new DebugScriptLoadContext(name, mods);
            var reference = new WeakReference(loadContext);
            IDebugRuntimeScript entry = null;
            var stage = "entry";
            try
            {
                token.ThrowIfCancellationRequested();
                entry = LoadEntry(loadContext, image, symbols);
                stage = "execute";
                var answer = await entry.RunAsync(context, token);
                token.ThrowIfCancellationRequested();
                var reply = Reply("completed");
                reply.Value = Detach(answer);
                return (reply, reference);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                return (Reply("cancelled", "The script was cancelled."), reference);
            }
            catch (Exception error)
            {
                var message = error.GetBaseException().Message;
                GameLogger.LogStructured("DEBUG_SCRIPT", message, LogLevel.Error,
                    new Dictionary<string, object> { ["code"] = "debug_script.execution_failed", ["stage"] = stage },
                    exception: error.GetBaseException());
                return (Reply(stage, message.Length <= MaxErrorLength ? message : message[..MaxErrorLength]), reference);
            }
            finally
            {
                entry = null;
                loadContext.Unload();
                loadContext = null;
            }
        }

        /// <summary>A reply at <paramref name="stage"/> with no value, no diagnostics and nothing loaded.</summary>
        internal static ScriptRunOutput Reply(string stage, string error = null, ScriptDiagnostic[] diagnostics = null) => new()
        {
            Stage = stage,
            Value = null,
            Diagnostics = diagnostics ?? Array.Empty<ScriptDiagnostic>(),
            Unload = "not_loaded",
            Error = error,
        };

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static IDebugRuntimeScript LoadEntry(DebugScriptLoadContext context, byte[] image, byte[] symbols)
        {
            using var assemblyStream = new MemoryStream(image, writable: false);
            using var symbolStream = new MemoryStream(symbols, writable: false);
            var assembly = context.LoadFromStream(assemblyStream, symbolStream);
            Type entry = null;
            foreach (var type in assembly.GetExportedTypes())
            {
                if (!type.IsClass || type.IsAbstract || !typeof(IDebugRuntimeScript).IsAssignableFrom(type))
                    continue;
                if (entry != null)
                    throw new InvalidOperationException("Define exactly one public IDebugRuntimeScript class.");
                entry = type;
            }

            if (entry == null || entry.ContainsGenericParameters || entry.GetConstructor(Type.EmptyTypes) == null)
                throw new InvalidOperationException("Define one public, non-generic IDebugRuntimeScript class with a public parameterless constructor.");
            return (IDebugRuntimeScript)Activator.CreateInstance(entry);
        }

        private static JsonNode Detach(JsonNode value)
        {
            if (value == null)
                return null;
            ValidateJson(value, 0);
            var json = value.ToJsonString();
            if (Encoding.UTF8.GetByteCount(json) > MaxResultBytes)
                throw new InvalidOperationException("The script result exceeds 128 KiB.");
            return JsonNode.Parse(json);
        }

        private static void ValidateJson(JsonNode value, int depth)
        {
            if (depth >= 64)
                throw new InvalidOperationException("The script result is too deeply nested.");
            if (value is JsonObject properties)
            {
                foreach (var property in properties)
                    ValidateJson(property.Value, depth + 1);
            }
            else if (value is JsonArray elements)
            {
                foreach (var element in elements)
                    ValidateJson(element, depth + 1);
            }
            else if (value is JsonValue scalar && scalar.GetValue<object>() is not (JsonElement or string or bool or
                sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal))
            {
                throw new InvalidOperationException("Return JSON primitives, arrays and objects from the script.");
            }
        }
    }
}
