namespace Cthangover.Core.Bootstrap
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Threading.Tasks;
    using Cthangover.Core.Utils;
    using Cthangover.Core.Games;
    using Cthangover.Core.Mods;
    using Godot;

    /// <summary>Lets engine mods finish asynchronous cleanup before SceneTree and its servers are torn down.</summary>
    public static class ApplicationExit
    {
        /// <summary>Handlers start together; Quit waits for all of them. Mods must unregister when leaving the tree.</summary>
        public static event Func<SceneTree, Task> Preparing;
        private static SceneTree runtime;
        private static bool quitting;
        private static int requestedCode;

        /// <summary>True once cleanup starts; background producers must not restart during shutdown.</summary>
        public static bool IsQuitting => quitting;

        /// <summary>Routes the OS window close request through the same cleanup as menus and test drivers.</summary>
        public static void Attach(SceneTree tree)
        {
            if (runtime == tree) return;
            runtime = tree;
            tree.AutoAcceptQuit = false;
            tree.Root.CloseRequested += OnCloseRequested;
        }

        private static void OnCloseRequested() => Quit(runtime);

        /// <summary>Preserves failure exit codes even if another caller requests exit while cleanup is pending.</summary>
        public static async void Quit(SceneTree tree, int exitCode = 0)
        {
            if (quitting)
            {
                if (exitCode != 0) requestedCode = exitCode;
                return;
            }
            quitting = true;
            requestedCode = exitCode;
            var pending = new List<Task>();
            try
            {
                // A short startup scene may quit before service nodes enter the tree.
                // Close their owner before taking the Preparing handler snapshot.
                ModRoot.DiscardPending();
                pending.Add(PrepareAsync(StopWarmUp, tree));
                if (Preparing != null)
                    foreach (Func<SceneTree, Task> handler in Preparing.GetInvocationList())
                        pending.Add(PrepareAsync(handler, tree));
                await Task.WhenAll(pending);
            }
            catch (Exception error)
            {
                requestedCode = 1;
                GameLogger.Log("BOOT", "Application cleanup failed: " + error.Message, LogLevel.Error);
            }
            GameLogger.Log("BOOT", "Shutdown: stop animations", LogLevel.Debug);
            GodotLifetime.StopAnimations(tree);
            GameLogger.Log("BOOT", "Shutdown: drain managed finalizers", LogLevel.Debug);
            GodotLifetime.DrainFinalizers();
            GameLogger.Log("BOOT", $"Shutdown: request SceneTree exit with code {requestedCode}", LogLevel.Debug);
            tree.Quit(requestedCode);
        }

        private static Task StopWarmUp(SceneTree tree) => GameSession.StopWarmUpAsync();

        private static async Task PrepareAsync(Func<SceneTree, Task> handler, SceneTree tree)
        {
            var label = handler.Method.DeclaringType?.FullName + "." + handler.Method.Name;
            var started = Stopwatch.GetTimestamp();
            GameLogger.Log("BOOT", "Shutdown: start " + label, LogLevel.Debug);
            try
            {
                await (handler(tree) ?? Task.CompletedTask);
            }
            finally
            {
                GameLogger.Log("BOOT", $"Shutdown: settled {label} after {Stopwatch.GetElapsedTime(started).TotalMilliseconds:F1} ms", LogLevel.Debug);
            }
        }
    }
}
