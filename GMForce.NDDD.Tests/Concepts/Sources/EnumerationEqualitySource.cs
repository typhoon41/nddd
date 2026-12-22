namespace GMForce.NDDD.Tests.Concepts.Sources;

internal static class EnumerationEqualitySource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new EnumerationEqualityData(Severity.Medium, Severity.Medium, true)).SetArgDisplayNames("sameValue"),
        new TestCaseData(new EnumerationEqualityData(Severity.Low, Severity.High, false)).SetArgDisplayNames("differentValue"),
        new TestCaseData(new EnumerationEqualityData(Severity.Medium, Urgency.Medium, false)).SetArgDisplayNames("differentConcreteType"),
        new TestCaseData(new EnumerationEqualityData(Severity.Medium, null, false)).SetArgDisplayNames("rightNull"),
        new TestCaseData(new EnumerationEqualityData(null, Severity.Medium, false)).SetArgDisplayNames("leftNull"),
        new TestCaseData(new EnumerationEqualityData(null, null, true)).SetArgDisplayNames("bothNull"),
    ];
}
