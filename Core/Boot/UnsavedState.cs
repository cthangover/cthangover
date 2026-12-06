namespace Cthangover.Core.Bootstrap
{
    using System;
    using System.Collections.Generic;

    /// <summary>Game-thread registry of live documents whose owners can describe unsaved state without saving it.</summary>
    public static class UnsavedState
    {
        private static readonly List<Registration> sources = new();

        /// <summary>Registers a description for one document. Return null while clean and dispose before releasing the document.</summary>
        public static IDisposable Register(Func<string> describe)
        {
            ArgumentNullException.ThrowIfNull(describe);
            var source = new Registration(describe);
            sources.Add(source);
            return source;
        }

        internal static IEnumerable<string> Describe()
        {
            foreach (var source in sources.ToArray())
            {
                var description = source.Describe();
                if (!string.IsNullOrWhiteSpace(description))
                    yield return description;
            }
        }

        internal static IEnumerable<string> DescribeGameplay(string scene)
        {
            yield return scene + ": live scene instances (including the current camera and scene-local changes)";
            yield return "Unsaved runtime progress";
            yield return "Dormant gameplay state held in memory";
            foreach (var owner in AppServices.Current.Resettables)
                yield return "Unsaved state owned by " + owner.Id;
        }

        private sealed class Registration(Func<string> describe) : IDisposable
        {
            public string Describe() => describe();
            public void Dispose() => sources.Remove(this);
        }
    }
}
