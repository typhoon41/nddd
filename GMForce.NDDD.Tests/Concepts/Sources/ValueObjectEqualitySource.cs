namespace GMForce.NDDD.Tests.Concepts.Sources;

internal static class ValueObjectEqualitySource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new ValueObjectEqualityData(new Money(Amounts.Hundred, Currencies.Euro), new Money(Amounts.Hundred, Currencies.Euro), true))
            .SetArgDisplayNames("allValuesMatch"),
        new TestCaseData(new ValueObjectEqualityData(new Money(Amounts.Hundred, Currencies.Euro), new Money(Amounts.TwoHundred, Currencies.Euro), false))
            .SetArgDisplayNames("amountDiffers"),
        new TestCaseData(new ValueObjectEqualityData(new Money(Amounts.Hundred, Currencies.Euro), new Money(Amounts.Hundred, Currencies.UsDollar), false))
            .SetArgDisplayNames("currencyDiffers"),
        new TestCaseData(new ValueObjectEqualityData(new Tags(TagNames.Urgent, TagNames.Billing), new Tags(TagNames.Urgent), false))
            .SetArgDisplayNames("extraValueOnLeft"),
        new TestCaseData(new ValueObjectEqualityData(new Tags(TagNames.Urgent), new Tags(TagNames.Urgent, TagNames.Billing), false))
            .SetArgDisplayNames("extraValueOnRight"),
        new TestCaseData(new ValueObjectEqualityData(new Money(Amounts.Hundred, Currencies.Euro), null, false))
            .SetArgDisplayNames("rightNull"),
        new TestCaseData(new ValueObjectEqualityData(null, null, true))
            .SetArgDisplayNames("bothNull"),
    ];
}
