namespace GMForce.NDDD.Tests.Abstractions.Sources;

internal static class WithinSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new WithinData(new DateOnly(2026, 1, 15), new DateTimeOffset(2026, 1, 15, 13, 0, 0, TimeSpan.Zero)))
            .SetArgDisplayNames("winterIsUtcPlusOne"),
        new TestCaseData(new WithinData(new DateOnly(2026, 7, 15), new DateTimeOffset(2026, 7, 15, 12, 0, 0, TimeSpan.Zero)))
            .SetArgDisplayNames("summerIsUtcPlusTwo"),
        new TestCaseData(new WithinData(new DateOnly(2026, 3, 29), new DateTimeOffset(2026, 3, 29, 12, 0, 0, TimeSpan.Zero)))
            .SetArgDisplayNames("dayOfTheSwitch"),
    ];
}
