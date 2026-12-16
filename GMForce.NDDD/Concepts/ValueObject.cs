using System.Diagnostics.CodeAnalysis;

namespace GMForce.NDDD.Concepts;

public abstract class ValueObject
{
    protected abstract IEnumerable<object> GetAtomicValues();

    public static bool operator ==(ValueObject left, ValueObject right)
    {
        return left is null ? right is null : left.Equals(right);
    }

    public static bool operator !=(ValueObject left, ValueObject right)
    {
        return !(left == right);
    }

    [ExcludeFromCodeCoverage]
    public override bool Equals(object? obj)
    {
        if (obj == null || obj.GetType() != GetType())
        {
            return false;
        }

        return GetAtomicValues().SequenceEqual(((ValueObject)obj).GetAtomicValues());
    }

    [ExcludeFromCodeCoverage]
    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var value in GetAtomicValues())
        {
            hash.Add(value);
        }

        return hash.ToHashCode();
    }
}
