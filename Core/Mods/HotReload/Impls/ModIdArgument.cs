namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System;
    using System.Linq;

    /// <summary>
    /// The mod-id syntax every kernel command accepts in a <c>mod</c> argument, declared once so the input contracts
    /// and their schemas cannot drift apart, plus the "is it loaded" check commands perform after binding (the
    /// binder validates syntax, only the live registry knows which mods are active).
    /// </summary>
    internal static class ModIdArgument
    {
        /// <summary>Letters, digits, underscores and hyphens, 1..128 characters; also matches <c>__core__</c>.</summary>
        internal const string Pattern = "[A-Za-z0-9_-]{1,128}";

        private const int ListedMods = 40;

        /// <summary>Refuses a mod that is not active in this process, naming the field and some active mods.</summary>
        internal static void EnsureLoaded(string id, string field = "mod")
        {
            if (ModRegistry.Instance.Mods.ContainsKey(id))
                return;
            var active = ModRegistry.Instance.Mods.Keys.Order(StringComparer.Ordinal).ToArray();
            var listed = active.Length == 0 ? "none" : string.Join(", ", active.Take(ListedMods))
                + (active.Length > ListedMods ? $" and {active.Length - ListedMods} more" : "");
            throw new ArgumentException($"field '{field}' received \"{id}\", which is not an active mod in this process (ids are case-sensitive). Active mods: {listed}.");
        }
    }
}
