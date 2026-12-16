namespace GMForce.NDDD.Tests.Comparison;

/// <summary>The single assertion of every test: whole outcomes compared once.</summary>
internal static class OutcomeExtensions
{
    public static void ShouldEqual<T>(this T actual, T expected) =>
        Assert.That(actual, Is.EqualTo(expected).UsingPropertiesComparer());

    public static void ShouldThrow<TException>(this Action act) where TException : Exception =>
        Assert.That(act, Throws.TypeOf<TException>());
}
