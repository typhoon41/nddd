namespace GMForce.NDDD.Tests.Concepts.Sources;

internal static class EnumerationEqualitySource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new EnumerationEqualityData(Priority.Medium, Priority.Medium, true)).SetArgDisplayNames("sameValue"),
        new TestCaseData(new EnumerationEqualityData(Priority.Low, Priority.High, false)).SetArgDisplayNames("differentValue"),
        new TestCaseData(new EnumerationEqualityData(Priority.Medium, Urgency.Medium, false)).SetArgDisplayNames("differentConcreteType"),
        new TestCaseData(new EnumerationEqualityData(Priority.Medium, null, false)).SetArgDisplayNames("rightNull"),
        new TestCaseData(new EnumerationEqualityData(null, Priority.Medium, false)).SetArgDisplayNames("leftNull"),
        new TestCaseData(new EnumerationEqualityData(null, null, true)).SetArgDisplayNames("bothNull"),
    ];
}
