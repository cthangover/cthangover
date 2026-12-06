namespace Cthangover.Core.Games.LaunchParameters
{
    /// <summary>Controls the managed log file sinks for an in-memory test launch.</summary>
    public sealed class TestLogFilesParameter : StringLaunchParameter
    {
        public TestLogFilesParameter() { }
        public TestLogFilesParameter(string value) : base(value, value is "off" or "errors") { }
        public override string Key => "test-log-files";
        public override string Documentation => "In in-memory test mode, write errors only or no managed log files (errors|off).";
    }
}
