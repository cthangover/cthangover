namespace Cthangover.Core.Games.LaunchParameters
{
    /// <summary>Keeps test reports in the process for an attached development client.</summary>
    public sealed class TestResultsInMemoryParameter : SwitchLaunchParameter
    {
        public TestResultsInMemoryParameter() { }
        public TestResultsInMemoryParameter(string value) : base(true, true) { }
        public override string Key => "test-results-in-memory";
        public override string Documentation => "Keeps test results in memory and disables the default test report file export.";
    }
}
