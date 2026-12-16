namespace GMForce.NDDD.Tests.Concepts;

internal sealed class ValueObjectFixture
{
    [TestCaseSource(typeof(ValueObjectEqualitySource), nameof(ValueObjectEqualitySource.Cases))]
    public void EqualityFollowsAtomicValues(ValueObjectEqualityData row)
    {
        var equal = row.Left == row.Right;

        equal.ShouldEqual(row.Expected);
    }

    [Test]
    public void InequalityNegatesEquality()
    {
        var unequal = new Money(Amounts.Hundred, Currencies.Euro) != new Money(Amounts.Hundred, Currencies.UsDollar);

        unequal.ShouldEqual(true);
    }

    [Test]
    public void EqualValuesShareHashCode()
    {
        var money = new Money(Amounts.Hundred, Currencies.Euro);

        money.GetHashCode().ShouldEqual(new Money(Amounts.Hundred, Currencies.Euro).GetHashCode());
    }

    [Test]
    public void HashesWithoutAtomicValues()
    {
        var empty = new Tags();

        empty.GetHashCode().ShouldEqual(new Tags().GetHashCode());
    }
}
