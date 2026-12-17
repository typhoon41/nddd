namespace GMForce.NDDD.Tests.Concepts.Sources;

internal static class EntityEqualitySource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new EntityEqualityData(new OrderEntity(EntityIds.First), new OrderEntity(EntityIds.First), true))
            .SetArgDisplayNames("sameTypeAndId"),
        new TestCaseData(new EntityEqualityData(new OrderEntity(EntityIds.First), new OrderEntity(EntityIds.Second), false))
            .SetArgDisplayNames("differentId"),
        new TestCaseData(new EntityEqualityData(new OrderEntity(EntityIds.First), new CustomerEntity(EntityIds.First), false))
            .SetArgDisplayNames("differentConcreteType"),
        new TestCaseData(new EntityEqualityData(new OrderEntity(EntityIds.First), null, false))
            .SetArgDisplayNames("null"),
    ];
}
