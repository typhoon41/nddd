namespace GMForce.NDDD.Tests.Persistance.Models;

internal sealed record RecordedEvent(string Name) : IDomainEvent
{
    public dynamic Data => Name;
}
