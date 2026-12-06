namespace GMForce.NDDD.Tests.Abstractions;

internal static class PeriodSource
{
    public static IEnumerable<TestCaseData> ContainsCases()
    {
        yield return new TestCaseData(Dates.Before, false).SetName("beforeRange");
        yield return new TestCaseData(Dates.Earlier, true).SetName("onStartBoundary");
        yield return new TestCaseData(Dates.Between, true).SetName("withinRange");
        yield return new TestCaseData(Dates.Later, true).SetName("onEndBoundary");
        yield return new TestCaseData(Dates.After, false).SetName("afterRange");
    }

    public static IEnumerable<TestCaseData> InFutureCases()
    {
        yield return new TestCaseData(Dates.Before, true).SetName("currentTimeBeforeStartIsInFuture");
        yield return new TestCaseData(Dates.Between, false).SetName("currentTimeAfterStartIsNotInFuture");
    }

    public static IEnumerable<TestCaseData> InPastCases()
    {
        yield return new TestCaseData(Dates.Between, false).SetName("currentTimeBeforeEndIsNotInPast");
        yield return new TestCaseData(Dates.After, true).SetName("currentTimeAfterEndIsInPast");
    }

    public static IEnumerable<TestCaseData> OverlapsCases()
    {
        yield return new TestCaseData(Dates.Before, Dates.Between, true).SetName("overlapsStart");
        yield return new TestCaseData(Dates.Between, Dates.After, true).SetName("overlapsEnd");
        yield return new TestCaseData(Dates.Before, Dates.After, true).SetName("containsWholePeriod");
        yield return new TestCaseData(Dates.Between, Dates.Between, true).SetName("insidePeriod");
        yield return new TestCaseData(Dates.Before, Dates.Earlier, false).SetName("touchesStart");
        yield return new TestCaseData(Dates.Later, Dates.After, false).SetName("touchesEnd");
        yield return new TestCaseData(Dates.Before, Dates.Before, false).SetName("entirelyBefore");
    }

    public static IEnumerable<TestCaseData> WithinCases()
    {
        yield return new TestCaseData(new DateOnly(2026, 1, 15), new DateTimeOffset(2026, 1, 15, 13, 0, 0, TimeSpan.Zero)).SetName("winterIsUtcPlusOne");
        yield return new TestCaseData(new DateOnly(2026, 7, 15), new DateTimeOffset(2026, 7, 15, 12, 0, 0, TimeSpan.Zero)).SetName("summerIsUtcPlusTwo");
        yield return new TestCaseData(new DateOnly(2026, 3, 29), new DateTimeOffset(2026, 3, 29, 12, 0, 0, TimeSpan.Zero)).SetName("changeOverDayAfterTheSwitch");
    }

    public static IEnumerable<TestCaseData> InPresentCases()
    {
        yield return new TestCaseData(Dates.Before, false).SetName("currentTimeBeforeRangeIsNotInPresent");
        yield return new TestCaseData(Dates.Between, true).SetName("currentTimeWithinRangeIsInPresent");
        yield return new TestCaseData(Dates.After, false).SetName("currentTimeAfterRangeIsNotInPresent");
    }
}
