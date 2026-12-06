namespace Cthangover.Core.Games.LaunchParameters
{
    /// <summary>Opts in to the file report when using the in-memory test runner.</summary>
    public sealed class TestReportExportParameter : SwitchLaunchParameter
    {
        public TestReportExportParameter() { }
        public TestReportExportParameter(string value) : base(true, true) { }
        public override string Key => "test-report-export";
        public override string Documentation => "Exports the ordinary JSON/JSONL test report to disk.";
    }
}
