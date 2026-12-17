namespace GMForce.NDDD.Tests.Abstractions.Sources;

internal static class ContainsSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new MomentData(Dates.BeforeRange, false)).SetArgDisplayNames("beforeRange"),
        new TestCaseData(new MomentData(Dates.RangeStart, true)).SetArgDisplayNames("onStart"),
        new TestCaseData(new MomentData(Dates.WithinRange, true)).SetArgDisplayNames("withinRange"),
        new TestCaseData(new MomentData(Dates.RangeEnd, true)).SetArgDisplayNames("onEnd"),
        new TestCaseData(new MomentData(Dates.AfterRange, false)).SetArgDisplayNames("afterRange"),
    ];
}
