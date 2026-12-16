namespace GMForce.NDDD.Tests.Concepts.Models;

/// <summary>A value object whose number of atomic values varies.</summary>
internal sealed class Tags(params string[] names) : ValueObject
{
    protected override IEnumerable<object> GetAtomicValues() => names;
}
