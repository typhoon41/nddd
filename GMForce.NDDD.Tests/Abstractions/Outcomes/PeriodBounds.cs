namespace GMForce.NDDD.Tests.Abstractions.Outcomes;

internal sealed record PeriodBounds(DateTimeOffset Start, TimeSpan StartOffset, DateTimeOffset End, TimeSpan EndOffset)
{
    public static PeriodBounds Of(Period period) => new(period.StartDate, period.StartDate.Offset, period.EndDate, period.EndDate.Offset);

    public static PeriodBounds InUtc(DateTimeOffset start, DateTimeOffset end) => new(start, TimeSpan.Zero, end, TimeSpan.Zero);
}
