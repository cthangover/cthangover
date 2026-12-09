namespace Cthangover.Core.Mods.HotReload.Impls.Catalog
{
    using System.Text.Json.Nodes;

    /// <summary>
    /// Result of <c>describe</c> with <c>name</c>: the catalogue row plus the command's input and output JSON schemas.
    /// The schemas are <see cref="JsonNode"/>s because a schema document is open-ended by nature.
    /// </summary>
    public sealed class CommandContract : DescribeOutput
    {
        /// <summary>Empty for kernel commands, otherwise the providing mod id.</summary>
        public string Owner { get; set; }

        /// <summary>Command name.</summary>
        public string Name { get; set; }

        /// <summary>Short description.</summary>
        public string Description { get; set; }

        /// <summary>Besides the quiet state: <c>during_test_run</c>, <c>during_transition</c>.</summary>
        public string[] Availability { get; set; }

        /// <summary>JSON schema of the arguments.</summary>
        public JsonNode InputSchema { get; set; }

        /// <summary>JSON schema of the result.</summary>
        public JsonNode OutputSchema { get; set; }
    }
}
