namespace GMForce.NDDD.Tests.Concepts.Models;

internal sealed class SlotTakenConflict() : DomainConflictException(Reason)
{
    public const string Reason = "The slot is already taken.";
}
