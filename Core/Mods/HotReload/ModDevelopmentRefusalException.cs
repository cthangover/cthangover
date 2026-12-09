namespace Cthangover.Core.Mods.HotReload
{
    using System;
    using System.Linq;

    /// <summary>
    /// A refusal a command body raises with its own stable machine code. The registry replies
    /// <c>{ok:false, code, error}</c> with <see cref="Code"/> and the message prefixed by the command label, exactly
    /// like a generic refusal (<see cref="ArgumentException"/>/<see cref="InvalidOperationException"/>, code
    /// <c>command_rejected</c>) but with a code a client can branch on, e.g. <c>development_control_disabled</c>.
    /// <para>
    /// Use it for a refusal whose reason a caller is expected to recognise programmatically; plain exceptions
    /// remain right for one-off mistakes the message already explains. The code is part of the command's public
    /// contract: keep it stable, lower snake_case, and do not reuse the registry's own codes
    /// (<c>invalid_arguments</c>, <c>unknown_command</c>, ...) for a different meaning. A refusal never carries a result;
    /// a command that must return structured diagnostics with <c>ok:false</c> sets
    /// <see cref="ModDevelopmentContext.Succeeded"/> to false and returns its typed output instead.
    /// </para>
    /// </summary>
    public sealed class ModDevelopmentRefusalException : InvalidOperationException
    {
        /// <summary>Creates a refusal with a stable lower snake_case <paramref name="code"/> and a caller-facing English message.</summary>
        public ModDevelopmentRefusalException(string code, string message)
            : base(message)
        {
            if (string.IsNullOrEmpty(code) || !char.IsAsciiLetterLower(code[0])
                || code.Any(c => !char.IsAsciiLetterLower(c) && !char.IsAsciiDigit(c) && c != '_'))
                throw new ArgumentException($"A refusal code must be lower snake_case (letters, digits, underscores, starting with a letter); received '{code}'.", nameof(code));
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException($"The refusal '{code}' needs a message telling the caller what to change.", nameof(message));
            Code = code;
        }

        /// <summary>The stable machine code placed in the reply's <c>code</c> field.</summary>
        public string Code { get; }
    }
}
