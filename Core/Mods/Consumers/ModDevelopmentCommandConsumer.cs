namespace Cthangover.Core.Mods.Consumers
{
    using System.Collections.Generic;
    using System.Reflection;
    using Cthangover.Core.Mods.HotReload;
    using Cthangover.Core.Utils;

    /// <summary>
    /// Registers the development commands of one mod assembly as a single batch for exactly the lifetime of that
    /// assembly: every public concrete <see cref="ModDevelopmentCommand"/> subclass in it. The batch is validated
    /// together (duplicate names inside it reject every claimant) and owns its serializer metadata, which leaves with
    /// the assembly on unload.
    /// </summary>
    public sealed class ModDevelopmentCommandConsumer : IAssemblyConsumer
    {
        /// <inheritdoc />
        public string Id => "development_commands";

        /// <summary>Normal registry range (see <see cref="IAssemblyConsumer.Order"/>).</summary>
        public int Order => 500;

        /// <inheritdoc />
        public void OnAssemblyLoaded(Assembly assembly, string modId)
        {
            var commands = new List<ModDevelopmentCommand>(Reflections.FindAndCreate<ModDevelopmentCommand>(assembly));
            if (commands.Count != 0)
                ModDevelopmentCommands.AddBatch(modId, assembly, commands);
        }

        /// <inheritdoc />
        public void OnAssemblyUnloading(Assembly assembly, string modId) => ModDevelopmentCommands.RemoveBatch(modId, assembly);
    }
}
