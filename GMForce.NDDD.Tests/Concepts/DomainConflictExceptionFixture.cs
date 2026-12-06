namespace GMForce.NDDD.Tests.Concepts;

internal sealed class DomainConflictExceptionFixture
{
    [Test]
    public void CarriesMessageOfDerivedConflict()
    {
        DomainConflictException conflict = new SlotTakenConflict();

        conflict.Message.ShouldBe(SlotTakenConflict.Reason);
    }

    private sealed class SlotTakenConflict() : DomainConflictException(Reason)
    {
        public const string Reason = "The slot is already taken.";
    }
}
