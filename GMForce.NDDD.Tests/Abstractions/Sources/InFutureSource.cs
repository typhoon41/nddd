namespace GMForce.NDDD.Tests.Abstractions.Sources;

internal static class InFutureSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new MomentData(Dates.BeforeRange, true)).SetArgDisplayNames("nowBeforeStart"),
        new TestCaseData(new MomentData(Dates.RangeStart, false)).SetArgDisplayNames("nowOnStart"),
        new TestCaseData(new MomentData(Dates.WithinRange, false)).SetArgDisplayNames("nowAfterStart"),
    ];
}
