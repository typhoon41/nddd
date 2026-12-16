namespace GMForce.NDDD.Tests.Persistance;

internal sealed class EntityDtoFixture
{
    [Test]
    public void StartsWithoutDomainEvents()
    {
        var dto = new OrderDto();

        dto.DomainEvents.ShouldEqual([]);
    }

    [Test]
    public void AddsDomainEvent()
    {
        var dto = new OrderDto();

        dto.AddDomainEvent(new RecordedEvent(EventNames.OrderPlaced));

        dto.DomainEvents.ShouldEqual([new RecordedEvent(EventNames.OrderPlaced)]);
    }

    [Test]
    public void KeepsDomainEventsInOrder()
    {
        var dto = OrderDtoWith(EventNames.OrderPlaced);

        dto.AddDomainEvent(new RecordedEvent(EventNames.OrderPaid));

        dto.DomainEvents.ShouldEqual([new RecordedEvent(EventNames.OrderPlaced), new RecordedEvent(EventNames.OrderPaid)]);
    }

    [Test]
    public void ClearsDomainEvents()
    {
        var dto = OrderDtoWith(EventNames.OrderPlaced);

        dto.ClearDomainEvents();

        dto.DomainEvents.ShouldEqual([]);
    }

    private static OrderDto OrderDtoWith(string eventName)
    {
        var dto = new OrderDto();
        dto.AddDomainEvent(new RecordedEvent(eventName));
        return dto;
    }
}
