namespace GMForce.NDDD.Tests.Concepts.Models;

/// <summary>An enumeration sharing <see cref="Priority"/>'s values, to tell the concrete types apart.</summary>
internal sealed class Urgency(int value, string displayName) : Enumeration<int>(value, displayName)
{
    public static Urgency Medium => new(2, "Medium");
}
