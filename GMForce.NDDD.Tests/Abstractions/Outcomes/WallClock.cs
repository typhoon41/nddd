namespace GMForce.NDDD.Tests.Abstractions.Outcomes;

internal sealed record WallClock(DateTime Start, DateTime End)
{
    public static WallClock Of(Period period, TimeZoneInfo zone) => new(period.StartIn(zone), period.EndIn(zone));
}
