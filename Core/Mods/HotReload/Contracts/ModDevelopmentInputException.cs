namespace Cthangover.Core.Mods.HotReload.Contracts
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// A request whose arguments do not match the command's input contract. The message lists every problem and
    /// points to <c>describe</c>; the registry replies with it under the code <c>invalid_arguments</c>. A mismatch
    /// usually means the caller targets another contract version, so it is never repaired silently.
    /// </summary>
    public sealed class ModDevelopmentInputException : ArgumentException
    {
        /// <summary>Builds the refusal for the command labelled <paramref name="label"/>.</summary>
        public ModDevelopmentInputException(string label, string describeRequest, IReadOnlyList<string> problems)
            : base(label + ": invalid arguments: " + string.Join("; ", problems) + ". Send " + describeRequest
                + " for the input contract.")
        {
            Problems = problems;
        }

        /// <summary>Each problem, naming the field path, the received value and the broken rule.</summary>
        public IReadOnlyList<string> Problems { get; }
    }
}
