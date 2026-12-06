namespace GMForce.NDDD.Tests.Abstractions;

internal sealed class PeriodFixture
{
    [Test]
    public void ThrowsWhenStartDateIsAfterEndDate()
    {
        Action act = () => new Period(Dates.Later, Dates.Earlier);

        Should.Throw<ArgumentOutOfRangeException>(act);
    }

    [Test]
    public void CreatesWithValidDateRange()
    {
        var period = new Period(Dates.Earlier, Dates.Later);

        period.StartDate.ShouldBe(Dates.Earlier);
        period.EndDate.ShouldBe(Dates.Later);
    }

    [TestCaseSource(typeof(PeriodSource), nameof(PeriodSource.ContainsCases))]
    public void ContainsReflectsDatePosition(DateTimeOffset date, bool expected)
    {
        var period = new Period(Dates.Earlier, Dates.Later);

        period.Contains(date).ShouldBe(expected);
    }

    [TestCaseSource(typeof(PeriodSource), nameof(PeriodSource.InFutureCases))]
    public void InFutureReflectsCurrentTime(DateTimeOffset now, bool expected)
    {
        var period = new Period(Dates.Earlier, Dates.Later);

        period.InFuture(FakeTimeAt(now)).ShouldBe(expected);
    }

    [TestCaseSource(typeof(PeriodSource), nameof(PeriodSource.InPastCases))]
    public void InPastReflectsCurrentTime(DateTimeOffset now, bool expected)
    {
        var period = new Period(Dates.Earlier, Dates.Later);

        period.InPast(FakeTimeAt(now)).ShouldBe(expected);
    }

    [TestCaseSource(typeof(PeriodSource), nameof(PeriodSource.InPresentCases))]
    public void InPresentReflectsCurrentTime(DateTimeOffset now, bool expected)
    {
        var period = new Period(Dates.Earlier, Dates.Later);

        period.InPresent(FakeTimeAt(now)).ShouldBe(expected);
    }

    [Test]
    public void InMinutesCalculatesDuration()
    {
        var period = new Period(Dates.KnownStart, Dates.KnownEnd);

        period.InMinutes.ShouldBe(Dates.KnownDurationMinutes);
    }

    [Test]
    public void DurationIsTimeBetweenEnds()
    {
        var period = new Period(Dates.KnownStart, Dates.KnownEnd);

        period.Duration.ShouldBe(TimeSpan.FromMinutes(Dates.KnownDurationMinutes));
    }

    [TestCaseSource(typeof(PeriodSource), nameof(PeriodSource.OverlapsCases))]
    public void OverlapsOnlyWhenSharingTime(DateTimeOffset otherStart, DateTimeOffset otherEnd, bool expected)
    {
        var period = new Period(Dates.Earlier, Dates.Later);

        period.Overlaps(new Period(otherStart, otherEnd)).ShouldBe(expected);
    }

    [TestCaseSource(typeof(PeriodSource), nameof(PeriodSource.WithinCases))]
    public void WithinConvertsWallClockToUtc(DateOnly day, DateTimeOffset expectedStart)
    {
        var period = Period.Within(day, new TimeOnly(14, 0), new TimeOnly(15, 30), Zones.Belgrade);

        period.ShouldBe(new Period(expectedStart, expectedStart.AddMinutes(90)));
    }

    [Test]
    public void DaysSpanWholeLocalDays()
    {
        var period = Period.Days(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 6), Zones.Belgrade);

        period.ShouldBe(new Period(new DateTimeOffset(2026, 11, 30, 23, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 12, 6, 22, 59, 59, TimeSpan.Zero).AddTicks(TimeSpan.TicksPerSecond - 1)));
    }

    [Test]
    public void StartInAndEndInReadWallClockBack()
    {
        var period = Period.Within(new DateOnly(2026, 7, 15), new TimeOnly(14, 0), new TimeOnly(15, 30), Zones.Belgrade);

        (period.StartIn(Zones.Belgrade), period.EndIn(Zones.Belgrade))
            .ShouldBe((new DateTime(2026, 7, 15, 14, 0, 0), new DateTime(2026, 7, 15, 15, 30, 0)));
    }

    [Test]
    public void DerivedPeriodKeepsBaseValues()
    {
        Period period = new ShiftPeriod(Dates.KnownStart, Dates.KnownEnd, "morning");

        period.InMinutes.ShouldBe(Dates.KnownDurationMinutes);
    }

    [Test]
    public void ToStringFormatsAsBracketedDateRange()
    {
        var period = new Period(Dates.KnownStart, Dates.KnownEnd);

        period.ToString().ShouldBe($"[{period.StartDate:d}, {period.EndDate:d}]");
    }

    private sealed record ShiftPeriod(DateTimeOffset Start, DateTimeOffset End, string Name) : Period(Start, End);

    private static TimeProvider FakeTimeAt(DateTimeOffset at)
    {
        var timeProvider = A.Fake<TimeProvider>();
        A.CallTo(() => timeProvider.GetUtcNow()).Returns(at);
        return timeProvider;
    }
}
