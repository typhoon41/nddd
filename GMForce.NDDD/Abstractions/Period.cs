namespace GMForce.NDDD.Abstractions;

public record Period
{
    public Period(DateTimeOffset startDate, DateTimeOffset endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentOutOfRangeException(nameof(startDate), $@"{nameof(startDate)} should be < {nameof(endDate)}");
        }

        StartDate = startDate.UtcDateTime;
        EndDate = endDate.UtcDateTime;
    }

    public DateTimeOffset StartDate { get; }

    public DateTimeOffset EndDate { get; }

    public TimeSpan Duration => EndDate - StartDate;

    public int InMinutes => (int)Math.Round(Duration.TotalMinutes);

    /// <summary>The instants of a wall-clock time range on one day in the given time zone.</summary>
    public static Period Within(DateOnly day, TimeOnly start, TimeOnly end, TimeZoneInfo zone) =>
        new(InstantOf(day, start, zone), InstantOf(day, end, zone));

    /// <summary>Whole days in the given time zone, from the first day's midnight to the end of the last day.</summary>
    public static Period Days(DateOnly first, DateOnly last, TimeZoneInfo zone) =>
        new(InstantOf(first, TimeOnly.MinValue, zone), InstantOf(last, TimeOnly.MaxValue, zone));

    public bool Contains(DateTimeOffset date) => date >= StartDate && date <= EndDate;

    /// <summary>Periods that only touch (one ends when the other starts) do not overlap.</summary>
    public bool Overlaps(Period other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return StartDate < other.EndDate && EndDate > other.StartDate;
    }

    public DateTime StartIn(TimeZoneInfo zone) => TimeZoneInfo.ConvertTime(StartDate, zone).DateTime;

    public DateTime EndIn(TimeZoneInfo zone) => TimeZoneInfo.ConvertTime(EndDate, zone).DateTime;

    public bool InFuture(TimeProvider timeProvider) => StartDate > timeProvider.GetUtcNow();

    public bool InPast(TimeProvider timeProvider) => EndDate < timeProvider.GetUtcNow();

    public bool InPresent(TimeProvider timeProvider) => Contains(timeProvider.GetUtcNow());

    public override string ToString() => $"[{StartDate:d}, {EndDate:d}]";

    private static DateTimeOffset InstantOf(DateOnly day, TimeOnly time, TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(zone);
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(day.ToDateTime(time, DateTimeKind.Unspecified), zone));
    }
}
