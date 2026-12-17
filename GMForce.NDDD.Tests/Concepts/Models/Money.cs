namespace GMForce.NDDD.Tests.Concepts.Models;

internal sealed class Money(decimal amount, string currency) : ValueObject
{
    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return amount;
        yield return currency;
    }
}
