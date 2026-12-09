namespace Cthangover.Core.Mods.HotReload.Impls.Runtime
{
    using System;
    using System.Linq;
    using System.Text.Json;
    using Cthangover.Core.Bootstrap;
    using Cthangover.Core.Games;
    using Cthangover.Core.Mods.Host;
    using Cthangover.Core.Scenes;
    using Cthangover.Core.Settings;
    using Cthangover.Core.Utils;
    using Godot;

    /// <summary>
    /// Reads the process status and runtime snapshots shared by <c>status</c>, <c>runtime.inspect</c>,
    /// <c>inspect</c> (<c>area=runtime</c>) and <c>diagnose</c>. Godot-bound; no command logic.
    /// </summary>
    internal static class RuntimeQuery
    {
        /// <summary>Fills the process identity fields of <paramref name="status"/> and returns it.</summary>
        internal static T Fill<T>(T status, SceneTree tree) where T : ProcessStatus
        {
            status.Protocol = 1;
            status.Instance = DebugHostInstance.Id.ToString();
            status.Pid = System.Environment.ProcessId;
            status.Phase = Boot.Phase.ToString();
            status.ProjectRoot = GamePaths.Globalize("res://");
            status.Connections = DebugHost.ActiveConnections;
            status.Game = ActiveGame.Id;
            status.Scene = SceneManager.GetCurrentSceneName();
            status.Paused = tree.Paused;
            status.SceneInstance = tree.CurrentScene?.GetInstanceId();
            return status;
        }

        /// <summary>The <c>status</c> result.</summary>
        internal static RuntimeStatus Status(SceneTree tree) => WithMods(Fill(new RuntimeStatus(), tree));

        /// <summary>The runtime snapshot, with the detached save slot <paramref name="slot"/> when it is not null.</summary>
        internal static RuntimeSnapshot Inspect(SceneTree tree, string slot)
        {
            var result = WithMods(Fill(new RuntimeSnapshot(), tree));
            result.GameMinute = GameData.Instance.Runtime?.Time.Tick;
            if (slot == null)
                return result;

            var snapshot = SaveService.BuildPackage(SaveService.HotReloadSlot);
            if (!snapshot.ModData.TryGetValue(slot, out var data))
            {
                var slots = snapshot.ModData.Keys.Order(StringComparer.Ordinal).ToArray();
                throw new ArgumentException($"field 'mod' received \"{slot}\", which is not a runtime save slot. Slots now: "
                    + (slots.Length == 0 ? "none" : string.Join(", ", slots)) + " (__core__ holds the kernel state).");
            }

            result.Slot = slot;
            result.State = JsonSerializer.SerializeToNode(data);
            return result;
        }

        private static T WithMods<T>(T status) where T : RuntimeStatus
        {
            status.Mods = ModRegistry.Instance.Mods.Keys.Order(StringComparer.Ordinal).ToArray();
            return status;
        }
    }
}
