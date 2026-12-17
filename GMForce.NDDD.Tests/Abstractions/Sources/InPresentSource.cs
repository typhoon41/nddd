namespace GMForce.NDDD.Tests.Abstractions.Sources;

internal static class InPresentSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new MomentData(Dates.BeforeRange, false)).SetArgDisplayNames("nowBeforeRange"),
        new TestCaseData(new MomentData(Dates.WithinRange, true)).SetArgDisplayNames("nowWithinRange"),
        new TestCaseData(new MomentData(Dates.AfterRange, false)).SetArgDisplayNames("nowAfterRange"),
    ];
}
