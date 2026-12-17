namespace GMForce.NDDD.Tests.Codebooks;

/// <summary>A range from <see cref="RangeStart"/> to <see cref="RangeEnd"/>, the moments around it, and one hour.</summary>
internal static class Dates
{
    public const int HourInMinutes = 60;

    public static DateTimeOffset BeforeRange => new(2022, 1, 1, 0, 0, 0, TimeSpan.Zero);
    public static DateTimeOffset RangeStart => new(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
    public static DateTimeOffset WithinRange => new(2025, 6, 1, 0, 0, 0, TimeSpan.Zero);
    public static DateTimeOffset RangeEnd => new(2026, 12, 31, 0, 0, 0, TimeSpan.Zero);
    public static DateTimeOffset AfterRange => new(2028, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static DateTimeOffset HourStart => new(2024, 6, 1, 10, 0, 0, TimeSpan.Zero);
    public static DateTimeOffset HourEnd => new(2024, 6, 1, 11, 0, 0, TimeSpan.Zero);
}
