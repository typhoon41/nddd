namespace GMForce.NDDD.Tests.Concepts;

internal sealed class EnumerationFixture
{
    [Test]
    public void ToStringReturnsDisplayName()
    {
        var text = Priority.Medium.ToString();

        text.ShouldEqual("Medium");
    }

    [TestCaseSource(typeof(ComparisonSource), nameof(ComparisonSource.Cases))]
    public void ComparesByValue(ComparisonData row)
    {
        var sign = Math.Sign(row.Left.CompareTo(row.Right));

        sign.ShouldEqual(row.ExpectedSign);
    }

    [Test]
    public void RejectsComparisonWithNull()
    {
        Action act = () => _ = Priority.Low.CompareTo(null);

        act.ShouldThrow<ArgumentNullException>();
    }

    [TestCaseSource(typeof(EnumerationEqualitySource), nameof(EnumerationEqualitySource.Cases))]
    public void EqualityFollowsTypeAndValue(EnumerationEqualityData row)
    {
        var equal = row.Left == row.Right;

        equal.ShouldEqual(row.Expected);
    }

    [Test]
    public void InequalityNegatesEquality()
    {
        var unequal = Priority.Low != Priority.High;

        unequal.ShouldEqual(true);
    }

    [Test]
    public void EqualValuesShareHashCode()
    {
        var priority = Priority.Medium;

        priority.GetHashCode().ShouldEqual(Priority.Medium.GetHashCode());
    }
}
