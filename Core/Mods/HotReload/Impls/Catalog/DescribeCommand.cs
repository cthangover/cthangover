namespace Cthangover.Core.Mods.HotReload.Impls.Catalog
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload.Contracts;

    /// <summary>
    /// Returns one command's input and output JSON schemas — the contract a caller binds to — or searches the
    /// catalogue. Every command publishes both schemas, this one included.
    /// </summary>
    public sealed class DescribeCommand : ModDevelopmentCommand<DescribeInput, DescribeOutput>
    {
        private const int DefaultLimit = 20;

        /// <inheritdoc />
        public override string Name => "describe";

        /// <inheritdoc />
        public override string Description => "With name (and mod for a mod command) returns that command's input and output JSON schemas; otherwise searches commands by query and optional mod, with offset and limit.";

        /// <inheritdoc />
        public override Task<DescribeOutput> ExecuteAsync(DescribeInput input, ModDevelopmentContext context, CancellationToken token)
        {
            if (input.Name != null)
            {
                if (input.Query != null || input.Offset != null || input.Limit != null)
                    throw new ArgumentException("fields 'query', 'offset' and 'limit' page a search and cannot be combined with 'name', which returns one contract; send either name (with mod for a mod command) or a search.");
                return Task.FromResult<DescribeOutput>(Contract(input.Mod ?? "", input.Name));
            }

            var words = (input.Query ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var offset = input.Offset ?? 0;
            var limit = input.Limit ?? DefaultLimit;
            var matches = ModDevelopmentCommands.Describe(input.Mod).Where(entry => Matches(entry, words)).ToList();
            var items = matches.Skip(offset).Take(limit).ToArray();
            return Task.FromResult<DescribeOutput>(new CommandSearchPage
            {
                Entries = items.Select(CommandCatalog.Row).ToArray(),
                Total = matches.Count,
                NextOffset = items.Length != 0 && items.Length < matches.Count - offset ? offset + items.Length : null,
            });
        }

        private static CommandContract Contract(string owner, string name)
        {
            var registration = ModDevelopmentCommands.Find(owner, name);
            if (registration == null)
            {
                var space = owner.Length == 0 ? "the kernel namespace" : "mod '" + owner + "'";
                throw new ArgumentException($"field 'name' received \"{name}\", but {space} has no such command. Pass mod=<id> for a mod command; send {{\"command\":\"commands\"}} to list commands.");
            }

            return new CommandContract
            {
                Owner = registration.Owner,
                Name = registration.Name,
                Description = registration.Description,
                Availability = CommandCatalog.Availability(registration.Availability),
                InputSchema = registration.InputSchema.DeepClone(),
                OutputSchema = registration.OutputSchema.DeepClone(),
            };
        }

        private static bool Matches(ModDevelopmentCommandRegistration entry, string[] words)
        {
            foreach (var word in words)
            {
                if (!entry.Name.Contains(word, StringComparison.OrdinalIgnoreCase)
                    && !entry.Owner.Contains(word, StringComparison.OrdinalIgnoreCase)
                    && !(entry.Description?.Contains(word, StringComparison.OrdinalIgnoreCase) ?? false))
                    return false;
            }
            return true;
        }
    }
}
