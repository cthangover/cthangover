namespace Cthangover.Core.Mods.HotReload.Impls.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Games;
    using Cthangover.Core.Games.LaunchParameters;
    using Cthangover.Core.Mods.Host;
    using Cthangover.Core.Mods.Unload;
    using Cthangover.Core.Utils;

    /// <summary>
    /// Compiles a trusted debug script on a worker without registering a mod or writing an assembly cache, runs it on
    /// the game thread and verifies its temporary assembly is collected. Every outcome short of completion — scripts
    /// disabled, compile errors, a transition during compilation, a failing entry, a timeout — answers <c>ok:false</c>
    /// with the typed result, so compiler diagnostics reach the caller as data.
    /// </summary>
    public sealed class ScriptRunCommand : ModDevelopmentCommand<ScriptRunInput, ScriptRunOutput>
    {
        private const int MaxSourceBytes = 32 * 1024;

        /// <inheritdoc />
        public override string Name => "script.run";

        /// <inheritdoc />
        public override string Description => "Runs trusted C# source implementing one public IDebugRuntimeScript; optional mods (loaded ids, dependencies added) and timeout_ms 100..30000. Requires --"
            + AllowDebugScriptsParameter.Name + " at startup. Returns value, diagnostics and unload state.";

        /// <inheritdoc />
        public override async Task<ScriptRunOutput> ExecuteAsync(ScriptRunInput input, ModDevelopmentContext context, CancellationToken token)
        {
            if (!IsEnabled())
            {
                context.Succeeded = false;
                return ScriptInvoker.Reply("disabled", "Start the game with --" + AllowDebugScriptsParameter.Name + " to execute C#.");
            }

            var bytes = Encoding.UTF8.GetByteCount(input.Source);
            if (bytes > MaxSourceBytes)
                throw new ArgumentException($"field 'source' has {bytes} bytes of UTF-8, the maximum allowed is {MaxSourceBytes} (32 KiB); move bulk data out of the script.");

            var mods = ScriptReferences.Load(input.Mods);
            var name = "debug_script_" + Guid.NewGuid().ToString("N");
            using var timeout = new CancellationTokenSource(input.TimeoutMs);
            using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(token, timeout.Token);
            var compiler = new DebugScriptCompiler(name, input.Source, mods, cancellation.Token);
            (byte[] Image, byte[] Symbols, List<ScriptDiagnostic> Diagnostics) compilation;
            try
            {
                compilation = await Task.Run(compiler.Compile, cancellation.Token);
                cancellation.Token.ThrowIfCancellationRequested();
            }
            catch (OperationCanceledException) when (timeout.IsCancellationRequested && !token.IsCancellationRequested)
            {
                context.Succeeded = false;
                return ScriptInvoker.Reply("timeout", "The script compilation exceeded its time budget.");
            }

            var diagnostics = compilation.Diagnostics.ToArray();
            if (compilation.Image == null)
            {
                context.Succeeded = false;
                return ScriptInvoker.Reply("compile", "The script did not compile.", diagnostics);
            }

            if (!GameEnvironment.IsMainThread)
                throw new InvalidOperationException("The script dispatcher did not resume on the game thread.");
            if (GameSession.IsSwitching || ModManager.Instance.IsReloading || ModHotReloadService.IsReloadRunning
                || !ScriptReferences.AreCurrent(mods, input.Mods))
            {
                context.Succeeded = false;
                return ScriptInvoker.Reply("transition", "The active assemblies changed while the script compiled. Wait for the transition and retry.", diagnostics);
            }

            var scriptContext = new DebugScriptContext(context.Tree);
            var (reply, weakContext) = await ScriptInvoker.InvokeAsync(name, compilation.Image, compilation.Symbols, mods, scriptContext, cancellation.Token);
            if (scriptContext.Changed)
                context.MarkChanged();

            reply.Diagnostics = diagnostics;
            if (reply.Stage == "cancelled" && timeout.IsCancellationRequested && !token.IsCancellationRequested)
            {
                reply.Stage = "timeout";
                reply.Error = "The script execution exceeded its cooperative time budget.";
            }

            var ticket = new ModUnloadTicket(new[] { (name, weakContext) });
            var alive = await ticket.CollectAsync(context.Tree, frames: 5);
            reply.Unload = alive.Count == 0 ? "collected" : "pending";
            context.Succeeded = reply.Stage == "completed";
            return reply;
        }

        private static bool IsEnabled()
            => GameEnvironment.IsRuntime && GameEnvironment.IsMainThread
                && AllowsScripts(GameLaunchArgs.Startup) && AllowsScripts(GameLaunchArgs.Current);

        private static bool AllowsScripts(GameLaunchArgs args)
            => args.Contains<AllowDebugScriptsParameter>() && !args.Contains<NoDevelopmentControlParameter>();
    }
}
