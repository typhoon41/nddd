namespace GMForce.NDDD.Tests.Abstractions.Sources;

internal static class OverlapSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new OverlapData(Dates.BeforeRange, Dates.WithinRange, true)).SetArgDisplayNames("overlapsStart"),
        new TestCaseData(new OverlapData(Dates.WithinRange, Dates.AfterRange, true)).SetArgDisplayNames("overlapsEnd"),
        new TestCaseData(new OverlapData(Dates.BeforeRange, Dates.AfterRange, true)).SetArgDisplayNames("containsWholePeriod"),
        new TestCaseData(new OverlapData(Dates.WithinRange, Dates.WithinRange, true)).SetArgDisplayNames("insidePeriod"),
        new TestCaseData(new OverlapData(Dates.BeforeRange, Dates.RangeStart, false)).SetArgDisplayNames("touchesStart"),
        new TestCaseData(new OverlapData(Dates.RangeEnd, Dates.AfterRange, false)).SetArgDisplayNames("touchesEnd"),
        new TestCaseData(new OverlapData(Dates.BeforeRange, Dates.BeforeRange, false)).SetArgDisplayNames("entirelyBefore"),
    ];
}
