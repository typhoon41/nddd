using System.ComponentModel.DataAnnotations.Schema;
using GMForce.NDDD.Contracts;

namespace GMForce.NDDD.Persistance;

public abstract record EntityDto
{
    [NotMapped]
    public IList<IDomainEvent> DomainEvents { get; } = [];
    public Guid Id { get; set; }

    public void AddDomainEvent(IDomainEvent @event) => DomainEvents.Add(@event);

    public void ClearDomainEvents() => DomainEvents.Clear();
}
