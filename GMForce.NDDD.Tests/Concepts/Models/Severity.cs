namespace GMForce.NDDD.Tests.Concepts.Models;

internal sealed class Severity(int value, string displayName) : Enumeration<int>(value, displayName)
{
    public static Severity Low => new(1, "Low");
    public static Severity Medium => new(2, "Medium");
    public static Severity High => new(3, "High");
}
