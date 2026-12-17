namespace GMForce.NDDD.Tests.Concepts;

internal sealed class EntityFixture
{
    [TestCaseSource(typeof(EntityEqualitySource), nameof(EntityEqualitySource.Cases))]
    public void EqualityFollowsTypeAndId(EntityEqualityData row)
    {
        var equal = row.Entity.Equals(row.Other);

        equal.ShouldEqual(row.Expected);
    }

    [Test]
    public void EqualEntitiesShareHashCode()
    {
        var entity = new OrderEntity(EntityIds.First);

        entity.GetHashCode().ShouldEqual(new OrderEntity(EntityIds.First).GetHashCode());
    }
}
