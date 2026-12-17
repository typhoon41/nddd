namespace GMForce.NDDD.Tests.Abstractions.Sources;

internal static class InPastSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new MomentData(Dates.WithinRange, false)).SetArgDisplayNames("nowBeforeEnd"),
        new TestCaseData(new MomentData(Dates.RangeEnd, false)).SetArgDisplayNames("nowOnEnd"),
        new TestCaseData(new MomentData(Dates.AfterRange, true)).SetArgDisplayNames("nowAfterEnd"),
    ];
}
