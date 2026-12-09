namespace Cthangover.Core.Mods.HotReload.Impls.Catalog
{
    /// <summary>One registered command as listed by <c>commands</c> and <c>describe</c>.</summary>
    public sealed class CommandRow
    {
        /// <summary>Empty for kernel commands, otherwise the providing mod id (the request's <c>provider</c>).</summary>
        public string Owner { get; set; }

        /// <summary>Command name.</summary>
        public string Name { get; set; }

        /// <summary>Short description.</summary>
        public string Description { get; set; }

        /// <summary>Besides the quiet state: <c>during_test_run</c>, <c>during_transition</c>.</summary>
        public string[] Availability { get; set; }
    }
}
