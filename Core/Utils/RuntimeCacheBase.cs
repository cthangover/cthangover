namespace Cthangover.Core.Utils
{
    using System;
    using System.IO;

    /// <summary>
    /// Resolves an optional seed of immutable cache artifacts mounted by a development runner.
    /// Cache owners still publish, touch and evict exclusively in their normal writable roots.
    /// </summary>
    public static class RuntimeCacheBase
    {
        private static readonly string root = Environment.GetEnvironmentVariable("CTHANGOVER_READONLY_CACHE");

        /// <summary>Returns the configured read directory for a known cache category, or null.</summary>
        public static string GetDirectory(string category)
        {
            if (category is not ("assemblies" or "test_assemblies" or "assets3d" or "assets3d-pages" or "terrain"))
                throw new ArgumentOutOfRangeException(nameof(category));
            if (string.IsNullOrEmpty(root) || !Path.IsPathFullyQualified(root))
                return null;
            return Path.Combine(root, category);
        }
    }
}
