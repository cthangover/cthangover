namespace Cthangover.Core.Games.LaunchParameters
{
    using System.Globalization;

    /// <summary>Limits how long a startup test process remains available for report retrieval.</summary>
    public sealed class TestReportWaitParameter : LaunchParameter<int>
    {
        public TestReportWaitParameter() { }
        public TestReportWaitParameter(string value) : this(Parse(value)) { }
        private TestReportWaitParameter(int parsed) : base(parsed, parsed > 0) { }
        public override string Key => "test-report-wait";
        public override string Format => "integer";
        public override string Documentation => "Keeps the completed in-memory test process alive for up to 600 seconds.";

        private static int Parse(string value) =>
            int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds) && seconds is >= 1 and <= 600
                ? seconds : 0;
    }
}
