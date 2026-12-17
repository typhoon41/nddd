namespace GMForce.NDDD.Tests.Concepts;

internal sealed class DomainConflictExceptionFixture
{
    [Test]
    public void CarriesDerivedConflictMessage()
    {
        DomainConflictException conflict = new SlotTakenConflict();

        conflict.Message.ShouldEqual(SlotTakenConflict.Reason);
    }
}
