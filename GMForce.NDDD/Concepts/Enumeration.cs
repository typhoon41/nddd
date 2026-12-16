using System.Diagnostics.CodeAnalysis;

namespace GMForce.NDDD.Concepts;

public abstract class Enumeration<T>(T value, string displayName) : IComparable where T : IComparable
{
    public T Value { get; } = value;

    public string DisplayName { get; } = displayName;

    public override string ToString() => DisplayName;

    [ExcludeFromCodeCoverage]
    public int CompareTo(object? obj)
    {
        ArgumentNullException.ThrowIfNull(obj);
        return Value.CompareTo(((Enumeration<T>)obj).Value);
    }

    [ExcludeFromCodeCoverage]
    public override bool Equals(object? obj)
    {
        if (obj is Enumeration<T> otherValue)
        {
            var typeMatches = GetType() == obj.GetType();
            var valueMatches = Value.Equals(otherValue.Value);

            return typeMatches && valueMatches;
        }

        return false;
    }

    public override int GetHashCode() => HashCode.Combine(Value);

    public static bool operator ==(Enumeration<T>? left, Enumeration<T>? right) => left?.Equals(right) ?? right is null;

    public static bool operator !=(Enumeration<T>? left, Enumeration<T>? right) => !(left == right);
}
