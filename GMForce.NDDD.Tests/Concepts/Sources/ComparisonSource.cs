namespace GMForce.NDDD.Tests.Concepts.Sources;

internal static class ComparisonSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new ComparisonData(Priority.Low, Priority.High, -1)).SetArgDisplayNames("lowerValueIsLess"),
        new TestCaseData(new ComparisonData(Priority.Medium, Priority.Medium, 0)).SetArgDisplayNames("equalValueIsSame"),
        new TestCaseData(new ComparisonData(Priority.High, Priority.Low, 1)).SetArgDisplayNames("higherValueIsGreater"),
    ];
}
