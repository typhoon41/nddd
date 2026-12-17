namespace GMForce.NDDD.Tests.Concepts.Models;

internal sealed class Priority(int value, string displayName) : Enumeration<int>(value, displayName)
{
    public static Priority Low => new(1, "Low");
    public static Priority Medium => new(2, "Medium");
    public static Priority High => new(3, "High");
}
